using LifeSimulation.Characters;
using LifeSimulation.Simulation;
using UnityEngine;

namespace LifeSimulation.World
{
    [ExecuteAlways]
    [DefaultExecutionOrder(-200)]
    public sealed class WorldBlockout : MonoBehaviour
    {
        const string RootName = "WillowCreek";
        const string PlayerHouseId = "b_z01_player_house";

        void Awake()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (GetComponent<NeighborhoodSimulation>() == null)
            {
                gameObject.AddComponent<NeighborhoodSimulation>();
            }
        }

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
                DestroyTransient(previous);
            }

            HidePlaceholder("Ground");
            HidePlaceholder("Block");
            StreetLampGlow.Reset();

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
            var roof = MaterialOf(new Color(0.62f, 0.32f, 0.28f));
            var person = MaterialOf(new Color(0.35f, 0.45f, 0.62f));

            CreatePlane(root.transform, "Terrain", new Vector3(world.dimensions.width * 0.5f, 0f, world.dimensions.depth * 0.5f), new Vector3(world.dimensions.width, world.dimensions.depth), terrain, true);

            if (world.zones != null)
            {
                foreach (var zone in world.zones)
                {
                    var tint = zone.id == "Z02" ? town : residential;
                    CreatePlane(root.transform, zone.id, new Vector3((zone.minX + zone.maxX) * 0.5f, 0.01f, (zone.minZ + zone.maxZ) * 0.5f), new Vector3(zone.maxX - zone.minX, zone.maxZ - zone.minZ), tint, false);
                    BuildRoads(root.transform, zone.roads, primary, secondary, path);
                    BuildPlaces(root.transform, zone.landmarks, house, neighbor, shop, civic, park, water, busStop, roof);
                    BuildPlaces(root.transform, zone.buildings, house, neighbor, shop, civic, park, water, busStop, roof);
                    BuildInteractables(root.transform, zone.interactables, prop, path);
                    BuildProps(root.transform, zone.props, prop);
                }
            }

            BuildRoads(root.transform, world.links, primary, secondary, path);
            BuildNpcs(root.transform, world, person);
            BuildStreetDressing(root.transform);
            BuildHomeInterior(root.transform, civic);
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

        static void BuildPlaces(Transform parent, Place[] places, Material home, Material neighbor, Material shop, Material civic, Material park, Material water, Material busStop, Material roofMaterial)
        {
            if (places == null)
            {
                return;
            }

            foreach (var place in places)
            {
                var surface = !place.id.StartsWith("b_") && place.height <= 1.3f && !place.id.Contains("bus");
                var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = place.id;
                cube.transform.SetParent(parent, false);
                var wall = surface ? 0.04f : StyledWallHeight(place);
                var lift = surface ? 0.03f : wall * 0.5f + 0.05f;
                cube.transform.position = new Vector3(place.x, lift, place.z);
                cube.transform.localScale = new Vector3(place.sizeX, wall, place.sizeZ);
                if (surface)
                {
                    RemoveCollider(cube);
                }

                var walls = MaterialFor(place, home, neighbor, shop, civic, park, water, busStop);
                Paint(cube, walls);
                MarkTransient(cube);

                if (!surface)
                {
                    var roofHeight = wall * 0.5f;
                    var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    roof.name = place.id + "_roof";
                    roof.transform.SetParent(parent, false);
                    roof.transform.position = new Vector3(place.x, wall + roofHeight * 0.5f + 0.05f, place.z);
                    roof.transform.localScale = new Vector3(place.sizeX * 1.12f, roofHeight, place.sizeZ * 1.12f);
                    RemoveCollider(roof);
                    Paint(roof, place.id.Contains("bus") ? busStop : roofMaterial);
                    MarkTransient(roof);

                    var door = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    door.name = place.id + "_door";
                    door.transform.SetParent(parent, false);
                    var towardCenter = new Vector3(place.x - place.entryX, 0f, place.z - place.entryZ);
                    if (towardCenter.sqrMagnitude < 0.01f)
                    {
                        towardCenter = Vector3.forward;
                    }

                    door.transform.position = new Vector3(place.entryX, 1.05f, place.entryZ) + towardCenter.normalized * 0.2f;
                    door.transform.rotation = Quaternion.LookRotation(towardCenter.normalized, Vector3.up);
                    door.transform.localScale = new Vector3(1.5f, 2.05f, 0.22f);
                    RemoveCollider(door);
                    Paint(door, civic);
                    MarkTransient(door);

                    if (place.id.Contains("player_house"))
                    {
                        var glow = StreetLampGlow.CreateMaterial(StreetLampGlow.WindowDay);
                        PlaceFacadeWindow(parent, place.id + "_window_east", new Vector3(place.x + 1.7f, 1.7f, place.entryZ - 0.12f), glow);
                        PlaceFacadeWindow(parent, place.id + "_window_west", new Vector3(place.x - 1.7f, 1.7f, place.entryZ - 0.12f), glow);
                    }
                }

                var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = place.id + "_entry";
                step.transform.SetParent(parent, false);
                step.transform.position = new Vector3(place.entryX, 0.06f, place.entryZ);
                step.transform.localScale = new Vector3(2.4f, 0.08f, 1.5f);
                RemoveCollider(step);
                Paint(step, civic);
                MarkTransient(step);
            }
        }

        static void PlaceFacadeWindow(Transform parent, string objectName, Vector3 position, Material glow)
        {
            var window = GameObject.CreatePrimitive(PrimitiveType.Cube);
            window.name = objectName;
            window.transform.SetParent(parent, false);
            window.transform.position = position;
            window.transform.localScale = new Vector3(0.85f, 0.7f, 0.08f);
            RemoveCollider(window);
            Paint(window, glow);
            MarkTransient(window);
        }

        static float StyledWallHeight(Place place)
        {
            if (place.id.Contains("town_hall"))
            {
                return 4.6f;
            }

            if (place.id.Contains("apt"))
            {
                return 3.6f;
            }

            if (place.id.Contains("bus"))
            {
                return 2.4f;
            }

            return 3.1f;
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
                box.transform.localScale = item.kind == "garden"
                    ? new Vector3(2.4f, 0.12f, 2.4f)
                    : item.kind == "crossing"
                        ? new Vector3(6f, 0.02f, 3f)
                        : item.kind == "bench"
                            ? new Vector3(2.4f, 0.72f, 0.9f)
                            : item.kind == "table"
                                ? new Vector3(1.2f, 0.78f, 1.2f)
                                : item.kind == "board"
                                    ? new Vector3(1.5f, 1.7f, 0.22f)
                                    : new Vector3(0.75f, 1.2f, 0.6f);
                box.transform.position = new Vector3(item.x, box.transform.localScale.y * 0.5f + 0.02f, item.z);
                if (flat)
                {
                    RemoveCollider(box);
                }

                Paint(box, item.kind == "crossing" ? crossing : material);
                if (item.kind == "mailbox")
                {
                    var mailbox = box.AddComponent<Mailbox>();
                    mailbox.Household = item.id == "int_z01_mailbox_01";
                }
                else if (item.kind == "bench")
                {
                    box.AddComponent<Bench>();
                }
                else if (item.kind == "board")
                {
                    box.AddComponent<NoticeBoard>();
                }

                MarkTransient(box);
            }
        }

        static void BuildProps(Transform parent, PropRule[] props, Material material)
        {
            if (props == null || !HasLamp(props))
            {
                return;
            }

            var bulbMaterial = StreetLampGlow.CreateMaterial();
            var bankObject = new GameObject("StreetLamps");
            bankObject.transform.SetParent(parent, false);
            bankObject.AddComponent<StreetLampBank>().Bind(bulbMaterial);
            MarkTransient(bankObject);

            foreach (var prop in props)
            {
                if (prop.kind != "lamp" || prop.spacing <= 0f)
                {
                    continue;
                }

                for (var x = prop.fromX; x <= prop.toX + 0.01f; x += prop.spacing)
                {
                    var lamp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    lamp.name = prop.id;
                    lamp.transform.SetParent(parent, false);
                    lamp.transform.position = new Vector3(x, 1.35f, prop.z);
                    lamp.transform.localScale = new Vector3(0.7f, 1.35f, 0.7f);
                    RemoveCollider(lamp);
                    Paint(lamp, material);
                    MarkTransient(lamp);

                    var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    bulb.name = prop.id + "_bulb";
                    bulb.transform.SetParent(parent, false);
                    bulb.transform.position = new Vector3(x, 2.78f, prop.z);
                    bulb.transform.localScale = new Vector3(0.36f, 0.36f, 0.36f);
                    RemoveCollider(bulb);
                    Paint(bulb, bulbMaterial);
                    MarkTransient(bulb);
                }
            }
        }

        static bool HasLamp(PropRule[] props)
        {
            foreach (var prop in props)
            {
                if (prop != null && prop.kind == "lamp" && prop.spacing > 0f)
                {
                    return true;
                }
            }

            return false;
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

                var body = ChibiAvatar.Create(parent, npc.id, material, new Vector3(home.spawnX + slot * 1.3f, 0f, home.spawnZ));
                var presence = body.AddComponent<NpcPresence>();
                presence.NpcId = npc.id;
                presence.DisplayName = string.IsNullOrEmpty(npc.displayName) ? npc.profile : npc.displayName;
                presence.Profile = npc.profile;
                MarkTransient(body);
            }
        }

        static void BuildStreetDressing(Transform parent)
        {
            var trunk = MaterialOf(new Color(0.45f, 0.32f, 0.22f));
            var leaf = MaterialOf(new Color(0.33f, 0.62f, 0.28f));
            var leafAlt = MaterialOf(new Color(0.46f, 0.72f, 0.36f));
            var path = MaterialOf(new Color(0.76f, 0.66f, 0.46f));
            var avenueNorth = StreetDressing.AvenueCenterZ + StreetDressing.AvenueHalfWidth;
            var pathLength = StreetDressing.PathEndZ - avenueNorth;
            var walk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            walk.name = "PlayerHomePath";
            walk.transform.SetParent(parent, false);
            walk.transform.position = new Vector3(StreetDressing.PlayerDoorX, 0.035f, avenueNorth + pathLength * 0.5f);
            walk.transform.localScale = new Vector3(2.2f, 0.04f, pathLength);
            RemoveCollider(walk);
            Paint(walk, path);
            MarkTransient(walk);

            var index = 0;
            for (var x = StreetDressing.FirstTreeX; x <= StreetDressing.LastTreeX + 0.01f; x += StreetDressing.TreeSpacing)
            {
                if (!StreetDressing.KeepsTheDoorClear(x))
                {
                    continue;
                }

                PlaceTree(parent, new Vector3(x, 0f, StreetDressing.TreeRowZ), trunk, index % 2 == 0 ? leaf : leafAlt);
                index++;
            }

            foreach (var tree in StreetDressing.ParkTrees)
            {
                PlaceTree(parent, new Vector3(tree.x, 0f, tree.y), trunk, leaf);
            }

            for (var z = avenueNorth + 8f; z < StreetDressing.PathEndZ - 4f; z += 8f)
            {
                PlaceBush(parent, new Vector3(StreetDressing.PlayerDoorX - 2.6f, 0f, z), leafAlt);
                PlaceBush(parent, new Vector3(StreetDressing.PlayerDoorX + 2.6f, 0f, z), leaf);
            }

            var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coin.name = "coin_yard";
            coin.transform.SetParent(parent, false);
            coin.transform.position = new Vector3(923.6f, 0.16f, 1004f);
            coin.transform.localScale = new Vector3(0.42f, 0.05f, 0.42f);
            RemoveCollider(coin);
            Paint(coin, MaterialOf(new Color(0.93f, 0.78f, 0.28f)));
            var pickup = coin.AddComponent<CoinPickup>();
            pickup.PickupId = "coin_yard";
            MarkTransient(coin);

            var parkCoin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            parkCoin.name = "coin_park";
            parkCoin.transform.SetParent(parent, false);
            parkCoin.transform.position = new Vector3(1004f, 0.16f, 1072f);
            parkCoin.transform.localScale = new Vector3(0.42f, 0.05f, 0.42f);
            RemoveCollider(parkCoin);
            Paint(parkCoin, MaterialOf(new Color(0.93f, 0.78f, 0.28f)));
            var parkPickup = parkCoin.AddComponent<CoinPickup>();
            parkPickup.PickupId = "coin_park";
            MarkTransient(parkCoin);
        }

        static void PlaceBush(Transform parent, Vector3 position, Material leaf)
        {
            var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bush.name = "Bush";
            bush.transform.SetParent(parent, false);
            bush.transform.position = position + new Vector3(0f, 0.28f, 0f);
            bush.transform.localScale = new Vector3(0.9f, 0.55f, 0.9f);
            RemoveCollider(bush);
            Paint(bush, leaf);
            MarkTransient(bush);
        }

        static void PlaceTree(Transform parent, Vector3 position, Material trunk, Material leaf)
        {
            var stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stem.name = "TreeTrunk";
            stem.transform.SetParent(parent, false);
            stem.transform.position = position + new Vector3(0f, 0.85f, 0f);
            stem.transform.localScale = new Vector3(0.42f, 0.85f, 0.42f);
            Paint(stem, trunk);
            MarkTransient(stem);

            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.name = "TreeCanopy";
            canopy.transform.SetParent(parent, false);
            canopy.transform.position = position + new Vector3(0f, 2.35f, 0f);
            canopy.transform.localScale = new Vector3(2.3f, 1.7f, 2.3f);
            RemoveCollider(canopy);
            Paint(canopy, leaf);
            MarkTransient(canopy);
        }

        static void BuildHomeInterior(Transform parent, Material doorMaterial)
        {
            var home = new GameObject("PlayerHome");
            home.transform.SetParent(parent, false);
            MarkTransient(home);

            var floorMaterial = MaterialOf(new Color(0.62f, 0.45f, 0.28f));
            var wallMaterial = MaterialOf(new Color(0.94f, 0.9f, 0.82f));
            var bedMaterial = MaterialOf(new Color(0.45f, 0.55f, 0.72f));
            const float x = PlayerHome.InteriorX;
            const float z = PlayerHome.InteriorZ;
            const float halfX = 3.2f;
            const float halfZ = PlayerHome.HalfDepth;
            const float thickness = 0.3f;
            const float height = 3.1f;

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "PlayerHomeFloor";
            floor.transform.SetParent(home.transform, false);
            floor.transform.position = new Vector3(x, 0.04f, z);
            floor.transform.localScale = new Vector3(halfX * 2f, 0.08f, halfZ * 2f);
            Paint(floor, floorMaterial);
            MarkTransient(floor);

            SolidBox(home.transform, "PlayerHomeWallNorth", new Vector3(x, height * 0.5f, z + halfZ), new Vector3(halfX * 2f + thickness, height, thickness), wallMaterial);
            SolidBox(home.transform, "PlayerHomeWallEast", new Vector3(x + halfX, height * 0.5f, z), new Vector3(thickness, height, halfZ * 2f), wallMaterial);
            SolidBox(home.transform, "PlayerHomeWallWest", new Vector3(x - halfX, height * 0.5f, z), new Vector3(thickness, height, halfZ * 2f), wallMaterial);
            SolidBox(home.transform, "PlayerHomeWallSouth", new Vector3(x, height * 0.5f, z - halfZ), new Vector3(halfX * 2f + thickness, height, thickness), wallMaterial);

            var door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "PlayerHomeExit";
            door.transform.SetParent(home.transform, false);
            door.transform.position = new Vector3(x, 1.05f, z - halfZ + 0.28f);
            door.transform.localScale = new Vector3(1.4f, 2.05f, 0.12f);
            RemoveCollider(door);
            Paint(door, doorMaterial);
            MarkTransient(door);

            var bed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bed.name = "PlayerHomeBed";
            bed.transform.SetParent(home.transform, false);
            bed.transform.position = new Vector3(PlayerHome.BedPoint.x, 0.4f, PlayerHome.BedPoint.z);
            bed.transform.localScale = new Vector3(1.8f, 0.55f, 2f);
            Paint(bed, bedMaterial);
            MarkTransient(bed);

            SolidBox(home.transform, "PlayerHomeTable", new Vector3(PlayerHome.MealPoint.x, 0.35f, PlayerHome.MealPoint.z), new Vector3(1.1f, 0.7f, 1.1f), floorMaterial);
            var meal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            meal.name = "PlayerHomeMeal";
            meal.transform.SetParent(home.transform, false);
            meal.transform.position = new Vector3(PlayerHome.MealPoint.x, 0.78f, PlayerHome.MealPoint.z);
            meal.transform.localScale = new Vector3(0.55f, 0.06f, 0.55f);
            RemoveCollider(meal);
            Paint(meal, bedMaterial);
            MarkTransient(meal);

            var rugMaterial = MaterialOf(new Color(0.62f, 0.28f, 0.32f));
            var glass = MaterialOf(new Color(0.55f, 0.78f, 0.84f));
            var rug = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rug.name = "PlayerHomeRug";
            rug.transform.SetParent(home.transform, false);
            rug.transform.position = new Vector3(x, 0.1f, z - 0.15f);
            rug.transform.localScale = new Vector3(3.1f, 0.03f, 2.3f);
            RemoveCollider(rug);
            Paint(rug, rugMaterial);
            MarkTransient(rug);

            var window = GameObject.CreatePrimitive(PrimitiveType.Cube);
            window.name = "PlayerHomeWindow";
            window.transform.SetParent(home.transform, false);
            window.transform.position = new Vector3(x, 1.65f, z + halfZ - 0.22f);
            window.transform.localScale = new Vector3(1.5f, 0.9f, 0.06f);
            RemoveCollider(window);
            Paint(window, glass);
            MarkTransient(window);
        }

        static void SolidBox(Transform parent, string objectName, Vector3 position, Vector3 scale, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = objectName;
            box.transform.SetParent(parent, false);
            box.transform.position = position;
            box.transform.localScale = scale;
            Paint(box, material);
            MarkTransient(box);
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
                DestroyTransient(collider);
            }
        }

        static void MarkTransient(GameObject target)
        {
            target.hideFlags = HideFlags.DontSave;
        }

        static void DestroyTransient(Object target)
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
