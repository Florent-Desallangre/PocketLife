using LifeSimulation.Simulation;
using NUnit.Framework;

namespace LifeSimulation.Tests
{
    public sealed class GameClockTests
    {
        [Test]
        public void StartsOnTheMorningOfDayOne()
        {
            var clock = new GameClock();

            Assert.AreEqual("Jour 1  08:00", clock.FormatLabel());
        }

        [Test]
        public void OneRealMinuteAdvancesOneGameHour()
        {
            var clock = new GameClock(1, 0, 0);

            clock.Advance(60f);

            Assert.AreEqual(1, clock.Day);
            Assert.AreEqual(1, clock.Hour);
            Assert.AreEqual(0, clock.Minute);
        }

        [Test]
        public void ThirtyRealSecondsAdvanceThirtyGameMinutes()
        {
            var clock = new GameClock(1, 8, 0);

            clock.Advance(30f);

            Assert.AreEqual(8, clock.Hour);
            Assert.AreEqual(30, clock.Minute);
        }

        [Test]
        public void AFullDayRollsTheCalendar()
        {
            var clock = new GameClock(1, 8, 0);

            clock.Advance(24f * 60f);

            Assert.AreEqual(2, clock.Day);
            Assert.AreEqual(8, clock.Hour);
            Assert.AreEqual(0, clock.Minute);
        }

        [Test]
        public void NegativeTimeDoesNotRewind()
        {
            var clock = new GameClock(1, 8, 15);

            clock.Advance(-10f);

            Assert.AreEqual(8, clock.Hour);
            Assert.AreEqual(15, clock.Minute);
        }
    }
}
