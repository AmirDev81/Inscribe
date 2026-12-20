using Inscribe.Player;
using Inscribe.Utility;
using System.Collections;
using UnityEngine;

namespace Inscribe.Enemies
{
    public class EnemyCross : Enemy
    {
        [SerializeField] private float distance;
        [SerializeField] private float blinkDelay;
        [SerializeField] private float meleeDamage;

        Timer blinkTimer = new Timer();
        Timer MeleeTimer = new Timer();

        Vector3 blinkPosition;
        bool blinkPosCalculated = false;
        float randomDegree;
        bool blinkFadeToggle = true;

        GameObject blinkPositionObject;

        private void Awake()
        {
            SetInitialStats();
            var s = GetComponent<SpriteRenderer>();
            blinkPositionObject = Instantiate(new GameObject("CrossBlinkPosition"), blinkPosition, Quaternion.identity);
            blinkPositionObject.AddComponent<SpriteRenderer>().sprite = s.sprite;
            blinkPositionObject.GetComponent<SpriteRenderer>().color = new Color(s.color.r, s.color.g, s.color.b, 0.2f);
            blinkTimer.StartTimer(blinkDelay);
        }

        private void CalculateBlinkPosition()
        {
            if (!blinkPosCalculated)
            {
                randomDegree = Random.Range(0f, Mathf.PI * 2f);
                blinkPosCalculated = true;
            }

            Vector3 nearThePlayer = new Vector2(Mathf.Cos(randomDegree), Mathf.Sin(randomDegree)) * distance;
            blinkPosition = nearThePlayer + playerPosition;
        }

        private void Update()
        {
            blinkTimer.UpdateTimer();
            MeleeTimer.UpdateTimer();
            CalculateBlinkPosition();

            if (blinkTimer.Done)
                BlinkNearPlayer();

            if (blinkPosCalculated)
            {
                if (blinkPositionObject != null && blinkFadeToggle)
                {
                    blinkPositionObject.SetActive(true);
                    blinkPositionObject.transform.position = blinkPosition;
                }
            }
            else
            {
                if (blinkPositionObject != null)
                    blinkPositionObject.SetActive(false);
            }

            if (DistanceToTarget(playerPosition) < distance + 0.7f && MeleeTimer.Done)
            {
                PlayerScript.Instance.TakeDamage(meleeDamage);
                MeleeTimer.StartTimer(0.5f);
            }

        }

        public void BlinkNearPlayer()
        {
            StartCoroutine(Blink());
        }

        public IEnumerator Blink()
        {
            if (blinkPositionObject != null)
            {
                blinkPositionObject.SetActive(false);
                blinkFadeToggle = false;
            }
            blinkTimer.StartTimer(blinkDelay);
            yield return new WaitForSeconds(0.35f);
            transform.position = blinkPosition;
            blinkPosCalculated = false;
            blinkFadeToggle = true;
        }

        private void OnDestroy()
        {
            if (blinkPositionObject != null)
                Destroy(blinkPositionObject);
        }
    }
}