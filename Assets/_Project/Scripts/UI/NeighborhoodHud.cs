using LifeSimulation.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace LifeSimulation.UI
{
    [DefaultExecutionOrder(-50)]
    public sealed class NeighborhoodHud : MonoBehaviour
    {
        public GameClock Clock { get; private set; }

        RectTransform safeArea;
        Text timeLabel;
        Rect lastSafeArea;

        void Awake()
        {
            Clock = new GameClock();
            safeArea = CreateSafeArea();
            timeLabel = CreateTimeLabel(safeArea);
            ApplySafeArea();
            if (GetComponent<HomeVisitPrompt>() == null)
            {
                gameObject.AddComponent<HomeVisitPrompt>();
            }
        }

        void Update()
        {
            if (Clock == null)
            {
                return;
            }

            Clock.Advance(Time.deltaTime);
            if (timeLabel != null)
            {
                timeLabel.text = Clock.FormatLabel();
            }

            if (Screen.safeArea != lastSafeArea)
            {
                ApplySafeArea();
            }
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
