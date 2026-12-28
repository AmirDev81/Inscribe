using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Shapes;
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.LowLevelPhysics2D.PhysicsShape;
namespace Inscribe.NewRingUI
{
    [RequireComponent(typeof(UIDocument))]
    public class RingScreen : Singleton<RingScreen>
    {
        public static bool isPanelOn = false;
        private ShapeReserve reserve;
        private ShapeRing ring;

        private List<ComboData> combos = new List<ComboData>();
        [SerializeField] private List<ComboRecipe> recipes;
        [SerializeField] private ShapeDropTable dropTable;

        private VisualElement root;
        private VisualElement reserveList;
        private Label reserveCounter;
        private Button closeButton;
        private VisualElement ringArea;
        private Label ringCounter;
        private readonly Button[] ringButtons = new Button[ShapeRing.SlotCount];
        private readonly Action[] ringClicks = new Action[ShapeRing.SlotCount];
        
        private readonly EventCallback<PointerEnterEvent>[] ringPointerEnters =
            new EventCallback<PointerEnterEvent>[ShapeRing.SlotCount];
        private readonly EventCallback<PointerLeaveEvent>[] ringPointerLeaves =
            new EventCallback<PointerLeaveEvent>[ShapeRing.SlotCount];

        private int hoveredSlot = -1;

        private int selectedIndex = -1;
        private ScrollView comboList;
        private Label comboCounter;
        private ComboData chosenCombo;
        private Label placementHint;
        private VisualElement replacementOverlay;
        private Label currentShapeLabel;
        private Label incomingShapeLabel;
        private Label replacementCostLabel;
        private Button cancelReplacementButton;
        private Button confirmReplacementButton;
        private int pendingReplacementSlot = -1;
        private int pendingReserveIndex = -1;
        private Label replacementWarningLabel;
        private Label frontSlotLabel;

        private Label activationRuneCounter;
        private PlayerStats playerStats;


        private class ComboCardData
        {
            public Combo GameplayCombo;
            public ComboData Data;
            public bool IsAssembled;
            public bool IsUnlocked;
            public bool IsActive;
            public bool IsFront;

            public readonly HashSet<int> Slots = new HashSet<int>();
        }

        private List<ComboCardData> activeCombos = new List<ComboCardData>();

