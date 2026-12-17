using UnityEngine;

namespace LifeSimulation.Cameras
{
    public static class OrbitCameraMath
    {
        public static float ClampPitch(float pitch, float minPitch, float maxPitch)
        {
            return Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        public static float ApplyLookPitch(float pitch, float lookPixelsY, float degreesPerPixel, float minPitch, float maxPitch)
        {
            return ClampPitch(pitch - lookPixelsY * degreesPerPixel, minPitch, maxPitch);
        }

        public static float FollowYaw(float currentYaw, float desiredYaw, float smoothTime, float deltaTime)
        {
            var delta = Mathf.DeltaAngle(currentYaw, desiredYaw);
            if (smoothTime <= 0.0001f || deltaTime <= 0f)
            {
                return Mathf.DeltaAngle(0f, desiredYaw);
            }

            var blend = 1f - Mathf.Exp(-deltaTime / smoothTime);
            return Mathf.DeltaAngle(0f, currentYaw + delta * blend);
        }
    }
}
