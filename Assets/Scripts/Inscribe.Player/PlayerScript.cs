using Inscribe.Core;
using Inscribe.Map;
using Inscribe.ComboLogic;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
namespace Inscribe.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerScript : Singleton<PlayerScript>, IDamageable, IKeyHolder
    {
        public bool isMoving => _movementInput.magnitude > 0;
        public float MaxHP => maxHp;
        public void SetNegateDamage(bool negateDamage) => this.negateDamage = negateDamage;

        public PlayerUIManger uiManager;

        [SerializeField] private PlayerUIs playerUIs;
        [SerializeField] private TMP_Text essence;
        private Rigidbody2D _rb2d;
        private Vector2 _movementInput;
        private float hp, maxHp, _moveSpeed;
        private bool negateDamage = false;
        public DashManager _dashManager;
        public PlayerShieldManager _shieldManager = new PlayerShieldManager();
        public SpriteRenderer spriteRenderer;

        private readonly HashSet<KeyData> _heldKeys = new HashSet<KeyData>();
        public IReadOnlyCollection<KeyData> HeldKeys => _heldKeys;

        private void Start()
        {
            uiManager = new PlayerUIManger(playerUIs);
            maxHp = PlayerStats.Instance.MaxHealth.Value;
            hp = maxHp;
            _rb2d = GetComponent<Rigidbody2D>();
            _dashManager = new DashManager(this, _rb2d, GetComponent<SpriteRenderer>());
            _dashManager.Start();
            _shieldManager.Start();
            CombosActive.OnComboToggled += HandleComboToggled;
            MaxHpStat.OnMaxHpChanged += SetMaxHp;
        }

        private void Update()
        {

            if (Input.GetKeyDown(KeyCode.R))
            {
                MetaProgress.AddEssence(2);
            }
            essence.SetText($"Essence: {MetaProgress.Essence}");

            _dashManager.Update();
            _shieldManager.Update();
            _movementInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            ModifyHP();
            uiManager.ModifyHPUI(hp, maxHp);
        }
        private void FixedUpdate() => Move();
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("enemy"))
            {
                if (CombosActive.IsActive(ComboType.Phase) && _dashManager.isDashing())
                {
                    if (collision.TryGetComponent<IDamageable>(out var damageable))
                        damageable.TakeDamage(PlayerStats.Instance.AttackDamage.Value * 0.5f);
                }
            }
        }
        private void OnDestroy() => MaxHpStat.OnMaxHpChanged -= SetMaxHp;

        public void AddKey(KeyData key) => _heldKeys.Add(key);
        private void HandleComboToggled(ComboType type, bool toggle)
        {
            if (type == ComboType.Fortress) SetFortress(toggle);
            if (type == ComboType.Bastion) SetNegateDamage(toggle);
        }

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

            if (_dashManager.isDashing() && !CombosActive.IsActive(ComboType.Blink))
                _rb2d.linearVelocity = _dashManager.DashDirection * _moveSpeed;
            else
                _rb2d.linearVelocity = input * _moveSpeed;
        }
        public void SetMoveSpeed(float speed) => _moveSpeed = speed;

        public void TakeDamage(float damage)
        {
            if (_dashManager.IsInvisincible) return;
            if (negateDamage)
            {
                negateDamage = false;
                return;
            }

            var damageTaken = (damage - PlayerStats.Instance.Armor.Value) * (1 - PlayerStats.Instance.DamageReduction.Value);

            if (CombosActive.IsActive(ComboType.Regrowth))
            {
                var afterPercentOnly = damage * (1 - PlayerStats.Instance.DamageReduction.Value);
                if (afterPercentOnly < 7)
                {
                    hp += 2;
                    return;
                }
            }

            if (CombosActive.IsActive(ComboType.Fortress))
                _shieldManager.TakeDamageOnShield(damageTaken);
            else TakePureDamage(damageTaken);
        }

        public void TakePureDamage(float damage)
        {
            hp -= damage;
            Flash();
        }

        public void SetMaxHp(float maxHp)
        {
            var p = hp / this.maxHp;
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
            spriteRenderer.color = Color.white;
        }


    }
}