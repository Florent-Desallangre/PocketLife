using System.Collections.Generic;
using LifeSimulation.Simulation;
using UnityEngine;

namespace LifeSimulation.World
{
    public static class StreetLampGlow
    {
        struct Glow
        {
            public Material Material;
            public Color DayColor;
        }

        static readonly List<Glow> tracked = new List<Glow>();
        static readonly Color LampDay = new Color(0.22f, 0.24f, 0.28f);
        public static readonly Color WindowDay = new Color(0.65f, 0.8f, 0.92f);

        public static void Reset()
        {
            tracked.Clear();
        }
        public static float Strength(float day)
        {
            var night = 1f - Mathf.Clamp01(day);
            return night * night;
        }

        public static Color Emission(float day)
        {
            return new Color(1f, 0.72f, 0.28f) * (Strength(day) * 2.4f);
        }

        public static void Apply(Material material, float day, Color dayColor)
        {
            if (material == null)
            {
                return;
            }

            var strength = Strength(day);
            material.color = Color.Lerp(dayColor, new Color(1f, 0.9f, 0.55f), strength);
            material.SetColor("_EmissionColor", Emission(day));
        }

        public static void ApplyTracked(float day)
        {
            for (var index = tracked.Count - 1; index >= 0; index--)
            {
                var glow = tracked[index];
                if (glow.Material == null)
                {
                    tracked.RemoveAt(index);
                    continue;
                }

                Apply(glow.Material, day, glow.DayColor);
            }
        }

        public static Material CreateMaterial()
        {
            return CreateMaterial(LampDay);
        }

        public static Material CreateMaterial(Color dayColor)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.EnableKeyword("_EMISSION");
            material.hideFlags = HideFlags.DontSave;
            Apply(material, 1f, dayColor);
            tracked.Add(new Glow { Material = material, DayColor = dayColor });
            return material;
        }
    }

    public sealed class StreetLampBank : MonoBehaviour
    {
        Material bulb;
        NeighborhoodSimulation simulation;

        public void Bind(Material material)
        {
            bulb = material;
        }

        void Update()
        {
            if (bulb == null)
            {
                return;
            }

            if (simulation == null)
            {
                simulation = FindFirstObjectByType<NeighborhoodSimulation>();
            }

            if (simulation == null || simulation.Clock == null)
            {
                return;
            }

            var sample = Daylight.Evaluate(simulation.Clock.Hour, simulation.Clock.Minute);
            StreetLampGlow.ApplyTracked(sample.Day);
        }
    }
}
