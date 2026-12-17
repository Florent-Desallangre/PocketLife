using UnityEngine;

namespace LifeSimulation.Characters
{
    [CreateAssetMenu(fileName = "LocomotionSettings", menuName = "Life Simulation/Locomotion")]
    public sealed class LocomotionSettings : ScriptableObject
    {
        public float WalkSpeed = 3.5f;
        public float RunSpeed = 5.2f;
        public float SpeedSmoothTime = 0.2f;
        public float RotationSmoothTime = 0.12f;
        public float Gravity = -20f;
    }
}
