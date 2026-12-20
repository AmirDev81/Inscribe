using UnityEngine;
namespace Inscribe.Enemies.Unmade
{
    public class UnmadeArm : MonoBehaviour
    {
        [SerializeField] private Transform[] bones;

        [SerializeField] private Transform target;

        public Vector3 TargetPosition => target.position;

        [Header("Rotation Propagation")]
        [SerializeField] private float angleSmoothTime = 0.1f;

        [SerializeField] private float tipFollowTime = 0.03f;

        [SerializeField] private int solveIterations = 4;

        [Header("Segment Length")]
        [SerializeField] private float minSegmentLength = 0.3f;
        [SerializeField] private float maxSegmentLength = 1.0f;
        [SerializeField] private float segmentLengthSmoothTime = 0.15f;

        private int N;
        private float segmentLength;
        private float segmentLengthVel;

        private Vector2[] solvePoints;
        private Vector2[] displayPoints;
        private Vector2 tipVelocity;

        private float[] targetAngles;
        private float[] smoothedAngles;
        private float[] angleVels;
        private float MaxReach => maxSegmentLength * (N - 1);

        void Start()
        {
            if (bones == null || bones.Length < 2)
            {
                Debug.LogError("ProceduralChainArm: need at least 2 bones.", this);
                enabled = false;
                return;
            }

            N = bones.Length + 1;
            solvePoints = new Vector2[N];
            displayPoints = new Vector2[N];
            targetAngles = new float[bones.Length];
            smoothedAngles = new float[bones.Length];
            angleVels = new float[bones.Length];

            Vector2 basePos = transform.position;
            segmentLength = Mathf.Clamp(
                Vector2.Distance(bones[0].position, bones[1].position),
                minSegmentLength, maxSegmentLength);

            for (int i = 0; i < N; i++)
                solvePoints[i] = basePos + Vector2.right * (segmentLength * i);
            System.Array.Copy(solvePoints, displayPoints, N);

            for (int i = 0; i < bones.Length; i++)
            {
                float a = Mathf.Atan2(
                    displayPoints[i + 1].y - displayPoints[i].y,
                    displayPoints[i + 1].x - displayPoints[i].x) * Mathf.Rad2Deg;
                targetAngles[i] = a;
                smoothedAngles[i] = a;
            }
        }

        void LateUpdate()
        {
            Vector2 basePos = transform.position;

            float targetDist = target != null
                ? Vector2.Distance(basePos, target.position)
                : segmentLength * (N - 1);
            float desiredLen = Mathf.Clamp(targetDist / (N - 1), minSegmentLength, maxSegmentLength);
            segmentLength = Mathf.SmoothDamp(
                segmentLength, desiredLen, ref segmentLengthVel, segmentLengthSmoothTime);

            Vector2 tipGoal = target != null ? (Vector2)target.position : displayPoints[N - 1];
            Vector2 toGoal = tipGoal - basePos;
            if (toGoal.magnitude > MaxReach)
                tipGoal = basePos + toGoal.normalized * MaxReach;

            displayPoints[N - 1] = Vector2.SmoothDamp(
                displayPoints[N - 1], tipGoal, ref tipVelocity, tipFollowTime);

            System.Array.Copy(displayPoints, solvePoints, N);
            for (int iter = 0; iter < solveIterations; iter++)
            {
                solvePoints[N - 1] = displayPoints[N - 1];
                for (int i = N - 2; i >= 0; i--)
                    solvePoints[i] = solvePoints[i + 1]
                        + Dir(solvePoints[i] - solvePoints[i + 1]) * segmentLength;

                solvePoints[0] = basePos;
                for (int i = 1; i < N; i++)
                    solvePoints[i] = solvePoints[i - 1]
                        + Dir(solvePoints[i] - solvePoints[i - 1]) * segmentLength;
            }

            for (int i = 0; i < bones.Length; i++)
            {
                Vector2 a = solvePoints[i];
                Vector2 b = solvePoints[i + 1];
                targetAngles[i] = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
            }

            for (int i = 0; i < bones.Length; i++)
            {
                float goal;
                if (i == 0)
                {
                    goal = targetAngles[0];
                }
                else
                {
                    float localDelta = Mathf.DeltaAngle(targetAngles[i - 1], targetAngles[i]);
                    goal = smoothedAngles[i - 1] + localDelta;
                }
                smoothedAngles[i] = Mathf.SmoothDampAngle(
                    smoothedAngles[i], goal, ref angleVels[i], angleSmoothTime);
            }

            Vector2 pos = basePos;
            for (int i = 0; i < bones.Length; i++)
            {
                float rad = smoothedAngles[i] * Mathf.Deg2Rad;
                bones[i].position = pos;
                bones[i].rotation = Quaternion.Euler(0, 0, smoothedAngles[i]);
                pos += new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * segmentLength;
            }
        }
        static Vector2 Dir(Vector2 v) => v.sqrMagnitude < 1e-8f ? Vector2.right : v.normalized;

        public void NormalExtendArm(float value) => target.position = transform.position + transform.right * minSegmentLength * (N + ((value / 1f) * 11f));
        public void ExtendTwordsTarget(float value, Vector3 targetPosition) => target.position += (targetPosition - target.position) * 1.2f;
        //public void ExtendTwordsTarget(float value, Vector3 targetPosition) => target.position = targetPosition;
        //public void ExtendTwordsTarget(Vector3 targetPosition) => target.position = targetPosition;
    }
}