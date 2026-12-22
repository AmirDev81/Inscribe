using UnityEngine;

public class EnemyGlowPulse : MonoBehaviour
{
    [SerializeField] private float pulseSpeed = 1.5f;
    [SerializeField] private float minScale = 1.7f;
    [SerializeField] private float maxScale = 1.9f;

    private Vector3 initialScale;

    private void Awake()
    {
        initialScale = transform.localScale;
    }

    private void Update()
    {
        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

        float scale = Mathf.Lerp(minScale, maxScale, pulse);

        transform.localScale = initialScale * (scale / 1.8f);
    }
}
