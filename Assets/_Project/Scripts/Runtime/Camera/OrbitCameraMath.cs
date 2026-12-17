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
    }
}
