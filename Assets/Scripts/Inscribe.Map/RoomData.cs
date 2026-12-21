using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Map
{
    [CreateAssetMenu(menuName = "Escape/Room")]
    public class RoomData : ScriptableObject
    {
        public int roomId;
        public string displayName;
        [TextArea] public string description;
        public List<RoomBehavior> behaviors = new();
    }
}
