using UnityEngine;

namespace Inscribe.Map
{
    [CreateAssetMenu(menuName = "Escape/Key")]
    public class KeyData : ScriptableObject
    {
        public string keyId;
        public Sprite icon;
    }
}
