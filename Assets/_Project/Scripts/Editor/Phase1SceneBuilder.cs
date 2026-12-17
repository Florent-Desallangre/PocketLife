using LifeSimulation.Bootstrap;
using LifeSimulation.Cameras;
using LifeSimulation.Characters;
using LifeSimulation.Input;
using LifeSimulation.UI;
using LifeSimulation.World;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace LifeSimulation.EditorTools
{
    public static class Phase1SceneBuilder
    {
        const string SettingsDirectory = "Assets/_Project/Settings";
        const string BootstrapPath = "Assets/_Project/Scenes/Bootstrap/Bootstrap.unity";
        const string NeighborhoodPath = "Assets/_Project/Scenes/Neighborhood/Neighborhood.unity";

        [MenuItem("Life Simulation/Build Phase 1 Scenes")]
        public static void Build()
        {
            EnsureFolder("Assets/_Project");
            EnsureFolder("Assets/_Project/Settings");
            EnsureFolder("Assets/_Project/Scenes");
            EnsureFolder("Assets/_Project/Scenes/Bootstrap");
            EnsureFolder("Assets/_Project/Scenes/Neighborhood");

            var locomotion = LoadOrCreate<LocomotionSettings>(SettingsDirectory + "/LocomotionSettings.asset");
            var cameraSettings = LoadOrCreate<CameraSettings>(SettingsDirectory + "/CameraSettings.asset");
            AssetDatabase.SaveAssets();
            var actions = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            if (actions == null)
            {
                throw new System.InvalidOperationException("InputSystem_Actions.inputactions est introuvable.");
            }

            BuildBootstrap();
            BuildNeighborhood(locomotion, cameraSettings, actions);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootstrapPath, true),
                new EditorBuildSettingsScene(NeighborhoodPath, true),
            };
            AssetDatabase.SaveAssets();
            Debug.Log("Phase 1 scenes built.");
        }

        static void BuildBootstrap()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var bootstrap = new GameObject("Bootstrap");
            bootstrap.AddComponent<GameBootstrap>();
            EditorSceneManager.SaveScene(scene, BootstrapPath);
        }

        static void BuildNeighborhood(LocomotionSettings locomotion, CameraSettings cameraSettings, UnityEngine.InputSystem.InputActionAsset actions)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var lightObject = new GameObject("Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.74f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.78f, 0.72f, 0.6f);
            RenderSettings.ambientGroundColor = new Color(0.35f, 0.32f, 0.28f);

            EnsureFolder("Assets/_Project/Art");
            EnsureFolder("Assets/_Project/Art/Materials");
            var groundMaterial = CreateLitMaterial("Assets/_Project/Art/Materials/MAT_Ground.mat", new Color(0.45f, 0.62f, 0.38f));
            var blockMaterial = CreateLitMaterial("Assets/_Project/Art/Materials/MAT_Block.mat", new Color(0.72f, 0.55f, 0.38f));
            var playerMaterial = CreateLitMaterial("Assets/_Project/Art/Materials/MAT_Player.mat", new Color(0.93f, 0.62f, 0.45f));

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(4f, 1f, 4f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;

            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Block";
            block.transform.position = new Vector3(4f, 0.5f, 6f);
            block.transform.localScale = new Vector3(2f, 1f, 2f);
            block.GetComponent<Renderer>().sharedMaterial = blockMaterial;

            var player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 0.2f, 0f);
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            Object.DestroyImmediate(body.GetComponent<CapsuleCollider>());
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            body.transform.localScale = new Vector3(1.15f, 0.58f, 1f);
            body.GetComponent<Renderer>().sharedMaterial = playerMaterial;
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.5f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            var gameplayInput = player.AddComponent<GameplayInput>();
            var reader = player.AddComponent<DeviceInputReader>();
            var motor = player.AddComponent<PlayerMotor>();
            motor.Initialize(locomotion, gameplayInput);
            player.AddComponent<WorldBlockout>();
            player.AddComponent<ChibiAvatar>();
            var lookTarget = new GameObject("LookTarget");
            lookTarget.transform.SetParent(player.transform, false);
            lookTarget.transform.localPosition = new Vector3(0f, 1.45f, 0f);

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = cameraSettings.FieldOfView;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<CinemachineBrain>();
            cameraObject.transform.position = new Vector3(0f, 4f, -7.5f);

            var virtualCameraObject = new GameObject("PlayerCamera");
            var virtualCamera = virtualCameraObject.AddComponent<CinemachineCamera>();
            virtualCamera.Target = new CameraTarget
            {
                TrackingTarget = lookTarget.transform,
                LookAtTarget = lookTarget.transform,
                CustomLookAtTarget = false,
            };
            var lens = virtualCamera.Lens;
            lens.FieldOfView = cameraSettings.FieldOfView;
            virtualCamera.Lens = lens;
            var orbital = virtualCameraObject.AddComponent<CinemachineOrbitalFollow>();
            virtualCameraObject.AddComponent<CinemachineRotationComposer>();
            var deoccluder = virtualCameraObject.AddComponent<CinemachineDeoccluder>();
            deoccluder.CollideAgainst = Physics.DefaultRaycastLayers;
            deoccluder.IgnoreTag = "Player";
            deoccluder.MinimumDistanceFromTarget = 0.4f;
            deoccluder.AvoidObstacles = new CinemachineDeoccluder.ObstacleAvoidance
            {
                Enabled = true,
                DistanceLimit = 0f,
                MinimumOcclusionTime = 0f,
                CameraRadius = 0.2f,
                Strategy = CinemachineDeoccluder.ObstacleAvoidance.ResolutionStrategy.PullCameraForward,
                MaximumEffort = 4,
                SmoothingTime = 0f,
                Damping = 0.15f,
                DampingWhenOccluded = 0.15f,
            };
            var driver = virtualCameraObject.AddComponent<OrbitCameraDriver>();
            driver.Initialize(cameraSettings, gameplayInput, orbital);

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
            BuildTouchControls(gameplayInput);

            var readerObject = new SerializedObject(reader);
            readerObject.FindProperty("actions").objectReferenceValue = actions;
            readerObject.FindProperty("input").objectReferenceValue = gameplayInput;
            readerObject.ApplyModifiedPropertiesWithoutUndo();

            var motorObject = new SerializedObject(motor);
            motorObject.FindProperty("settings").objectReferenceValue = locomotion;
            motorObject.FindProperty("input").objectReferenceValue = gameplayInput;
            motorObject.ApplyModifiedPropertiesWithoutUndo();

            var driverObject = new SerializedObject(driver);
            driverObject.FindProperty("settings").objectReferenceValue = cameraSettings;
            driverObject.FindProperty("input").objectReferenceValue = gameplayInput;
            driverObject.FindProperty("orbital").objectReferenceValue = orbital;
            driverObject.ApplyModifiedPropertiesWithoutUndo();

            if (motorObject.FindProperty("settings").objectReferenceValue == null || driverObject.FindProperty("settings").objectReferenceValue == null)
            {
                throw new System.InvalidOperationException("Les réglages de déplacement ou de caméra n'ont pas été enregistrés dans la scène.");
            }

            EditorUtility.SetDirty(motor);
            EditorUtility.SetDirty(driver);
            EditorSceneManager.SaveScene(scene, NeighborhoodPath);
        }

        static void BuildTouchControls(GameplayInput input)
        {
            var canvasObject = new GameObject("TouchControls");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            canvasObject.AddComponent<NeighborhoodHud>();

            var look = CreateImage("LookZone", canvasObject.transform, new Color(1f, 1f, 1f, 0f));
            var lookRect = look.rectTransform;
            lookRect.anchorMin = new Vector2(0.42f, 0f);
            lookRect.anchorMax = new Vector2(1f, 1f);
            lookRect.offsetMin = Vector2.zero;
            lookRect.offsetMax = Vector2.zero;
            look.gameObject.AddComponent<LookZone>().Initialize(input);

            var stick = CreateImage("Joystick", canvasObject.transform, new Color(1f, 1f, 1f, 0.28f));
            var stickRect = stick.rectTransform;
            stickRect.anchorMin = new Vector2(0f, 0f);
            stickRect.anchorMax = new Vector2(0f, 0f);
            stickRect.pivot = new Vector2(0.5f, 0.5f);
            stickRect.sizeDelta = new Vector2(220f, 220f);
            stickRect.anchoredPosition = new Vector2(180f, 180f);
            var knob = CreateImage("Handle", stick.transform, new Color(1f, 1f, 1f, 0.7f));
            knob.rectTransform.sizeDelta = new Vector2(90f, 90f);
            stick.gameObject.AddComponent<VirtualJoystick>().Initialize(input, knob.rectTransform, 70f);

            var sprint = CreateImage("Sprint", canvasObject.transform, new Color(0.95f, 0.72f, 0.35f, 0.9f));
            var sprintRect = sprint.rectTransform;
            sprintRect.anchorMin = new Vector2(1f, 0f);
            sprintRect.anchorMax = new Vector2(1f, 0f);
            sprintRect.pivot = new Vector2(0.5f, 0.5f);
            sprintRect.sizeDelta = new Vector2(140f, 140f);
            sprintRect.anchoredPosition = new Vector2(-160f, 180f);
            sprint.gameObject.AddComponent<SprintButton>().Initialize(input);
            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(sprint.transform, false);
            var label = labelObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.text = "Courir";
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.15f, 0.1f, 0.05f);
            label.resizeTextForBestFit = true;
            var labelRect = label.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
        }

        static Image CreateImage(string name, Transform parent, Color color)
        {
            var imageObject = new GameObject(name);
            imageObject.transform.SetParent(parent, false);
            var image = imageObject.AddComponent<Image>();
            image.color = color;
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            return image;
        }

        static Material CreateLitMaterial(string path, Color color)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                return existing;
            }

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = color;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var slash = path.LastIndexOf('/');
            var parent = path.Substring(0, slash);
            var folder = path.Substring(slash + 1);
            if (!AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
