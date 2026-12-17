using LifeSimulation.World;
using NUnit.Framework;
using UnityEngine;

namespace LifeSimulation.Tests
{
    public sealed class StreetDressingTests
    {
        [Test]
        public void StreetTreesStayOffThePathAndNorthOfTheAvenue()
        {
            Assert.Greater(StreetDressing.TreeRowZ, StreetDressing.AvenueCenterZ + StreetDressing.AvenueHalfWidth);
            Assert.Greater(StreetDressing.StreetTreeCount(), 10);

            var closest = float.MaxValue;
            for (var x = StreetDressing.FirstTreeX; x <= StreetDressing.LastTreeX + 0.01f; x += StreetDressing.TreeSpacing)
            {
                if (StreetDressing.KeepsTheDoorClear(x))
                {
                    closest = Mathf.Min(closest, Mathf.Abs(x - StreetDressing.PlayerDoorX));
                }
            }

            Assert.GreaterOrEqual(closest, StreetDressing.PathClearance);
        }

        [Test]
        public void ParkTreesSitInsideThePark()
        {
            foreach (var tree in StreetDressing.ParkTrees)
            {
                Assert.Greater(tree.x, 970f);
                Assert.Less(tree.x, 1030f);
                Assert.Greater(tree.y, 1060f);
                Assert.Less(tree.y, 1110f);
            }
        }
    }
}
