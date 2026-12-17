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

        void Awake()
        {
            if (orbital == null)
            {
                orbital = GetComponent<CinemachineOrbitalFollow>();
            }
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
        }

        void Update()
        {
            if (settings == null || input == null || orbital == null)
            {
                return;
            }

            var look = input.LookPixels;
            if (look.sqrMagnitude < 0.0001f)
            {
                return;
            }

            var horizontal = orbital.HorizontalAxis;
            horizontal.Value += look.x * settings.SensitivityDegreesPerPixel;
            orbital.HorizontalAxis = horizontal;

            var vertical = orbital.VerticalAxis;
            vertical.Value = OrbitCameraMath.ApplyLookPitch(
                vertical.Value,
                look.y,
                settings.SensitivityDegreesPerPixel,
                settings.MinPitch,
                settings.MaxPitch);
            orbital.VerticalAxis = vertical;
        }
    }
}
