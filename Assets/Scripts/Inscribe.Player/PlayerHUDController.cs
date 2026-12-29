using Inscribe.Core;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Inscribe.Map;
using Inscribe.NewRingUI;
namespace Inscribe.Player
{
    [RequireComponent(typeof(UIDocument))]
    public class PlayerHUDController : Singleton<PlayerHUDController>
    {
        private VisualElement root;

        private const int HealthSegmentCount = 20;
        private VisualElement healthSegmentsContainer;
        private readonly List<VisualElement> healthSegmentIndicators = new();

        private Label healthValue;
        private Label healthRegen;

        private VisualElement shieldSection;
        private VisualElement shieldFill;
        private Label shieldValue;
        private Label shieldRegen;

        private VisualElement dashChargesContainer;
        private Label dashRecharge;
        private readonly List<VisualElement> dashChargeIndicators = new();
        private readonly List<VisualElement> dashChargeFills = new();
        private Label shardsValue;
        private Label runesValue;
        private VisualElement combatStatus;
        private Label enemyCount;
        private Button inscriptionButton;
        private Label inscriptionHint;
        private PlayerStats playerStats;
        private bool inscriptionAvailable;
        private bool wasInscriptionAvailable;

        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;

            healthSegmentsContainer = root.Q<VisualElement>("health-segments");
            InitializeHealthSegments();
            healthValue = root.Q<Label>("health-value");
            healthRegen = root.Q<Label>("health-regen");

            shieldSection = root.Q<VisualElement>("shield-section");
            shieldFill = root.Q<VisualElement>("shield-fill");
            shieldValue = root.Q<Label>("shield-value");
            shieldRegen = root.Q<Label>("shield-regen");
            shardsValue = root.Q<Label>("shards-value");
            runesValue = root.Q<Label>("runes-value");
            dashChargesContainer = root.Q<VisualElement>("dash-charges");
            dashRecharge = root.Q<Label>("dash-recharge");
            combatStatus = root.Q<VisualElement>("combat-status");
            enemyCount = root.Q<Label>("enemy-count");
            inscriptionButton = root.Q<Button>("inscription-button");
            inscriptionHint = root.Q<Label>("inscription-hint");
            inscriptionButton.focusable = false;
            inscriptionButton.clicked += OpenInscription;
            wasInscriptionAvailable = CanOpenInscription();
            playerStats = PlayerStats.Instance;

