using Inscribe.Core;
using Inscribe.ComboLogic;
using UnityEngine.UI;
using TMPro;
namespace Inscribe.Player
{
    [System.Serializable]
    public class PlayerUIs
    {
        public Slider _healthSlider;
        public Slider _shieldSlider;
        public Image _dashCooldownSlider;

        public TMP_Text _shieldText;
        public TMP_Text _hpText;
        public TMP_Text _shieldRegenText;
        public TMP_Text _hpRegenText;
    }

    public class PlayerUIManger
    {
        PlayerUIs playerUis;
        public PlayerUIManger(PlayerUIs uis)
        {
            playerUis = uis;
        }
        public void ModifyShieldSliderUI(float shield, float maxShield)
        {
            playerUis._shieldSlider.value = shield / maxShield;
        }

        public void ModifyHPUI(float hp, float Maxhp)
        {
            playerUis._healthSlider.value = hp / Maxhp;
            playerUis._hpText.SetText($"{(int)hp}/{(int)PlayerStats.Instance.MaxHealth.Value}");
            playerUis._hpRegenText.SetText($"+{PlayerStats.Instance.HPRegen.Value}");
        }

        public void ModifyShieldUI(float shield, float maxShield, float shieldRegen)
        {
            playerUis._shieldSlider?.gameObject?.SetActive(CombosActive.IsActive(ComboType.Fortress));
            playerUis._shieldText?.SetText(CombosActive.IsActive(ComboType.Fortress) ? $"{(int)shield}/{(int)maxShield}" : "");
            playerUis._shieldRegenText?.SetText(CombosActive.IsActive(ComboType.Fortress) ? $"+{shieldRegen}" : "");
        }
        public void ModifyDashSliderValue(float value)
        {
            playerUis._dashCooldownSlider.fillAmount = value;
        }
    }
}