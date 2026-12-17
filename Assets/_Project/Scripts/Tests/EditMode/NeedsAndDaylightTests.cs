using LifeSimulation.Simulation;
using NUnit.Framework;

namespace LifeSimulation.Tests
{
    public sealed class NeedsAndDaylightTests
    {
        [Test]
        public void PauseFreezesTheClockAndDoubleSpeedDoublesTheHour()
        {
            var paused = new GameClock(1, 8, 0);
            paused.SetSpeed(0f);
            paused.Advance(60f);
            Assert.AreEqual(8, paused.Hour);
            Assert.AreEqual("Pause", paused.SpeedLabel());

            var fast = new GameClock(1, 8, 0);
            fast.SetSpeed(2f);
            fast.Advance(60f);
            Assert.AreEqual(10, fast.Hour);
            Assert.AreEqual("x2", fast.SpeedLabel());
        }

        [Test]
        public void HungerAndEnergyFallAndStayInsideTheirRange()
        {
            var needs = new Needs();

            needs.Tick(30f, false);

            Assert.AreEqual(0f, needs.Hunger);
            Assert.AreEqual(0f, needs.Energy);
        }

        [Test]
        public void SprintingDrainsEnergyFaster()
        {
            var walking = new Needs();
            var running = new Needs();

            walking.Tick(2f, false);
            running.Tick(2f, true);

            Assert.Less(running.Energy, walking.Energy);
            Assert.AreEqual(walking.Hunger, running.Hunger);
        }

        [Test]
        public void EatingRaisesHungerAndSleepFillsEnergy()
        {
            var needs = new Needs();
            needs.Tick(5f, false);
            Assert.AreEqual(60f, needs.Hunger, 0.01f);

            needs.Eat();
            needs.Eat();
            Assert.AreEqual(Needs.Max, needs.Hunger);

            needs.Sleep();
            Assert.AreEqual(Needs.Max, needs.Energy);
            Assert.AreEqual(Needs.Max - Needs.HungerPerGameHour * Needs.SleepHours, needs.Hunger, 0.01f);
        }

        [Test]
        public void MorningStaysBrightAndMidnightGoesDark()
        {
            var morning = Daylight.Evaluate(8, 0);
            var midnight = Daylight.Evaluate(0, 0);

            Assert.Greater(morning.Intensity, 1f);
            Assert.Less(midnight.Intensity, 0.15f);
            Assert.Greater(morning.Day, midnight.Day);
        }
    }
}