            if (playerStats != null)
            {
                playerStats.ShardsChanged += UpdateShards;
                playerStats.ActivationRunesChanged += UpdateRunes;

                // Initialize the HUD with the current values.
                UpdateShards(playerStats.Shards);
                UpdateRunes(playerStats.ActivationRunes);
            }
        }
        private void InitializeHealthSegments()
        {
            healthSegmentsContainer.Clear();
            healthSegmentIndicators.Clear();

            for (int i = 0; i < HealthSegmentCount; i++)
            {
                var segment = new VisualElement();
                segment.AddToClassList("health-segment");

                healthSegmentsContainer.Add(segment);
                healthSegmentIndicators.Add(segment);
            }
        }
        private void UpdateShards(int amount)
        {
            shardsValue.text = amount.ToString();
        }
        private void Update()
        {
            var counter = EnemyCounter.Current;

            combatStatus.style.display = counter != null
                ? DisplayStyle.Flex
                : DisplayStyle.None;

            if (counter != null)
                enemyCount.text = counter.AliveEnemies.ToString();

            UpdateInscriptionAvailability();
            UpdateInscriptionPulse();
        }
        private void UpdateInscriptionPulse()
        {
            if (!inscriptionAvailable)
            {
                inscriptionButton.style.scale =
                    new Scale(Vector2.one);

                return;
            }

            float pulse = (Mathf.Sin(Time.unscaledTime * 2f) + 1f) * 0.5f;

            float scale = Mathf.Lerp(1f, 1.035f, pulse);

            inscriptionButton.style.scale =
                new Scale(new Vector2(scale, scale));
        }
        private void OpenInscription()
        {
            if (!CanOpenInscription())
                return;

            RingScreen.Instance.Show();
        }
        private void UpdateRunes(int amount)
        {
            runesValue.text = amount.ToString();
        }
        private bool CanOpenInscription()
        {
            Room room = Room.CurrentRoom;

            if (room == null || room.DATA == null)
                return false;

            bool isShopRoom = room.DATA.behaviors.Exists(
                behavior => behavior is ShopRoomBehavior
            );

            bool combatCleared = EnemyCounter.Current?.IsCleared == true;

            return isShopRoom || combatCleared || room.DATA.behaviors.Count <= 0; 
        }
        public void UpdateDash(int currentCharges, int maxCharges, float rechargeProgress)
        {
            maxCharges = Mathf.Max(0, maxCharges);
            currentCharges = Mathf.Clamp(currentCharges, 0, maxCharges);
            rechargeProgress = Mathf.Clamp01(rechargeProgress);

            if (dashChargeIndicators.Count != maxCharges)
            {
                dashChargesContainer.Clear();
                dashChargeIndicators.Clear();
                dashChargeFills.Clear();

                for (int i = 0; i < maxCharges; i++)
                {
                    var indicator = new VisualElement();
                    indicator.AddToClassList("dash-charge");

                    var fill = new VisualElement();
                    fill.AddToClassList("dash-charge-fill");

                    indicator.Add(fill);

                    dashChargesContainer.Add(indicator);

                    dashChargeIndicators.Add(indicator);
                    dashChargeFills.Add(fill);
                }
            }

            for (int i = 0; i < maxCharges; i++)
            {
                bool isReady = i < currentCharges;
                bool isRecharging = i == currentCharges && currentCharges < maxCharges;

                var indicator = dashChargeIndicators[i];
                var fill = dashChargeFills[i];

                indicator.EnableInClassList("dash-charge-ready", isReady);

                fill.style.width = Length.Percent(
                    isReady ? 100f : isRecharging ? rechargeProgress * 100f : 0f
                );
            }
        }
        private void UpdateInscriptionAvailability()
        {
            bool available = CanOpenInscription();

            inscriptionButton.SetEnabled(available);

            inscriptionHint.text = available
                ? "AVAILABLE"
                : "CLEAR ENEMIES TO ACCESS";

            if (available && !wasInscriptionAvailable)
            {
                PlayInscriptionPulse();
            }

            wasInscriptionAvailable = available;
        }
        public void UpdateHealth(float current, float maximum, float regen)
        {
            float percentage = maximum > 0
                ? Mathf.Clamp01(current / maximum)
                : 0f;

            int filledSegments = Mathf.CeilToInt(
                percentage * HealthSegmentCount
            );

            for (int i = 0; i < healthSegmentIndicators.Count; i++)
            {
                var segment = healthSegmentIndicators[i];

                if (i < filledSegments)
                    segment.AddToClassList("health-segment-filled");
                else
                    segment.RemoveFromClassList("health-segment-filled");
            }

            healthValue.text =
                $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(maximum)}";

            healthRegen.text = $"+{regen:0.##} HP / SEC";
        }
        public void UpdateShield(float current, float maximum, float regen, bool visible)
        {
            shieldSection.style.display = visible
                ? DisplayStyle.Flex
                : DisplayStyle.None;

            if (!visible)
                return;

            float percentage = maximum > 0
                ? Mathf.Clamp01(current / maximum)
                : 0f;

            shieldFill.style.width = Length.Percent(percentage * 100f);
            shieldValue.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(maximum)}";
            shieldRegen.text = $"+{regen:0.##} SHIELD / SEC";
        }
        private void OnDisable()
        {
            if (playerStats == null)
                return;

            playerStats.ShardsChanged -= UpdateShards;
            playerStats.ActivationRunesChanged -= UpdateRunes;

            playerStats = null;
            if (inscriptionButton != null)
                inscriptionButton.clicked -= OpenInscription;
        }
        private void PlayInscriptionPulse()
        {
            inscriptionButton.schedule.Execute(() =>
                inscriptionButton.AddToClassList("inscription-pulse")
            ).StartingIn(0);

            inscriptionButton.schedule.Execute(() =>
                inscriptionButton.RemoveFromClassList("inscription-pulse")
            ).StartingIn(220);

            inscriptionButton.schedule.Execute(() =>
                inscriptionButton.AddToClassList("inscription-pulse")
            ).StartingIn(420);

            inscriptionButton.schedule.Execute(() =>
                inscriptionButton.RemoveFromClassList("inscription-pulse")
            ).StartingIn(640);
        }
    }
}
