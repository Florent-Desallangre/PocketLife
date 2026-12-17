using LifeSimulation.Input;
using UnityEngine;

namespace LifeSimulation.Simulation
{
    [DefaultExecutionOrder(20)]
    public sealed class NeighborhoodSimulation : MonoBehaviour
    {
        public GameClock Clock { get; private set; }
        public Needs Needs { get; private set; }

        GameplayInput input;

        void Awake()
        {
            Clock = new GameClock();
            Needs = new Needs();
            input = GetComponent<GameplayInput>();
            if (GetComponent<DayNightLight>() == null)
            {
                gameObject.AddComponent<DayNightLight>();
            }
        }

        void Update()
        {
            if (Clock == null || Needs == null)
            {
                return;
            }

            var hours = Clock.Advance(Time.unscaledDeltaTime);
            Needs.Tick(hours, input != null && input.Sprint);
        }

        public void Eat()
        {
            if (Needs != null)
            {
                Needs.Eat();
            }
        }

        public void Sleep()
        {
            if (Needs == null || Clock == null)
            {
                return;
            }

            Needs.Sleep();
            Clock.AdvanceGameHours(Needs.SleepHours);
        }
    }
}
