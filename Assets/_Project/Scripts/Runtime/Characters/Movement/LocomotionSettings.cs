using UnityEngine;

namespace LifeSimulation.Characters
{
    [CreateAssetMenu(fileName = "LocomotionSettings", menuName = "Life Simulation/Locomotion")]
    public sealed class LocomotionSettings : ScriptableObject
    {
        public float WalkSpeed = 5.2f;
        public float RunSpeed = 7.6f;
        public float SpeedSmoothTime = 0.12f;
        public float RotationSmoothTime = 0.12f;
        public float Gravity = -20f;
    }
}
