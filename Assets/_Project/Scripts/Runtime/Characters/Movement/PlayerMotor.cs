using LifeSimulation.Input;
using UnityEngine;

namespace LifeSimulation.Characters
{
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] LocomotionSettings settings;
        [SerializeField] GameplayInput input;

        CharacterController controller;
        float currentSpeed;
        float speedVelocity;
        float verticalVelocity;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<LocomotionSettings>();
                Debug.LogError("LocomotionSettings manquant sur le joueur. Les vitesses par défaut sont utilisées.", this);
            }
        }

        public void Initialize(LocomotionSettings locomotionSettings, GameplayInput gameplayInput)
        {
            settings = locomotionSettings;
            input = gameplayInput;
            controller = GetComponent<CharacterController>();
        }

        void Update()
        {
            if (settings == null || input == null || controller == null)
            {
                return;
            }

            input.Compose();
            var move = input.Move;
            var targetSpeed = LocomotionMath.TargetSpeed(move, input.Sprint, settings.WalkSpeed, settings.RunSpeed);
            currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedVelocity, settings.SpeedSmoothTime);

            var cameraYaw = Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity;
            var direction = LocomotionMath.CameraRelativeDirection(move, cameraYaw);
            if (direction.sqrMagnitude > 0.0001f)
            {
                var targetRotation = Quaternion.LookRotation(direction, Vector3.up);
                var remaining = Quaternion.Angle(transform.rotation, targetRotation);
                var step = LocomotionMath.RotationStepDegrees(remaining, settings.RotationSmoothTime, Time.deltaTime);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, step);
            }

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += settings.Gravity * Time.deltaTime;
            var motion = direction * currentSpeed;
            motion.y = verticalVelocity;
            controller.Move(motion * Time.deltaTime);
        }
    }
}
