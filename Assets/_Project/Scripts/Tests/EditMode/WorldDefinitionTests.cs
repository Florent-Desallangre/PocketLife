using System.IO;
using LifeSimulation.World;
using NUnit.Framework;
using UnityEngine;

namespace LifeSimulation.Tests
{
    public sealed class WorldDefinitionTests
    {
        [Test]
        public void PlanCoversTheTwoMvpZonesAndThePlayerHouse()
        {
            var path = Path.Combine(Application.dataPath, "_Project/Resources/World/world_definition.json");
            var world = WorldDefinition.Parse(File.ReadAllText(path));

            Assert.AreEqual("willow_creek", world.id);
            Assert.AreEqual(1200f, world.dimensions.width);
            Assert.AreEqual(12f, world.roadWidths.primary);
            Assert.AreEqual(2.2f, world.interactionRadii.door);

            var residential = world.FindZone("Z01");
            var town = world.FindZone("Z02");
            Assert.AreEqual(800f, residential.minX);
            Assert.AreEqual(1200f, residential.maxX);
            Assert.AreEqual(400f, town.minX);
            Assert.AreEqual(800f, town.maxZ);

            var house = world.FindPlace("b_z01_player_house");
            Assert.AreEqual(920f, house.x);
            Assert.AreEqual(1020f, house.z);
            Assert.AreEqual(1014f, house.entryZ);
            Assert.AreEqual(1011f, house.spawnZ);

            var cafe = world.FindPlace("b_z02_cafe");
            Assert.AreEqual(513f, cafe.entryX);
            Assert.AreEqual(8f, cafe.entryX - cafe.x);

            Assert.AreEqual(12, world.npcs.Length);
        }
    }
}
