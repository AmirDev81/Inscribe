using UnityEngine;

namespace Inscribe.Utility
{
    public static class Rotation
    {
        public static float RotateTowardsObject2DLerp(this Transform transform, Vector3 target, float duration, float offset = 0)
        {
            float targetH = target.x - transform.position.x;
            float targetV = target.y - transform.position.y;
            float angle = Mathf.Atan2(targetV, targetH) * Mathf.Rad2Deg;

            Quaternion rotation = Quaternion.Euler(0, 0, angle - offset);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime / duration);
            return angle - offset;
        }
        public static float RotateTowardsMouse2DLerp(this Transform transform, float duration, float offset = 0)
        {
            var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float targetH = mousePos.x - transform.position.x;
            float targetV = mousePos.y - transform.position.y;
            float angle = Mathf.Atan2(targetV, targetH) * Mathf.Rad2Deg;

            Quaternion rotation = Quaternion.Euler(0, 0, angle - offset);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime / duration);
            return angle - offset;
        }

        public static float RotationAngle(this Transform transform, Transform target)
        {
            float targetH = target.position.x - transform.position.x;
            float targetV = target.position.y - transform.position.y;
            float angle = Mathf.Atan2(targetV, targetH) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, angle);
            return Mathf.Abs(Quaternion.Angle(transform.rotation, rotation));
        }


        public static Vector3 ScreenToWorldOnPlane(this Camera cam,Vector3 screenPos,float posZ)
        {
            Ray ray = cam.ScreenPointToRay(screenPos);
            Plane plane = new Plane(Vector3.forward, new Vector3(0, 0, posZ));
            if(plane.Raycast(ray,out float distance))
                return ray.GetPoint(distance);
            return Vector3.zero;
        }
    }
}