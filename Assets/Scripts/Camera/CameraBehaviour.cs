using UnityEngine;

namespace Game.Camera
{
    [CreateAssetMenu(fileName = "CameraBehaviour", menuName = "Scriptable Objects/Camera Behaviour")]
    [System.Serializable]
    public class CameraBehaviour : ScriptableObject
    {

        [System.Serializable]
        public class CameraLookAhead
        {
            public Vector2 Strength;
            public Vector2 MaxDistance;
        }

        [System.Serializable]
        public class CameraSmoothing
        {
            public float Strength;
        }

        [System.Serializable]
        public class CameraDeadzone
        {
            public Vector2 Size;
        }

        public Vector3 Offset;

        public CameraLookAhead LookAhead;
        public CameraSmoothing Smoothing;
        public CameraDeadzone Deadzone;

    }
}
