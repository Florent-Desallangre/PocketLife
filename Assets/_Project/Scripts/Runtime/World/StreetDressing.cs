using UnityEngine;

namespace LifeSimulation.World
{
    public static class StreetDressing
    {
        public const float AvenueCenterZ = 960f;
        public const float AvenueHalfWidth = 6f;
        public const float PlayerDoorX = 920f;
        public const float PathEndZ = 1016f;
        public const float TreeRowZ = 992f;
        public const float TreeSpacing = 14f;
        public const float FirstTreeX = 832f;
        public const float LastTreeX = 1160f;
        public const float PathClearance = 3.2f;

        public static readonly Vector2[] ParkTrees =
        {
            new Vector2(972f, 1068f),
            new Vector2(1028f, 1068f),
            new Vector2(1000f, 1106f)
        };

        public static bool KeepsTheDoorClear(float x)
        {
            return Mathf.Abs(x - PlayerDoorX) >= PathClearance;
        }

        public static int StreetTreeCount()
        {
            var count = 0;
            for (var x = FirstTreeX; x <= LastTreeX + 0.01f; x += TreeSpacing)
            {
                if (KeepsTheDoorClear(x))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
