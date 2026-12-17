using LifeSimulation.Input;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LifeSimulation.UI
{
    public sealed class SprintButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] GameplayInput input;

        public void Initialize(GameplayInput gameplayInput)
        {
            input = gameplayInput;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (input != null)
            {
                input.ReportTouchSprint(true);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (input != null)
            {
                input.ReportTouchSprint(false);
            }
        }
    }
}
