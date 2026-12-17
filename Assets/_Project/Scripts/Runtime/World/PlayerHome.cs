using UnityEngine;

namespace LifeSimulation.World
{
    public static class PlayerHome
    {
        public const float InteriorX = 920f;
        public const float InteriorZ = 1600f;
        public const float HalfDepth = 2.8f;

        public const float FurnitureRadius = 1.8f;

        public static Vector3 InsideSpawn => new Vector3(InteriorX, 0.2f, InteriorZ);

        public static Vector3 ExitPoint => new Vector3(InteriorX, 0f, InteriorZ - HalfDepth + 0.9f);

        public static Vector3 BedPoint => new Vector3(InteriorX, 0f, InteriorZ + 1.3f);

        public static Vector3 MealPoint => new Vector3(InteriorX - 1.6f, 0f, InteriorZ - 0.2f);
    }

    public static class DoorRange
    {
        public static bool Contains(Vector3 player, float doorX, float doorZ, float radius)
        {
            var dx = player.x - doorX;
            var dz = player.z - doorZ;
            return dx * dx + dz * dz <= radius * radius;
        }
    }
}
