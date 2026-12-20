using UnityEngine;

namespace Inscribe.Enemies
{
    public class EnemyDiamond : Enemy
    {
        private void Awake()
        {
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }
}