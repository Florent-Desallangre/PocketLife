using LifeSimulation.Input;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LifeSimulation.UI
{
    public sealed class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] GameplayInput input;
        [SerializeField] RectTransform handle;
        [SerializeField] float radius = 90f;

        public void Initialize(GameplayInput gameplayInput, RectTransform knob, float stickRadius)
        {
            input = gameplayInput;
            handle = knob;
            radius = stickRadius;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (input == null)
            {
                return;
            }

            var background = (RectTransform)transform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out var local);
            var clamped = Vector2.ClampMagnitude(local, radius);
            if (handle != null)
            {
                handle.anchoredPosition = clamped;
            }

            input.ReportTouchMove(clamped / radius, true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }

            if (input != null)
            {
                input.ReportTouchMove(Vector2.zero, false);
            }
        }
    }
}
