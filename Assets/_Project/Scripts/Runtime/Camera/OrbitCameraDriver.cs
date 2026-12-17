using LifeSimulation.Input;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEngine;

namespace LifeSimulation.Cameras
{
    [DefaultExecutionOrder(100)]
    public sealed class OrbitCameraDriver : MonoBehaviour
    {
        [SerializeField] CameraSettings settings;
        [SerializeField] GameplayInput input;
        [SerializeField] CinemachineOrbitalFollow orbital;

        bool alignBehindPlayer;

        void Awake()
        {
            if (orbital == null)
            {
                orbital = GetComponent<CinemachineOrbitalFollow>();
            }

            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<CameraSettings>();
                Debug.LogError("CameraSettings manquant sur la caméra. Les valeurs par défaut sont utilisées.", this);
            }

            ApplyRestPose();
        }

        public void Initialize(CameraSettings cameraSettings, GameplayInput gameplayInput, CinemachineOrbitalFollow orbitalFollow)
        {
            settings = cameraSettings;
            input = gameplayInput;
            orbital = orbitalFollow;
            ApplyRestPose();
        }

        public void ApplyRestPose()
        {
            if (settings == null || orbital == null)
            {
                return;
            }

            orbital.Radius = settings.Distance;
            orbital.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.Sphere;

            var tracker = orbital.TrackerSettings;
            tracker.BindingMode = BindingMode.WorldSpace;
            tracker.PositionDamping = Vector3.one * settings.PositionDamping;
            tracker.RotationDamping = Vector3.one * settings.PositionDamping;
            tracker.QuaternionDamping = settings.PositionDamping;
            orbital.TrackerSettings = tracker;

            var horizontal = orbital.HorizontalAxis;
            horizontal.Value = 0f;
            horizontal.Center = 0f;
            horizontal.Range = new Vector2(-180f, 180f);
            horizontal.Wrap = true;
            horizontal.Recentering.Enabled = false;
            orbital.HorizontalAxis = horizontal;

            var vertical = orbital.VerticalAxis;
            vertical.Value = settings.InitialPitch;
            vertical.Center = settings.InitialPitch;
            vertical.Range = new Vector2(settings.MinPitch, settings.MaxPitch);
            vertical.Wrap = false;
            vertical.Recentering.Enabled = false;
            orbital.VerticalAxis = vertical;

            var radial = orbital.RadialAxis;
            radial.Value = 1f;
            radial.Center = 1f;
            radial.Range = new Vector2(settings.MinDistance / settings.Distance, settings.MaxDistance / settings.Distance);
            radial.Wrap = false;
            radial.Recentering.Enabled = false;
            orbital.RadialAxis = radial;

            var vcam = GetComponent<CinemachineCamera>();
            if (vcam != null)
            {
                var lens = vcam.Lens;
                lens.FieldOfView = settings.FieldOfView;
                vcam.Lens = lens;
            }

            var composer = GetComponent<CinemachineRotationComposer>();
            if (composer != null)
            {
                var composition = composer.Composition;
                composition.ScreenPosition = new Vector2(0f, -0.02f);
                composer.Composition = composition;
                composer.Damping = new Vector2(0.12f, 0.12f);
            }

            var deoccluder = GetComponent<CinemachineDeoccluder>();
            if (deoccluder != null)
            {
                deoccluder.MinimumDistanceFromTarget = settings.MinDistance;
            }
        }

        void Update()
        {
            if (settings == null || input == null || orbital == null)
            {
                return;
            }

            var horizontal = orbital.HorizontalAxis;
            var vertical = orbital.VerticalAxis;
            var look = input.LookPixels;
            if (look.sqrMagnitude > 0.0001f)
            {
                alignBehindPlayer = false;
                horizontal.Value += look.x * settings.SensitivityDegreesPerPixel;
                vertical.Value = OrbitCameraMath.ApplyLookPitch(
                    vertical.Value,
                    look.y,
                    settings.SensitivityDegreesPerPixel,
                    settings.MinPitch,
                    settings.MaxPitch);
            }
            else if (orbital.FollowTarget != null && (input.Move.sqrMagnitude > 0.0001f || alignBehindPlayer))
            {
                var desiredYaw = orbital.FollowTarget.eulerAngles.y;
                horizontal.Value = OrbitCameraMath.FollowYaw(
                    horizontal.Value,
                    desiredYaw,
                    settings.FollowYawSmoothTime,
                    Time.deltaTime);
                var remaining = Mathf.Abs(Mathf.DeltaAngle(horizontal.Value, desiredYaw));
                alignBehindPlayer = input.Move.sqrMagnitude > 0.0001f || remaining > 0.75f;
            }

            orbital.HorizontalAxis = horizontal;
            orbital.VerticalAxis = vertical;
        }
    }
}
