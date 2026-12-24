using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float RotateSpeed;

    void Update()
    {
        transform.Rotate(new Vector3(0, 0, 1) * RotateSpeed);
    }

}
