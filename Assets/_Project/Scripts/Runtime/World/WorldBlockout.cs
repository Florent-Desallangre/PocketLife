using UnityEngine;

namespace LifeSimulation.World
{
    [ExecuteAlways]
    [DefaultExecutionOrder(-200)]
    public sealed class WorldBlockout : MonoBehaviour
    {
        const string RootName = "WillowCreek";
        const string PlayerHouseId = "b_z01_player_house";

        void OnEnable()
        {
            Rebuild();
        }

        public void Rebuild()
        {
            var asset = Resources.Load<TextAsset>("World/world_definition");
            if (asset == null)
            {
                Debug.LogError("world_definition.json est introuvable dans Resources/World.", this);
                return;
            }

            var world = WorldDefinition.Parse(asset.text);
            var previous = GameObject.Find(RootName);
            if (previous != null)
            {
                DestroyObject(previous);
            }

            HidePlaceholder("Ground");
            HidePlaceholder("Block");

            var root = new GameObject(RootName);
            MarkTransient(root);
            var terrain = MaterialOf(new Color(0.42f, 0.56f, 0.34f));
            var residential = MaterialOf(new Color(0.5f, 0.64f, 0.38f));
            var town = MaterialOf(new Color(0.62f, 0.56f, 0.42f));
            var park = MaterialOf(new Color(0.34f, 0.62f, 0.32f));
            var primary = MaterialOf(new Color(0.24f, 0.24f, 0.26f));
            var secondary = MaterialOf(new Color(0.34f, 0.34f, 0.36f));
            var path = MaterialOf(new Color(0.62f, 0.58f, 0.5f));
            var house = MaterialOf(new Color(0.93f, 0.62f, 0.45f));
            var neighbor = MaterialOf(new Color(0.72f, 0.55f, 0.4f));
            var civic = MaterialOf(new Color(0.78f, 0.74f, 0.64f));
            var shop = MaterialOf(new Color(0.84f, 0.42f, 0.36f));
            var water = MaterialOf(new Color(0.42f, 0.66f, 0.78f));
            var busStop = MaterialOf(new Color(0.86f, 0.74f, 0.28f));
            var prop = MaterialOf(new Color(0.55f, 0.48f, 0.38f));
            var person = MaterialOf(new Color(0.35f, 0.45f, 0.62f));

            CreatePlane(root.transform, "Terrain", new Vector3(world.dimensions.width * 0.5f, 0f, world.dimensions.depth * 0.5f), new Vector3(world.dimensions.width, world.dimensions.depth), terrain, true);

            if (world.zones != null)
            {
                foreach (var zone in world.zones)
                {
                    var tint = zone.id == "Z02" ? town : residential;
                    CreatePlane(root.transform, zone.id, new Vector3((zone.minX + zone.maxX) * 0.5f, 0.01f, (zone.minZ + zone.maxZ) * 0.5f), new Vector3(zone.maxX - zone.minX, zone.maxZ - zone.minZ), tint, false);
                    BuildRoads(root.transform, zone.roads, primary, secondary, path);
                    BuildPlaces(root.transform, zone.landmarks, house, neighbor, shop, civic, park, water, busStop);
                    BuildPlaces(root.transform, zone.buildings, house, neighbor, shop, civic, park, water, busStop);
                    BuildInteractables(root.transform, zone.interactables, prop, path);
                    BuildProps(root.transform, zone.props, prop);
                }
            }

            BuildRoads(root.transform, world.links, primary, secondary, path);
            BuildNpcs(root.transform, world, person);
            if (Application.isPlaying)
            {
                PlacePlayer(world);
            }
        }

        static void BuildRoads(Transform parent, RoadSegment[] roads, Material primary, Material secondary, Material path)
        {
            if (roads == null)
            {
                return;
            }

            foreach (var road in roads)
            {
                var material = road.kind == "primary" ? primary : road.kind == "secondary" ? secondary : path;
                var height = road.kind == "pedestrian" ? 0.055f : 0.04f;
                if (road.points == null)
                {
                    continue;
                }

                for (var i = 0; i < road.points.Length - 1; i++)
                {
                    var a = new Vector3(road.points[i].x, height, road.points[i].z);
                    var b = new Vector3(road.points[i + 1].x, height, road.points[i + 1].z);
                    var delta = b - a;
                    var length = delta.magnitude;
                    if (length < 0.01f)
                    {
                        continue;
                    }

                    var piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    piece.name = road.id;
                    piece.transform.SetParent(parent, false);
                    piece.transform.position = (a + b) * 0.5f;
                    piece.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
                    piece.transform.localScale = new Vector3(road.width, 0.04f, length);
                    RemoveCollider(piece);
                    Paint(piece, material);
                    MarkTransient(piece);
                }
            }
        }

        static void BuildPlaces(Transform parent, Place[] places, Material home, Material neighbor, Material shop, Material civic, Material park, Material water, Material busStop)
        {
            if (places == null)
            {
                return;
            }

            foreach (var place in places)
            {
                var surface = place.height <= 0.2f;
                var cube = GameObject.CreatePrimitive(surface ? PrimitiveType.Cube : PrimitiveType.Cube);
                cube.name = place.id;
                cube.transform.SetParent(parent, false);
                var height = surface ? 0.04f : place.height;
                var lift = surface ? 0.03f : height * 0.5f + 0.05f;
                cube.transform.position = new Vector3(place.x, lift, place.z);
                cube.transform.localScale = new Vector3(place.sizeX, height, place.sizeZ);
                if (surface)
                {
                    RemoveCollider(cube);
                }

                Paint(cube, MaterialFor(place, home, neighbor, shop, civic, park, water, busStop));
                MarkTransient(cube);

                var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = place.id + "_entry";
                step.transform.SetParent(parent, false);
                step.transform.position = new Vector3(place.entryX, 0.08f, place.entryZ);
                step.transform.localScale = new Vector3(1.6f, 0.08f, 1.6f);
                RemoveCollider(step);
                Paint(step, civic);
                MarkTransient(step);
            }
        }

