using UnityEngine;

namespace LifeSimulation.Input
{
    public sealed class GameplayInput : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public Vector2 LookPixels { get; private set; }
        public bool Sprint { get; private set; }

        Vector2 deviceMove;
        Vector2 deviceLook;
        Vector2 touchMove;
        Vector2 touchLook;
        bool deviceSprint;
        bool touchMoveActive;
        bool touchSprintHeld;

        public void ReportDevice(Vector2 move, Vector2 lookPixels, bool sprint)
        {
            deviceMove = move;
            deviceLook += lookPixels;
            deviceSprint = sprint;
        }

        public void ReportTouchMove(Vector2 move, bool active)
        {
            touchMove = move;
            touchMoveActive = active;
        }

        public void ReportTouchLook(Vector2 deltaPixels)
        {
            touchLook += deltaPixels;
        }

        public void ReportTouchSprint(bool held)
        {
            touchSprintHeld = held;
        }

        public void Compose()
        {
            Move = touchMoveActive ? Vector2.ClampMagnitude(touchMove, 1f) : Vector2.ClampMagnitude(deviceMove, 1f);
            LookPixels = deviceLook + touchLook;
            Sprint = deviceSprint || touchSprintHeld;
            deviceLook = Vector2.zero;
            touchLook = Vector2.zero;
        }
    }
}
