using UnityEngine;
using UnityEngine.InputSystem;

namespace LifeSimulation.Input
{
    [DefaultExecutionOrder(-100)]
    public sealed class DeviceInputReader : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] GameplayInput input;

        InputAction moveAction;
        InputAction lookAction;
        InputAction sprintAction;

        void OnEnable()
        {
            if (actions == null || input == null)
            {
                return;
            }

            var map = actions.FindActionMap("Player", true);
            moveAction = map.FindAction("Move", true);
            lookAction = map.FindAction("Look", true);
            sprintAction = map.FindAction("Sprint", true);
            map.Enable();
        }

        void OnDisable()
        {
            if (actions == null)
            {
                return;
            }

            var map = actions.FindActionMap("Player", false);
            if (map != null)
            {
                map.Disable();
            }
        }

        void Update()
        {
            if (input == null || moveAction == null)
            {
                return;
            }

            input.ReportDevice(moveAction.ReadValue<Vector2>(), lookAction.ReadValue<Vector2>(), sprintAction.IsPressed());
        }
    }
}
