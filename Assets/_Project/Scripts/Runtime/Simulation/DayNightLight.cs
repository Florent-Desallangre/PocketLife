using UnityEngine;

namespace LifeSimulation.Simulation
{
    public sealed class DayNightLight : MonoBehaviour
    {
        NeighborhoodSimulation simulation;
        Light sun;

        void Awake()
        {
            simulation = GetComponent<NeighborhoodSimulation>();
        }

        void Update()
        {
            if (simulation == null || simulation.Clock == null)
            {
                return;
            }

            if (sun == null)
            {
                sun = FindSun();
            }

            var sample = Daylight.Evaluate(simulation.Clock.Hour, simulation.Clock.Minute);
            RenderSettings.ambientLight = sample.Ambient;
            if (sun == null)
            {
                return;
            }

            sun.intensity = sample.Intensity;
            sun.color = sample.LightColor;
            var yaw = (simulation.Clock.Hour + simulation.Clock.Minute / 60f) / 24f * 360f;
            sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(8f, 58f, sample.Day), yaw, 0f);
        }

        static Light FindSun()
        {
            var lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var light in lights)
            {
                if (light.type == LightType.Directional && light.name == "Sun")
                {
                    return light;
                }
            }

            foreach (var light in lights)
            {
                if (light.type == LightType.Directional)
                {
                    return light;
                }
            }

            return null;
        }
    }
}
