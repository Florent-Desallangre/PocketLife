using UnityEngine;

namespace LifeSimulation.Characters
{
    public static class LocomotionMath
    {
        public static float TargetSpeed(Vector2 move, bool sprint, float walkSpeed, float runSpeed)
        {
            if (move.sqrMagnitude < 0.0001f)
            {
                return 0f;
            }

            return sprint ? runSpeed : walkSpeed;
        }

        public static Vector3 CameraRelativeDirection(Vector2 move, Quaternion cameraYaw)
        {
            if (move.sqrMagnitude < 0.0001f)
            {
                return Vector3.zero;
            }

            var forward = cameraYaw * Vector3.forward;
            var right = cameraYaw * Vector3.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            var world = forward * move.y + right * move.x;
            if (world.sqrMagnitude < 0.0001f)
            {
                return Vector3.zero;
            }

            return world.normalized;
        }

        public static float RotationStepDegrees(float remainingAngle, float smoothTime, float deltaTime)
        {
            if (smoothTime <= 0.0001f)
            {
                return remainingAngle;
            }

            return Mathf.Abs(remainingAngle) / smoothTime * deltaTime;
        }
    }
}
