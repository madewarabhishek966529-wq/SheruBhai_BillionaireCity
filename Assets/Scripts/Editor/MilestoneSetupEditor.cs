using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SheruBhai.Core;
using SheruBhai.Economy;
using SheruBhai.Input;
using SheruBhai.Interaction;
using SheruBhai.Performance;
using SheruBhai.Player;
using SheruBhai.UI;

namespace SheruBhai.Editor
{
    /// <summary>
    /// Automates Milestone 0 & Milestone 1 setup: URP mobile presets, quality levels, PlayerSettings, InputActions, and Bootstrap/PrototypeCity scenes.
    /// </summary>
    public static class MilestoneSetupEditor
    {
        private const string SettingsRoot = "Assets/Settings";
        private const string UrpRoot = "Assets/Settings/URP";
        private const string MaterialsRoot = "Assets/Art/Materials";
        private const string PrefabsRoot = "Assets/Prefabs";
        private const string ScenesRoot = "Assets/Scenes";
        private const string InputAssetPath = "Assets/Settings/SheruInputActions.inputactions";
        private const string BootstrapScenePath = "Assets/Scenes/Bootstrap.unity";
        private const string PrototypeCityScenePath = "Assets/Scenes/PrototypeCity.unity";

        [MenuItem("Sheru Bhai/Setup Milestone 0 & 1 Project")]
        public static void SetupProjectAndScenes()
        {
            EnsureDirectories();
            ConfigureInputSystemAndPlayerSettings();
            InputActionAsset inputAsset = CreateOrUpdateInputActionsAsset();
            SetupUrpAndQualityLevels();

            CreateBootstrapScene(inputAsset);
            CreatePrototypeCityScene(inputAsset);
            ConfigureBuildScenes();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Sheru Bhai Milestone 0 & 1 setup completed cleanly.");
        }

        public static void BuildAndroidDevelopmentApk()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("Android Build Support is not installed in this Unity editor.");
                EditorApplication.Exit(2);
                return;
            }

