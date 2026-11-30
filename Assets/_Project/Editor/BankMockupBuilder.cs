using System.Collections.Generic;
using System.IO;
using Friendslop.Gameplay;
using Friendslop.Player;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Friendslop.EditorTools
{
    /// <summary>
    /// Menü "Friendslop/Mockup: Bank-Kreuzung bauen": erzeugt ein begehbares Look-Mockup – Straßenkreuzung mit
    /// großer Bank (Schalterhalle, Büro, Wachraum, Tresorraum), Stadtvierteln aus Kenney-Kits (CC0),
    /// Straßenlaternen, Golden-Hour-Licht und Post-Processing.
    /// Wegwerf-Mockup: alles wird bei jedem Lauf neu erzeugt (Prefabs unter Prefabs/Mockup, Szene Bank_Kreuzung).
    /// </summary>
    public static class BankMockupBuilder
    {
        const string Root = "Assets/_Project";
        const string MatDir = Root + "/Art/Materials/Mockup";
        const string PrefabDir = Root + "/Prefabs/Mockup";
        const string ScenePath = Root + "/Scenes/Bank_Kreuzung.unity";
        const string VolumePath = Root + "/Settings/PP_Mockup.asset";
        const string Kenney = "Assets/ThirdParty/Kenney/";

        const float S = 8f;     // City-Kits sind Miniaturen: 1 Einheit = 1 Straßenkachel -> 8 m
        const float FS = 0.2f;  // Furniture-Kit ist riesig (Wand 12.9 hoch) -> 2.6 m
        const float CS = 1.7f;  // Car-Kit: Limousine 2.55 lang -> 4.3 m

        // Bank-Maße (lokal, Ursprung = vordere linke Ecke, Front zeigt nach -Z)
        const float F = 0.3f;   // Fußbodenhöhe (Sockel)
        const float H = 6f;     // Raumhöhe Schalterhalle
        const float W = 24f;
        const float D = 20f;

        static Dictionary<string, Material> s_Mats;
        static float s_TileH;

        [MenuItem("Friendslop/Mockup: Bank-Kreuzung bauen", priority = 20)]
        public static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
        }

        public static void Build()
        {
            EnsureFolder(MatDir);
            EnsureFolder(PrefabDir);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateMaterials();
            ConfigureUrp();
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/Player.prefab");
            var prefabList = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(Root + "/Settings/NetworkPrefabs.asset");
            if (playerPrefab == null || prefabList == null)
            {
                Debug.LogError("[Mockup] Player-Prefab/NetworkPrefabs fehlen – zuerst 'Friendslop/Setup Basis-Szene' ausführen.");
                return;
            }
            FixPlayerCamera(Root + "/Prefabs/Player.prefab");
            s_TileH = MeasureHeight("CityRoads/tile-low") * S;

            // ---- Prefabs
            var lamp = SavePrefab(BuildStreetLamp(), "StreetLamp");
            var atm = SavePrefab(BuildAtm(), "ATM");
            var safe = SavePrefab(BuildSafe(), "Safe");
            var vaultDoor = SavePrefab(BuildVaultDoor(), "VaultDoor");
            var pallet = SavePrefab(BuildMoneyPallet(), "MoneyPallet");
            var bank = SavePrefab(BuildBank(atm, safe, vaultDoor, pallet), "Bank");

            // ---- Szene
            SetupLighting();
            var level = new GameObject("Level").transform;
            var bankInst = (GameObject)PrefabUtility.InstantiatePrefab(bank, level);
            var bankPos = new Vector3(8f, s_TileH, 10f);
            bankInst.transform.position = bankPos;
            BuildCity(level, lamp);
            BuildBounds(level);
            BuildSpawns(bankPos);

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
            ProjectSetup.AddSceneToBuild(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Mockup] Fertig: {ScenePath}");
        }

        // ================================================================ Materialien

        static void CreateMaterials()
        {
            s_Mats = new Dictionary<string, Material>();
            Mat("stone", new Color(0.90f, 0.81f, 0.66f), 0.15f);
            Mat("stoneDark", new Color(0.64f, 0.54f, 0.43f), 0.15f);
            Mat("trim", new Color(0.96f, 0.94f, 0.89f), 0.2f);
            Mat("marble", new Color(0.93f, 0.91f, 0.87f), 0.75f);
            Mat("marbleDark", new Color(0.22f, 0.25f, 0.29f), 0.7f);
            Mat("wood", new Color(0.50f, 0.30f, 0.17f), 0.35f);
            Mat("woodLight", new Color(0.74f, 0.53f, 0.32f), 0.3f);
            Mat("glass", new Color(0.72f, 0.88f, 1f, 0.22f), 0.95f, transparent: true);
            Mat("brass", new Color(1f, 0.78f, 0.36f), 0.75f, 0.9f);
            Mat("steel", new Color(0.62f, 0.65f, 0.70f), 0.6f, 0.75f);
            Mat("steelDark", new Color(0.26f, 0.28f, 0.32f), 0.5f, 0.6f);
            Mat("money", new Color(0.46f, 0.70f, 0.42f), 0.2f);
            Mat("moneyBand", new Color(0.97f, 0.92f, 0.76f), 0.2f);
            Mat("gold", new Color(1f, 0.76f, 0.22f), 0.85f, 1f, new Color(0.25f, 0.16f, 0.02f));
            Mat("carpet", new Color(0.62f, 0.13f, 0.15f), 0.05f);
            Mat("black", new Color(0.07f, 0.07f, 0.08f), 0.4f);
            Mat("roof", new Color(0.42f, 0.43f, 0.47f), 0.1f);
            Mat("concrete", new Color(0.66f, 0.66f, 0.64f), 0.1f);
            Mat("grass", new Color(0.44f, 0.62f, 0.31f), 0.05f);
            Mat("teal", new Color(0.13f, 0.62f, 0.62f), 0.3f);
            Mat("canvas", new Color(0.30f, 0.45f, 0.70f), 0.1f);
            Mat("lampGlow", new Color(1f, 0.92f, 0.75f), 0.5f, 0f, new Color(2.6f, 2.0f, 1.3f));
            Mat("screen", new Color(0.3f, 0.7f, 1f), 0.9f, 0f, new Color(0.6f, 1.5f, 2.4f));
            Mat("signGlow", new Color(1f, 0.85f, 0.5f), 0.5f, 0f, new Color(3.2f, 2.2f, 0.8f));
            Mat("alarm", new Color(1f, 0.15f, 0.1f), 0.5f, 0f, new Color(3f, 0.2f, 0.1f));
            Mat("white", new Color(0.95f, 0.95f, 0.95f), 0.3f);
        }

        static void Mat(string name, Color color, float smooth, float metal = 0f, Color? emission = null,
            bool transparent = false)
        {
            string path = $"{MatDir}/M_{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", metal);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            if (transparent)
            {
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_ZWrite", 0f);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            EditorUtility.SetDirty(mat);
            s_Mats[name] = mat;
        }

        // ================================================================ URP, Licht, Post-Processing

        static void ConfigureUrp()
        {
            var pipeline = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline == null) return;
            pipeline.shadowDistance = 110f;
            pipeline.shadowCascadeCount = 4;
            pipeline.supportsHDR = true;
            var pso = new SerializedObject(pipeline);
            SetProp(pso, "m_SoftShadowsSupported", true);
            SetProp(pso, "m_MainLightShadowmapResolution", 4096);
            pso.ApplyModifiedPropertiesWithoutUndo();

            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Root + "/Settings/URP_Renderer.asset");
            if (rendererData == null) return;
            rendererData.renderingMode = RenderingMode.ForwardPlus; // viele Punktlichter (Laternen, Deckenlampen)

            // SSAO ist internal -> per Reflection anlegen
            var ssaoType = typeof(UniversalRendererData).Assembly.GetType(
                "UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion");
            if (ssaoType != null && !rendererData.rendererFeatures.Exists(f => f != null && f.GetType() == ssaoType))
            {
                var feature = (ScriptableRendererFeature)ScriptableObject.CreateInstance(ssaoType);
                feature.name = "SSAO";
                AssetDatabase.AddObjectToAsset(feature, rendererData);
                rendererData.rendererFeatures.Add(feature);
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long localId);
                var so = new SerializedObject(rendererData);
                so.Update();
                var map = so.FindProperty("m_RendererFeatureMap");
                map.arraySize++;
                map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(rendererData);
            EditorUtility.SetDirty(pipeline);
        }

        static void SetProp(SerializedObject so, string name, object value)
        {
            var p = so.FindProperty(name);
            if (p == null) { Debug.LogWarning($"[Mockup] Property {name} nicht gefunden"); return; }
            if (value is bool b) p.boolValue = b;
            else if (value is int i) p.intValue = i;
        }

        static void FixPlayerCamera(string path)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            var cam = root.GetComponentInChildren<Camera>(true);
            if (cam != null)
            {
                cam.farClipPlane = 400f;
                ProjectSetup.ConfigureCamera(cam);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            PrefabUtility.UnloadPrefabContents(root);
        }

        static void SetupLighting()
        {
            // Golden Hour: tiefe, warme Sonne von Südwesten -> lange Schatten, Bankfront angestrahlt
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.80f, 0.60f);
            sun.intensity = 1.5f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.85f;
            sunGo.transform.rotation = Quaternion.Euler(24f, 38f, 0f);
            RenderSettings.sun = sun;

            var sky = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/SKY_GoldenHour.mat");
            if (sky == null)
            {
                sky = new Material(Shader.Find("Skybox/Procedural"));
                AssetDatabase.CreateAsset(sky, MatDir + "/SKY_GoldenHour.mat");
            }
            sky.SetFloat("_SunSize", 0.05f);
            sky.SetFloat("_SunSizeConvergence", 4f);
            sky.SetFloat("_AtmosphereThickness", 1.0f);
            sky.SetColor("_SkyTint", new Color(0.55f, 0.62f, 0.80f));
            sky.SetColor("_GroundColor", new Color(0.45f, 0.40f, 0.36f));
            sky.SetFloat("_Exposure", 1.0f);
            EditorUtility.SetDirty(sky);
            RenderSettings.skybox = sky;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.60f, 0.54f, 0.48f);
            RenderSettings.ambientGroundColor = new Color(0.30f, 0.27f, 0.24f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0085f;
            RenderSettings.fogColor = new Color(0.84f, 0.74f, 0.66f);

            // Reflexionen (Metall, Glas, Marmor) – einmal beim Start gerendert
            Probe("ReflectionProbe_Street", new Vector3(0, 8, 0), new Vector3(100, 30, 100));
            Probe("ReflectionProbe_Bank", new Vector3(20, 3.5f, 20), new Vector3(24, 7, 20));

            // Post-Processing
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumePath) != null) AssetDatabase.DeleteAsset(VolumePath);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, VolumePath);
            var tone = Add<Tonemapping>(profile); tone.mode.Override(TonemappingMode.Neutral);
            var bloom = Add<Bloom>(profile);
            bloom.threshold.Override(1.0f); bloom.intensity.Override(0.55f); bloom.scatter.Override(0.7f);
            bloom.tint.Override(new Color(1f, 0.9f, 0.8f));
            var ca = Add<ColorAdjustments>(profile);
            ca.postExposure.Override(-0.1f); ca.contrast.Override(12f); ca.saturation.Override(10f);
            var wb = Add<WhiteBalance>(profile); wb.temperature.Override(3f);
            var vig = Add<Vignette>(profile); vig.intensity.Override(0.24f); vig.smoothness.Override(0.45f);
            var smh = Add<ShadowsMidtonesHighlights>(profile);
            smh.shadows.Override(new Vector4(0.92f, 0.96f, 1.08f, 0f)); // leicht bläuliche Schatten
            EditorUtility.SetDirty(profile);

            var volGo = new GameObject("PostProcessVolume");
            var vol = volGo.AddComponent<Volume>();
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

        static void Probe(string name, Vector3 pos, Vector3 size)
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
        }

        // ================================================================ Kleine Prefabs

        static GameObject BuildStreetLamp()
        {
            var root = new GameObject("StreetLamp");
            var model = Place("CityRoads/light-curved", root.transform, Vector3.zero, 0f, S, center: false);
            var b = WorldBounds(model);
            var head = new Vector3(0f, b.max.y - 0.35f, b.min.z + 0.45f);
            Box(root.transform, "Bulb", head, new Vector3(0.45f, 0.12f, 0.7f), "lampGlow", false);
            var l = PointLight(root.transform, "Light", head + Vector3.down * 0.4f,
                new Color(1f, 0.78f, 0.52f), 16f, 26f);
            l.shadows = LightShadows.None;
            return root;
        }

        static GameObject BuildAtm()
        {
            // Pivot: Boden, Rückseite; Front zeigt nach -Z
            var root = new GameObject("ATM");
            var t = root.transform;
            Box(t, "Body", new Vector3(0, 1.0f, -0.32f), new Vector3(1.0f, 2.0f, 0.64f), "steelDark");
            Box(t, "Face", new Vector3(0, 1.0f, -0.65f), new Vector3(0.86f, 1.5f, 0.04f), "steel", false);
            var scr = Box(t, "Screen", new Vector3(0, 1.38f, -0.68f), new Vector3(0.5f, 0.36f, 0.03f), "screen", false);
            scr.transform.localRotation = Quaternion.Euler(-12f, 0, 0);
            var keys = Box(t, "Keypad", new Vector3(0, 0.98f, -0.76f), new Vector3(0.46f, 0.05f, 0.22f), "black", false);
            keys.transform.localRotation = Quaternion.Euler(15f, 0, 0);
            Box(t, "CardSlot", new Vector3(0.28f, 1.1f, -0.68f), new Vector3(0.12f, 0.03f, 0.04f), "signGlow", false);
            Box(t, "CashSlot", new Vector3(0, 0.78f, -0.68f), new Vector3(0.5f, 0.05f, 0.04f), "black", false);
            Box(t, "Header", new Vector3(0, 2.15f, -0.4f), new Vector3(1.1f, 0.35f, 0.8f), "teal");
            PixelText(t, "Label", "ATM", new Vector3(0, 2.04f, -0.81f), 0.045f, 0.03f, "white");
            return root;
        }

        static GameObject BuildSafe()
        {
            var root = new GameObject("Safe");
            var t = root.transform;
            Box(t, "Body", new Vector3(0, 0.75f, 0), new Vector3(1.0f, 1.3f, 0.9f), "steelDark");
            Box(t, "Door", new Vector3(0, 0.75f, -0.46f), new Vector3(0.84f, 1.12f, 0.05f), "steel", false);
            Cyl(t, "Dial", new Vector3(0.12f, 0.85f, -0.52f), 0.13f, 0.06f, "brass", false, new Vector3(90, 0, 0));
            Box(t, "Handle", new Vector3(-0.2f, 0.75f, -0.54f), new Vector3(0.06f, 0.35f, 0.06f), "brass", false);
            for (int i = 0; i < 4; i++)
                Box(t, "Foot" + i, new Vector3(i % 2 == 0 ? -0.4f : 0.4f, 0.05f, i < 2 ? -0.35f : 0.35f),
                    new Vector3(0.12f, 0.1f, 0.12f), "black", false);
            return root;
        }

        static GameObject BuildVaultDoor()
        {
            // Pivot = Scharnier (links unten), geschlossen liegt die Tür in der XY-Ebene
            var root = new GameObject("VaultDoor");
            var t = root.transform;
            var c = new Vector3(1.3f, 1.35f, -0.25f);
            Cyl(t, "Rim", c, 1.38f, 0.42f, "steelDark", true, new Vector3(90, 0, 0));
            Cyl(t, "Disc", c + new Vector3(0, 0, -0.05f), 1.22f, 0.42f, "steel", false, new Vector3(90, 0, 0));
            Cyl(t, "Hub", c + new Vector3(0, 0, -0.3f), 0.28f, 0.2f, "brass", false, new Vector3(90, 0, 0));
            for (int i = 0; i < 3; i++)
                Cyl(t, "Spoke" + i, c + new Vector3(0, 0, -0.42f), 0.05f, 1.5f, "brass", false,
                    new Vector3(0, 0, i * 60f));
            for (int i = 0; i < 10; i++)
            {
                float a = i * Mathf.PI * 2f / 10f;
                Cyl(t, "Bolt" + i, c + new Vector3(Mathf.Cos(a) * 1.05f, Mathf.Sin(a) * 1.05f, -0.29f), 0.07f,
                    0.06f, "brass", false, new Vector3(90, 0, 0));
            }
            Box(t, "Hinge", new Vector3(0.05f, 1.35f, -0.25f), new Vector3(0.25f, 1.6f, 0.3f), "steelDark", false);
            return root;
        }

        static GameObject BuildMoneyPallet()
        {
            var root = new GameObject("MoneyPallet");
            var t = root.transform;
            Box(t, "Pallet", new Vector3(0, 0.07f, 0), new Vector3(1.2f, 0.14f, 1.0f), "woodLight");
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 0.4f, 0);
            col.size = new Vector3(1.2f, 0.8f, 1.0f);
            for (int layer = 0; layer < 4; layer++)
            for (int x = 0; x < 4; x++)
            for (int z = 0; z < 3; z++)
            {
                if (layer == 3 && (x + z) % 2 == 1) continue; // oberste Lage unvollständig -> wirkt "angefasst"
                var p = new Vector3(-0.42f + x * 0.28f, 0.2f + layer * 0.13f, -0.32f + z * 0.32f);
                Box(t, "Bundle", p, new Vector3(0.26f, 0.12f, 0.3f), "money", false);
                Box(t, "Band", p, new Vector3(0.265f, 0.125f, 0.06f), "moneyBand", false);
            }
            return root;
        }

        // ================================================================ Bank

        static GameObject BuildBank(GameObject atm, GameObject safe, GameObject vaultDoor, GameObject pallet)
        {
            var root = new GameObject("Bank");
            var t = root.transform;
            const float wt = 0.4f; // Wandstärke
            float top = F + H;

            // --- Sockel, Boden, Portikus
            BoxMM(t, "Floor", new Vector3(0, 0, 0), new Vector3(W, F, D), "marble");
            BoxMM(t, "Portico", new Vector3(5f, 0, -4.4f), new Vector3(19f, F, 0), "stone");
            BoxMM(t, "Step", new Vector3(5.5f, 0, -5f), new Vector3(18.5f, 0.15f, -4.4f), "stoneDark");
            BoxMM(t, "Runner", new Vector3(11f, F, 0.3f), new Vector3(13f, F + 0.02f, 9.4f), "carpet", false);
            BoxMM(t, "Inlay_L", new Vector3(10.6f, F, 0.3f), new Vector3(10.75f, F + 0.01f, 9.4f), "brass", false);
            BoxMM(t, "Inlay_R", new Vector3(13.25f, F, 0.3f), new Vector3(13.4f, F + 0.01f, 9.4f), "brass", false);

            // --- Außenwände
            float wy0 = F + 1.0f, wy1 = F + 4.4f;
            Wall(t, "Wall_Front", true, 0, W, 0, wt, 0, top, "stone",
                new Hole(6f, 8.5f, wy0, wy1, true), new Hole(10.5f, 13.5f, F, F + 3.4f, false),
                new Hole(15.5f, 18f, wy0, wy1, true), new Hole(20f, 22.5f, wy0, wy1, true));
            Wall(t, "Wall_Back", true, 0, W, D, wt, 0, top, "stone",
                new Hole(2f, 5f, wy0, wy1, true), new Hole(10.4f, 11.6f, F, F + 2.4f, false));
            Wall(t, "Wall_Left", false, 0, D, 0, wt, 0, top, "stone",
                new Hole(2.5f, 5f, wy0, wy1, true), new Hole(6.5f, 9f, wy0, wy1, true), new Hole(15f, 18f, wy0, wy1, true));
            Wall(t, "Wall_Right", false, 0, D, W, wt, 0, top, "stone",
                new Hole(2.5f, 5f, wy0, wy1, true), new Hole(6.5f, 9f, wy0, wy1, true));

            // Holzvertäfelung innen (Schalterhalle)
            BoxMM(t, "Panel_L", new Vector3(0.2f, F, 0.2f), new Vector3(0.28f, F + 1.0f, 9.6f), "wood", false);
            BoxMM(t, "Panel_R", new Vector3(23.72f, F, 0.2f), new Vector3(23.8f, F + 1.0f, 9.6f), "wood", false);
            BoxMM(t, "Panel_F1", new Vector3(0.2f, F, 0.2f), new Vector3(10.5f, F + 1.0f, 0.28f), "wood", false);
            BoxMM(t, "Panel_F2", new Vector3(13.5f, F, 0.2f), new Vector3(23.8f, F + 1.0f, 0.28f), "wood", false);

            // --- Decke, Dach, Gesims
            BoxMM(t, "Ceiling", new Vector3(-0.2f, top, -0.2f), new Vector3(W + 0.2f, top + 0.3f, D + 0.2f), "trim");
            BoxMM(t, "Roof", new Vector3(-0.4f, top + 0.3f, -0.4f), new Vector3(W + 0.4f, top + 0.45f, D + 0.4f), "roof");
            BoxMM(t, "Cornice_F", new Vector3(-0.6f, top - 0.5f, -0.6f), new Vector3(W + 0.6f, top + 0.3f, -0.2f), "trim");
            BoxMM(t, "Cornice_B", new Vector3(-0.6f, top - 0.5f, D + 0.2f), new Vector3(W + 0.6f, top + 0.3f, D + 0.6f), "trim");
            BoxMM(t, "Cornice_L", new Vector3(-0.6f, top - 0.5f, -0.2f), new Vector3(-0.2f, top + 0.3f, D + 0.2f), "trim");
            BoxMM(t, "Cornice_R", new Vector3(W + 0.2f, top - 0.5f, -0.2f), new Vector3(W + 0.6f, top + 0.3f, D + 0.2f), "trim");
            BoxMM(t, "Parapet_F", new Vector3(-0.4f, top + 0.45f, -0.4f), new Vector3(W + 0.4f, top + 1.1f, -0.1f), "stoneDark");
            BoxMM(t, "Parapet_B", new Vector3(-0.4f, top + 0.45f, D + 0.1f), new Vector3(W + 0.4f, top + 1.1f, D + 0.4f), "stoneDark");
            BoxMM(t, "Parapet_L", new Vector3(-0.4f, top + 0.45f, -0.1f), new Vector3(-0.1f, top + 1.1f, D + 0.1f), "stoneDark");
            BoxMM(t, "Parapet_R", new Vector3(W + 0.1f, top + 0.45f, -0.1f), new Vector3(W + 0.4f, top + 1.1f, D + 0.1f), "stoneDark");
            // Dachaufbauten: Klimageräte, Luke
            BoxMM(t, "AC_1", new Vector3(3f, top + 0.45f, 14f), new Vector3(5f, top + 1.6f, 16.5f), "steel");
            BoxMM(t, "AC_2", new Vector3(6f, top + 0.45f, 14f), new Vector3(8f, top + 1.6f, 16.5f), "steel");
            BoxMM(t, "RoofHatch", new Vector3(11f, top + 0.45f, 16f), new Vector3(12.4f, top + 0.8f, 17.4f), "steelDark");

            // --- Portikus mit Säulen und Giebel
            foreach (float x in new[] { 6f, 10f, 14f, 18f })
            {
                Cyl(t, "Column", new Vector3(x, F + H / 2f, -3.5f), 0.45f, H, "trim");
                BoxMM(t, "ColumnBase", new Vector3(x - 0.6f, F, -4.1f), new Vector3(x + 0.6f, F + 0.3f, -2.9f), "stoneDark", false);
                BoxMM(t, "ColumnCap", new Vector3(x - 0.6f, top - 0.3f, -4.1f), new Vector3(x + 0.6f, top, -2.9f), "stoneDark", false);
            }
            BoxMM(t, "Entablature", new Vector3(4.6f, top, -4.4f), new Vector3(19.4f, top + 1.2f, -0.2f), "stone");
            BoxMM(t, "Pediment_1", new Vector3(5.0f, top + 1.2f, -4.2f), new Vector3(19.0f, top + 1.7f, -0.2f), "trim");
            BoxMM(t, "Pediment_2", new Vector3(7.5f, top + 1.7f, -4.0f), new Vector3(16.5f, top + 2.2f, -0.2f), "trim");
            BoxMM(t, "Pediment_3", new Vector3(10.0f, top + 2.2f, -3.8f), new Vector3(14.0f, top + 2.6f, -0.2f), "trim");
            PixelText(t, "Sign_Bank", "BANK", new Vector3(12f, top + 0.1f, -4.45f), 0.2f, 0.1f, "signGlow");
            var sideSign = PixelText(t, "Sign_Side", "BANK", new Vector3(-0.25f, top - 2.2f, 11f), 0.14f, 0.08f, "signGlow");
            sideSign.localRotation = Quaternion.Euler(0, 90, 0);

            // Fahnen links/rechts vom Portikus
            foreach (float x in new[] { 3.5f, 20.5f })
            {
                Cyl(t, "FlagPole", new Vector3(x, 4.5f, -1.2f), 0.06f, 9f, "steel", false);
                BoxMM(t, "Flag", new Vector3(x + 0.05f, 6.6f, -1.25f), new Vector3(x + 1.6f, 8.6f, -1.15f), "teal", false);
            }

            // Wandleuchten außen
            foreach (float x in new[] { 9.2f, 14.8f })
            {
                Box(t, "WallLamp", new Vector3(x, F + 2.9f, -0.35f), new Vector3(0.3f, 0.45f, 0.3f), "lampGlow", false);
                PointLight(t, "WallLampLight", new Vector3(x, F + 2.6f, -0.8f), new Color(1f, 0.8f, 0.55f), 7f, 6f);
            }

            // --- Eingang: automatische Schiebetür (Glas)
            var entrance = new GameObject("EntranceDoor").transform;
            entrance.SetParent(t, false);
            entrance.localPosition = new Vector3(12f, F, -0.3f);
            var leafL = GlassLeaf(entrance, "Leaf_L", new Vector3(-0.75f, 0, 0), 1.5f, 3.4f);
            var leafR = GlassLeaf(entrance, "Leaf_R", new Vector3(0.75f, 0, 0), 1.5f, 3.4f);
            AddAutoDoor(entrance.gameObject, AutoDoor.Mode.Slide, new[] { leafL, leafR },
                new[] { new Vector3(-1.4f, 0, 0), new Vector3(1.4f, 0, 0) }, 3f);

            // Geldautomat draußen
            var atmInst = Instance(atm, t, new Vector3(2.6f, 0, -0.2f), 0f);
            atmInst.name = "ATM_Outside";
            BoxMM(t, "ATM_Canopy", new Vector3(1.6f, 2.7f, -1.3f), new Vector3(3.6f, 2.85f, -0.2f), "teal", false);
            PointLight(t, "ATM_Light", new Vector3(2.6f, 2.5f, -1.0f), new Color(0.75f, 0.9f, 1f), 5f, 3f);

            // --- Schalter (Kasse 1-3) bei z = 10
            BoxMM(t, "Counter_A", new Vector3(0.2f, F, 9.6f), new Vector3(21f, F + 1.05f, 10.4f), "wood");
            BoxMM(t, "CounterTop_A", new Vector3(0.2f, F + 1.05f, 9.5f), new Vector3(21f, F + 1.15f, 10.5f), "marbleDark");
            BoxMM(t, "Counter_B", new Vector3(22.6f, F, 9.6f), new Vector3(23.8f, F + 1.05f, 10.4f), "wood");
            BoxMM(t, "CounterTop_B", new Vector3(22.6f, F + 1.05f, 9.5f), new Vector3(23.8f, F + 1.15f, 10.5f), "marbleDark");
            Wall(t, "CounterGlass", true, 0.2f, 21f, 10f, 0.05f, F + 1.15f, F + 2.5f, "glass",
                new Hole(4.5f, 5.5f, F + 1.15f, F + 1.55f, false), new Hole(10f, 11f, F + 1.15f, F + 1.55f, false),
                new Hole(15.5f, 16.5f, F + 1.15f, F + 1.55f, false));
            BoxMM(t, "CounterRail", new Vector3(0.2f, F + 2.5f, 9.94f), new Vector3(21f, F + 2.58f, 10.06f), "brass", false);
            float[] tellers = { 5f, 10.5f, 16f };
            string[] digits = { "1", "2", "3" };
            for (int i = 0; i < tellers.Length; i++)
            {
                float x = tellers[i];
                Place("Furniture/computerScreen", t, new Vector3(x, F + 1.15f, 10.15f), 180f, FS * 0.8f, false);
                Place("Furniture/chairDesk", t, new Vector3(x, F, 11.4f), 180f, FS);
                BoxMM(t, "TellerSign", new Vector3(x - 0.45f, F + 2.75f, 9.96f), new Vector3(x + 0.45f, F + 3.35f, 10.04f), "marbleDark", false);
                PixelText(t, "TellerNo", digits[i], new Vector3(x, F + 2.82f, 9.93f), 0.09f, 0.03f, "signGlow");
                Cyl(t, "Rod", new Vector3(x, F + 3.35f + (top - F - 3.35f) / 2f, 10f), 0.02f, top - F - 3.35f, "brass", false);
            }

            // Schranke im Tresen (Personaldurchgang)
            var gate = new GameObject("StaffGate").transform;
            gate.SetParent(t, false);
            gate.localPosition = new Vector3(21f, F, 10f);
            var gateLeaf = new GameObject("Leaf").transform;
            gateLeaf.SetParent(gate, false);
            BoxMM(gateLeaf, "Panel", new Vector3(0.05f, 0, -0.06f), new Vector3(1.55f, 1.05f, 0.06f), "wood");
            AddAutoDoor(gate.gameObject, AutoDoor.Mode.Swing, new[] { gateLeaf }, new[] { new Vector3(90f, 0, 0) }, 1.8f);

            // Absperrpfosten mit Kordel vor den Schaltern
            for (int i = 0; i < tellers.Length; i++)
            {
                float x = tellers[i];
                float zr = 7.6f;
                Cyl(t, "Post", new Vector3(x - 1.4f, F + 0.5f, zr), 0.05f, 1f, "brass", false);
                Cyl(t, "Post", new Vector3(x + 1.4f, F + 0.5f, zr), 0.05f, 1f, "brass", false);
                BoxMM(t, "Rope", new Vector3(x - 1.4f, F + 0.85f, zr - 0.03f), new Vector3(x - 0.6f, F + 0.92f, zr + 0.03f), "carpet", false);
                BoxMM(t, "Rope", new Vector3(x + 0.6f, F + 0.85f, zr - 0.03f), new Vector3(x + 1.4f, F + 0.92f, zr + 0.03f), "carpet", false);
            }

            // Schalterhalle: Säulen, Bänke, Pflanzen, Info-Insel, Uhr, Logo
            Cyl(t, "HallColumn", new Vector3(7f, F + H / 2f, 4.8f), 0.4f, H, "marble");
            Cyl(t, "HallColumn", new Vector3(17f, F + H / 2f, 4.8f), 0.4f, H, "marble");
            Place("Furniture/benchCushion", t, new Vector3(0.9f, F, 3.8f), 90f, FS);
            Place("Furniture/benchCushion", t, new Vector3(0.9f, F, 7.2f), 90f, FS);
            Place("Furniture/pottedPlant", t, new Vector3(0.9f, F, 0.9f), 0f, FS);
            Place("Furniture/pottedPlant", t, new Vector3(23.1f, F, 0.9f), 0f, FS);
            Place("Furniture/pottedPlant", t, new Vector3(0.9f, F, 9.0f), 0f, FS);
            Place("Furniture/pottedPlant", t, new Vector3(9.6f, F, 0.9f), 0f, FS);
            Place("Furniture/pottedPlant", t, new Vector3(14.4f, F, 0.9f), 0f, FS);
            BoxMM(t, "InfoDesk", new Vector3(18.5f, F, 3f), new Vector3(21.5f, F + 1.0f, 4.2f), "wood");
            BoxMM(t, "InfoDeskTop", new Vector3(18.4f, F + 1.0f, 2.9f), new Vector3(21.6f, F + 1.08f, 4.3f), "marbleDark");
            Place("Furniture/laptop", t, new Vector3(20f, F + 1.08f, 3.6f), 180f, FS, false);
            Place("Furniture/trashcan", t, new Vector3(22.8f, F, 4.8f), 0f, FS * 0.8f);
            var clock = Cyl(t, "Clock", new Vector3(12f, F + 4.6f, 12.82f), 0.55f, 0.08f, "white", false, new Vector3(90, 0, 0));
            Cyl(clock.transform.parent, "ClockRim", new Vector3(12f, F + 4.6f, 12.86f), 0.62f, 0.06f, "brass", false, new Vector3(90, 0, 0));
            BoxMM(t, "ClockHand1", new Vector3(11.98f, F + 4.6f, 12.76f), new Vector3(12.02f, F + 4.98f, 12.78f), "black", false);
            BoxMM(t, "ClockHand2", new Vector3(12f, F + 4.58f, 12.76f), new Vector3(12.3f, F + 4.62f, 12.78f), "black", false);
            PixelText(t, "Logo", "BANK", new Vector3(5.5f, F + 4.1f, 12.8f), 0.1f, 0.05f, "brass");

            // Deckenlampen Halle + Schalterbereich
            foreach (float x in new[] { 4f, 12f, 20f })
            foreach (float z in new[] { 2.8f, 7.2f })
                CeilingLamp(t, new Vector3(x, top, z), 11f, 6f);
            foreach (float x in tellers)
                CeilingLamp(t, new Vector3(x, top, 11.7f), 7f, 3.5f);

            // Überwachungskameras + Alarmleuchten
            SecurityCam(t, new Vector3(0.5f, top - 0.6f, 0.5f), 45f);
            SecurityCam(t, new Vector3(23.5f, top - 0.6f, 0.5f), -45f);
            SecurityCam(t, new Vector3(12f, top - 0.6f, 12.6f), 180f);
            Box(t, "Alarm_1", new Vector3(10.0f, top - 0.4f, 12.8f), new Vector3(0.3f, 0.2f, 0.12f), "alarm", false);
            Box(t, "Alarm_2", new Vector3(14.0f, top - 0.4f, 12.8f), new Vector3(0.3f, 0.2f, 0.12f), "alarm", false);

            // --- Hinter dem Tresen: Aktenschränke
            for (int i = 0; i < 4; i++)
                Place("Furniture/bookcaseClosedDoors", t, new Vector3(1.5f + i * 1.0f, F, 12.5f), 180f, FS);
            Place("Furniture/sideTableDrawers", t, new Vector3(8.6f, F, 12.6f), 180f, FS);
            Place("Furniture/cardboardBoxClosed", t, new Vector3(23f, F, 11.2f), 15f, FS * 1.2f);
            Place("Furniture/cardboardBoxClosed", t, new Vector3(23.1f, F + 0.56f, 11.2f), -10f, FS * 1.0f);

            // --- Trennwand z = 13 (Büro, Flur, Tresor)
            Wall(t, "Wall_Partition", true, 0.2f, 15f, 13f, 0.25f, F, top, "stone",
                new Hole(2.5f, 3.7f, F, F + 2.4f, false), new Hole(10f, 12f, F, F + 2.8f, false));
            Wall(t, "Wall_VaultFront", true, 15f, W - 0.2f, 13f, 0.8f, F, top, "concrete",
                new Hole(18.2f, 20.8f, F, F + 2.7f, false));
            Wall(t, "Wall_VaultSide", false, 13.4f, D - 0.2f, 15f, 0.8f, F, top, "concrete");
            Wall(t, "Wall_Office", false, 13.1f, D - 0.2f, 8f, 0.2f, F, top, "stone");
            // Tresortür-Rahmen
            BoxMM(t, "VaultFrame_T", new Vector3(17.9f, F + 2.7f, 12.5f), new Vector3(21.1f, F + 3.0f, 13.5f), "steelDark");
            BoxMM(t, "VaultFrame_L", new Vector3(17.9f, F, 12.5f), new Vector3(18.2f, F + 2.7f, 13.5f), "steelDark");
            BoxMM(t, "VaultFrame_R", new Vector3(20.8f, F, 12.5f), new Vector3(21.1f, F + 3.0f, 13.5f), "steelDark");
            var vd = Instance(vaultDoor, t, new Vector3(18.2f, F, 12.55f), 100f); // weit aufgeschwenkt
            vd.name = "VaultDoor";
            PixelText(t, "VaultSign", "BANK", new Vector3(19.5f, F + 3.3f, 12.55f), 0.07f, 0.03f, "brass");

            // Bürotür
            SwingDoor(t, "OfficeDoor", new Vector3(2.5f, F, 13f), 1.2f, 2.4f, -90f, "wood");
            // Hintertür (Personal) zur Gasse
            SwingDoor(t, "BackDoor", new Vector3(10.4f, F, 20f), 1.2f, 2.4f, -90f, "steelDark");
            Box(t, "BackDoorLamp", new Vector3(11f, F + 2.8f, D + 0.35f), new Vector3(0.3f, 0.2f, 0.3f), "lampGlow", false);
            PointLight(t, "BackDoorLight", new Vector3(11f, F + 2.5f, D + 0.9f), new Color(1f, 0.75f, 0.5f), 8f, 6f);

            // --- Büro (Filialleitung)
            Place("Furniture/desk", t, new Vector3(4f, F, 16.8f), 0f, FS);
            Place("Furniture/chairDesk", t, new Vector3(4f, F, 18.0f), 180f, FS);
            Place("Furniture/laptop", t, new Vector3(4f, F + 0.77f, 16.8f), 0f, FS, false);
            Place("Furniture/bookcaseClosedDoors", t, new Vector3(0.8f, F, 17.5f), 90f, FS);
            Place("Furniture/bookcaseClosedDoors", t, new Vector3(0.8f, F, 16.5f), 90f, FS);
            Place("Furniture/pottedPlant", t, new Vector3(7.2f, F, 13.8f), 0f, FS);
            Place("Furniture/rugRectangle", t, new Vector3(4f, F, 16.5f), 0f, FS * 1.1f, false);
            var officeSafe = Instance(safe, t, new Vector3(7.1f, F, 19.2f), 180f);
            officeSafe.name = "OfficeSafe";
            officeSafe.transform.localScale = Vector3.one * 0.75f;
            BoxMM(t, "Painting", new Vector3(2.5f, F + 1.6f, 19.72f), new Vector3(5.5f, F + 3.2f, 19.8f), "brass", false);
            BoxMM(t, "PaintingCanvas", new Vector3(2.65f, F + 1.75f, 19.68f), new Vector3(5.35f, F + 3.05f, 19.72f), "canvas", false);
            CeilingLamp(t, new Vector3(4f, top, 16.5f), 8f, 5f);

            // --- Flur / Wachraum
            BoxMM(t, "GuardDesk", new Vector3(8.4f, F, 15.2f), new Vector3(9.4f, F + 0.8f, 18.8f), "woodLight");
            for (int i = 0; i < 3; i++)
            {
                var mon = Box(t, "Monitor", new Vector3(8.75f, F + 1.1f + (i == 1 ? 0.4f : 0f), 15.9f + i * 1.0f),
                    new Vector3(0.08f, 0.5f, 0.8f), "screen", false);
                mon.transform.localRotation = Quaternion.Euler(0, 0, 0);
            }
            Place("Furniture/chairDesk", t, new Vector3(10.2f, F, 17f), 90f, FS);
            for (int i = 0; i < 4; i++)
                Place("Furniture/bookcaseClosedDoors", t, new Vector3(14.4f, F, 14.2f + i * 0.85f), -90f, FS);
            Place("Furniture/sideTableDrawers", t, new Vector3(13.6f, F, 19.4f), 180f, FS);
            Place("Furniture/kitchenCoffeeMachine", t, new Vector3(13.6f, F + 0.77f, 19.4f), 180f, FS, false);
            CeilingLamp(t, new Vector3(11.5f, top, 16.5f), 8f, 4f);

            // --- Tresorraum
            BoxMM(t, "VaultFloor", new Vector3(15.4f, F, 13.4f), new Vector3(23.8f, F + 0.01f, 19.8f), "steelDark", false);
            var boxes = new GameObject("DepositBoxes").transform;
            boxes.SetParent(t, false);
            BoxMM(boxes, "Back_Backing", new Vector3(15.6f, F, 19.35f), new Vector3(23.6f, F + 2.7f, 19.8f), "steelDark");
            BoxMM(boxes, "Side_Backing", new Vector3(23.35f, F, 13.6f), new Vector3(23.8f, F + 2.7f, 19.35f), "steelDark");
            for (int r = 0; r < 6; r++)
            {
                float y = F + 0.35f + r * 0.38f;
                for (int c = 0; c < 15; c++)
                    Box(boxes, "Box", new Vector3(15.9f + c * 0.5f, y, 19.33f), new Vector3(0.46f, 0.34f, 0.04f), "steel", false);
                for (int c = 0; c < 11; c++)
                    Box(boxes, "Box", new Vector3(23.33f, y, 13.9f + c * 0.5f), new Vector3(0.04f, 0.34f, 0.46f), "steel", false);
            }
            Instance(pallet, t, new Vector3(17.2f, F, 17.6f), 0f);
            Instance(pallet, t, new Vector3(19.0f, F, 17.6f), 8f);
            Instance(pallet, t, new Vector3(21.2f, F, 16.2f), -5f);
            BoxMM(t, "GoldTable", new Vector3(16.2f, F, 14.0f), new Vector3(18.0f, F + 0.85f, 15.0f), "steel");
            for (int layer = 0; layer < 3; layer++)
            for (int i = 0; i < 5 - layer; i++)
                Box(t, "GoldBar", new Vector3(16.5f + layer * 0.14f + i * 0.28f, F + 0.9f + layer * 0.09f, 14.5f),
                    new Vector3(0.24f, 0.09f, 0.5f), "gold", false);
            var vaultSafe = Instance(safe, t, new Vector3(22.6f, F, 14.3f), -90f);
            vaultSafe.name = "BigSafe";
            vaultSafe.transform.localScale = Vector3.one * 1.3f;
            PointLight(t, "VaultLight", new Vector3(17.5f, top - 1.5f, 16.5f), new Color(0.85f, 0.95f, 1f), 8f, 5f);
            PointLight(t, "VaultLight", new Vector3(21.5f, top - 1.5f, 16.5f), new Color(0.85f, 0.95f, 1f), 8f, 5f);
            SecurityCam(t, new Vector3(15.6f, top - 1.0f, 13.6f), 135f);

            // --- Gasse hinter der Bank
            Place("CityRoads/dumpster", t, new Vector3(15f, 0, D + 2.3f), 90f, S);
            Place("CityRoads/dumpster", t, new Vector3(18f, 0, D + 2.3f), 90f, S);
            Place("Furniture/cardboardBoxClosed", t, new Vector3(7f, 0, D + 1.2f), 20f, FS * 1.3f);
            Place("Furniture/cardboardBoxClosed", t, new Vector3(7.7f, 0, D + 1.6f), -15f, FS * 1.3f);
            Place("Furniture/cardboardBoxClosed", t, new Vector3(7.3f, 0.6f, D + 1.4f), 40f, FS * 1.1f);

            SetStatic(root, true);
            foreach (var door in root.GetComponentsInChildren<AutoDoor>(true)) SetStatic(door.gameObject, false);
            return root;
        }

        static Transform GlassLeaf(Transform parent, string name, Vector3 center, float width, float height)
        {
            var leaf = new GameObject(name).transform;
            leaf.SetParent(parent, false);
            leaf.localPosition = center;
            Box(leaf, "Glass", new Vector3(0, height / 2f, 0), new Vector3(width, height, 0.05f), "glass");
            Box(leaf, "Frame_T", new Vector3(0, height - 0.04f, 0), new Vector3(width, 0.08f, 0.08f), "brass", false);
            Box(leaf, "Frame_B", new Vector3(0, 0.06f, 0), new Vector3(width, 0.12f, 0.08f), "brass", false);
            Box(leaf, "Frame_S1", new Vector3(-width / 2f + 0.03f, height / 2f, 0), new Vector3(0.06f, height, 0.08f), "brass", false);
            Box(leaf, "Frame_S2", new Vector3(width / 2f - 0.03f, height / 2f, 0), new Vector3(0.06f, height, 0.08f), "brass", false);
            Box(leaf, "Handle", new Vector3(0, 1.1f, -0.06f), new Vector3(0.6f, 0.05f, 0.04f), "brass", false);
            return leaf;
        }

        static void SwingDoor(Transform parent, string name, Vector3 hingePos, float width, float height, float angle, string mat)
        {
            var door = new GameObject(name).transform;
            door.SetParent(parent, false);
            door.localPosition = hingePos;
            var leaf = new GameObject("Leaf").transform;
            leaf.SetParent(door, false);
            BoxMM(leaf, "Panel", new Vector3(0.02f, 0, -0.05f), new Vector3(width - 0.02f, height, 0.05f), mat);
            Box(leaf, "Knob", new Vector3(width - 0.15f, 1.05f, -0.09f), new Vector3(0.06f, 0.06f, 0.06f), "brass", false);
            Box(leaf, "Knob2", new Vector3(width - 0.15f, 1.05f, 0.09f), new Vector3(0.06f, 0.06f, 0.06f), "brass", false);
            // Trigger in Türmitte, nicht am Scharnier
            var ad = AddAutoDoor(door.gameObject, AutoDoor.Mode.Swing, new[] { leaf }, new[] { new Vector3(angle, 0, 0) }, 2.2f);
            ad.transform.localPosition = hingePos; // Scharnier bleibt Pivot
        }

        static AutoDoor AddAutoDoor(GameObject go, AutoDoor.Mode mode, Transform[] leaves, Vector3[] offsets, float radius)
        {
            var ad = go.AddComponent<AutoDoor>();
            var so = new SerializedObject(ad);
            so.FindProperty("mode").enumValueIndex = (int)mode;
            so.FindProperty("triggerRadius").floatValue = radius;
            var l = so.FindProperty("leaves");
            l.arraySize = leaves.Length;
            for (int i = 0; i < leaves.Length; i++) l.GetArrayElementAtIndex(i).objectReferenceValue = leaves[i];
            var o = so.FindProperty("openOffsets");
            o.arraySize = offsets.Length;
            for (int i = 0; i < offsets.Length; i++) o.GetArrayElementAtIndex(i).vector3Value = offsets[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return ad;
        }

        static void CeilingLamp(Transform parent, Vector3 ceilingPos, float range, float intensity)
        {
            Box(parent, "LampFixture", ceilingPos + Vector3.down * 0.1f, new Vector3(1.3f, 0.1f, 1.3f), "lampGlow", false);
            Box(parent, "LampRim", ceilingPos + Vector3.down * 0.06f, new Vector3(1.45f, 0.06f, 1.45f), "brass", false);
            PointLight(parent, "CeilingLight", ceilingPos + Vector3.down * 0.6f, new Color(1f, 0.87f, 0.7f), range, intensity);
        }

        static void SecurityCam(Transform parent, Vector3 pos, float rotY)
        {
            var cam = new GameObject("SecurityCam").transform;
            cam.SetParent(parent, false);
            cam.localPosition = pos;
            cam.localRotation = Quaternion.Euler(25f, rotY, 0f);
            Box(cam, "Body", new Vector3(0, 0, 0.15f), new Vector3(0.22f, 0.2f, 0.45f), "white", false);
            Cyl(cam, "Lens", new Vector3(0, 0, 0.4f), 0.07f, 0.06f, "black", false, new Vector3(90, 0, 0));
            Box(cam, "LED", new Vector3(0.07f, 0.07f, 0.38f), new Vector3(0.03f, 0.03f, 0.03f), "alarm", false);
            Box(cam, "Mount", new Vector3(0, 0.15f, 0), new Vector3(0.06f, 0.2f, 0.06f), "steelDark", false);
        }

        // ================================================================ Stadt

        static void BuildCity(Transform level, GameObject lamp)
        {
            var city = new GameObject("City").transform;
            city.SetParent(level, false);
            var roads = new GameObject("Roads").transform; roads.SetParent(city, false);
            var buildings = new GameObject("Buildings").transform; buildings.SetParent(city, false);
            var props = new GameObject("Props").transform; props.SetParent(city, false);
            var lamps = new GameObject("StreetLamps").transform; lamps.SetParent(city, false);
            var backdrop = new GameObject("Backdrop").transform; backdrop.SetParent(city, false);

            BoxMM(city, "Ground", new Vector3(-150, -0.2f, -150), new Vector3(150, -0.01f, 150), "grass");

            // Straßenraster: Kreuzung in der Mitte, Gehwegkacheln drumherum
            for (int i = -9; i <= 9; i++)
            for (int j = -9; j <= 9; j++)
            {
                var p = new Vector3(i * S, 0, j * S);
                bool inner = Mathf.Abs(i) <= 6 && Mathf.Abs(j) <= 6;
                if (i == 0 && j == 0) Place("CityRoads/road-crossroad-path", roads, p, 0, S, center: false);
                else if (j == 0) Place("CityRoads/road-straight", roads, p, 0, S, center: false);
                else if (i == 0) Place("CityRoads/road-straight", roads, p, 90, S, center: false);
                else if (inner) Place("CityRoads/tile-low", roads, p, 0, S, center: false);
            }

            float y = s_TileH;
            // NW: Geschäftsstraße
            Row(buildings, new[] { "building-skyscraper-a", "building-c", "building-e", "building-g" }, -1, +1, y);
            Col(buildings, new[] { "building-h", "building-b", "building-k" }, -1, +1, y);
            // SW: Geschäfte + Hochhaus-Ecke
            Row(buildings, new[] { "building-skyscraper-b", "building-d", "building-f", "building-i" }, -1, -1, y);
            Col(buildings, new[] { "building-j", "building-l", "building-m" }, -1, -1, y);
            // SE: Wohnhäuser mit Vorgärten
            float[] houseX = { 15f, 29f, 41f };
            string[] houses = { "building-type-c", "building-type-f", "building-type-k" };
            for (int k = 0; k < houseX.Length; k++)
            {
                Place("CitySuburban/" + houses[k], buildings, new Vector3(houseX[k], y, -15f), 180f, S);
                Place("CitySuburban/fence-1x3", props, new Vector3(houseX[k], y, -8.6f), 0f, S);
                Place("CitySuburban/tree-large", props, new Vector3(houseX[k] + 4.5f, y, -10f), k * 40f, S, false);
            }
            Place("CitySuburban/building-type-m", buildings, new Vector3(15f, y, -30f), 90f, S);
            Place("CitySuburban/building-type-p", buildings, new Vector3(15f, y, -42f), 90f, S);
            // NE neben der Bank: Parkplatz
            BoxMM(props, "ParkingLot", new Vector3(34f, y, 6f), new Vector3(44f, y + 0.03f, 30f), "roof", false);
            for (int k = 0; k < 4; k++)
                BoxMM(props, "ParkingLine", new Vector3(34.5f, y + 0.03f, 9f + k * 5.5f), new Vector3(43.5f, y + 0.04f, 9.15f + k * 5.5f), "white", false);
            Place("Cars/suv-luxury", props, new Vector3(39f, y, 11.8f), 90f, CS);
            Place("Cars/sedan-sports", props, new Vector3(39.5f, y, 17.3f), -90f, CS);
            Place("Cars/police", props, new Vector3(39f, y, 22.8f), 90f, CS);

            // Straßenlaternen
            foreach (float x in new[] { -40f, -24f, -8f, 36f })
                Instance(lamp, lamps, new Vector3(x, y, 5f), 0f);
            foreach (float x in new[] { -32f, -16f, 8f, 24f, 40f })
                Instance(lamp, lamps, new Vector3(x, y, -5f), 180f);
            foreach (float z in new[] { 16f, 32f, -16f, -32f })
            {
                Instance(lamp, lamps, new Vector3(5f, y, z), 90f);
                Instance(lamp, lamps, new Vector3(-5f, y, z + 8f), -90f);
            }
            // Ampeln + Schilder an der Kreuzung
            Place("CityRoads/traffic-light", props, new Vector3(4.9f, y, 4.9f), 180f, S, false);
            Place("CityRoads/traffic-light", props, new Vector3(-4.9f, y, -4.9f), 0f, S, false);
            Place("CityRoads/traffic-light", props, new Vector3(-4.9f, y, 4.9f), 90f, S, false);
            Place("CityRoads/traffic-light", props, new Vector3(4.9f, y, -4.9f), -90f, S, false);
            Place("CityRoads/road-sign-stop", props, new Vector3(-12f, y, 4.9f), 90f, S, false);

            // Bäume entlang der Straßen
            foreach (float x in new[] { -36f, -20f, -12f })
            {
                Place("CitySuburban/tree-large", props, new Vector3(x, y, 6.2f), x * 7f, S * 0.9f, false);
                Place("CitySuburban/tree-large", props, new Vector3(x + 4f, y, -6.2f), x * 3f, S * 0.9f, false);
            }
            foreach (float z in new[] { -24f, 24f, 40f })
                Place("CitySuburban/tree-small", props, new Vector3(-6.3f, y, z), z * 5f, S, false);
            Place("CitySuburban/tree-large", props, new Vector3(5.8f, y, 38f), 10f, S, false);
            Place("CitySuburban/tree-large", props, new Vector3(5.8f, y, 26f), 50f, S, false);

            // Café-Ecke (NW) mit Sonnenschirmen und Bänken
            foreach (float x in new[] { -20f, -23.5f, -27f })
                Place("CityCommercial/detail-parasol-a", props, new Vector3(x, y, 6.5f), 0f, S, false);
            Place("CitySuburban/planter", props, new Vector3(-30f, y, 6.8f), 0f, S);
            Place("CitySuburban/planter", props, new Vector3(-16.5f, y, 6.8f), 0f, S);
            Place("Furniture/bench", props, new Vector3(6.8f, y, 22f), 90f, 0.25f);
            Place("Furniture/bench", props, new Vector3(6.8f, y, 32f), 90f, 0.25f);

            // Baustelle (SE-Ecke) – Deckung für Räuber
            Place("CityRoads/construction-barrier", props, new Vector3(7f, y, -6.5f), 0f, S, false);
            Place("CityRoads/construction-barrier", props, new Vector3(10f, y, -6.5f), 0f, S, false);
            for (int k = 0; k < 4; k++)
                Place("CityRoads/construction-cone", props, new Vector3(6f + k * 1.4f, 0.02f, -3.3f), k * 20f, S, false);
            Place("CityRoads/construction-light", props, new Vector3(12f, y, -6.5f), 0f, S, false);

            // Autos am Straßenrand (Fluchtwagen der Räuber im SW)
            Place("Cars/van", props, new Vector3(-13f, 0.02f, -2.6f), 90f, CS).name = "GetawayVan";
            Place("Cars/sedan", props, new Vector3(-24f, 0.02f, -2.6f), 90f, CS);
            Place("Cars/taxi", props, new Vector3(-34f, 0.02f, -2.6f), 90f, CS);
            Place("Cars/suv", props, new Vector3(-20f, 0.02f, 2.6f), -90f, CS);
            Place("Cars/hatchback-sports", props, new Vector3(-38f, 0.02f, 2.6f), -90f, CS);
            Place("Cars/police", props, new Vector3(30f, 0.02f, 2.6f), -90f, CS);
            Place("Cars/delivery", props, new Vector3(2.6f, 0.02f, 22f), 0f, CS);
            Place("Cars/sedan", props, new Vector3(-2.6f, 0.02f, -22f), 180f, CS);
            Place("Cars/garbage-truck", props, new Vector3(-2.6f, 0.02f, 34f), 180f, CS);

            // Kulisse rundherum (nicht begehbar)
            var rnd = new System.Random(42);
            string[] low = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n" };
            for (int side = 0; side < 4; side++)
            for (float a = -60f; a <= 60f; a += 9f)
            {
                if (Mathf.Abs(a) < 7f) continue; // Straße freilassen
                bool tall = rnd.Next(4) == 0;
                string model = tall
                    ? "CityCommercial/building-skyscraper-" + "abcde"[rnd.Next(5)]
                    : "CityCommercial/low-detail-building-" + low[rnd.Next(low.Length)];
                float dist = 56f + rnd.Next(3) * 4f;
                Vector3 pos; float rot;
                switch (side)
                {
                    case 0: pos = new Vector3(a, 0, dist); rot = 0f; break;
                    case 1: pos = new Vector3(a, 0, -dist); rot = 180f; break;
                    case 2: pos = new Vector3(dist, 0, a); rot = 90f; break;
                    default: pos = new Vector3(-dist, 0, a); rot = -90f; break;
                }
                Place(model, backdrop, pos, rot, S, false);
            }

            SetStatic(city.gameObject, true);
        }

        /// <summary>Häuserzeile entlang der X-Straße (Quadrant sx/sz), Fronten zur Straße.</summary>
        static void Row(Transform parent, string[] models, int sx, int sz, float y)
        {
            for (int k = 0; k < models.Length; k++)
                Place("CityCommercial/" + models[k], parent, new Vector3(sx * (12f + k * 8.5f), y, sz * 12.5f),
                    sz > 0 ? 0f : 180f, S);
        }

        /// <summary>Häuserzeile entlang der Z-Straße.</summary>
        static void Col(Transform parent, string[] models, int sx, int sz, float y)
        {
            for (int k = 0; k < models.Length; k++)
                Place("CityCommercial/" + models[k], parent, new Vector3(sx * 12.5f, y, sz * (21f + k * 8.5f)),
                    sx > 0 ? 90f : -90f, S);
        }

        static void BuildBounds(Transform level)
        {
            var b = new GameObject("MapBounds").transform;
            b.SetParent(level, false);
            const float e = 45f, h = 40f;
            Bound(b, new Vector3(0, h / 2, e), new Vector3(2 * e, h, 1));
            Bound(b, new Vector3(0, h / 2, -e), new Vector3(2 * e, h, 1));
            Bound(b, new Vector3(e, h / 2, 0), new Vector3(1, h, 2 * e));
            Bound(b, new Vector3(-e, h / 2, 0), new Vector3(1, h, 2 * e));
        }

        static void Bound(Transform parent, Vector3 pos, Vector3 size)
        {
            var go = new GameObject("Bound");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.AddComponent<BoxCollider>().size = size;
        }

        static void BuildSpawns(Vector3 bankPos)
        {
            // Gerade Indizes = Räuber (draußen beim Fluchtwagen), ungerade = Wachen (in der Bank).
            // Host (ClientId 0) startet also draußen, der erste Client drinnen.
            var root = new GameObject("SpawnPoints").transform;
            var robbers = new[] { new Vector3(-12f, s_TileH, -6.5f), new Vector3(-14f, s_TileH, -6.8f),
                new Vector3(-16f, s_TileH, -6.5f), new Vector3(-18f, s_TileH, -6.8f) };
            var guards = new[] { new Vector3(5f, F, 11.8f), new Vector3(16f, F, 11.8f),
                new Vector3(10.5f, F, 11.8f), new Vector3(11.5f, F, 16.5f) };
            var target = bankPos + new Vector3(12f, 0, -2f);
            for (int i = 0; i < 8; i++)
            {
                bool robber = i % 2 == 0;
                var pos = robber ? robbers[i / 2] : bankPos + guards[i / 2];
                var sp = new GameObject($"Spawn_{i}_{(robber ? "Robber" : "Guard")}");
                sp.transform.SetParent(root);
                sp.transform.position = pos + Vector3.up * 0.05f;
                var look = robber ? target : bankPos + new Vector3(12f, 0, 0);
                look.y = sp.transform.position.y;
                sp.transform.rotation = Quaternion.LookRotation(look - sp.transform.position);
                var comp = sp.AddComponent<PlayerSpawnPoint>();
                var so = new SerializedObject(comp);
                so.FindProperty("index").intValue = i;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // ================================================================ Helfer

        struct Hole
        {
            public float a0, a1, y0, y1;
            public bool glass;
            public Hole(float a0, float a1, float y0, float y1, bool glass)
            { this.a0 = a0; this.a1 = a1; this.y0 = y0; this.y1 = y1; this.glass = glass; }
        }

        /// <summary>Wand entlang X (alongX) oder Z mit Öffnungen (Fenster mit Glas, Türen offen).</summary>
        static void Wall(Transform parent, string name, bool alongX, float from, float to, float fixedCoord, float thick,
            float y0, float y1, string mat, params Hole[] holes)
        {
            var w = new GameObject(name).transform;
            w.SetParent(parent, false);
            Vector3 V(float a, float y, float c) => alongX ? new Vector3(a, y, c) : new Vector3(c, y, a);
            float c0 = fixedCoord - thick / 2f, c1 = fixedCoord + thick / 2f;
            System.Array.Sort(holes, (p, q) => p.a0.CompareTo(q.a0));
            float cur = from;
            foreach (var h in holes)
            {
                if (h.a0 > cur) BoxMM(w, "Seg", V(cur, y0, c0), V(h.a0, y1, c1), mat);
                if (h.y0 > y0) BoxMM(w, "Below", V(h.a0, y0, c0), V(h.a1, h.y0, c1), mat);
                if (h.y1 < y1) BoxMM(w, "Above", V(h.a0, h.y1, c0), V(h.a1, y1, c1), mat);
                if (h.glass)
                {
                    BoxMM(w, "Glass", V(h.a0, h.y0, fixedCoord - 0.03f), V(h.a1, h.y1, fixedCoord + 0.03f), "glass");
                    BoxMM(w, "Sill", V(h.a0 - 0.15f, h.y0 - 0.1f, c0 - 0.15f), V(h.a1 + 0.15f, h.y0, c1 + 0.15f), "trim", false);
                    BoxMM(w, "Lintel", V(h.a0 - 0.15f, h.y1, c0 - 0.1f), V(h.a1 + 0.15f, h.y1 + 0.25f, c1 + 0.1f), "trim", false);
                    BoxMM(w, "Mullion", V((h.a0 + h.a1) / 2f - 0.04f, h.y0, fixedCoord - 0.06f),
                        V((h.a0 + h.a1) / 2f + 0.04f, h.y1, fixedCoord + 0.06f), "trim", false);
                }
                cur = Mathf.Max(cur, h.a1);
            }
            if (cur < to) BoxMM(w, "Seg", V(cur, y0, c0), V(to, y1, c1), mat);
        }

        static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, string mat, bool collider = true)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = center;
            g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = s_Mats[mat];
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        static GameObject BoxMM(Transform parent, string name, Vector3 a, Vector3 b, string mat, bool collider = true)
        {
            var min = Vector3.Min(a, b);
            var max = Vector3.Max(a, b);
            return Box(parent, name, (min + max) / 2f, max - min, mat, collider);
        }

        static GameObject Cyl(Transform parent, string name, Vector3 center, float radius, float height, string mat,
            bool collider = true, Vector3? euler = null)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = center;
            g.transform.localRotation = Quaternion.Euler(euler ?? Vector3.zero);
            g.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
            g.GetComponent<Renderer>().sharedMaterial = s_Mats[mat];
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        static Light PointLight(Transform parent, string name, Vector3 pos, Color color, float range, float intensity)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            var l = g.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.range = range;
            l.intensity = intensity;
            l.shadows = LightShadows.None;
            return l;
        }

        /// <summary>
        /// Kenney-Modell platzieren. center=true: Grundfläche wird auf pos zentriert und auf pos.y gestellt
        /// (die Kits haben unterschiedliche Pivots). collider=true: MeshCollider je Teilmesh.
        /// </summary>
        static GameObject Place(string model, Transform parent, Vector3 pos, float rotY, float scale,
            bool collider = true, bool center = true)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Kenney + model + ".fbx");
            if (asset == null) { Debug.LogWarning($"[Mockup] Modell fehlt: {model}"); return new GameObject("MISSING_" + model); }
            var g = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, rotY, 0);
            g.transform.localScale = Vector3.one * scale;
            if (center)
            {
                var b = WorldBounds(g);
                var target = parent != null ? parent.TransformPoint(pos) : pos;
                g.transform.position += target - new Vector3(b.center.x, b.min.y, b.center.z);
            }
            if (collider)
                foreach (var mf in g.GetComponentsInChildren<MeshFilter>())
                    mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
            return g;
        }

        static GameObject Instance(GameObject prefab, Transform parent, Vector3 pos, float rotY)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, rotY, 0);
            return g;
        }

        static Bounds WorldBounds(GameObject g)
        {
            var rs = g.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(g.transform.position, Vector3.zero);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        static float MeasureHeight(string model)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Kenney + model + ".fbx");
            var g = (GameObject)Object.Instantiate(asset);
            float h = WorldBounds(g).max.y;
            Object.DestroyImmediate(g);
            return h;
        }

        static GameObject SavePrefab(GameObject root, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabDir}/{name}.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        static void SetStatic(GameObject go, bool isStatic)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
                t.gameObject.isStatic = isStatic;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }

        // ---------------------------------------------------------------- Pixel-Schrift (klotzige 3D-Buchstaben)

        static readonly Dictionary<char, string[]> s_Glyphs = new Dictionary<char, string[]>
        {
            ['A'] = new[] { ".##.", "#..#", "####", "#..#", "#..#" },
            ['B'] = new[] { "###.", "#..#", "###.", "#..#", "###." },
            ['K'] = new[] { "#..#", "#.#.", "##..", "#.#.", "#..#" },
            ['N'] = new[] { "#..#", "##.#", "#.##", "#..#", "#..#" },
            ['T'] = new[] { "###", ".#.", ".#.", ".#.", ".#." },
            ['M'] = new[] { "#...#", "##.##", "#.#.#", "#...#", "#...#" },
            ['1'] = new[] { ".#.", "##.", ".#.", ".#.", "###" },
            ['2'] = new[] { "##.", "..#", ".#.", "#..", "###" },
            ['3'] = new[] { "##.", "..#", ".#.", "..#", "##." },
        };

        /// <summary>Text aus Würfeln, Unterkante mittig auf pos, Schrift zeigt nach -Z.</summary>
        static Transform PixelText(Transform parent, string name, string text, Vector3 pos, float px, float depth, string mat)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            int total = 0;
            foreach (char ch in text) total += s_Glyphs[ch][0].Length + 1;
            total -= 1;
            float x = -total * px / 2f;
            foreach (char ch in text)
            {
                var g = s_Glyphs[ch];
                for (int r = 0; r < 5; r++)
                {
                    string row = g[r];
                    int c = 0;
                    while (c < row.Length)
                    {
                        if (row[c] != '#') { c++; continue; }
                        int start = c;
                        while (c < row.Length && row[c] == '#') c++;
                        float y = (4 - r) * px;
                        Box(root, "px", new Vector3(x + (start + (c - start) / 2f) * px, y + px / 2f, 0),
                            new Vector3((c - start) * px, px, depth), mat, false);
                    }
                }
                x += (g[0].Length + 1) * px;
            }
            return root;
        }
    }
}
