using UnityEngine;
using Zenject;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        [Inject]
        TimeContext TimeContext;
        public Transform Target;
        public CameraBehaviour CurrentBehaviour;


        private Vector3 _prevTargetPosition;
        private Vector3 TargetPosition;

        // Update is called once per frame
        void FixedUpdate()
        {
            var TargetPosition = Target.transform.position;
            TargetPosition += GetLookAhead(TargetPosition);
            TargetPosition += CurrentBehaviour.Offset;

            var smoothing = 1f - Mathf.Exp(-CurrentBehaviour.Smoothing.Strength * Time.deltaTime);

            var newPosition = Vector3.Lerp(transform.position, TargetPosition, smoothing);

            newPosition = CalculateDeadzonePosition(transform.position, newPosition, CurrentBehaviour.Deadzone.Size);


            transform.position = newPosition;

            _prevTargetPosition = Target.transform.position;
        }

        Vector3 GetLookAhead(Vector3 pos)
        {
            var LookAhead = (pos - _prevTargetPosition) * CurrentBehaviour.LookAhead.Strength;
            if (Mathf.Abs(LookAhead.x) > CurrentBehaviour.LookAhead.MaxDistance.x)
            {
                LookAhead.x = CurrentBehaviour.LookAhead.MaxDistance.x * Mathf.Sign(LookAhead.x);
            }
            if (Mathf.Abs(LookAhead.y) > CurrentBehaviour.LookAhead.MaxDistance.y)
            {
                LookAhead.y = CurrentBehaviour.LookAhead.MaxDistance.y * Mathf.Sign(LookAhead.y);
            }
            return LookAhead;
        }

        public Vector3 CalculateDeadzonePosition(Vector3 cameraPosition, Vector3 targetPosition, Vector2 deadzoneSize)
        {
            Vector3 desiredPosition = cameraPosition;

            float halfWidth = deadzoneSize.x * 0.5f;
            float halfHeight = deadzoneSize.y * 0.5f;

            float dx = targetPosition.x - cameraPosition.x;
            float dy = targetPosition.y - cameraPosition.y;

            if (Mathf.Abs(dx) > halfWidth)
            {
                desiredPosition.x += dx - Mathf.Sign(dx) * halfWidth;
            }

            if (Mathf.Abs(dy) > halfHeight)
            {
                desiredPosition.y += dy - Mathf.Sign(dy) * halfHeight;
            }

            return desiredPosition;
        }


        void OnDrawGizmos()
        {
            Gizmos.DrawWireCube(transform.position, CurrentBehaviour.Deadzone.Size * 2);
        }
    }
}
