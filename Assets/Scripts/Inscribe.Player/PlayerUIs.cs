using Inscribe.Core;
using TMPro;
using UnityEngine.UI;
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
            playerUis._shieldSlider.value = maxShield > 0 ? shield / maxShield : 0f;
        }

        public void ModifyHPUI(float hp, float Maxhp)
        {
            playerUis._healthSlider.value = Maxhp > 0 ? hp / Maxhp : 0f;
            playerUis._hpText.SetText($"{(int)hp}/{(int)PlayerStats.Instance.MaxHealth.Value}");
            playerUis._hpRegenText.SetText($"+{PlayerStats.Instance.HPRegen.Value}");
        }

        public void ModifyShieldUI(float shield, float maxShield, float shieldRegen, bool visible)
        {
            playerUis._shieldSlider?.gameObject?.SetActive(visible);
            playerUis._shieldText?.SetText(visible ? $"{(int)shield}/{(int)maxShield}" : "");
            playerUis._shieldRegenText?.SetText(visible ? $"+{shieldRegen}" : "");
        }
        public void ModifyDashSliderValue(float value)
        {
            playerUis._dashCooldownSlider.fillAmount = value;
        }
    }
}
