using System.Text;
using LifeSimulation.Simulation;
using LifeSimulation.World;
using UnityEngine;
using UnityEngine.UI;

namespace LifeSimulation.UI
{
    [DefaultExecutionOrder(40)]
    public sealed class NeighborhoodHud : MonoBehaviour
    {
        NeighborhoodSimulation simulation;
        RectTransform safeArea;
        Text timeLabel;
        Text needsLabel;
        Text speedLabel;
        Text coinsLabel;
        Text speechLabel;
        Text neighborLabel;
        GameObject neighborPanel;
        bool neighborsOpen;
        float speechUntil;
        Rect lastSafeArea;

        void Awake()
        {
            simulation = FindFirstObjectByType<NeighborhoodSimulation>();
            safeArea = CreateSafeArea();
            timeLabel = CreateTimeLabel(safeArea);
            CreateSpeedButton(safeArea);
            CreateSaveButton(safeArea);
            CreateNeighborsButton(safeArea);
            neighborPanel = CreateNeighborPanel(safeArea);
            needsLabel = CreateNeedsLabel(safeArea);
            coinsLabel = CreateCoinsLabel(safeArea);
            speechLabel = CreateSpeechLabel(safeArea);
            ApplySafeArea();
            RefreshLabels();
            if (GetComponent<HomeVisitPrompt>() == null)
            {
                gameObject.AddComponent<HomeVisitPrompt>();
            }
        }

        void Update()
        {
            if (simulation == null)
            {
                simulation = FindFirstObjectByType<NeighborhoodSimulation>();
            }

            RefreshLabels();

            if (Screen.safeArea != lastSafeArea)
            {
                ApplySafeArea();
            }
        }

        void RefreshLabels()
        {
            if (simulation == null || simulation.Clock == null)
            {
                return;
            }

            if (timeLabel != null)
            {
                timeLabel.text = simulation.Clock.FormatLabel();
            }

            if (needsLabel != null && simulation.Needs != null)
            {
                needsLabel.text = simulation.Needs.FormatLabel();
            }

            if (speedLabel != null)
            {
                speedLabel.text = "Temps  " + simulation.Clock.SpeedLabel();
            }

            if (coinsLabel != null && simulation.Wallet != null)
            {
                coinsLabel.text = simulation.Wallet.FormatLabel();
            }

            if (speechLabel != null && speechUntil > 0f && Time.unscaledTime > speechUntil)
            {
                speechLabel.text = "";
                speechUntil = 0f;
            }

            if (neighborsOpen)
            {
                RefreshNeighbors();
            }
        }

        public void ShowSpeech(string line)
        {
            if (speechLabel == null)
            {
                return;
            }

            speechLabel.text = line;
            speechUntil = Time.unscaledTime + 4.5f;
        }

        void SaveGame()
        {
            if (simulation == null)
            {
                return;
            }

            simulation.SaveManual();
            ShowSpeech("Partie sauvée.");
        }

        void ToggleNeighbors()
        {
            neighborsOpen = !neighborsOpen;
            if (neighborPanel != null)
            {
                neighborPanel.SetActive(neighborsOpen);
            }

            if (neighborsOpen)
            {
                RefreshNeighbors();
            }
        }

        void RefreshNeighbors()
        {
            if (neighborLabel == null || simulation == null || simulation.Relations == null)
            {
                return;
            }

            var people = FindObjectsByType<NpcPresence>(FindObjectsSortMode.None);
            System.Array.Sort(people, (left, right) => string.Compare(left.DisplayName, right.DisplayName, System.StringComparison.CurrentCulture));
            var builder = new StringBuilder();
            foreach (var npc in people)
            {
                if (npc == null)
                {
                    continue;
                }

                if (builder.Length > 0)
                {
                    builder.Append('\n');
                }

                builder.Append(npc.DisplayName);
                builder.Append("   ");
                builder.Append(Relations.Level(simulation.Relations.Affinity(npc.NpcId)));
            }

            neighborLabel.text = builder.Length == 0 ? "Personne dans le quartier." : builder.ToString();
        }

        void CycleSpeed()
        {
            if (simulation == null || simulation.Clock == null)
            {
                return;
            }

            simulation.Clock.CycleSpeed();
            RefreshLabels();
        }

        RectTransform CreateSafeArea()
        {
            var areaObject = new GameObject("SafeArea", typeof(RectTransform));
            var area = areaObject.GetComponent<RectTransform>();
            area.SetParent(transform, false);
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.offsetMin = Vector2.zero;
            area.offsetMax = Vector2.zero;

            var children = new Transform[transform.childCount];
            for (var i = 0; i < children.Length; i++)
            {
                children[i] = transform.GetChild(i);
            }

            foreach (var child in children)
            {
                if (child != area)
                {
                    child.SetParent(area, true);
                }
            }

            return area;
        }

        static Text CreateTimeLabel(RectTransform parent)
        {
            var labelObject = new GameObject("TimeLabel", typeof(RectTransform));
            var rect = labelObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(28f, -28f);
            rect.sizeDelta = new Vector2(520f, 72f);

            var label = labelObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 36;
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Color.white;
            label.raycastTarget = false;
            label.text = new GameClock().FormatLabel();

            var shadow = labelObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(2f, -2f);

            return label;
        }

