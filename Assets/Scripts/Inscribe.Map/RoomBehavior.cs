using UnityEngine;

namespace Inscribe.Map
{
    public abstract class RoomBehavior : ScriptableObject
    {
        public virtual void OnEnter(Room room) { }
        public virtual void OnExit(Room room) { }
        public virtual void OnTick(Room room, float dt) { }

        public float EnterDelay;
        public float ExitDelay;
    }
}
