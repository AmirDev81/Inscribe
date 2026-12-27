using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Map;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


namespace Inscribe.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerScript : Singleton<PlayerScript>, IDamageable, IKeyHolder
    {
        public bool isMoving => _movementInput.magnitude > 0;
        public float MaxHP => maxHp;

        public PlayerUIManger uiManager;

        [SerializeField] private PlayerUIs playerUIs;
        [SerializeField] private TMP_Text essence;

        private Rigidbody2D _rb2d;
        private Vector2 _movementInput;
        private float hp, maxHp, _moveSpeed;
        public DashManager _dashManager;
        public PlayerShieldManager _shieldManager = new PlayerShieldManager();
        public SpriteRenderer spriteRenderer;

        private readonly HashSet<KeyData> _heldKeys = new HashSet<KeyData>();
        public IReadOnlyCollection<KeyData> HeldKeys => _heldKeys;

        private ComboRuntime _combos;
        public ComboRuntime Combos => _combos;

        private Color _originalColor;

        private void Awake()
        {
            _combos = new ComboRuntime();
            _originalColor = GetComponent<SpriteRenderer>().color;
        }

        private void Start()
        {
            uiManager = new PlayerUIManger(playerUIs);
            maxHp = PlayerStats.Instance.MaxHealth.Value;
            hp = maxHp;
            _rb2d = GetComponent<Rigidbody2D>();
            _dashManager = new DashManager(this, _rb2d, GetComponent<SpriteRenderer>());
            _dashManager.Start();
            _shieldManager.Start();
            RegisterComboEffects();
            MaxHpStat.OnMaxHpChanged += SetMaxHp;
        }

        private void RegisterComboEffects()
        {
            _combos.Register(ComboType.Nova, new NovaEffect());
            _combos.Register(ComboType.Razor, new RazorEffect());
            _combos.Register(ComboType.Barrage, new BarrageEffect());
            _combos.Register(ComboType.Fortress, new FortressEffect(this));
            _combos.Register(ComboType.Bastion, new BastionEffect());
            _combos.Register(ComboType.Regrowth, new RegrowthEffect());
            _combos.Register(ComboType.Blink, new BlinkEffect());
            _combos.Register(ComboType.Phase, new PhaseEffect());
        }

        private void Update()
        {
            //essence.SetText($"Essence: {MetaProgress.Essence}");
            essence.SetText($"Runes: {PlayerStats.Instance.ActivationRunes}");

            if (Input.GetKeyDown(KeyCode.G))
            {
                PlayerStats.Instance.AddActivationRunes(2);
            }
            if (Input.GetKeyDown(KeyCode.H))
            {
                PlayerStats.Instance.TrySpendActivationRune();
            }

            _dashManager.Update();
            _shieldManager.Update();
            _movementInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            ModifyHP();
            uiManager.ModifyHPUI(hp, maxHp);
        }
        private void FixedUpdate() => Move();
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!_dashManager.IsDashing) return;
            if (!collision.CompareTag("enemy")) return;

            if (collision.TryGetComponent<IDamageable>(out var damageable))
                _combos.NotifyDashContact(damageable);
        }
        private void OnDestroy()
        {
            MaxHpStat.OnMaxHpChanged -= SetMaxHp;
            _combos?.Dispose();
        }

        public void AddKey(KeyData key) => _heldKeys.Add(key);

        private void ModifyHP()
        {
            hp = Mathf.Clamp(hp, 0, maxHp);
            hp += Time.deltaTime * PlayerStats.Instance.HPRegen.Value;
        }


        private void Move()
        {
            var input = _movementInput;
            if (PlayerMovementModifier.IsInverted)
                input = -input;

            if (_dashManager.IsDashing && _dashManager.OverridesMovement)
                _rb2d.linearVelocity = _dashManager.DashDirection * _moveSpeed;
            else
                _rb2d.linearVelocity = input * _moveSpeed;
        }
        public void SetMoveSpeed(float speed) => _moveSpeed = speed;

        public void TakeDamage(float damage)
        {
            if (_dashManager.IsInvisincible) return;

            var stats = PlayerStats.Instance;
            float reduction = stats.DamageReduction.Value;
            var info = new IncomingDamage
            {
                RawDamage = damage,
                DamageReduction = reduction,
                FinalDamage = (damage - stats.Armor.Value) * (1f - reduction),
            };

            _combos.ApplyIncomingDamage(info);

            if (info.Heal > 0f)
                hp += info.Heal;
            if (info.Cancelled) return;

            if (info.UseShield)
                _shieldManager.TakeDamageOnShield(info.FinalDamage);
            else
                TakePureDamage(info.FinalDamage);
        }

        public void TakePureDamage(float damage)
        {
            hp -= damage;
            Flash();
        }

        public void SetMaxHp(float maxHp)
        {
            var p = this.maxHp > 0 ? hp / this.maxHp : 1f;
            this.maxHp = PlayerStats.Instance.MaxHealth.Value;
            hp = p * this.maxHp;
            _shieldManager.SetMaxShield();
        }

        public void DisplaceTo(Vector2 pos)
        {
            _rb2d.position = pos;
            _rb2d.linearVelocity = Vector2.zero;
        }
        public void SetFortress(bool toggle)
        {
            _shieldManager.SetFortress(toggle);
        }

        public void Flash()
        {
            StartCoroutine(FlashEnum());
        }

        public IEnumerator FlashEnum()
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.08f);
            spriteRenderer.color = _originalColor;
        }
    }
}
