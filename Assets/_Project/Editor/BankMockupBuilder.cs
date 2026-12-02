using Friendslop.EditorTools.Mockup;
using Friendslop.Player;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static Friendslop.EditorTools.Mockup.Kit;

namespace Friendslop.EditorTools
{
    /// <summary>
    /// Menü "Friendslop/Mockup: Bank-Kreuzung bauen": erzeugt das begehbare Look-Mockup – Kreuzung mit Bank und
    /// fünf begehbaren, eingerichteten Gebäuden (Café, Juwelier, Späti, Wohnung, Einfamilienhaus), Interaktion per E,
    /// Verkehr, Golden-Hour-Licht und Post-Processing. Alles reproduzierbar; Bausteine in Editor/Mockup/.
    /// </summary>
    public static class BankMockupBuilder
    {
        const string ScenePath = Root + "/Scenes/Bank_Kreuzung.unity";
        const string VolumePath = Root + "/Settings/PP_Mockup.asset";
        const string PlayerPath = Root + "/Prefabs/Player.prefab";

        [MenuItem("Friendslop/Mockup: Bank-Kreuzung bauen", priority = 20)]
        public static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
        }

        public static void Build()
        {
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath);
            var prefabList = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(Root + "/Settings/NetworkPrefabs.asset");
            if (playerPrefab == null || prefabList == null)
            {
                Debug.LogError("[Mockup] Player-Prefab/NetworkPrefabs fehlen – zuerst 'Friendslop/Setup Basis-Szene' ausführen.");
                return;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Kit.Begin();
            Cars.Begin();
            ConfigureUrp();
            UpdatePlayerPrefab();
            City.MeasureTile();
            float y = City.TileH;

            // Gebäude als Prefabs (Verhalten im Prefab, Szene enthält nur Instanzen)
            var bank = SavePrefab(Bank.Build(), "Bank");
            var cafe = SavePrefab(Houses.Cafe(), "Cafe_Kiez");
            var jeweler = SavePrefab(Houses.Jeweler(), "Juwelier_Glanz");
            var spaeti = SavePrefab(Houses.Spaeti(), "Spaeti_247");
            var apartment = SavePrefab(Houses.Apartment(), "Wohnung_Heinz");
            var house = SavePrefab(Houses.FamilyHouse(), "Haus_Becker");
            var laundromat = SavePrefab(Houses.Laundromat(), "Waschsalon");

            SetupLighting();
            var level = new GameObject("Level").transform;
            var buildings = Group(level, "Buildings", Vector3.zero);
            Instance(bank, buildings, new Vector3(8f, y, 10f), 0f);
            Instance(cafe, buildings, new Vector3(-21f, y, 8f), 0f);
            Instance(jeweler, buildings, new Vector3(-33f, y, 8f), 0f);
            Instance(spaeti, buildings, new Vector3(-7f, y, -8f), 180f);
            Instance(apartment, buildings, new Vector3(-21f, y, -8f), 180f);
            Instance(house, buildings, new Vector3(22f, y, -10f), 180f);
            Instance(laundromat, buildings, new Vector3(32.45f, y, 12f), 0f);
            City.Build(level);
            BuildSpawns(y);

            var menuCam = new GameObject("MenuCamera");
            menuCam.tag = "MainCamera";
            var cam = menuCam.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.farClipPlane = 400f;
            ProjectSetup.ConfigureCamera(cam);
            menuCam.AddComponent<AudioListener>();
            menuCam.AddComponent<MenuCamera>();
            menuCam.transform.position = new Vector3(-6f, 9f, -14f);
            menuCam.transform.LookAt(new Vector3(18f, 3f, 12f));

            ProjectSetup.CreateNetworkInfrastructure(playerPrefab, prefabList);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            // Direkt in der Szene erzeugte NetworkObjects (z. B. Gullydeckel) bekommen ihre GlobalObjectIdHash erst,
            // wenn die Szene einen Pfad hat → OnValidate erneut auslösen und noch einmal speichern.
            var onValidate = typeof(NetworkObject).GetMethod("OnValidate",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            foreach (var no in Object.FindObjectsByType<NetworkObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                onValidate?.Invoke(no, null);
                EditorUtility.SetDirty(no);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            ProjectSetup.AddSceneToBuild(ScenePath);
            Kit.End();
            Debug.Log($"[Mockup] Fertig: {ScenePath}");
        }

        // ================================================================ Spieler

        /// <summary>Interaktion + Inventar auf das Player-Prefab, Kamera mit Post-Processing.</summary>
        static void UpdatePlayerPrefab()
        {
            var root = PrefabUtility.LoadPrefabContents(PlayerPath);
            if (root.GetComponent<PlayerInventory>() == null) root.AddComponent<PlayerInventory>();
            if (root.GetComponent<PlayerInteractor>() == null) root.AddComponent<PlayerInteractor>();
            var cam = root.GetComponentInChildren<Camera>(true);
            if (cam != null)
            {
                cam.farClipPlane = 400f;
                ProjectSetup.ConfigureCamera(cam);
            }
            PrefabUtility.SaveAsPrefabAsset(root, PlayerPath);
            PrefabUtility.UnloadPrefabContents(root);
        }

        // ================================================================ URP

        static void ConfigureUrp()
        {
            var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline == null) return;
            pipeline.shadowDistance = 90f;
            pipeline.shadowCascadeCount = 4;
            pipeline.supportsHDR = true;
            var so = new SerializedObject(pipeline);
            void P(string n, int v) { var p = so.FindProperty(n); if (p != null) p.intValue = v; else Debug.LogWarning("[Mockup] URP: " + n); }
            void Pb(string n, bool v) { var p = so.FindProperty(n); if (p != null) p.boolValue = v; else Debug.LogWarning("[Mockup] URP: " + n); }
            Pb("m_SoftShadowsSupported", true);
            P("m_MainLightShadowmapResolution", 4096);
            Pb("m_AdditionalLightShadowsSupported", true);
            P("m_AdditionalLightsRenderingMode", 1); // PerPixel
            P("m_AdditionalLightsShadowmapResolution", 4096);
            P("m_AdditionalLightsShadowResolutionTierLow", 256);
            P("m_AdditionalLightsShadowResolutionTierMedium", 512);
            P("m_AdditionalLightsShadowResolutionTierHigh", 1024);
            so.ApplyModifiedPropertiesWithoutUndo();

            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Root + "/Settings/URP_Renderer.asset");
            if (rendererData == null) return;
            rendererData.renderingMode = RenderingMode.ForwardPlus;
            var ssaoType = typeof(UniversalRendererData).Assembly.GetType("UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion");
            if (ssaoType != null && !rendererData.rendererFeatures.Exists(f => f != null && f.GetType() == ssaoType))
            {
                var feature = (ScriptableRendererFeature)ScriptableObject.CreateInstance(ssaoType);
                feature.name = "SSAO";
                AssetDatabase.AddObjectToAsset(feature, rendererData);
                rendererData.rendererFeatures.Add(feature);
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long localId);
                var rso = new SerializedObject(rendererData);
                rso.Update();
                var map = rso.FindProperty("m_RendererFeatureMap");
                map.arraySize++;
                map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
                rso.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(rendererData);
            EditorUtility.SetDirty(pipeline);
        }