        private void OnEnable()
        {
            AddComboData();
            root = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("root");
            reserveList = root.Q<VisualElement>("reserveList");
            reserveCounter = root.Q<Label>("reserveCounter");
            closeButton = root.Q<Button>("closeButton");
            ringArea = root.Q<VisualElement>("ringArea");
            ringCounter = root.Q<Label>("ringCounter");
            comboList = root.Q<ScrollView>("comboList");
            comboCounter = root.Q<Label>("comboCounter");
            activationRuneCounter = root.Q<Label>("activationRuneCounter");
            placementHint = root.Q<Label>("placementHint");
            replacementOverlay = root.Q<VisualElement>("replacementOverlay");
            currentShapeLabel = root.Q<Label>("currentShapeLabel");
            incomingShapeLabel = root.Q<Label>("incomingShapeLabel");
            replacementCostLabel = root.Q<Label>("replacementCostLabel");
            cancelReplacementButton = root.Q<Button>("cancelReplacementButton");
            confirmReplacementButton = root.Q<Button>("confirmReplacementButton");
            replacementWarningLabel = root.Q<Label>(className: "replacement-warning");
            frontSlotLabel = root.Q<Label>("frontSlotLabel");

            playerStats = PlayerStats.Instance;
            if (playerStats != null)
            {
                playerStats.ActivationRunesChanged += RefreshActivationRuneCount;
                RefreshActivationRuneCount(playerStats.ActivationRunes);
            }
            cancelReplacementButton.clicked += CancelReplacement;   
            confirmReplacementButton.clicked += ConfirmReplacement;
            replacementOverlay.style.display = DisplayStyle.None;
            reserve = GetComponent<ShapeReserve>();
            ring = GetComponent<ShapeRing>();

            for (int i = 0; i < ShapeRing.SlotCount; i++)
            {
                int slot = i;
                ringButtons[i] = root.Q<Button>($"slot{i + 1}");
                ringClicks[i] = () => InstallSelected(slot);
                ringButtons[i].clicked += ringClicks[i];

                ringPointerEnters[i] = _ =>
                {
                    hoveredSlot = slot;
                    RefreshPlacementHint();
                };

                ringPointerLeaves[i] = _ =>
                {
                    if (hoveredSlot == slot)
                    {
                        hoveredSlot = -1;
                        RefreshPlacementHint();
                    }
                };

                ringButtons[i].RegisterCallback(ringPointerEnters[i]);
                ringButtons[i].RegisterCallback(ringPointerLeaves[i]);

            }


            closeButton.clicked += Hide;
            reserve.Changed += OnReserveChanged;
            ring.Changed += RefreshRing;
            OnReserveChanged();
            RefreshRing();
            Hide();

        }
        private void Start()
        {
            ring.InitializeCombos(recipes);
            RefreshRing();
        }
        private void AddComboData()
        {
            combos.Clear();
            foreach (var r in recipes)
            {
                var icon = dropTable.GetIcon(r.shape1);
                var stats = dropTable.GetShapeStats(r.shape1);
                var shape1 = DataFactory.Create(r.shape1, icon, stats);

                icon = dropTable.GetIcon(r.shape2);
                stats = dropTable.GetShapeStats(r.shape2);
                var shape2 = DataFactory.Create(r.shape2, icon, stats);

                combos.Add(DataFactory.Create(r, shape1, shape2));
            }
        }
        private void OnDisable()
        {
            for (int i = 0; i < ShapeRing.SlotCount; i++)
            {
                if (ringButtons[i] == null)
                    return;

                if (ringClicks[i] != null)
                    ringButtons[i].clicked -= ringClicks[i];

                if (ringPointerEnters[i] != null)
                    ringButtons[i].UnregisterCallback(ringPointerEnters[i]);

                if (ringPointerLeaves[i] != null)
                    ringButtons[i].UnregisterCallback(ringPointerLeaves[i]);
            }

            if (cancelReplacementButton != null)
                cancelReplacementButton.clicked -= CancelReplacement;

            if (confirmReplacementButton != null)
                confirmReplacementButton.clicked -= ConfirmReplacement;

            if (closeButton != null)
                closeButton.clicked -= Hide;

            if (reserve != null)
                reserve.Changed -= OnReserveChanged;

            if (ring != null)
                ring.Changed -= RefreshRing;

            if (playerStats != null)
            {
                playerStats.ActivationRunesChanged -= RefreshActivationRuneCount;
                playerStats = null;
            }
        }
        public void Show()
        {
            root.style.display = DisplayStyle.Flex;
            isPanelOn = true;
        }
        public void Hide()
        {
            root.style.display = DisplayStyle.None;
            if (reserve.NewIndex != -1)
            {
                reserve.SetNewIndex(-1);
                RefreshReserve();
            }
            isPanelOn = false;
        }
        private void OnReserveChanged()
        {
            // Indexes shift when the reserve changes, so drop the selection.
            selectedIndex = -1;
            RefreshReserve();
        }
        public void ToggleSelection(int index)
        {
            selectedIndex = selectedIndex == index ? -1 : index;
            RefreshReserve();
        }
        private void InstallSelected(int slot)
        {
            if (selectedIndex < 0)
                return;

            ShapeData currentShape = ring.Get(slot);

            // Empty slots are always free to install into.
            if (currentShape == null)
            {
                ring.InstallFromReserve(reserve, selectedIndex, slot);
                return;
            }

            // Store the exact operation awaiting confirmation.
            pendingReplacementSlot = slot;
            pendingReserveIndex = selectedIndex;

            ShapeData incomingShape = reserve.Shapes[pendingReserveIndex];

            currentShapeLabel.text = currentShape.DisplayName;
            incomingShapeLabel.text = incomingShape.DisplayName;
            replacementCostLabel.text =
                $"{PlayerStats.Instance.NextRingReplacementCost} SHARDS";

            replacementWarningLabel.text =
                "The displaced shape will return to your reserve.";

            replacementOverlay.style.display = DisplayStyle.Flex;
        }
        private void CancelReplacement()
        {
            pendingReplacementSlot = -1;
            pendingReserveIndex = -1;

            replacementOverlay.style.display = DisplayStyle.None;
        }
        private void ConfirmReplacement()
        {
            // Validate the pending operation before charging.
            if (pendingReplacementSlot < 0 ||
                pendingReplacementSlot >= ShapeRing.SlotCount ||
                pendingReserveIndex < 0 ||
                pendingReserveIndex >= reserve.Shapes.Count)
            {
                CancelReplacement();
                return;
            }

            // The target must still contain an installed shape.
            if (ring.Get(pendingReplacementSlot) == null)
            {
                CancelReplacement();
                return;
            }

            if (!PlayerStats.Instance.TryPurchaseRingReplacement())
            {
                replacementWarningLabel.text = "NOT ENOUGH SHARDS.";
                return;
            }

            ring.InstallFromReserve(
                reserve,
                pendingReserveIndex,
                pendingReplacementSlot
            );

            CancelReplacement();
        }
        private void RefreshReserve()
        {
            reserveList.Clear();

            for (int i = reserve.Shapes.Count - 1; i >= 0; i--)
            {
                int index = i;
                VisualElement card = CreateReserveSlot(reserve.Shapes[i], i == reserve.NewIndex);
                card.EnableInClassList("selected", i == selectedIndex);
                card.RegisterCallback<ClickEvent>(_ => ToggleSelection(index));
                reserveList.Add(card);
            }

            reserveCounter.text = $"{reserve.Shapes.Count:00} / {ShapeReserve.Capacity:00}";
            ringArea.EnableInClassList("placing", selectedIndex >= 0);
            RefreshPlacementHint();
        }
        private void RefreshRing()
        {
            for (int i = 0; i < ShapeRing.SlotCount; i++)
            {
                ShapeData shape = ring.Get(i);
                VisualElement box = ringButtons[i].Q<VisualElement>(className: "ring-icon-box");
                box.Clear();
                ringButtons[i].EnableInClassList("empty", shape == null);
                ringButtons[i].RemoveFromClassList("selected");
                ringButtons[i].RemoveFromClassList("combo-linked");
                if (shape == null)
                {
                    box.Add(CreateLabel("+", "plus"));
                    continue;
                }
                ringButtons[i].EnableInClassList("front", i == ring.FrontSlotIndex);
                VisualElement icon = new VisualElement();
                icon.AddToClassList("installed-icon");
                SetIcon(icon, shape);
                icon.style.unityBackgroundImageTintColor = shape.Color;

                box.Add(icon);
            }
            frontSlotLabel.text = $"FRONT SLOT {ring.FrontSlotIndex + 1:00}";
            ringCounter.text = $"{ring.InstalledCount:00} / {ShapeRing.SlotCount:00} INSTALLED";
            RefreshCombos();
        }
        private void SetDetailIcon(string name, ShapeData shape)
        {
            VisualElement icon = root.Q<VisualElement>(name);
            SetIcon(icon, shape);
            icon.style.unityBackgroundImageTintColor = shape.Color;
        }
        private void SetIcon(VisualElement element, ShapeData shape)
        {
            if (shape.Icon != null)
            {
                element.style.backgroundImage = new StyleBackground(shape.Icon);
            }
            else
            {
                element.style.backgroundImage = StyleKeyword.None;
                Debug.LogWarning($"Shape  has no usable icon.");
            }
        }
        private VisualElement CreateReserveSlot(ShapeData shape, bool isNew)
        {
            VisualElement slot = new VisualElement();
            slot.AddToClassList("reserve-slot");

            VisualElement icon = new VisualElement();
            icon.AddToClassList("slot-icon");
            icon.style.backgroundImage = new StyleBackground(shape.Icon);
            icon.style.unityBackgroundImageTintColor = shape.Color;
            slot.Add(icon);

            VisualElement info = new VisualElement();
            info.Add(CreateLabel(shape.DisplayName, "slot-name"));
            // + green - ()
            foreach (var line in shape.StatLines)
            {
                if (line.normalColor)
                    info.Add(CreateLabel(line.stat, line.stat[0] == '+' ? "slot-green-stat" : "slot-red-stat"));
                else
                    info.Add(CreateLabel(line.stat, line.stat[0] == '-' ? "slot-green-stat" : "slot-red-stat"));
            }

            slot.Add(info);

            if (isNew)
            {
                slot.AddToClassList("new-shape");
                slot.Add(CreateLabel("NEW", "new-tag"));
            }

            return slot;
        }
        private void RefreshCombos()
        {
            activeCombos.Clear();

            foreach (Combo gameplayCombo in ring.Combos)
            {
                ComboType type = gameplayCombo.Recipe.comboType;

                // Only show combos discovered during this run.
                if (!CombosActive.IsDiscovered(type))
                    continue;

                ComboData data = combos.Find(c => c.Recipe == gameplayCombo.Recipe);

                if (data == null)
                {
                    Debug.LogWarning(
                        $"[RingScreen] No ComboData found for {gameplayCombo.Recipe.comboName}."
                    );
                    continue;
                }

                IReadOnlyList<ComboMatch> matches = ring.GetMatches(gameplayCombo);

                ComboCardData cardData = new ComboCardData
                {
                    GameplayCombo = gameplayCombo,
                    Data = data,
                    IsAssembled = matches.Count > 0,
                    IsUnlocked = CombosActive.IsUnlocked(type),
                    IsActive = gameplayCombo.isActive
                };

                foreach (ComboMatch match in matches)
                {
                    cardData.Slots.Add(match.FirstSlot);
                    cardData.Slots.Add(match.SecondSlot);

                    if (match.IsFront)
                        cardData.IsFront = true;
                }

                activeCombos.Add(cardData);
            }

            // Preserve the selected card while its combo remains discovered.
            if (!activeCombos.Exists(c => c.Data == chosenCombo))
            {
                chosenCombo = activeCombos.Count > 0
                    ? activeCombos[0].Data
                    : null;
            }

            comboList.Clear();

            foreach (ComboCardData combo in activeCombos)
                comboList.Add(CreateComboCard(combo));

            comboCounter.text = $"{activeCombos.Count:00} DISCOVERED";

            RefreshHighlights();
            RefreshDetails();
        }
        private void ChooseCombo(ComboData combo)
        {
            chosenCombo = combo;
            RefreshCombos();
        }
        private VisualElement CreateComboCard(ComboCardData combo)
        {
            ComboData data = combo.Data;

            VisualElement card = new VisualElement();
            card.AddToClassList("combo-card");
            card.EnableInClassList("chosen", data == chosenCombo);
            card.RegisterCallback<ClickEvent>(_ => ChooseCombo(data));

            VisualElement top = new VisualElement();
            top.AddToClassList("combo-top");

            top.Add(CreateLabel(data.DisplayName, "combo-name"));

            VisualElement state = new VisualElement();
            state.AddToClassList("combo-card-state");

            if (!combo.IsAssembled)
                state.Add(CreateLabel("INCOMPLETE", "badge-active"));
            else if (!combo.IsUnlocked)
                state.Add(CreateLabel("RUNE REQUIRED", "badge-active"));
            else if (combo.IsActive && combo.IsFront)
                state.Add(CreateLabel("×2 FRONT", "badge-front"));
            else if (combo.IsActive)
                state.Add(CreateLabel("ACTIVE", "badge-active"));
            else
                state.Add(CreateLabel("UNLOCKED", "badge-active"));

            state.Add(CreateActivationRuneButton(combo));
            top.Add(state);

            card.Add(top);

            VisualElement pair = new VisualElement();
            pair.AddToClassList("combo-pair");

            AddPairShape(pair, data.ShapeA);
            pair.Add(CreateLabel("+", "pair-plus"));
            AddPairShape(pair, data.ShapeB);

            card.Add(pair);
            card.Add(CreateLabel(data.ShortDescription, "combo-desc"));

            return card;
        }
        private Button CreateActivationRuneButton(ComboCardData combo)
        {
            Button button = new Button();
            button.AddToClassList("rune-button");
            button.EnableInClassList("unlocked", combo.IsUnlocked);

            button.userData = combo;

            VisualElement sigil = new VisualElement();
            sigil.AddToClassList("rune-sigil");

            string[] points =
            {
        "rune-point-top",
        "rune-point-right",
        "rune-point-bottom",
        "rune-point-left"
    };

            foreach (string pointClass in points)
            {
                VisualElement point = new VisualElement();
                point.AddToClassList("rune-point");
                point.AddToClassList(pointClass);
                sigil.Add(point);
            }

            VisualElement core = new VisualElement();
            core.AddToClassList("rune-core");
            sigil.Add(core);

            button.Add(sigil);

            button.SetEnabled(
                combo.IsAssembled &&
                !combo.IsUnlocked &&
                playerStats != null &&
                playerStats.ActivationRunes > 0
            );

            button.RegisterCallback<ClickEvent>(evt =>
            {
                // Prevent the parent card from also receiving this click.
                evt.StopPropagation();

                if (!combo.IsAssembled ||
                    combo.IsUnlocked ||
                    playerStats == null ||
                    playerStats.ActivationRunes <= 0)
                {
                    return;
                }

                if (ring.TryUnlockCombo(combo.GameplayCombo.Recipe.comboType))
                    RefreshRing();
            });

            return button;
        }
        private void AddPairShape(VisualElement pair, ShapeData shape)
        {
            VisualElement icon = new VisualElement();
            icon.AddToClassList("pair-icon");
            SetIcon(icon, shape);
            pair.Add(icon);
            pair.Add(CreateLabel(shape.DisplayName, "pair-name"));
        }
        private void RefreshHighlights()
        {
            ComboCardData chosen = activeCombos.Find(c => c.Data == chosenCombo);

            for (int i = 0; i < ShapeRing.SlotCount; i++)
            {
                bool isChosen = chosen != null && chosen.Slots.Contains(i);
                bool isLinked = activeCombos.Exists(c => c.Slots.Contains(i));

                ringButtons[i].EnableInClassList("selected", isChosen);
                ringButtons[i].EnableInClassList("combo-linked", isLinked && !isChosen);
            }
        }
        private void RefreshDetails()
        {
            ComboCardData chosen = activeCombos.Find(c => c.Data == chosenCombo);
            Visibility visibility = chosen == null ? Visibility.Hidden : Visibility.Visible;

            foreach (string name in new[] { "detailTitle", "detailPair", "detailDescription", "detailBonus" })
            {
                root.Q<VisualElement>(name).style.visibility = visibility;
            }

            if (chosen == null)
            {
                return;
            }

            ComboData data = chosen.Data;
            root.Q<Label>("detailName").text = data.DisplayName;
            root.Q<Label>("detailPairName").text = $"{data.ShapeA.DisplayName} + {data.ShapeB.DisplayName}".ToUpper();
            root.Q<Label>("detailHeading").text = data.Heading;
            root.Q<Label>("detailBody").text = data.Details;

            if (!chosen.IsAssembled)
            {
                root.Q<Label>("bonusValue").text = "INCOMPLETE";
                root.Q<Label>("bonusNote").text = "Reassemble this pair to restore its unlocked effect.";
            }
            else if (!chosen.IsUnlocked)
            {
                root.Q<Label>("bonusValue").text = "RUNE REQUIRED";
                root.Q<Label>("bonusNote").text = "Spend an Activation Rune to unlock this combo for the run.";
            }
            else if (chosen.IsActive && chosen.IsFront)
            {
                root.Q<Label>("bonusValue").text = "×2 EFFECT";
                root.Q<Label>("bonusNote").text = "One of the pair is in the Front slot.";
            }
            else
            {
                root.Q<Label>("bonusValue").text = "ACTIVE";
                root.Q<Label>("bonusNote").text = "Move one of the pair to the Front slot for its front bonus.";
            }



            SetDetailIcon("detailIconA", data.ShapeA);
            SetDetailIcon("detailIconB", data.ShapeB);
        }
        private Label CreateLabel(string text, string className)
        {
            Label label = new Label(text);
            label.AddToClassList(className);
            return label;
        }
        private void RefreshPlacementHint()
        {
            if (selectedIndex < 0)
            {
                placementHint.text = "Select a reserve shape to begin.";
                return;
            }

            ShapeData selectedShape = reserve.Shapes[selectedIndex];

            if (hoveredSlot < 0)
            {
                placementHint.text =
                    $"Choose a ring slot to install {selectedShape.DisplayName}.";
                return;
            }

            ShapeData targetShape = ring.Get(hoveredSlot);

            if (targetShape == null)
            {
                placementHint.text =
                    $"Install {selectedShape.DisplayName} in slot {hoveredSlot + 1}.";
            }
            else
            {
                placementHint.text =
                    $"Replace {targetShape.DisplayName} with {selectedShape.DisplayName} in slot {hoveredSlot + 1}. " +
                    "The displaced shape returns to the reserve.";
            }
        }
        private void RefreshActivationRuneCount(int count)
        {
            activationRuneCounter.text = $"RUNES {count:00}";

            if (comboList == null)
                return;

            comboList.Query<Button>(className: "rune-button").ForEach(button =>
            {
                ComboCardData combo = button.userData as ComboCardData;

                if (combo == null)
                    return;

                button.SetEnabled(
                    combo.IsAssembled &&
                    !combo.IsUnlocked &&
                    count > 0
                );
            });
        }

        //<ui:Label name="activationRuneCounter" text="RUNES 00" class="counter rune-counter"/>
    }
}
