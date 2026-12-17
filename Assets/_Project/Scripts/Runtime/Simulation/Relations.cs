using System;
using System.Collections.Generic;

namespace LifeSimulation.Simulation
{
    [Serializable]
    public sealed class SavedRelation
    {
        public string id;
        public float affinity;
        public int greets;
        public float lastGreetHour;
    }

    public readonly struct GreetResult
    {
        public readonly bool Gained;
        public readonly float Affinity;
        public readonly string Level;
        public readonly string Line;

        public GreetResult(bool gained, float affinity, string level, string line)
        {
            Gained = gained;
            Affinity = affinity;
            Level = level;
            Line = line;
        }
    }

    public sealed class Relations
    {
        public const float Min = -100f;
        public const float Max = 100f;
        public const float CooldownHours = 0.1f;

        readonly List<SavedRelation> bonds = new List<SavedRelation>();
        static readonly int[] Gains = { 8, 4, 2, 1 };

        public float Affinity(string id)
        {
            var bond = Find(id);
            return bond == null ? 0f : bond.affinity;
        }

        public static string Level(float affinity)
        {
            if (affinity <= -20f)
            {
                return "Conflit";
            }

            if (affinity >= 75f)
            {
                return "Meilleur ami";
            }

            if (affinity >= 40f)
            {
                return "Ami";
            }

            if (affinity >= 10f)
            {
                return "Connaissance";
            }

            return "Inconnu";
        }

        public GreetResult Greet(string id, string profile, float totalHours)
        {
            var bond = Find(id);
            if (bond == null)
            {
                bond = new SavedRelation { id = id, lastGreetHour = -100f };
                bonds.Add(bond);
            }

            var coolingDown = totalHours - bond.lastGreetHour < CooldownHours;
            if (!coolingDown)
            {
                var gain = bond.greets < Gains.Length ? Gains[bond.greets] : 0;
                bond.affinity = Clamp(bond.affinity + gain);
                bond.greets++;
                bond.lastGreetHour = totalHours;
            }

            var level = Level(bond.affinity);
            return new GreetResult(!coolingDown, bond.affinity, level, Dialogue.Greet(profile, level, coolingDown));
        }

        public SavedRelation[] Export()
        {
            return bonds.ToArray();
        }

        public void Import(SavedRelation[] rows)
        {
            bonds.Clear();
            if (rows == null)
            {
                return;
            }

            foreach (var row in rows)
            {
                if (row == null || string.IsNullOrEmpty(row.id))
                {
                    continue;
                }

                row.affinity = Clamp(row.affinity);
                bonds.Add(row);
            }
        }

        SavedRelation Find(string id)
        {
            foreach (var bond in bonds)
            {
                if (bond.id == id)
                {
                    return bond;
                }
            }

            return null;
        }

        static float Clamp(float value)
        {
            if (value < Min)
            {
                return Min;
            }

            if (value > Max)
            {
                return Max;
            }

            return value;
        }
    }
}
