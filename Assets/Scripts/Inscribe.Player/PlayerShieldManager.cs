using Inscribe.Core;
using UnityEngine;
using Inscribe.Utility;
namespace Inscribe.Player
{
    public class PlayerShieldManager
    {
        private float shield, shieldRegen, maxShield;
        private Timer shieldRegenTimer;
        public bool FortressActive { get; private set; }

        public void SetFortress(bool toggle)
        {
            FortressActive = toggle;
            if (toggle) SetMaxShield();
        }
        public void Start()
        {
            shieldRegenTimer = new Timer(2f);
        }
        public void ModifyShield()
        {
            shield = Mathf.Clamp(shield, 0, maxShield);
            shieldRegenTimer.UpdateTimer();
            PlayerScript.Instance.uiManager.ModifyShieldSliderUI(shield, maxShield);
            if (shieldRegenTimer.Done)
                shield += shieldRegen * Time.deltaTime;
        }

        public void Update()
        {
            PlayerScript.Instance.uiManager.ModifyShieldUI(shield, maxShield, shieldRegen, FortressActive);

            if (FortressActive)
                ModifyShield();
        }

        public void TakeDamageOnShield(float damage)
        {
            var s = shield - damage;
            if (s > 0)
                shield -= damage;
            else
            {
                shield = 0;
                PlayerScript.Instance.TakePureDamage(-s);
            }
            shieldRegenTimer.StartTimer(2);
        }

        public void SetMaxShield()
        {
            maxShield = PlayerScript.Instance.MaxHP * 0.20f;
            shield = maxShield;
            shieldRegen = PlayerStats.Instance.HPRegenPerRoom.Value;
        }
    }
}
