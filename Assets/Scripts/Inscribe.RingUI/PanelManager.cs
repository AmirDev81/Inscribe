using Inscribe.Core;
using UnityEngine;

namespace Inscribe.RingUI
{
    public class PanelManager : Singleton<PanelManager>
    {
        public Canvas RingPanel;
        public Canvas JournalPanel;
        private void Awake()
        {
            RingPanel.enabled = false;
            JournalPanel.enabled = false;
        }
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.I)) ToggleRingPanel(!RingPanel.enabled);
            Time.timeScale = RingPanel.enabled || JournalPanel.enabled ? 0f : 1.0f;
        }

        public void ToggleRingPanel(bool toggle)
        {
            RingPanel.enabled = toggle;
            if (!toggle) Inventory.Instance.DumpLeftover();
        }
        public void ToggleJournalPanel(bool toggle) => JournalPanel.enabled = toggle;
    }
}