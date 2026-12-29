using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Utility;
using UnityEngine;
namespace Inscribe.Player
{
    public class DashManager
    {
        private int _dashCharge;
        Timer _dashTimer;
        Timer _dashCooldownTimer;
        Timer _dashInvincibilityTimer;

        private Rigidbody2D _rb2d;
        private Vector2 _movementInput;
        private Vector2 _dashDirection;
        private SpriteRenderer _renderer;
        private Color _originalColor;
        private Color _fadedColor;

        private PlayerScript player;
        private PlayerStats stats => PlayerStats.Instance;

        /// <summary>True while a dash should lock movement to the dash direction (false for teleport dashes like Blink).</summary>
        public bool OverridesMovement { get; private set; }
        public DashManager(PlayerScript player, Rigidbody2D _rb2d, SpriteRenderer sprite)
        {
            this._rb2d = _rb2d;
            _renderer = sprite;
            _originalColor = sprite.color;
            _fadedColor = new Color(_originalColor.r, _originalColor.g, _originalColor.b, 0.2f);
            this.player = player;
        }

        public void Start()
        {
            _dashTimer = new Timer();
            _dashCooldownTimer = new Timer();
            _dashInvincibilityTimer = new Timer();
            SetMoveSpeed(stats.MoveSpeed.Value);
        }

        public void Update()
        {
            _movementInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            _dashTimer.UpdateTimer();
            _dashCooldownTimer.UpdateTimer();
            _dashInvincibilityTimer.UpdateTimer();
            int maxCharges = MaxDashCharges;
            _dashCharge = Mathf.Clamp(_dashCharge, 0, maxCharges);
            if (player.isMoving && Input.GetKeyDown(KeyCode.Space) && _dashCharge > 0)
                Dash();

            if (_dashTimer.TimeOut())
                SetMoveSpeed(stats.MoveSpeed.Value);
            if (_dashCharge < maxCharges && _dashCooldownTimer.TimeOut())
            {
                _dashCharge++;

                if (_dashCharge < maxCharges)
                    _dashCooldownTimer.StartTimer(stats.DashCooldown.Value);
            }
            PlayerHUDController.Instance?.UpdateDash(
                CurrentDashCharges,
                MaxDashCharges,
                DashRechargeProgress
            );
        }
        private void Dash()
        {
            var input = _movementInput;
            if (PlayerMovementModifier.IsInverted)
                input = -input;

            _dashDirection = input.normalized;

            var replacingDash = player.Combos.FindReplacingDash();
            if (replacingDash != null)
            {
                OverridesMovement = false;
                replacingDash.PerformDash(new DashContext
                {
                    Rigidbody = _rb2d,
                    Direction = _dashDirection,
                    Distance = stats.DashDistance.Value * 20f,
                });
            }
            else
            {
                OverridesMovement = true;
                SetMoveSpeed(20);
            }

            _dashTimer.StartTimer(stats.DashDistance.Value);
            _dashInvincibilityTimer.StartTimer(stats.DashInvincibility.Value);
            _dashCharge--;
            _dashCooldownTimer.StartTimer(stats.DashCooldown.Value);
        }

        public Vector2 DashDirection => _dashDirection;
        public bool IsInvisincible => _dashInvincibilityTimer.Value > 0;
        private void SetMoveSpeed(float speed) => player.SetMoveSpeed(speed);
        public bool IsDashing => _dashTimer.Value > 0;


        public int CurrentDashCharges => _dashCharge;

        public int MaxDashCharges => Mathf.Max(0, (int)stats.DashCharge.Value);

        public float DashRechargeProgress =>
            _dashCooldownTimer != null ? _dashCooldownTimer.Value01 : 0f;
    }
}