        void CreateSpeedButton(RectTransform parent)
        {
            var buttonObject = new GameObject("TimeSpeed", typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(28f, -104f);
            rect.sizeDelta = new Vector2(220f, 64f);

            var image = buttonObject.GetComponent<Image>();
            image.sprite = WhiteSprite();
            image.color = new Color(0.16f, 0.2f, 0.24f, 0.82f);

            var button = buttonObject.GetComponent<Button>();
            button.onClick.AddListener(CycleSpeed);

            var labelObject = new GameObject("Label", typeof(RectTransform));
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            speedLabel = labelObject.AddComponent<Text>();
            speedLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            speedLabel.fontSize = 32;
            speedLabel.alignment = TextAnchor.MiddleCenter;
            speedLabel.color = Color.white;
            speedLabel.raycastTarget = false;
            speedLabel.text = "Temps  x1";
        }

        void CreateSaveButton(RectTransform parent)
        {
            var buttonObject = new GameObject("SaveGame", typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(264f, -104f);
            rect.sizeDelta = new Vector2(180f, 64f);

            var image = buttonObject.GetComponent<Image>();
            image.sprite = WhiteSprite();
            image.color = new Color(0.16f, 0.2f, 0.24f, 0.82f);
            buttonObject.GetComponent<Button>().onClick.AddListener(SaveGame);

            var labelObject = new GameObject("Label", typeof(RectTransform));
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            var label = labelObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 32;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
            label.text = "Sauver";
        }

        void CreateNeighborsButton(RectTransform parent)
        {
            var buttonObject = new GameObject("Neighbors", typeof(RectTransform), typeof(Image), typeof(Button));
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(456f, -104f);
            rect.sizeDelta = new Vector2(200f, 64f);

            var image = buttonObject.GetComponent<Image>();
            image.sprite = WhiteSprite();
            image.color = new Color(0.16f, 0.2f, 0.24f, 0.82f);
            buttonObject.GetComponent<Button>().onClick.AddListener(ToggleNeighbors);

            var labelObject = new GameObject("Label", typeof(RectTransform));
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            var label = labelObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 32;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
            label.text = "Voisins";
        }

        GameObject CreateNeighborPanel(RectTransform parent)
        {
            var panelObject = new GameObject("NeighborPanel", typeof(RectTransform), typeof(Image));
            var rect = panelObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(28f, -310f);
            rect.sizeDelta = new Vector2(560f, 520f);
            var image = panelObject.GetComponent<Image>();
            image.sprite = WhiteSprite();
            image.color = new Color(0.1f, 0.12f, 0.16f, 0.88f);

            var labelObject = new GameObject("Names", typeof(RectTransform));
            var labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.SetParent(rect, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(18f, 16f);
            labelRect.offsetMax = new Vector2(-18f, -16f);

            neighborLabel = labelObject.AddComponent<Text>();
            neighborLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            neighborLabel.fontSize = 28;
            neighborLabel.alignment = TextAnchor.UpperLeft;
            neighborLabel.color = Color.white;
            neighborLabel.raycastTarget = false;
            panelObject.SetActive(false);
            return panelObject;
        }

        static Text CreateCoinsLabel(RectTransform parent)
        {
            var labelObject = new GameObject("CoinsLabel", typeof(RectTransform));
            var rect = labelObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-28f, -28f);
            rect.sizeDelta = new Vector2(420f, 72f);

            var label = labelObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 36;
            label.alignment = TextAnchor.MiddleRight;
            label.color = Color.white;
            label.raycastTarget = false;
            label.text = new Wallet().FormatLabel();
            var shadow = labelObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return label;
        }

        static Text CreateSpeechLabel(RectTransform parent)
        {
            var labelObject = new GameObject("SpeechLabel", typeof(RectTransform));
            var rect = labelObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 250f);
            rect.sizeDelta = new Vector2(760f, 120f);

            var label = labelObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 32;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
            var shadow = labelObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return label;
        }

        static Text CreateNeedsLabel(RectTransform parent)
        {
            var labelObject = new GameObject("NeedsLabel", typeof(RectTransform));
            var rect = labelObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(28f, -180f);
            rect.sizeDelta = new Vector2(520f, 110f);

            var label = labelObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 32;
            label.alignment = TextAnchor.UpperLeft;
            label.color = Color.white;
            label.raycastTarget = false;
            label.text = new Needs().FormatLabel();

            var shadow = labelObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return label;
        }

        static Sprite WhiteSprite()
        {
            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
        }

        void ApplySafeArea()
        {
            lastSafeArea = Screen.safeArea;
            if (safeArea == null || Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            safeArea.anchorMin = new Vector2(lastSafeArea.xMin / Screen.width, lastSafeArea.yMin / Screen.height);
            safeArea.anchorMax = new Vector2(lastSafeArea.xMax / Screen.width, lastSafeArea.yMax / Screen.height);
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
        }
    }
}
