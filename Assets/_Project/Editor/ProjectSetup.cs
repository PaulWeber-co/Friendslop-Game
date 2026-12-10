using System.IO;
using System.Reflection;
using Friendslop.Audio;
using Friendslop.Chat;
using Friendslop.Editor;
using Friendslop.Gameplay;
using Friendslop.Networking;
using Friendslop.Player;
using Friendslop.UI;
using Friendslop.Voice;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Editor.Configuration;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Friendslop.EditorTools
{
    /// <summary>
    /// Menü "Friendslop/Setup Basis-Szene": legt URP-Asset, Materialien, Player-Prefab,
    /// NetworkPrefabsList und die Szene "Main" (Test-Level) an und trägt sie in die Build Settings ein.
    /// Kann beliebig oft ausgeführt werden – überschreibt Prefab und Szene.
    ///
    /// Batchmode: Unity -batchmode -projectPath . -executeMethod Friendslop.EditorTools.ProjectSetup.RunBatch -quit -logFile -
    /// </summary>
    public static class ProjectSetup
    {
        const string Root = "Assets/_Project";
        const string SettingsDir = Root + "/Settings";
        const string MaterialsDir = Root + "/Art/Materials";
        const string PrefabsDir = Root + "/Prefabs";
        const string ScenesDir = Root + "/Scenes";
        const string PlayerPrefabPath = PrefabsDir + "/Player.prefab";
        const string PrefabListPath = Root + "/Settings/NetworkPrefabs.asset";
        const string ScenePath = ScenesDir + "/Main.unity";

        [MenuItem("Friendslop/Setup Basis-Szene", priority = 0)]
        public static void SetupFromMenu()
        {
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Friendslop Setup",
                    "Szene 'Main' und Player-Prefab existieren schon und werden überschrieben. Fortfahren?",
                    "Überschreiben", "Abbrechen"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Setup();
        }

        /// <summary>Einstieg für -executeMethod im Batchmode.</summary>
        public static void RunBatch()
        {
            try
            {
                Setup();
                EditorApplication.Exit(0);
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }

        public static void Setup()
        {
            EnsureFolders();
            ConfigurePlayerSettings();
            DisableDefaultNetworkPrefabs();
            var pipeline = EnsureUrp();
            var mats = EnsureMaterials();
            var playerPrefab = CreatePlayerPrefab(mats.player);
            var prefabList = CreatePrefabList(playerPrefab);
            CreateMainScene(playerPrefab, prefabList, mats);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Friendslop] Setup fertig. URP: {pipeline.name}, Szene: {ScenePath}");
        }

        // ---------------------------------------------------------------- Ordner & Settings

        const string DefaultNetworkPrefabsPath = "Assets/DefaultNetworkPrefabs.asset";

        /// <summary>
        /// NGO erzeugt sonst automatisch Assets/DefaultNetworkPrefabs.asset und hängt sie an jeden neuen
        /// NetworkManager. Zusammen mit unserer NetworkPrefabs.asset ist Player dann doppelt registriert
        /// ("duplicate GlobalObjectIdHash"). Wir verwenden nur Assets/_Project/Settings/NetworkPrefabs.asset.
        /// </summary>
        static void DisableDefaultNetworkPrefabs()
        {
            var settings = NetcodeForGameObjectsProjectSettings.instance;
            if (settings.GenerateDefaultNetworkPrefabs)
            {
                settings.GenerateDefaultNetworkPrefabs = false;
                // SaveSettings() ist internal – per Reflection aufrufen, damit die Einstellung auf Platte landet.
                typeof(NetcodeForGameObjectsProjectSettings)
                    .GetMethod("SaveSettings", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?.Invoke(settings, null);
            }
            if (AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(DefaultNetworkPrefabsPath) != null)
                AssetDatabase.DeleteAsset(DefaultNetworkPrefabsPath);
        }

        static void EnsureFolders()
        {
            foreach (var dir in new[] { SettingsDir, MaterialsDir, PrefabsDir, ScenesDir })
            {
                if (AssetDatabase.IsValidFolder(dir)) continue;
                var parent = Path.GetDirectoryName(dir).Replace('\\', '/');
                AssetDatabase.CreateFolder(parent, Path.GetFileName(dir));
            }
        }

        static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "Friendslop";
            PlayerSettings.productName = "FriendslopGame";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.runInBackground = true; // wichtig, wenn mehrere Instanzen nebeneinander laufen

            // Active Input Handling = "Both" (2). Wird erst nach Editor-Neustart wirksam.
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets != null && assets.Length > 0)
            {
                var so = new SerializedObject(assets[0]);
                var prop = so.FindProperty("activeInputHandler");
                if (prop != null && prop.intValue != 2)
                {
                    prop.intValue = 2;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    Debug.LogWarning("[Friendslop] Active Input Handling auf 'Both' gesetzt – bitte Editor neu starten.");
                }
            }
        }

        static UniversalRenderPipelineAsset EnsureUrp()
        {
            const string assetPath = SettingsDir + "/URP_Pipeline.asset";
            const string rendererPath = SettingsDir + "/URP_Renderer.asset";

            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
            if (pipeline == null)
            {
                var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, assetPath);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }
            QualitySettings.SetQualityLevel(current, false);
            return pipeline;
        }

        static (Material ground, Material block, Material accent, Material player) EnsureMaterials()
        {
            return (
                Mat("M_Ground", new Color(0.32f, 0.34f, 0.36f)),
                Mat("M_Block", new Color(0.85f, 0.55f, 0.25f)),
                Mat("M_Accent", new Color(0.25f, 0.6f, 0.85f)),
                Mat("M_Player", new Color(0.95f, 0.85f, 0.3f)));
        }

        static Material Mat(string name, Color color)
        {
            string path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.color = color;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // ---------------------------------------------------------------- Player-Prefab

        public static GameObject CreatePlayerPrefab(Material playerMat)
        {
            var root = new GameObject("Player");

            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.35f;
            cc.skinWidth = 0.04f;

            root.AddComponent<NetworkObject>();

            var nt = root.AddComponent<NetworkTransform>();
            nt.AuthorityMode = NetworkTransform.AuthorityModes.Owner; // Owner-Auth (ersetzt das frühere ClientNetworkTransform)
            nt.SyncRotAngleX = false;
            nt.SyncRotAngleZ = false;
            nt.SyncScaleX = nt.SyncScaleY = nt.SyncScaleZ = false;
            nt.Interpolate = true;

            root.AddComponent<NoiseEmitter>();
            root.AddComponent<PlayerChat>();
            root.AddComponent<PlayerInventory>();
            var pc = root.AddComponent<PlayerController>();
            root.AddComponent<PlayerInteractor>();

            // Sichtbarer Körper (ohne eigenen Collider – der CharacterController kollidiert)
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
            body.GetComponent<MeshRenderer>().sharedMaterial = playerMat;

            // "Nase", damit man sieht, wohin andere schauen
            var visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.name = "Visor";
            Object.DestroyImmediate(visor.GetComponent<Collider>());
            visor.transform.SetParent(root.transform, false);
            visor.transform.localPosition = new Vector3(0f, 1.55f, 0.3f);
            visor.transform.localScale = new Vector3(0.45f, 0.15f, 0.15f);

            // Kamera (nur beim Owner aktiv – PlayerController schaltet sie ein)
            var camRoot = new GameObject("CameraRoot");
            camRoot.transform.SetParent(root.transform, false);
            camRoot.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var cam = camRoot.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.fieldOfView = 75f;
            cam.enabled = false;
            ConfigureCamera(cam);
            var listener = camRoot.AddComponent<AudioListener>();
            listener.enabled = false;

            var so = new SerializedObject(pc);
            so.FindProperty("cameraRoot").objectReferenceValue = camRoot.transform;
            so.ApplyModifiedPropertiesWithoutUndo();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        public static NetworkPrefabsList CreatePrefabList(GameObject playerPrefab)
        {
            var list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(PrefabListPath);
            if (list == null)
            {
                list = ScriptableObject.CreateInstance<NetworkPrefabsList>();
                AssetDatabase.CreateAsset(list, PrefabListPath);
            }
            bool contains = false;
            foreach (var p in list.PrefabList)
                if (p.Prefab == playerPrefab) contains = true;
            if (!contains) list.Add(new NetworkPrefab { Prefab = playerPrefab });
            EditorUtility.SetDirty(list);
            return list;
        }

        // ---------------------------------------------------------------- Szene

        static void CreateMainScene(GameObject playerPrefab, NetworkPrefabsList prefabList,
            (Material ground, Material block, Material accent, Material player) mats)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Licht
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.sun = light;

            // Menü-Kamera
            var menuCam = new GameObject("MenuCamera");
            menuCam.tag = "MainCamera";
            ConfigureCamera(menuCam.AddComponent<Camera>());
            menuCam.AddComponent<AudioListener>();
            menuCam.AddComponent<MenuCamera>();
            menuCam.transform.position = new Vector3(0f, 14f, -20f);
            menuCam.transform.LookAt(Vector3.zero);

            // Test-Level
            var level = new GameObject("Level");
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(level.transform);
            ground.transform.localScale = new Vector3(6f, 1f, 6f); // 60 x 60 m
            ground.GetComponent<Renderer>().sharedMaterial = mats.ground;

            Block(level, "Wall_N", new Vector3(0, 2, 30), new Vector3(60, 4, 1), mats.block);
            Block(level, "Wall_S", new Vector3(0, 2, -30), new Vector3(60, 4, 1), mats.block);
            Block(level, "Wall_E", new Vector3(30, 2, 0), new Vector3(1, 4, 60), mats.block);
            Block(level, "Wall_W", new Vector3(-30, 2, 0), new Vector3(1, 4, 60), mats.block);
            Block(level, "Crate_1", new Vector3(6, 0.5f, 6), Vector3.one, mats.block);
            Block(level, "Crate_2", new Vector3(7.2f, 0.5f, 6.3f), Vector3.one, mats.block);
            Block(level, "Crate_Stack", new Vector3(6.6f, 1.5f, 6.1f), Vector3.one, mats.block);
            Block(level, "Platform", new Vector3(-8, 1, 8), new Vector3(4, 2, 4), mats.accent);
            var ramp = Block(level, "Ramp", new Vector3(-8, 1, 3.2f), new Vector3(3, 0.3f, 6), mats.accent);
            ramp.transform.rotation = Quaternion.Euler(-19f, 0f, 0f);
            // Kriechtunnel (nur geduckt passierbar)
            Block(level, "Tunnel_L", new Vector3(10, 0.65f, -6), new Vector3(0.5f, 1.3f, 4), mats.accent);
            Block(level, "Tunnel_R", new Vector3(12, 0.65f, -6), new Vector3(0.5f, 1.3f, 4), mats.accent);
            Block(level, "Tunnel_Roof", new Vector3(11, 1.45f, -6), new Vector3(2.5f, 0.3f, 4), mats.accent);
            // Sichtschutz-Wände für Proximity-Voice-Tests
            Block(level, "Cover_1", new Vector3(0, 1.5f, 15), new Vector3(8, 3, 0.5f), mats.block);
            Block(level, "Cover_2", new Vector3(-15, 1.5f, -10), new Vector3(0.5f, 3, 8), mats.block);

            // Spawnpunkte
            var spawns = new GameObject("SpawnPoints");
            var offsets = new[] { new Vector3(-2, 0, -2), new Vector3(2, 0, -2), new Vector3(-2, 0, 2), new Vector3(2, 0, 2) };
            for (int i = 0; i < offsets.Length; i++)
            {
                var sp = new GameObject($"Spawn_{i}");
                sp.transform.SetParent(spawns.transform);
                sp.transform.position = offsets[i] + new Vector3(0, 0.05f, -10);
                sp.transform.rotation = Quaternion.identity;
                var comp = sp.AddComponent<PlayerSpawnPoint>();
                var so = new SerializedObject(comp);
                so.FindProperty("index").intValue = i;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            CreateNetworkInfrastructure(playerPrefab, prefabList);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);

            AddSceneToBuild(ScenePath, first: true);
        }

        /// <summary>NetworkManager + GameBootstrap (Menü, Voice, Chat, HUD) – wird auch von anderen Szenen-Buildern genutzt.</summary>
        public static void CreateNetworkInfrastructure(GameObject playerPrefab, NetworkPrefabsList prefabList)
        {
            // NetworkManager
            var nmGo = new GameObject("NetworkManager");
            var utp = nmGo.AddComponent<UnityTransport>();
            var nm = nmGo.AddComponent<NetworkManager>();
            if (nm.NetworkConfig == null) nm.NetworkConfig = new NetworkConfig();
            nm.NetworkConfig.NetworkTransport = utp;
            nm.NetworkConfig.PlayerPrefab = playerPrefab;
            nm.NetworkConfig.ConnectionApproval = false;
            // Nur unsere eigene Liste referenzieren (keine DefaultNetworkPrefabs, keine leeren Einträge).
            var lists = nm.NetworkConfig.Prefabs.NetworkPrefabsLists;
            lists.RemoveAll(l => l == null || l != prefabList);
            if (!lists.Contains(prefabList)) lists.Add(prefabList);
            utp.SetConnectionData("127.0.0.1", 7777);

            // Spiel-Bootstrap (Menü, Voice, Chat, HUD)
            var boot = new GameObject("GameBootstrap");
            boot.AddComponent<NetworkBootstrap>();
            boot.AddComponent<VoiceManager>();
            boot.AddComponent<ChatManager>();
            boot.AddComponent<HudOverlay>();

            // Audio: AudioManager registrieren und die Kenney-CC0-Clips direkt zuordnen.
            var audio = boot.AddComponent<AudioManager>();
            AudioClipLibrary.Assign(audio);
        }

        /// <summary>URP-Kameraeinstellungen: Post-Processing an, SMAA.</summary>
        public static void ConfigureCamera(Camera cam)
        {
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        }

        /// <summary>Trägt eine Szene in die Build Settings ein, ohne andere Szenen zu entfernen.</summary>
        public static void AddSceneToBuild(string scenePath, bool first = false)
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            list.RemoveAll(s => s.path == scenePath);
            var entry = new EditorBuildSettingsScene(scenePath, true);
            if (first) list.Insert(0, entry); else list.Add(entry);
            EditorBuildSettings.scenes = list.ToArray();
        }

        static GameObject Block(GameObject parent, string name, Vector3 pos, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent.transform);
            go.transform.position = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.isStatic = true;
            return go;
        }
    }
}
