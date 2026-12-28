using Inscribe.Core;
namespace Inscribe.Player
{
    public class PlayerUIManger
    {
        public void ModifyHPUI(float hp, float Maxhp)
        {
            PlayerHUDController.Instance?.UpdateHealth(hp,Maxhp,PlayerStats.Instance.HPRegen.Value);
        }

        public void ModifyShieldUI(float shield, float maxShield, float shieldRegen, bool visible)
        {
            PlayerHUDController.Instance?.UpdateShield(shield,maxShield,shieldRegen,visible);
        }
        public void ModifyDashSliderValue()
        {
            var dashManager = PlayerScript.Instance?._dashManager;

            if (dashManager != null)
            {
                PlayerHUDController.Instance?.UpdateDash(
                    dashManager.CurrentDashCharges,
                    dashManager.MaxDashCharges,
                    dashManager.DashRechargeProgress
                );
            }
        }
    }
}