        static Material MaterialFor(Place place, Material home, Material neighbor, Material shop, Material civic, Material park, Material water, Material busStop)
        {
            if (place.id.Contains("player_house"))
            {
                return home;
            }

            if (place.id.Contains("fountain"))
            {
                return water;
            }

            if (place.id.Contains("bus"))
            {
                return busStop;
            }

            if (place.id.Contains("park") || place.id.Contains("playground") || place.id.Contains("square"))
            {
                return park;
            }

            if (place.id.Contains("grocery") || place.id.Contains("cafe"))
            {
                return shop;
            }

            if (place.id.Contains("house") || place.id.Contains("apt"))
            {
                return neighbor;
            }

            return civic;
        }

        static void BuildInteractables(Transform parent, Interactable[] items, Material material, Material crossing)
        {
            if (items == null)
            {
                return;
            }

            foreach (var item in items)
            {
                var flat = item.kind == "crossing" || item.kind == "garden";
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = item.id;
                box.transform.SetParent(parent, false);
                box.transform.position = new Vector3(item.x, flat ? 0.06f : 0.45f, item.z);
                box.transform.localScale = item.kind == "garden"
                    ? new Vector3(2f, 0.08f, 2f)
                    : item.kind == "crossing"
                        ? new Vector3(6f, 0.02f, 3f)
                        : item.kind == "bench"
                            ? new Vector3(1.6f, 0.45f, 0.5f)
                            : new Vector3(0.5f, 0.9f, 0.4f);
                if (flat)
                {
                    RemoveCollider(box);
                }

                Paint(box, item.kind == "crossing" ? crossing : material);
                MarkTransient(box);
            }
        }

        static void BuildProps(Transform parent, PropRule[] props, Material material)
        {
            if (props == null)
            {
                return;
            }

            foreach (var prop in props)
            {
                if (prop.spacing <= 0f)
                {
                    continue;
                }

                for (var x = prop.fromX; x <= prop.toX + 0.01f; x += prop.spacing)
                {
                    var lamp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    lamp.name = prop.id;
                    lamp.transform.SetParent(parent, false);
                    lamp.transform.position = new Vector3(x, 2f, prop.z);
                    lamp.transform.localScale = new Vector3(0.25f, 2f, 0.25f);
                    RemoveCollider(lamp);
                    Paint(lamp, material);
                    MarkTransient(lamp);
                }
            }
        }

        static void BuildNpcs(Transform parent, WorldDefinition world, Material material)
        {
            if (world.npcs == null)
            {
                return;
            }

            for (var index = 0; index < world.npcs.Length; index++)
            {
                var npc = world.npcs[index];
                var home = world.FindPlace(npc.home);
                if (home == null)
                {
                    continue;
                }

                var slot = 0;
                for (var earlier = 0; earlier < index; earlier++)
                {
                    if (world.npcs[earlier].home == npc.home)
                    {
                        slot++;
                    }
                }

                var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.name = npc.id;
                body.transform.SetParent(parent, false);
                body.transform.position = new Vector3(home.spawnX + slot * 0.8f, 0.9f, home.spawnZ);
                body.transform.localScale = new Vector3(0.5f, 0.9f, 0.5f);
                RemoveCollider(body);
                Paint(body, material);
                MarkTransient(body);
            }
        }

        void PlacePlayer(WorldDefinition world)
        {
            var house = world.FindPlace(PlayerHouseId);
            if (house == null)
            {
                return;
            }

            var controller = GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }

            transform.position = new Vector3(house.spawnX, 0.2f, house.spawnZ);
            transform.rotation = Quaternion.identity;
            if (controller != null)
            {
                controller.enabled = true;
            }
        }

        static void HidePlaceholder(string objectName)
        {
            var placeholder = GameObject.Find(objectName);
            if (placeholder != null && placeholder.name == objectName)
            {
                placeholder.SetActive(false);
            }
        }

        static void CreatePlane(Transform parent, string objectName, Vector3 center, Vector3 size, Material material, bool solid)
        {
            var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = objectName;
            plane.transform.SetParent(parent, false);
            plane.transform.position = center;
            plane.transform.localScale = new Vector3(size.x / 10f, 1f, size.y / 10f);
            if (!solid)
            {
                RemoveCollider(plane);
            }

            Paint(plane, material);
            MarkTransient(plane);
        }

        static Material MaterialOf(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = color;
            material.hideFlags = HideFlags.DontSave;
            return material;
        }

        static void Paint(GameObject target, Material material)
        {
            var renderer = target.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        static void RemoveCollider(GameObject target)
        {
            var collider = target.GetComponent<Collider>();
            if (collider != null)
            {
                DestroyObject(collider);
            }
        }

        static void MarkTransient(GameObject target)
        {
            target.hideFlags = HideFlags.DontSave;
        }

        static void DestroyObject(Object target)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(target);
            }
            else
            {
                Object.DestroyImmediate(target);
            }
        }
    }
}
