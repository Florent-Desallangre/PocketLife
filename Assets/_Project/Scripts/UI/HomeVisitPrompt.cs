using System.Collections.Generic;
using LifeSimulation.Simulation;
using LifeSimulation.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LifeSimulation.UI
{
    public sealed class HomeVisitPrompt : MonoBehaviour
    {
        const string HouseId = "b_z01_player_house";

        readonly List<Vector3> closedDoors = new List<Vector3>();
        Place house;
        float radius = 2.2f;
        bool inside;
        bool pressed;
        GameObject buttonObject;
        Text label;
        Transform player;
        NeighborhoodSimulation simulation;

        void Awake()
        {
            var parent = transform.Find("SafeArea") as RectTransform;
            if (parent == null)
            {
                parent = transform as RectTransform;
            }

            buttonObject = CreateButton(parent);
        }

        void Start()
        {
            var asset = Resources.Load<TextAsset>("World/world_definition");
            if (asset == null)
            {
                return;
            }

            var world = WorldDefinition.Parse(asset.text);
            house = world.FindPlace(HouseId);
            if (world.interactionRadii != null)
            {
                radius = world.interactionRadii.door;
            }

            if (world.zones == null)
            {
                return;
            }

            foreach (var zone in world.zones)
            {
                if (zone.buildings == null)
                {
                    continue;
                }

                foreach (var place in zone.buildings)
                {
                    if (place.id == HouseId || !HasEnter(place))
                    {
                        continue;
                    }

                    closedDoors.Add(new Vector3(place.entryX, 0f, place.entryZ));
                }
            }
        }

        void Update()
        {
            if (player == null)
            {
                var blockout = FindFirstObjectByType<WorldBlockout>();
                player = blockout != null ? blockout.transform : null;
            }

            if (player == null || house == null || buttonObject == null)
            {
                return;
            }

            var keyboard = Keyboard.current;
            var activate = pressed || (keyboard != null && keyboard.eKey.wasPressedThisFrame);
            pressed = false;

            if (simulation == null)
            {
                simulation = FindFirstObjectByType<NeighborhoodSimulation>();
            }

            if (inside)
            {
                var best = float.PositiveInfinity;
                var caption = "";
                var choice = 0;
                Offer(player.position, PlayerHome.ExitPoint, radius, 1, "Sortir", ref best, ref caption, ref choice);
                Offer(player.position, PlayerHome.BedPoint, PlayerHome.FurnitureRadius, 2, "Dormir", ref best, ref caption, ref choice);
                Offer(player.position, PlayerHome.MealPoint, PlayerHome.FurnitureRadius, 3, "Manger", ref best, ref caption, ref choice);
                Show(choice != 0, caption);
                if (choice != 0 && activate)
                {
                    if (choice == 1)
                    {
                        inside = false;
                        Teleport(new Vector3(house.spawnX, 0.2f, house.spawnZ));
                    }
                    else if (choice == 2 && simulation != null)
                    {
                        simulation.Sleep();
                    }
                    else if (choice == 3 && simulation != null)
                    {
                        simulation.Eat();
                    }
                }

                return;
            }

            if (DoorRange.Contains(player.position, house.entryX, house.entryZ, radius))
            {
                Show(true, "Entrer");
                if (activate)
                {
                    inside = true;
                    Teleport(PlayerHome.InsideSpawn);
                }

                return;
            }

            var closed = false;
            foreach (var door in closedDoors)
            {
                if (DoorRange.Contains(player.position, door.x, door.z, radius))
                {
                    closed = true;
                    break;
                }
            }

            Show(closed, "Fermé");
        }

        static void Offer(Vector3 playerPosition, Vector3 point, float reach, int id, string name, ref float best, ref string caption, ref int choice)
        {
            if (!DoorRange.Contains(playerPosition, point.x, point.z, reach))
            {
                return;
            }

            var dx = playerPosition.x - point.x;
            var dz = playerPosition.z - point.z;
            var distance = dx * dx + dz * dz;
            if (distance < best)
            {
                best = distance;
                caption = name;
                choice = id;
            }
        }

        void Show(bool visible, string caption)
        {
            buttonObject.SetActive(visible);
            if (visible && label != null)
            {
                label.text = caption;
            }
        }

        void Teleport(Vector3 position)
        {
            var controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }

            player.position = position;
            player.rotation = Quaternion.identity;
            if (controller != null)
            {
                controller.enabled = true;
            }
        }

        void Press()
        {
            pressed = true;
        }

        static bool HasEnter(Place place)
        {
            if (place.interactions == null)
            {
                return false;
            }

            foreach (var interaction in place.interactions)
            {
                if (interaction == "enter")
                {
                    return true;
                }
            }

            return false;
        }

        GameObject CreateButton(RectTransform parent)
        {
            var buttonObject = new GameObject("DoorPrompt", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.hideFlags = HideFlags.DontSave;
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 150f);
            rect.sizeDelta = new Vector2(280f, 88f);

            var texture = new Texture2D(1, 1);
            texture.hideFlags = HideFlags.DontSave;
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();

            var image = buttonObject.GetComponent<Image>();
            image.sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
            image.color = new Color(0.93f, 0.62f, 0.45f, 0.94f);

            var button = buttonObject.GetComponent<Button>();
            button.onClick.AddListener(Press);

            var labelObject = new GameObject("Label", typeof(RectTransform));
            labelObject.hideFlags = HideFlags.DontSave;
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            label = labelObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 36;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
            label.text = "Entrer";

            buttonObject.SetActive(false);
            return buttonObject;
        }
    }
}
