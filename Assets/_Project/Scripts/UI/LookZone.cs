using LifeSimulation.Input;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LifeSimulation.UI
{
    public sealed class LookZone : MonoBehaviour, IDragHandler
    {
        [SerializeField] GameplayInput input;

        public void Initialize(GameplayInput gameplayInput)
        {
            input = gameplayInput;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (input == null)
            {
                return;
            }

            input.ReportTouchLook(eventData.delta);
        }
    }
}
