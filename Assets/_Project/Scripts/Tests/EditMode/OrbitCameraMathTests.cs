using LifeSimulation.Cameras;
using NUnit.Framework;
using UnityEngine;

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

        [Test]
        public void FollowYawEasesBehindThePlayerAndWraps()
        {
            var halfway = OrbitCameraMath.FollowYaw(0f, 90f, 0.5f, 0.5f);
            Assert.AreEqual(90f * (1f - Mathf.Exp(-1f)), halfway, 0.001f);
            Assert.AreEqual(-170f, OrbitCameraMath.FollowYaw(170f, -170f, 0f, 0.1f), 0.001f);
        }
    }
}
