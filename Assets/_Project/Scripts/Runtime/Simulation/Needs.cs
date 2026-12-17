namespace LifeSimulation.Simulation
{
    public sealed class Needs
    {
        public const float Max = 100f;
        public const float StartHunger = 80f;
        public const float StartEnergy = 90f;
        public const float HungerPerGameHour = 4f;
        public const float EnergyPerGameHour = 5f;
        public const float SprintExtraPerGameHour = 6f;
        public const float MealRecovery = 40f;
        public const float SleepHours = 8f;
        public const float LowThreshold = 25f;

        public float Hunger { get; private set; } = StartHunger;
        public float Energy { get; private set; } = StartEnergy;

        public void Tick(float gameHours, bool sprinting)
        {
            if (gameHours <= 0f)
            {
                return;
            }

            Hunger = Clamp(Hunger - HungerPerGameHour * gameHours);
            var drain = EnergyPerGameHour + (sprinting ? SprintExtraPerGameHour : 0f);
            Energy = Clamp(Energy - drain * gameHours);
        }

        public void Restore(float hunger, float energy)
        {
            Hunger = Clamp(hunger);
            Energy = Clamp(energy);
        }

        public void Eat()
        {
            Hunger = Clamp(Hunger + MealRecovery);
        }

        public void Sleep()
        {
            Hunger = Clamp(Hunger - HungerPerGameHour * SleepHours);
            Energy = Max;
        }

        public string FormatLabel()
        {
            return $"{Describe("Faim", Hunger)}\n{Describe("Énergie", Energy)}";
        }

        static string Describe(string name, float value)
        {
            var state = value < LowThreshold ? " basse" : "";
            return $"{name}{state}  {value:0}";
        }

        static float Clamp(float value)
        {
            if (value < 0f)
            {
                return 0f;
            }

            if (value > Max)
            {
                return Max;
            }

            return value;
        }
    }
}
