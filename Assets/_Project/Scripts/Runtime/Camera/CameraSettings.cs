using UnityEngine;

namespace LifeSimulation.Cameras
{
    [CreateAssetMenu(fileName = "CameraSettings", menuName = "Life Simulation/Camera")]
    public sealed class CameraSettings : ScriptableObject
    {
        public float Distance = 7.5f;
        public float MinDistance = 5f;
        public float MaxDistance = 10f;
        public float InitialPitch = 35f;
        public float MinPitch = 25f;
        public float MaxPitch = 55f;
        public float SensitivityDegreesPerPixel = 0.15f;
        public float FieldOfView = 45f;
        public float PositionDamping = 0.15f;
        public float FollowYawSmoothTime = 0.5f;
    }
}
