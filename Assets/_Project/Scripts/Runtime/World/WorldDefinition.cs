using System;
using UnityEngine;

namespace LifeSimulation.World
{
    [Serializable]
    public sealed class WorldFile
    {
        public WorldDefinition world;
    }

    [Serializable]
    public sealed class WorldDefinition
    {
        public string id;
        public string name;
        public string version;
        public string[] mvpScope;
        public Dimensions dimensions;
        public Conventions coordinateConventions;
        public GridSettings grid;
        public InteractionRadii interactionRadii;
        public RoadWidths roadWidths;
        public Zone[] zones;
        public RoadSegment[] links;
        public Transition[] transitions;
        public Npc[] npcs;

        public static WorldDefinition Parse(string json)
        {
            var file = JsonUtility.FromJson<WorldFile>(json);
            if (file == null || file.world == null)
            {
                throw new InvalidOperationException("world_definition.json est illisible.");
            }

            return file.world;
        }

        public Zone FindZone(string zoneId)
        {
            if (zones == null)
            {
                return null;
            }

            foreach (var zone in zones)
            {
                if (zone.id == zoneId)
                {
                    return zone;
                }
            }

            return null;
        }

        public Place FindPlace(string placeId)
        {
            if (zones == null)
            {
                return null;
            }

            foreach (var zone in zones)
            {
                var place = zone.FindPlace(placeId);
                if (place != null)
                {
                    return place;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class Dimensions
    {
        public float width;
        public float depth;
        public string unit;
        public string origin;
        public string northAxis;
        public float defaultGroundY;
    }

    [Serializable]
    public sealed class Conventions
    {
        public string buildingPivot;
        public string rotationUnit;
        public string zeroDegreeFacing;
        public string positiveYawTurnsFacadeToward;
        public float characterWidth;
        public float playerHouseCharacterWidths;
    }

    [Serializable]
    public sealed class GridSettings
    {
        public float cellSize;
        public bool snapBuildings;
        public bool snapFurniture;
    }

    [Serializable]
    public sealed class InteractionRadii
    {
        public float door;
        public float npcOrBoard;
        public float garden;
    }

    [Serializable]
    public sealed class RoadWidths
    {
        public float primary;
        public float primaryCarriageway;
        public float primarySidewalk;
        public float secondary;
        public float secondaryCarriageway;
        public float secondarySidewalk;
        public float pedestrian;
    }

    [Serializable]
    public sealed class Zone
    {
        public string id;
        public string name;
        public float minX;
        public float maxX;
        public float minZ;
        public float maxZ;
        public RoadSegment[] roads;
        public Place[] buildings;
        public Place[] landmarks;
        public Interactable[] interactables;
        public PropRule[] props;

        public Place FindPlace(string placeId)
        {
            var building = Find(buildings, placeId);
            return building ?? Find(landmarks, placeId);
        }

        static Place Find(Place[] places, string placeId)
        {
            if (places == null)
            {
                return null;
            }

            foreach (var place in places)
            {
                if (place.id == placeId)
                {
                    return place;
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class RoadSegment
    {
        public string id;
        public string kind;
        public float width;
        public XZ[] points;
    }

    [Serializable]
    public sealed class XZ
    {
        public float x;
        public float z;
    }

    [Serializable]
    public sealed class Place
    {
        public string id;
        public string role;
        public float x;
        public float z;
        public float rotY;
        public float sizeX;
        public float sizeZ;
        public float height;
        public float entryX;
        public float entryZ;
        public float spawnX;
        public float spawnZ;
        public string[] interactions;
    }

    [Serializable]
    public sealed class Interactable
    {
        public string id;
        public string kind;
        public float x;
        public float z;
        public float radius;
    }

    [Serializable]
    public sealed class PropRule
    {
        public string id;
        public string kind;
        public float x;
        public float z;
        public float fromX;
        public float toX;
        public float spacing;
    }

    [Serializable]
    public sealed class Transition
    {
        public string id;
        public string fromZone;
        public string toZone;
        public float x;
        public float z;
    }

    [Serializable]
    public sealed class Npc
    {
        public string id;
        public string displayName;
        public string profile;
        public string home;
        public string zone;
    }
}
