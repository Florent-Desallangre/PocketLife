using LifeSimulation.Characters;
using NUnit.Framework;
using UnityEngine;

namespace LifeSimulation.Tests
{
    public sealed class LocomotionMathTests
    {
        [Test]
        public void NoMoveGivesZeroSpeedEvenWhenSprinting()
        {
            Assert.AreEqual(0f, LocomotionMath.TargetSpeed(Vector2.zero, true, 3.5f, 5.2f));
        }

        [Test]
        public void WalkAndRunUseConfiguredSpeeds()
        {
            Assert.AreEqual(3.5f, LocomotionMath.TargetSpeed(Vector2.up, false, 3.5f, 5.2f));
            Assert.AreEqual(5.2f, LocomotionMath.TargetSpeed(Vector2.right, true, 3.5f, 5.2f));
        }

        [Test]
        public void ForwardInputFollowsCameraYaw()
        {
            var direction = LocomotionMath.CameraRelativeDirection(Vector2.up, Quaternion.Euler(0f, 90f, 0f));
            Assert.That(Vector3.Angle(direction, Vector3.right), Is.LessThan(0.1f));
        }

        [Test]
        public void EmptyInputDoesNotProduceADirection()
        {
            Assert.AreEqual(Vector3.zero, LocomotionMath.CameraRelativeDirection(Vector2.zero, Quaternion.identity));
        }
    }
}
