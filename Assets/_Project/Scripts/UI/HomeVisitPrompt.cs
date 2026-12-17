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
        readonly List<string> closedDoorIds = new List<string>();
        Place house;
        float radius = 2.2f;
        bool inside;
        bool pressed;
        GameObject buttonObject;
        Text label;
        Transform player;
        NeighborhoodSimulation simulation;
        NeighborhoodHud hud;
        NpcPresence[] neighbors = System.Array.Empty<NpcPresence>();
        CoinPickup[] pickups = System.Array.Empty<CoinPickup>();
        Mailbox[] mailboxes = System.Array.Empty<Mailbox>();
        Bench[] benches = System.Array.Empty<Bench>();
        NoticeBoard[] boards = System.Array.Empty<NoticeBoard>();
        NpcPresence greetTarget;
        CoinPickup coinTarget;
        Mailbox mailTarget;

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

            neighbors = FindObjectsByType<NpcPresence>(FindObjectsSortMode.None);
            pickups = FindObjectsByType<CoinPickup>(FindObjectsSortMode.None);
            mailboxes = FindObjectsByType<Mailbox>(FindObjectsSortMode.None);
            benches = FindObjectsByType<Bench>(FindObjectsSortMode.None);
            boards = FindObjectsByType<NoticeBoard>(FindObjectsSortMode.None);
            hud = GetComponent<NeighborhoodHud>();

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
                    closedDoorIds.Add(place.id);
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

            var best = float.PositiveInfinity;
            var caption = "";
            var choice = 0;
            greetTarget = null;
            coinTarget = null;
            mailTarget = null;
            Offer(player.position, new Vector3(house.entryX, 0f, house.entryZ), radius, 4, "Entrer", ref best, ref caption, ref choice);
            for (var index = 0; index < closedDoors.Count; index++)
            {
                var doorId = closedDoorIds[index];
                var shop = doorId == "b_z02_grocery_mvp";
                var cafe = doorId == "b_z02_cafe";
                var doorChoice = cafe ? 12 : shop ? 9 : 5;
                var doorCaption = cafe ? "Boire" : shop ? "Acheter" : "Fermé";
                Offer(player.position, closedDoors[index], radius, doorChoice, doorCaption, ref best, ref caption, ref choice);
            }

            foreach (var npc in neighbors)
            {
                if (npc == null)
                {
                    continue;
                }

                Consider(npc.transform.position, 3f, 6, "Saluer", ref best, ref caption, ref choice, () => greetTarget = npc);
            }

            foreach (var bench in benches)
            {
                if (bench == null)
                {
                    continue;
                }

                Consider(bench.transform.position, 1.8f, 10, "S'asseoir", ref best, ref caption, ref choice, () => { });
            }

            foreach (var board in boards)
            {
                if (board == null)
                {
                    continue;
                }

                Consider(board.transform.position, 2.2f, 11, "Lire", ref best, ref caption, ref choice, () => { });
            }

            foreach (var mailbox in mailboxes)
            {
                if (mailbox == null)
                {
                    continue;
                }

                var box = mailbox;
                Consider(box.transform.position, radius, 8, "Regarder", ref best, ref caption, ref choice, () => mailTarget = box);
            }

            foreach (var pickup in pickups)
            {
                if (pickup == null || !pickup.gameObject.activeInHierarchy)
                {
                    continue;
                }

                var coin = pickup;
                Consider(coin.transform.position, 1.8f, 7, "Ramasser", ref best, ref caption, ref choice, () => coinTarget = coin);
            }

            Show(choice != 0, caption);
            if (choice == 0 || !activate)
            {
                return;
            }

            if (choice == 4)
            {
                inside = true;
                Teleport(PlayerHome.InsideSpawn);
            }
            else if (choice == 6 && simulation != null && greetTarget != null)
            {
                var result = simulation.Greet(greetTarget.NpcId, greetTarget.Profile);
                if (hud != null)
                {
                    var who = string.IsNullOrEmpty(greetTarget.DisplayName) ? greetTarget.Profile : greetTarget.DisplayName;
                    hud.ShowSpeech(who + "\n" + result.Line + "\n" + result.Level);
                }
            }
            else if (choice == 10 && simulation != null && hud != null)
            {
                if (simulation.Needs != null && simulation.Needs.Energy >= Needs.Max - 0.01f)
                {
                    hud.ShowSpeech("Le banc est confortable.");
                }
                else
                {
                    hud.ShowSpeech(simulation.Rest() ? "Tu reprends ton souffle.\n+12 énergie" : "Tu viens de t'asseoir.");
                }
            }
            else if (choice == 11 && hud != null)
            {
                hud.ShowSpeech(NoticeBoard.Notice);
            }
            else if (choice == 12 && simulation != null && hud != null)
            {
                hud.ShowSpeech(simulation.BuyDrink() ? "Tu bois un café.\n-20 pièces" : DrinkRefusal(simulation));
            }
            else if (choice == 9 && simulation != null && hud != null)
            {
                hud.ShowSpeech(simulation.BuySnack() ? "Tu manges un encas.\n-15 pièces" : "Pas assez de pièces.");
            }
            else if (choice == 8 && hud != null)
            {
                var letter = mailTarget != null && mailTarget.Household && simulation != null && simulation.CollectMail();
                hud.ShowSpeech(letter ? "Une lettre de la mairie.\n+25 pièces" : "La boîte est vide.");
            }
            else if (choice == 7 && simulation != null && coinTarget != null && simulation.Collect(coinTarget.PickupId, CoinPickup.Value))
            {
                coinTarget.gameObject.SetActive(false);
                if (hud != null)
                {
                    hud.ShowSpeech("+20 pièces");
                }
            }
        }

        void Consider(Vector3 point, float reach, int id, string name, ref float best, ref string caption, ref int choice, System.Action select)
        {
            if (!DoorRange.Contains(player.position, point.x, point.z, reach))
            {
                return;
            }

            var dx = player.position.x - point.x;
            var dz = player.position.z - point.z;
            var distance = dx * dx + dz * dz;
            if (distance < best)
            {
                best = distance;
                caption = name;
                choice = id;
                select();
            }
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

        static string DrinkRefusal(NeighborhoodSimulation simulation)
        {
            if (simulation.Needs != null && simulation.Needs.Energy >= Needs.Max - 0.01f)
            {
                return "Tu n'as plus soif.";
            }

            return "Pas assez de pièces.";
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
