using UnityEngine;

namespace LifeSimulation.Cameras
{
    [CreateAssetMenu(fileName = "CameraSettings", menuName = "Life Simulation/Camera")]
    public sealed class CameraSettings : ScriptableObject
    {
        public float Distance = 18f;
        public float MinDistance = 12f;
        public float MaxDistance = 26f;
        public float InitialPitch = 42f;
        public float MinPitch = 32f;
        public float MaxPitch = 55f;
        public float SensitivityDegreesPerPixel = 0.15f;
        public float FieldOfView = 40f;
        public float PositionDamping = 0.15f;
        public float FollowYawSmoothTime = 0.5f;
    }
}
