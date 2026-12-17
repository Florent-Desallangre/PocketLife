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
            Assert.AreEqual(1.15f, world.coordinateConventions.characterWidth, 0.001f);
            Assert.AreEqual(5f, house.sizeX / world.coordinateConventions.characterWidth, 0.02f);
            Assert.AreEqual(house.z - house.sizeZ * 0.5f, house.entryZ, 0.02f);
            Assert.AreEqual(house.entryZ - 2f, house.spawnZ, 0.02f);

            var cafe = world.FindPlace("b_z02_cafe");
            Assert.AreEqual(cafe.x + cafe.sizeX * 0.5f, cafe.entryX, 0.02f);

            var park = world.FindPlace("l_z01_park");
            Assert.AreEqual(60f, park.sizeX);

            Assert.AreEqual(12, world.npcs.Length);
            Assert.AreEqual("Camille Moreau", world.npcs[0].displayName);
            Assert.IsTrue(DoorRange.Contains(new Vector3(house.spawnX, 0f, house.spawnZ), house.entryX, house.entryZ, world.interactionRadii.door));
            Assert.IsFalse(DoorRange.Contains(new Vector3(house.x, 0f, house.z), house.entryX, house.entryZ, world.interactionRadii.door));
        }
    }
}
