using UnityEngine;
using UnityEngine.UI;

namespace Inscribe.Enemies.Unmade
{
    public class UnmadeHealthBarUI : MonoBehaviour
    {
        [SerializeField] private Slider _spiralBar;
        [SerializeField] private Slider _unmadeBar;
        [SerializeField] private GameObject _spiralBarRoot;
        [SerializeField] private GameObject _unmadeBarRoot;

        private void Awake() => HideBoth();

        public void ShowSpiral()
        {
            if (_spiralBarRoot != null) _spiralBarRoot.SetActive(true);
            if (_unmadeBarRoot != null) _unmadeBarRoot.SetActive(false);
        }

        public void ShowUnmade()
        {
            if (_spiralBarRoot != null) _spiralBarRoot.SetActive(false);
            if (_unmadeBarRoot != null) _unmadeBarRoot.SetActive(true);
        }

        public void HideBoth()
        {
            if (_spiralBarRoot != null) _spiralBarRoot.SetActive(false);
            if (_unmadeBarRoot != null) _unmadeBarRoot.SetActive(false);
        }

        public void Tick(UnmadeHealthPool first, UnmadeHealthPool second)
        {
            if (_spiralBar != null && first != null)  _spiralBar.value = first.Value01;
            if (_unmadeBar != null && second != null) _unmadeBar.value = second.Value01;
        }
    }
}