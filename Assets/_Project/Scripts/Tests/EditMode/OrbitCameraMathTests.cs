using LifeSimulation.Cameras;
using NUnit.Framework;

namespace LifeSimulation.Tests
{
    public sealed class OrbitCameraMathTests
    {
        [Test]
        public void PitchStaysInsideTheLockedRange()
        {
            Assert.AreEqual(55f, OrbitCameraMath.ClampPitch(80f, 25f, 55f));
            Assert.AreEqual(25f, OrbitCameraMath.ClampPitch(0f, 25f, 55f));
            Assert.AreEqual(35f, OrbitCameraMath.ClampPitch(35f, 25f, 55f));
        }

        [Test]
        public void DragUpRaisesPitchAndStopsAtTheMaximum()
        {
            Assert.AreEqual(36.5f, OrbitCameraMath.ApplyLookPitch(35f, -10f, 0.15f, 25f, 55f), 0.001f);
            Assert.AreEqual(55f, OrbitCameraMath.ApplyLookPitch(54f, -100f, 0.15f, 25f, 55f));
        }
    }
}
