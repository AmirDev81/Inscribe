using System.Collections;
using UnityEngine;

namespace Inscribe.Enemies
{
    public class HexagonShield : MonoBehaviour
    {

        public float hp = 7;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("bullet"))
            {
                hp--;
                if (hp < 0) Die();
                StartCoroutine(FlashEnum());
                Destroy(collision.gameObject);
            }
        }

        public IEnumerator FlashEnum()
        {
            GetComponent<SpriteRenderer>().color = Color.red;
            yield return new WaitForSeconds(0.08f);
            GetComponent<SpriteRenderer>().color = Color.white;
        }

        protected virtual void Die()
        {
            Destroy(gameObject);
        }
    }
}