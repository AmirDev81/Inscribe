using UnityEngine;

public class ItemFloat : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float floatHeight = 0.08f;
    [SerializeField] private float rotationAmount = 4f;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private void Awake()
    {
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    private void Update()
    {
        float movement = Mathf.Sin(Time.time * floatSpeed);

        transform.localPosition = initialPosition +
            Vector3.up * movement * floatHeight;

        transform.localRotation = initialRotation *
            Quaternion.Euler(0f, 0f, movement * rotationAmount);
    }
}