            SetupProjectAndScenes();

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            EditorUserBuildSettings.development = true;
            Directory.CreateDirectory("Build");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { BootstrapScenePath, PrototypeCityScenePath },
                locationPathName = "Build/SheruBhai_Prototype_Dev.apk",
                target = BuildTarget.Android,
                options = BuildOptions.Development
            };

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"Android build result: {report.summary.result} ({report.summary.totalErrors} errors)");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                EditorApplication.Exit(1);
        }

        private static void EnsureDirectories()
        {
            Directory.CreateDirectory(SettingsRoot);
            Directory.CreateDirectory(UrpRoot);
            Directory.CreateDirectory(MaterialsRoot);
            Directory.CreateDirectory($"{PrefabsRoot}/Characters");
            Directory.CreateDirectory($"{PrefabsRoot}/UI");
            Directory.CreateDirectory($"{PrefabsRoot}/Environment");
            Directory.CreateDirectory(ScenesRoot);
            Directory.CreateDirectory("Assets/Tests/EditMode");
            Directory.CreateDirectory("Assets/Tests/PlayMode");
        }

        private static void ConfigureInputSystemAndPlayerSettings()
        {
            PlayerSettings.companyName = "SheruBhaiStudios";
            PlayerSettings.productName = "Sheru Bhai: Billionaire City";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.sherubhai.billionairecity");
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);

            // Landscape only
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.renderOutsideSafeArea = true;

            // Active input handler: 1 = New Input System Package
            Object[] psAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (psAssets != null && psAssets.Length > 0)
            {
                var psSo = new SerializedObject(psAssets[0]);
                SerializedProperty activeInputProp = psSo.FindProperty("activeInputHandler");
                if (activeInputProp != null)
                {
                    activeInputProp.intValue = 1;
                    psSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            if (BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android) &&
                EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            }
        }

        private static InputActionAsset CreateOrUpdateInputActionsAsset()
        {
            InputActionAsset generated = SheruInputActionsFactory.CreateDefaultAsset();
            string json = generated.ToJson();
            Object.DestroyImmediate(generated);

            File.WriteAllText(InputAssetPath, json);
            AssetDatabase.ImportAsset(InputAssetPath, ImportAssetOptions.ForceUpdate);
            return AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputAssetPath);
        }

        private static void SetupUrpAndQualityLevels()
        {
            string rendererPath = $"{UrpRoot}/MobileUniversalRenderer.asset";
            UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (rendererData == null)
            {
                const string defaultRendererPath = "Assets/UniversalRenderer.asset";
                if (AssetDatabase.LoadAssetAtPath<UniversalRendererData>(defaultRendererPath) == null)
                {
                    var tempUrp = UniversalRenderPipelineAsset.Create();
                    tempUrp.LoadBuiltinRendererData(RendererType.UniversalRenderer);
                    Object.DestroyImmediate(tempUrp);
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                }

                string moveError = AssetDatabase.MoveAsset(defaultRendererPath, rendererPath);
                if (!string.IsNullOrEmpty(moveError))
                    Debug.LogWarning($"Could not move {defaultRendererPath} to {rendererPath}: {moveError}");

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath)
                               ?? AssetDatabase.LoadAssetAtPath<UniversalRendererData>(defaultRendererPath);
            }

            UniversalRenderPipelineAsset lowAsset = CreateOrUpdateUrpAsset(
                $"{UrpRoot}/Mobile_Low_URPAsset.asset", rendererData,
                renderScale: 0.75f, msaa: MsaaQuality.Disabled, shadowDist: 20f,
                shadowRes: 512, cascades: 1, softShadows: false, additionalLights: 0);

            UniversalRenderPipelineAsset medAsset = CreateOrUpdateUrpAsset(
                $"{UrpRoot}/Mobile_Medium_URPAsset.asset", rendererData,
                renderScale: 0.90f, msaa: MsaaQuality._2x, shadowDist: 35f,
                shadowRes: 1024, cascades: 1, softShadows: false, additionalLights: 1);

            UniversalRenderPipelineAsset highAsset = CreateOrUpdateUrpAsset(
                $"{UrpRoot}/Mobile_High_URPAsset.asset", rendererData,
                renderScale: 1.00f, msaa: MsaaQuality._2x, shadowDist: 50f,
                shadowRes: 2048, cascades: 2, softShadows: true, additionalLights: 2);

            GraphicsSettings.defaultRenderPipeline = medAsset;

            ConfigureQualitySettings(lowAsset, medAsset, highAsset);
        }

        private static UniversalRenderPipelineAsset CreateOrUpdateUrpAsset(
            string path,
            UniversalRendererData rendererData,
            float renderScale,
            MsaaQuality msaa,
            float shadowDist,
            int shadowRes,
            int cascades,
            bool softShadows,
            int additionalLights)
        {
            UniversalRenderPipelineAsset asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (asset == null)
            {
                asset = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(asset, path);
            }

            var rendererSo = new SerializedObject(asset);
            SerializedProperty listProp = rendererSo.FindProperty("m_RendererDataList");
            if (listProp != null && listProp.isArray)
            {
                if (listProp.arraySize == 0)
                    listProp.InsertArrayElementAtIndex(0);
                listProp.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
            }
            SetIntProp(rendererSo, "m_DefaultRendererIndex", 0);
            rendererSo.ApplyModifiedPropertiesWithoutUndo();

            asset.renderScale = renderScale;
            asset.msaaSampleCount = (int)msaa;
            asset.supportsHDR = false;
            asset.shadowDistance = shadowDist;
            asset.shadowCascadeCount = cascades;
            asset.useSRPBatcher = true;
            asset.supportsDynamicBatching = false;
            asset.supportsCameraDepthTexture = false;
            asset.supportsCameraOpaqueTexture = false;
            asset.maxAdditionalLightsCount = additionalLights;

            var so = new SerializedObject(asset);
            SetIntProp(so, "m_MainLightShadowmapResolution", shadowRes);
            SetBoolProp(so, "m_MainLightShadowsSupported", true);
            SetBoolProp(so, "m_AdditionalLightShadowsSupported", false);
            SetBoolProp(so, "m_SoftShadowsSupported", softShadows);
            SetIntProp(so, "m_AdditionalLightsRenderingMode", additionalLights > 0 ? (int)LightRenderingMode.PerVertex : (int)LightRenderingMode.Disabled);
            SetBoolProp(so, "m_UseAdaptivePerformance", true);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void ConfigureQualitySettings(
            UniversalRenderPipelineAsset lowAsset,
            UniversalRenderPipelineAsset medAsset,
            UniversalRenderPipelineAsset highAsset)
        {
            Object[] qsAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset");
            if (qsAssets == null || qsAssets.Length == 0) return;

            var so = new SerializedObject(qsAssets[0]);
            SerializedProperty listProp = so.FindProperty("m_QualitySettings");
            if (listProp == null || !listProp.isArray) return;

            // Keep 3 levels: Low, Medium, High
            while (listProp.arraySize > 3)
                listProp.DeleteArrayElementAtIndex(listProp.arraySize - 1);
            while (listProp.arraySize < 3)
                listProp.InsertArrayElementAtIndex(listProp.arraySize);

            ConfigureQualityEntry(listProp.GetArrayElementAtIndex(0), "Low", lowAsset, pixelLights: 0, shadows: 0, shadowDist: 20f, lodBias: 0.5f, vSync: 0);
            ConfigureQualityEntry(listProp.GetArrayElementAtIndex(1), "Medium", medAsset, pixelLights: 1, shadows: 1, shadowDist: 35f, lodBias: 0.8f, vSync: 0);
            ConfigureQualityEntry(listProp.GetArrayElementAtIndex(2), "High", highAsset, pixelLights: 2, shadows: 2, shadowDist: 50f, lodBias: 1.0f, vSync: 0);

            SerializedProperty currentQuality = so.FindProperty("m_CurrentQuality");
            if (currentQuality != null) currentQuality.intValue = 1;

            SerializedProperty platformDefaults = so.FindProperty("m_PerPlatformDefaultQuality");
            if (platformDefaults != null)
            {
                SerializedProperty androidProp = platformDefaults.FindPropertyRelative("Android");
                if (androidProp != null) androidProp.intValue = 1;
                SerializedProperty standaloneProp = platformDefaults.FindPropertyRelative("Standalone");
                if (standaloneProp != null) standaloneProp.intValue = 1;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureQualityEntry(
            SerializedProperty entry,
            string name,
            UniversalRenderPipelineAsset urpAsset,
            int pixelLights,
            int shadows,
            float shadowDist,
            float lodBias,
            int vSync)
        {
            SetStringProp(entry, "name", name);
            SetIntProp(entry, "pixelLightCount", pixelLights);
            SetIntProp(entry, "shadows", shadows);
            SetFloatProp(entry, "shadowDistance", shadowDist);
            SetFloatProp(entry, "lodBias", lodBias);
            SetIntProp(entry, "vSyncCount", vSync);
            SetIntProp(entry, "antiAliasing", 0);
            SetBoolProp(entry, "realtimeReflectionProbes", false);
            SerializedProperty crp = entry.FindPropertyRelative("customRenderPipeline");
            if (crp != null) crp.objectReferenceValue = urpAsset;
        }

        private static void CreateBootstrapScene(InputActionAsset inputAsset)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.1f, 0.14f);
            camGo.tag = "MainCamera";
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>();

            var systemsGo = CreateGameSystemsObject(inputAsset, loadInitialScene: true);
            systemsGo.name = "GameSystems";

            EditorSceneManager.SaveScene(scene, BootstrapScenePath);
        }

        private static void CreatePrototypeCityScene(InputActionAsset inputAsset)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.68f, 0.80f, 0.94f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.56f, 0.58f);
            RenderSettings.ambientGroundColor = new Color(0.32f, 0.28f, 0.24f);

            // Materials
            Material matGround = CreateLitMaterial("Mat_Plaza", new Color(0.76f, 0.72f, 0.65f));
            Material matRoad = CreateLitMaterial("Mat_Road", new Color(0.24f, 0.25f, 0.28f));
            Material matSidewalk = CreateLitMaterial("Mat_Sidewalk", new Color(0.62f, 0.62f, 0.60f));
            Material matBldgWarm = CreateLitMaterial("Mat_BuildingWarm", new Color(0.86f, 0.54f, 0.36f));
            Material matBldgTeal = CreateLitMaterial("Mat_BuildingTeal", new Color(0.24f, 0.58f, 0.64f));
            Material matBldgSand = CreateLitMaterial("Mat_BuildingSand", new Color(0.84f, 0.74f, 0.52f));
            Material matLionWhite = CreateLitMaterial("Mat_LionWhite", new Color(0.96f, 0.96f, 0.97f));
            Material matLionGold = CreateLitMaterial("Mat_LionGold", new Color(0.92f, 0.72f, 0.22f));

            // Light
            var lightGo = new GameObject("Directional Light");
            Light dirLight = lightGo.AddComponent<Light>();
            dirLight.type = LightType.Directional;
            dirLight.intensity = 1.15f;
            dirLight.color = new Color(1f, 0.96f, 0.88f);
            dirLight.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            lightGo.AddComponent<UniversalAdditionalLightData>();

            // Compact Stylized Old Navapur Blockout Environment
            var envRoot = new GameObject("Environment");
            CreateBlock("Ground", envRoot.transform, new Vector3(0f, -0.5f, 0f), new Vector3(64f, 1f, 64f), matGround);
            CreateBlock("MainRoad", envRoot.transform, new Vector3(0f, 0.01f, 0f), new Vector3(10f, 0.02f, 60f), matRoad);
            CreateBlock("CrossRoad", envRoot.transform, new Vector3(0f, 0.01f, 0f), new Vector3(60f, 0.02f, 10f), matRoad);
            CreateBlock("PlazaPlatform", envRoot.transform, new Vector3(0f, 0.04f, 14f), new Vector3(14f, 0.08f, 14f), matSidewalk);

            // Stylized Blockout Buildings (walls & camera collision targets)
            CreateBlock("Building_Bungalow_NW", envRoot.transform, new Vector3(-16f, 4f, 16f), new Vector3(12f, 8f, 12f), matBldgWarm);
            CreateBlock("Building_Shop_NE", envRoot.transform, new Vector3(16f, 3.5f, 16f), new Vector3(11f, 7f, 10f), matBldgTeal);
            CreateBlock("Building_Tower_SW", envRoot.transform, new Vector3(-17f, 6f, -15f), new Vector3(10f, 12f, 10f), matBldgSand);
            CreateBlock("Building_TeaStall_SE", envRoot.transform, new Vector3(15f, 2.5f, -14f), new Vector3(8f, 5f, 8f), matBldgWarm);
            CreateBlock("ArchPillar_Left", envRoot.transform, new Vector3(-4.5f, 2.5f, 22f), new Vector3(1.5f, 5f, 1.5f), matBldgSand);
            CreateBlock("ArchPillar_Right", envRoot.transform, new Vector3(4.5f, 2.5f, 22f), new Vector3(1.5f, 5f, 1.5f), matBldgSand);
            CreateBlock("ArchBeam_Top", envRoot.transform, new Vector3(0f, 5.2f, 22f), new Vector3(11f, 1.2f, 1.8f), matLionGold);

            // Boundary Curbs
            CreateBlock("Wall_North", envRoot.transform, new Vector3(0f, 1f, 31.5f), new Vector3(64f, 2f, 1f), matSidewalk);
            CreateBlock("Wall_South", envRoot.transform, new Vector3(0f, 1f, -31.5f), new Vector3(64f, 2f, 1f), matSidewalk);
            CreateBlock("Wall_West", envRoot.transform, new Vector3(-31.5f, 1f, 0f), new Vector3(1f, 2f, 64f), matSidewalk);
            CreateBlock("Wall_East", envRoot.transform, new Vector3(31.5f, 1f, 0f), new Vector3(1f, 2f, 64f), matSidewalk);

            // One Milestone-1 Interactable Landmark
            GameObject monument = CreateBlock("NavapurMonument", envRoot.transform, new Vector3(0f, 1.1f, 12f), new Vector3(1.6f, 2.2f, 1.6f), matLionGold);
            monument.AddComponent<LandmarkInteractable>();

            // GameSystems fallback so PrototypeCity can launch directly in Editor or via Bootstrap
            GameObject systemsGo = CreateGameSystemsObject(inputAsset, loadInitialScene: false);
            GameInputRouter inputRouter = systemsGo.GetComponent<GameInputRouter>();

            // Camera
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 180f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>();
            ThirdPersonCameraRig camRig = camGo.AddComponent<ThirdPersonCameraRig>();

            // Player (Sheru Placeholder)
            CreatePlayerCharacter(matLionWhite, matLionGold, inputRouter, camGo.transform, camRig, out PlayerInteractor interactor);

            // Touch HUD & EventSystem
            CreateTouchHud(inputRouter, interactor);
            CreateEventSystem();

            EditorSceneManager.SaveScene(scene, PrototypeCityScenePath);
        }

        private static GameObject CreateGameSystemsObject(InputActionAsset inputAsset, bool loadInitialScene)
        {
            var go = new GameObject("GameSystems");
            var bootstrap = go.AddComponent<SheruBootstrap>();
            var bootstrapSo = new SerializedObject(bootstrap);
            SetBoolProp(bootstrapSo, "loadInitialSceneOnStart", loadInitialScene);
            SetStringProp(bootstrapSo, "initialSceneName", "PrototypeCity");
            bootstrapSo.ApplyModifiedPropertiesWithoutUndo();

            go.AddComponent<AppLifecycleController>();
            var router = go.AddComponent<GameInputRouter>();
            var routerSo = new SerializedObject(router);
            SerializedProperty assetProp = routerSo.FindProperty("inputActionsAsset");
            if (assetProp != null)
            {
                assetProp.objectReferenceValue = inputAsset;
                routerSo.ApplyModifiedPropertiesWithoutUndo();
            }

            go.AddComponent<Wallet>();
            return go;
        }

        private static GameObject CreatePlayerCharacter(
            Material suitMat,
            Material goldMat,
            GameInputRouter inputRouter,
            Transform cameraTransform,
            ThirdPersonCameraRig cameraRig,
            out PlayerInteractor interactor)
        {
            var player = new GameObject("Player_Sheru_Placeholder");
            player.transform.position = new Vector3(0f, 0.1f, -4f);

            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.35f;
            cc.slopeLimit = 45f;

            // Visual capsule body (no collider; CharacterController handles collision)
            GameObject bodyVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bodyVisual.name = "BodyVisual";
            bodyVisual.transform.SetParent(player.transform, false);
            bodyVisual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            bodyVisual.transform.localScale = new Vector3(0.65f, 0.9f, 0.65f);
            Object.DestroyImmediate(bodyVisual.GetComponent<Collider>());
            bodyVisual.GetComponent<Renderer>().sharedMaterial = suitMat;

            // Stylized forward-facing lion mane/visor accent
            GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.name = "SunglassesVisor";
            visor.transform.SetParent(player.transform, false);
            visor.transform.localPosition = new Vector3(0f, 1.52f, 0.25f);
            visor.transform.localScale = new Vector3(0.36f, 0.12f, 0.2f);
            Object.DestroyImmediate(visor.GetComponent<Collider>());
            visor.GetComponent<Renderer>().sharedMaterial = goldMat;

            ThirdPersonMotor motor = player.AddComponent<ThirdPersonMotor>();
            motor.Configure(inputRouter, cameraTransform);

            interactor = player.AddComponent<PlayerInteractor>();
            interactor.Configure(inputRouter, cameraTransform, ~0);

            cameraRig.Configure(player.transform, inputRouter, ~0);
            return player;
        }

        private static void CreateTouchHud(GameInputRouter inputRouter, PlayerInteractor interactor)
        {
            Font uiFont = LoadDefaultUiFont();

            var canvasGo = new GameObject("TouchHudCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            TouchHudController hudController = canvasGo.AddComponent<TouchHudController>();

            // Safe-Area Root
            RectTransform safeAreaRoot = CreateUiRect("SafeAreaRoot", canvasGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            safeAreaRoot.gameObject.AddComponent<SafeAreaFitter>();

            CanvasGroup controlsGroup = safeAreaRoot.gameObject.AddComponent<CanvasGroup>();

            // Right-Side Camera Drag Zone (placed first so buttons render & raycast above it)
            RectTransform dragRect = CreateUiRect("CameraDragZone", safeAreaRoot, new Vector2(0.45f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            Image dragImage = dragRect.gameObject.AddComponent<Image>();
            dragImage.color = new Color(0f, 0f, 0f, 0f);
            dragImage.raycastTarget = true;
            dragRect.gameObject.AddComponent<CameraDragPanel>();

            // Left Controls Root + Virtual Stick
            RectTransform leftRoot = CreateUiRect("LeftControlsRoot", safeAreaRoot, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 40f), new Vector2(300f, 300f));
            leftRoot.pivot = Vector2.zero;

            RectTransform stickZone = CreateUiRect("VirtualJoystickZone", leftRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image stickZoneImg = stickZone.gameObject.AddComponent<Image>();
            stickZoneImg.color = new Color(1f, 1f, 1f, 0.01f);

            RectTransform stickBg = CreateUiRect("StickBackground", stickZone, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(180f, 180f));
            stickBg.pivot = new Vector2(0.5f, 0.5f);
            Image stickBgImg = stickBg.gameObject.AddComponent<Image>();
            stickBgImg.color = new Color(0.12f, 0.14f, 0.18f, 0.48f);
            stickBgImg.raycastTarget = false;

            RectTransform stickHandle = CreateUiRect("StickHandle", stickBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(76f, 76f));
            stickHandle.pivot = new Vector2(0.5f, 0.5f);
            Image stickHandleImg = stickHandle.gameObject.AddComponent<Image>();
            stickHandleImg.color = new Color(0.95f, 0.78f, 0.26f, 0.9f);
            stickHandleImg.raycastTarget = false;

            VirtualJoystickPanel joystick = stickZone.gameObject.AddComponent<VirtualJoystickPanel>();
            joystick.Configure(stickBg, stickHandle, 75f);

            // Right Controls Root + Sprint + Context Action
            RectTransform rightRoot = CreateUiRect("RightControlsRoot", safeAreaRoot, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 40f), new Vector2(300f, 260f));
            rightRoot.pivot = new Vector2(1f, 0f);

            var sprintBtnRect = CreateActionButton("SprintButton", rightRoot, "SPRINT", uiFont, new Vector2(1f, 0f), new Vector2(-10f, 10f), new Vector2(124f, 124f), new Color(0.18f, 0.45f, 0.78f, 0.88f));
            VirtualTouchButton sprintTouch = sprintBtnRect.gameObject.AddComponent<VirtualTouchButton>();
            sprintTouch.SetControlPath("<SheruVirtualTouch>/sprint");

            var contextBtnRect = CreateActionButton("ContextActionButton", rightRoot, "INTERACT", uiFont, new Vector2(1f, 0f), new Vector2(-10f, 155f), new Vector2(250f, 84f), new Color(0.88f, 0.65f, 0.18f, 0.94f));
            VirtualTouchButton contextTouch = contextBtnRect.gameObject.AddComponent<VirtualTouchButton>();
            contextTouch.SetControlPath("<SheruVirtualTouch>/interact");
            Text contextText = contextBtnRect.GetComponentInChildren<Text>();

            // Top Bar: Diagnostics + Pause + Notification Toast
            RectTransform diagRect = CreateUiRect("DiagnosticsBadge", safeAreaRoot, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(460f, 44f));
            diagRect.pivot = new Vector2(0f, 1f);
            Image diagBg = diagRect.gameObject.AddComponent<Image>();
            diagBg.color = new Color(0.06f, 0.08f, 0.12f, 0.68f);
            diagBg.raycastTarget = false;
            Text diagText = CreateText("DiagnosticsText", diagRect, "30 FPS | Medium", uiFont, 22, TextAnchor.MiddleLeft);
            diagText.rectTransform.offsetMin = new Vector2(14f, 0f);
            diagText.rectTransform.offsetMax = new Vector2(-14f, 0f);
            FrameRateMonitor monitor = canvasGo.AddComponent<FrameRateMonitor>();
            monitor.SetTargets(diagText, diagRect.gameObject);

            RectTransform pauseRect = CreateUiRect("PauseButton", safeAreaRoot, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -20f), new Vector2(148f, 60f));
            pauseRect.pivot = new Vector2(1f, 1f);
            Button pauseButton = CreateUiButton(pauseRect, "PAUSE", uiFont, new Color(0.16f, 0.2f, 0.28f, 0.88f));

            RectTransform bannerRect = CreateUiRect("NotificationBanner", safeAreaRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(720f, 64f));
            bannerRect.pivot = new Vector2(0.5f, 1f);
            Image bannerBg = bannerRect.gameObject.AddComponent<Image>();
            bannerBg.color = new Color(0.08f, 0.12f, 0.18f, 0.9f);
            bannerBg.raycastTarget = false;
            Text bannerText = CreateText("NotificationText", bannerRect, "", uiFont, 24, TextAnchor.MiddleCenter);

            // Pause & Settings Modal
            PauseSettingsPanel settingsPanel = CreatePauseSettingsModal(safeAreaRoot, hudController, uiFont);

            hudController.Configure(
                inputRouter,
                interactor,
                settingsPanel,
                controlsGroup,
                leftRoot,
                rightRoot,
                contextBtnRect.gameObject,
                contextText,
                bannerRect.gameObject,
                bannerText,
                pauseButton);
        }

        private static PauseSettingsPanel CreatePauseSettingsModal(RectTransform safeAreaRoot, TouchHudController hud, Font uiFont)
        {
            RectTransform modalRoot = CreateUiRect("PauseSettingsModal", safeAreaRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image backdrop = modalRoot.gameObject.AddComponent<Image>();
            backdrop.color = new Color(0.04f, 0.06f, 0.09f, 0.88f);

            PauseSettingsPanel panel = safeAreaRoot.gameObject.AddComponent<PauseSettingsPanel>();

            RectTransform card = CreateUiRect("SettingsCard", modalRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(920f, 660f));
            card.pivot = new Vector2(0.5f, 0.5f);
            Image cardImg = card.gameObject.AddComponent<Image>();
            cardImg.color = new Color(0.12f, 0.15f, 0.2f, 0.98f);

            Text title = CreateText("Title", card, "SETTINGS & PAUSE", uiFont, 34, TextAnchor.MiddleCenter);
            title.rectTransform.anchorMin = new Vector2(0f, 1f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.pivot = new Vector2(0.5f, 1f);
            title.rectTransform.anchoredPosition = new Vector2(0f, -18f);
            title.rectTransform.sizeDelta = new Vector2(0f, 54f);

            Slider sensSlider = CreateSliderRow(card, "Look Sensitivity", uiFont, -95f, 0.2f, 3.0f, 1.0f, out Text sensText);
            Slider scaleSlider = CreateSliderRow(card, "Control Size", uiFont, -165f, 0.75f, 1.4f, 1.0f, out Text scaleText);
            Slider opacitySlider = CreateSliderRow(card, "Control Opacity", uiFont, -235f, 0.3f, 1.0f, 0.85f, out Text opacityText);

            Toggle invYToggle = CreateToggleRow(card, "Invert Camera Y", uiFont, -305f, -200f);
            Toggle diagToggle = CreateToggleRow(card, "Show FPS / Memory HUD", uiFont, -305f, 200f);

            Text qualityStatus = CreateText("QualityStatus", card, "Quality: Medium | Target: 30 FPS", uiFont, 24, TextAnchor.MiddleCenter);
            qualityStatus.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            qualityStatus.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            qualityStatus.rectTransform.anchoredPosition = new Vector2(0f, -372f);
            qualityStatus.rectTransform.sizeDelta = new Vector2(780f, 40f);

            Button lowBtn = CreateModalButton(card, "LOW", uiFont, new Vector2(-260f, -435f), new Vector2(160f, 56f), new Color(0.24f, 0.29f, 0.36f, 1f));
            Button medBtn = CreateModalButton(card, "MEDIUM", uiFont, new Vector2(-85f, -435f), new Vector2(160f, 56f), new Color(0.24f, 0.29f, 0.36f, 1f));
            Button highBtn = CreateModalButton(card, "HIGH", uiFont, new Vector2(90f, -435f), new Vector2(160f, 56f), new Color(0.24f, 0.29f, 0.36f, 1f));
            Button fps30Btn = CreateModalButton(card, "30 FPS", uiFont, new Vector2(250f, -435f), new Vector2(120f, 56f), new Color(0.24f, 0.36f, 0.44f, 1f));
            Button fps60Btn = CreateModalButton(card, "60 FPS", uiFont, new Vector2(380f, -435f), new Vector2(120f, 56f), new Color(0.24f, 0.36f, 0.44f, 1f));

            Button resetBtn = CreateModalButton(card, "RESET DEFAULTS", uiFont, new Vector2(-170f, -560f), new Vector2(260f, 68f), new Color(0.55f, 0.25f, 0.22f, 1f));
            Button resumeBtn = CreateModalButton(card, "RESUME", uiFont, new Vector2(170f, -560f), new Vector2(260f, 68f), new Color(0.22f, 0.56f, 0.34f, 1f));

            panel.Configure(
                modalRoot.gameObject, hud,
                sensSlider, sensText,
                scaleSlider, scaleText,
                opacitySlider, opacityText,
                invYToggle, diagToggle,
                lowBtn, medBtn, highBtn,
                fps30Btn, fps60Btn,
                qualityStatus, resumeBtn, resetBtn);

            modalRoot.gameObject.SetActive(false);
            return panel;
        }

        private static void CreateEventSystem()
        {
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            var uiModule = esGo.AddComponent<InputSystemUIInputModule>();
            uiModule.pointerBehavior = UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack;
        }

        private static void ConfigureBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootstrapScenePath, true),
                new EditorBuildSettingsScene(PrototypeCityScenePath, true)
            };
        }

        private static Material CreateLitMaterial(string name, Color color)
        {
            string path = $"{MaterialsRoot}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(lit);
                AssetDatabase.CreateAsset(mat, path);
            }

            mat.SetColor("_BaseColor", color);
            mat.color = color;
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject CreateBlock(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static Font LoadDefaultUiFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return font;
        }

        private static RectTransform CreateUiRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            return rt;
        }

        private static RectTransform CreateActionButton(string name, Transform parent, string label, Font font, Vector2 anchor, Vector2 anchoredPos, Vector2 size, Color color)
        {
            RectTransform rt = CreateUiRect(name, parent, anchor, anchor, anchoredPos, size);
            rt.pivot = anchor;
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            CreateText($"{name}Label", rt, label, font, 24, TextAnchor.MiddleCenter);
            return rt;
        }

        private static Button CreateUiButton(RectTransform rt, string label, Font font, Color color)
        {
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            CreateText($"{rt.name}Label", rt, label, font, 22, TextAnchor.MiddleCenter);
            return btn;
        }

        private static Button CreateModalButton(RectTransform parent, string label, Font font, Vector2 pos, Vector2 size, Color color)
        {
            RectTransform rt = CreateUiRect($"Btn_{label}", parent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), pos, size);
            rt.pivot = new Vector2(0.5f, 0.5f);
            return CreateUiButton(rt, label, font, color);
        }

        private static Text CreateText(string name, Transform parent, string content, Font font, int size, TextAnchor align)
        {
            RectTransform rt = CreateUiRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Text txt = rt.gameObject.AddComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = size;
            txt.alignment = align;
            txt.color = Color.white;
            txt.raycastTarget = false;
            return txt;
        }

        private static Slider CreateSliderRow(RectTransform card, string label, Font font, float yPos, float minVal, float maxVal, float defaultVal, out Text valueText)
        {
            RectTransform row = CreateUiRect($"Row_{label}", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, yPos), new Vector2(820f, 52f));
            row.pivot = new Vector2(0.5f, 0.5f);

            Text title = CreateText("Label", row, label, font, 22, TextAnchor.MiddleLeft);
            title.rectTransform.anchorMin = new Vector2(0f, 0f);
            title.rectTransform.anchorMax = new Vector2(0.35f, 1f);

            RectTransform sliderRect = CreateUiRect("Slider", row, new Vector2(0.37f, 0.2f), new Vector2(0.84f, 0.8f), Vector2.zero, Vector2.zero);
            Slider slider = sliderRect.gameObject.AddComponent<Slider>();
            slider.minValue = minVal;
            slider.maxValue = maxVal;
            slider.value = defaultVal;

            RectTransform bg = CreateUiRect("Background", sliderRect, new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Vector2.zero, Vector2.zero);
            bg.gameObject.AddComponent<Image>().color = new Color(0.28f, 0.32f, 0.38f, 1f);

            RectTransform fillArea = CreateUiRect("Fill Area", sliderRect, new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Vector2.zero, Vector2.zero);
            RectTransform fill = CreateUiRect("Fill", fillArea, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            fill.gameObject.AddComponent<Image>().color = new Color(0.92f, 0.72f, 0.22f, 1f);
            slider.fillRect = fill;

            RectTransform handleArea = CreateUiRect("Handle Slide Area", sliderRect, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            RectTransform handle = CreateUiRect("Handle", handleArea, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(28f, 0f));
            Image handleImg = handle.gameObject.AddComponent<Image>();
            handleImg.color = Color.white;
            slider.handleRect = handle;
            slider.targetGraphic = handleImg;

            valueText = CreateText("Value", row, defaultVal.ToString("F2"), font, 22, TextAnchor.MiddleRight);
            valueText.rectTransform.anchorMin = new Vector2(0.86f, 0f);
            valueText.rectTransform.anchorMax = new Vector2(1f, 1f);
            return slider;
        }

        private static Toggle CreateToggleRow(RectTransform card, string label, Font font, float yPos, float xOffset)
        {
            RectTransform row = CreateUiRect($"Toggle_{label}", card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(xOffset, yPos), new Vector2(360f, 44f));
            row.pivot = new Vector2(0.5f, 0.5f);

            Toggle toggle = row.gameObject.AddComponent<Toggle>();
            RectTransform box = CreateUiRect("Background", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(36f, 36f));
            box.pivot = new Vector2(0.5f, 0.5f);
            Image boxImg = box.gameObject.AddComponent<Image>();
            boxImg.color = new Color(0.28f, 0.32f, 0.38f, 1f);

            RectTransform check = CreateUiRect("Checkmark", box, new Vector2(0.18f, 0.18f), new Vector2(0.82f, 0.82f), Vector2.zero, Vector2.zero);
            Image checkImg = check.gameObject.AddComponent<Image>();
            checkImg.color = new Color(0.92f, 0.72f, 0.22f, 1f);

            toggle.targetGraphic = boxImg;
            toggle.graphic = checkImg;

            Text txt = CreateText("Label", row, label, font, 22, TextAnchor.MiddleLeft);
            txt.rectTransform.offsetMin = new Vector2(48f, 0f);
            return toggle;
        }

        private static void SetIntProp(SerializedObject so, string name, int value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.intValue = value;
        }

        private static void SetIntProp(SerializedProperty parent, string name, int value)
        {
            SerializedProperty p = parent.FindPropertyRelative(name);
            if (p != null) p.intValue = value;
        }

        private static void SetFloatProp(SerializedProperty parent, string name, float value)
        {
            SerializedProperty p = parent.FindPropertyRelative(name);
            if (p != null) p.floatValue = value;
        }

        private static void SetBoolProp(SerializedObject so, string name, bool value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.boolValue = value;
        }

        private static void SetBoolProp(SerializedProperty parent, string name, bool value)
        {
            SerializedProperty p = parent.FindPropertyRelative(name);
            if (p != null) p.boolValue = value;
        }

        private static void SetStringProp(SerializedObject so, string name, string value)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null) p.stringValue = value;
        }

        private static void SetStringProp(SerializedProperty parent, string name, string value)
        {
            SerializedProperty p = parent.FindPropertyRelative(name);
            if (p != null) p.stringValue = value;
        }
    }
}
