using UnityEngine;

namespace LifeSimulation.Simulation
{
    public readonly struct DaylightSample
    {
        public readonly float Day;
        public readonly float Intensity;
        public readonly Color LightColor;
        public readonly Color Ambient;

        public DaylightSample(float day, float intensity, Color lightColor, Color ambient)
        {
            Day = day;
            Intensity = intensity;
            LightColor = lightColor;
            Ambient = ambient;
        }
    }

    public static class Daylight
    {
        public static DaylightSample Evaluate(int hour, int minute)
        {
            var hours = hour + Mathf.Clamp(minute, 0, 59) / 60f;
            var elevation = Mathf.Sin((hours - 6f) / 24f * Mathf.PI * 2f);
            var day = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.05f, 0.45f, elevation));
            var intensity = Mathf.Lerp(0.05f, 1.1f, day);
            var noon = new Color(1f, 0.96f, 0.88f);
            var dusk = new Color(1f, 0.55f, 0.32f);
            var night = new Color(0.35f, 0.45f, 0.75f);
            Color light;
            if (day > 0.75f)
            {
                light = noon;
            }
            else if (day > 0.2f)
            {
                light = Color.Lerp(dusk, noon, Mathf.InverseLerp(0.2f, 0.75f, day));
            }
            else
            {
                light = Color.Lerp(night, dusk, Mathf.InverseLerp(0f, 0.2f, day));
            }

            var ambient = Color.Lerp(new Color(0.07f, 0.09f, 0.16f), new Color(0.52f, 0.56f, 0.52f), day);
            return new DaylightSample(day, intensity, light, ambient);
        }
    }
}