        // ================================================================ Licht & Post

        static void SetupLighting()
        {
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.79f, 0.58f);
            sun.intensity = 1.6f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.9f;
            sun.shadowNormalBias = 0.3f;
            sunGo.transform.rotation = Quaternion.Euler(22f, 38f, 0f);
            RenderSettings.sun = sun;

            string skyPath = MatDir + "/SKY_GoldenHour.mat";
            var sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
            if (sky == null)
            {
                sky = new Material(Shader.Find("Skybox/Procedural"));
                AssetDatabase.CreateAsset(sky, skyPath);
            }
            sky.SetFloat("_SunSize", 0.045f);
            sky.SetFloat("_SunSizeConvergence", 4f);
            sky.SetFloat("_AtmosphereThickness", 1.05f);
            sky.SetColor("_SkyTint", new Color(0.5f, 0.6f, 0.8f));
            sky.SetColor("_GroundColor", new Color(0.42f, 0.38f, 0.34f));
            sky.SetFloat("_Exposure", 1.0f);
            EditorUtility.SetDirty(sky);
            RenderSettings.skybox = sky;

            // Ambient bewusst etwas dunkler → Innenräume leben von ihren Lampen
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.4f, 0.45f, 0.56f);
            RenderSettings.ambientEquatorColor = new Color(0.47f, 0.42f, 0.37f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.2f, 0.18f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0085f;
            RenderSettings.fogColor = new Color(0.82f, 0.72f, 0.64f);

            Probe("ReflectionProbe_Street", new Vector3(0, 8, 0), new Vector3(100, 30, 100), 0);
            Probe("ReflectionProbe_Bank", new Vector3(20, 3.5f, 20), new Vector3(24, 7, 20), 1);
            // Eine Probe pro Innenraum → Böden/Glas spiegeln den Raum statt des Himmels
            Probe("ReflectionProbe_Cafe", new Vector3(-14, 2f, 14), new Vector3(14, 3.8f, 12), 1);
            Probe("ReflectionProbe_Jeweler", new Vector3(-28, 2f, 13), new Vector3(10, 3.8f, 10), 1);
            Probe("ReflectionProbe_Spaeti", new Vector3(-13, 1.9f, -13), new Vector3(12, 3.6f, 10), 1);
            Probe("ReflectionProbe_Apartment", new Vector3(-27, 1.9f, -14), new Vector3(12, 3.4f, 12), 1);
            Probe("ReflectionProbe_House", new Vector3(16, 3.2f, -15), new Vector3(12, 6.2f, 10), 1);

            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumePath) != null) AssetDatabase.DeleteAsset(VolumePath);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, VolumePath);
            Add<Tonemapping>(profile).mode.Override(TonemappingMode.ACES);
            var bloom = Add<Bloom>(profile);
            bloom.threshold.Override(1.05f); bloom.intensity.Override(0.6f); bloom.scatter.Override(0.68f);
            bloom.tint.Override(new Color(1f, 0.9f, 0.8f));
            var ca = Add<ColorAdjustments>(profile);
            ca.postExposure.Override(0.35f); ca.contrast.Override(8f); ca.saturation.Override(8f);
            Add<WhiteBalance>(profile).temperature.Override(4f);
            var vig = Add<Vignette>(profile); vig.intensity.Override(0.22f); vig.smoothness.Override(0.45f);
            var smh = Add<ShadowsMidtonesHighlights>(profile);
            smh.shadows.Override(new Vector4(0.93f, 0.97f, 1.07f, 0f));
            var lgg = Add<LiftGammaGain>(profile);
            lgg.gain.Override(new Vector4(1.02f, 1f, 0.97f, 0f));
            EditorUtility.SetDirty(profile);

            var vol = new GameObject("PostProcessVolume").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        static T Add<T>(VolumeProfile profile) where T : VolumeComponent
        {
            var c = profile.Add<T>(true);
            c.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(c, profile);
            return c;
        }

        static void Probe(string name, Vector3 pos, Vector3 size, int importance)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var p = go.AddComponent<ReflectionProbe>();
            p.mode = ReflectionProbeMode.Realtime;
            p.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            p.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces;
            p.size = size;
            p.resolution = 128;
            p.boxProjection = true;
            p.importance = importance;
        }

        // ================================================================ Spawns

        static void BuildSpawns(float y)
        {
            // Gerade Indizes = Räuber (draußen beim Fluchtwagen), ungerade = Wachen (in der Bank hinter dem Schalter).
            var root = new GameObject("SpawnPoints").transform;
            // um den Fluchtwagen (-28 / -5.7) herum, mit Abstand zu Laternen (x -23, -36) und Pollern
            var robbers = new[] { new Vector3(-25.3f, y, -6.4f), new Vector3(-31f, y, -6.4f), new Vector3(-25.3f, y, -5.0f), new Vector3(-31f, y, -5.0f) };
            var bank = new Vector3(8f, y + 0.3f, 10f);
            var guards = new[] { bank + new Vector3(5f, 0, 11.9f), bank + new Vector3(16f, 0, 11.9f), bank + new Vector3(10.5f, 0, 11.9f), bank + new Vector3(11.5f, 0, 16.5f) };
            for (int i = 0; i < 8; i++)
            {
                bool robber = i % 2 == 0;
                var pos = robber ? robbers[i / 2] : guards[i / 2];
                var sp = new GameObject($"Spawn_{i}_{(robber ? "Robber" : "Guard")}");
                sp.transform.SetParent(root);
                sp.transform.position = pos + Vector3.up * 0.05f;
                var look = robber ? new Vector3(20f, pos.y, 6f) : bank + new Vector3(12f, 0, 2f);
                look.y = sp.transform.position.y;
                sp.transform.rotation = Quaternion.LookRotation(look - sp.transform.position);
                Set(sp.AddComponent<PlayerSpawnPoint>(), ("index", i));
            }
        }
    }
}
