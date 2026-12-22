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

        public void ToggleRingPanel(bool toggle)
        {
            RingPanel.enabled = toggle;
            PauseController.SetPaused(PauseSource.Ring, toggle);
            if (!toggle) Inventory.Instance.DumpLeftover();
        }
        public void ToggleJournalPanel(bool toggle)
        {
            JournalPanel.enabled = toggle;
            PauseController.SetPaused(PauseSource.Journal, toggle);
        }

        private void OnDestroy()
        {
            PauseController.SetPaused(PauseSource.Ring, false);
            PauseController.SetPaused(PauseSource.Journal, false);
        }
    }
}
