using System.Collections.Generic;
using System.IO;
using Friendslop.Gameplay;
using TMPro;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.LowLevel;

namespace Friendslop.EditorTools.Mockup
{
    /// <summary>
    /// Baukasten für das Mockup: Materialien (mit CC0-Texturen), Boxen mit metergenauen UVs, Wände mit
    /// Fenstern/Türen, Lichter, 3D-Schrift (TextMeshPro), Kenney-Modelle, vernetzte Interaktions-Objekte.
    /// Konvention überall: lokale Koordinaten in Metern, Fronten zeigen nach -Z.
    /// </summary>
    public static class Kit
    {
        public const string Root = "Assets/_Project";
        public const string MatDir = Root + "/Art/Materials/Mockup";
        public const string MeshPath = Root + "/Art/Meshes/MockupMeshes.asset";
        public const string FontDir = Root + "/Art/Fonts";
        public const string PrefabDir = Root + "/Prefabs/Mockup";
        public const string Kenney = "Assets/ThirdParty/Kenney/";
        const string TexDir = "Assets/ThirdParty/ambientCG/";

        public const float CityScale = 8f;      // Straßenkacheln (1 Einheit = 8 m)
        public const float BuildingScale = 6f;  // Kenney-Häuser: ~2,6 m pro Stockwerk
        public const float FurnScale = 0.2f;    // Furniture-Kit: Küchenzeile 0,9 m, Bett 2,25 m
        public const float CarScale = 1.3f;     // Car-Kit: Limousine ~1,7 m hoch, 3,3 m lang

        static readonly Dictionary<string, Material> s_Mats = new Dictionary<string, Material>();
        static readonly Dictionary<string, Mesh> s_Meshes = new Dictionary<string, Mesh>();
        static readonly Dictionary<string, TMP_FontAsset> s_Fonts = new Dictionary<string, TMP_FontAsset>();
        static Mesh s_MeshContainer;

        // ================================================================ Setup

        public static void Begin()
        {
            EnsureFolder(MatDir);
            EnsureFolder(PrefabDir);
            EnsureFolder(Path.GetDirectoryName(MeshPath).Replace('\\', '/'));
            EnsureFolder(FontDir);
            s_Meshes.Clear();
            if (AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath) != null) AssetDatabase.DeleteAsset(MeshPath);
            s_MeshContainer = new Mesh { name = "MockupMeshes" };
            AssetDatabase.CreateAsset(s_MeshContainer, MeshPath);
            CreateMaterials();
            CreateFonts();
        }

        public static void End() => AssetDatabase.SaveAssets();

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // ================================================================ Materialien

        public static Material M(string name)
        {
            if (s_Mats.TryGetValue(name, out var m)) return m;
            Debug.LogWarning($"[Mockup] Material fehlt: {name}");
            return s_Mats["white"];
        }

        static void CreateMaterials()
        {
            s_Mats.Clear();
            // --- Texturierte Oberflächen (Kachelgröße in Metern)
            Tex("marble", "Marble006", 1.6f, new Color(1f, 0.98f, 0.95f), 0.8f);
            Tex("marbleDark", "Marble006", 1.6f, new Color(0.28f, 0.30f, 0.34f), 0.8f);
            Tex("parquet", "WoodFloor041", 2.2f, new Color(1f, 0.95f, 0.9f), 0.3f);
            Tex("wood", "Wood049", 1.4f, new Color(0.75f, 0.55f, 0.42f), 0.45f);
            Tex("woodDark", "Wood049", 1.4f, new Color(0.42f, 0.28f, 0.2f), 0.5f);
            Tex("woodLight", "Wood049", 1.4f, new Color(1f, 0.9f, 0.78f), 0.4f);
            Tex("tiles", "Tiles074", 1.2f, Color.white, 0.75f);
            Tex("tilesWall", "Tiles141", 1.0f, new Color(0.92f, 0.97f, 1f), 0.8f);
            Tex("bricks", "Bricks105", 2.4f, new Color(1f, 0.92f, 0.86f), 0.1f);
            Tex("bricksDark", "Bricks105", 2.4f, new Color(0.62f, 0.55f, 0.55f), 0.1f);
            Tex("plaster", "Plaster001", 2.5f, new Color(0.97f, 0.95f, 0.9f), 0.15f);
            Tex("plasterWarm", "Plaster001", 2.5f, new Color(0.98f, 0.86f, 0.68f), 0.15f);
            Tex("plasterSage", "Plaster001", 2.5f, new Color(0.72f, 0.82f, 0.7f), 0.15f);
            Tex("plasterRose", "Plaster001", 2.5f, new Color(0.95f, 0.76f, 0.72f), 0.15f);
            Tex("plasterBlue", "Plaster001", 2.5f, new Color(0.7f, 0.8f, 0.92f), 0.15f);
            Tex("plasterOchre", "Plaster001", 2.5f, new Color(0.93f, 0.78f, 0.5f), 0.15f);
            Tex("stone", "Concrete034", 2.5f, new Color(0.98f, 0.9f, 0.76f), 0.2f);
            Tex("stoneDark", "Concrete034", 2.5f, new Color(0.7f, 0.62f, 0.52f), 0.2f);
            Tex("concrete", "Concrete034", 2.5f, new Color(0.78f, 0.78f, 0.76f), 0.15f);
            Tex("wallpaper", "Wallpaper001A", 1.2f, new Color(1f, 0.97f, 0.92f), 0.1f);
            Tex("wallpaperGreen", "Wallpaper001A", 1.2f, new Color(0.75f, 0.9f, 0.78f), 0.1f);
            Tex("carpet", "Carpet014", 1.5f, new Color(0.75f, 0.2f, 0.2f), 0.05f);
            Tex("carpetBlue", "Carpet014", 1.5f, new Color(0.35f, 0.45f, 0.7f), 0.05f);
            Tex("carpetGrey", "Carpet014", 1.5f, new Color(0.6f, 0.6f, 0.62f), 0.05f);
            Tex("fabric", "Fabric048", 0.8f, new Color(0.85f, 0.75f, 0.65f), 0.1f);
            Tex("fabricGreen", "Fabric048", 0.8f, new Color(0.45f, 0.62f, 0.5f), 0.1f);
            Tex("metalPlate", "Metal032", 1.5f, new Color(0.7f, 0.72f, 0.75f), 0.6f, 0.8f);

            // --- Einfarbig
            Flat("trim", new Color(0.96f, 0.94f, 0.89f), 0.25f);
            Flat("white", new Color(0.95f, 0.95f, 0.95f), 0.4f);
            Flat("black", new Color(0.06f, 0.06f, 0.07f), 0.45f);
            Flat("roof", new Color(0.38f, 0.39f, 0.43f), 0.15f);
            Flat("roofTiles", new Color(0.62f, 0.27f, 0.2f), 0.25f);
            Flat("brass", new Color(1f, 0.78f, 0.36f), 0.8f, 0.95f);
            Flat("gold", new Color(1f, 0.77f, 0.25f), 0.9f, 1f, new Color(0.22f, 0.14f, 0.02f));
            Flat("silver", new Color(0.9f, 0.92f, 0.95f), 0.9f, 1f);
            Flat("steel", new Color(0.62f, 0.65f, 0.7f), 0.65f, 0.8f);
            Flat("steelDark", new Color(0.24f, 0.26f, 0.3f), 0.55f, 0.6f);
            Flat("chrome", new Color(0.85f, 0.87f, 0.9f), 0.95f, 1f);
            Flat("money", new Color(0.47f, 0.7f, 0.45f), 0.25f);
            Flat("moneyBand", new Color(0.97f, 0.92f, 0.76f), 0.2f);
            Flat("velvet", new Color(0.35f, 0.08f, 0.16f), 0.15f);
            Flat("velvetBlue", new Color(0.1f, 0.14f, 0.32f), 0.15f);
            Flat("teal", new Color(0.12f, 0.58f, 0.6f), 0.35f);
            Flat("tealDark", new Color(0.07f, 0.35f, 0.38f), 0.35f);
            Flat("red", new Color(0.78f, 0.16f, 0.14f), 0.4f);
            Flat("yellow", new Color(0.98f, 0.78f, 0.2f), 0.4f);
            Flat("orange", new Color(0.96f, 0.5f, 0.15f), 0.4f);
            Flat("pink", new Color(0.97f, 0.62f, 0.72f), 0.5f);
            Flat("green", new Color(0.3f, 0.62f, 0.32f), 0.3f);
            Flat("blue", new Color(0.22f, 0.42f, 0.78f), 0.4f);
            Flat("purple", new Color(0.5f, 0.3f, 0.7f), 0.4f);
            Flat("cream", new Color(0.98f, 0.93f, 0.8f), 0.3f);
            Flat("chalkboard", new Color(0.13f, 0.17f, 0.15f), 0.1f);
            Flat("grass", new Color(0.42f, 0.6f, 0.3f), 0.05f);
            Flat("soil", new Color(0.32f, 0.24f, 0.17f), 0.05f);
            Flat("leaf", new Color(0.3f, 0.55f, 0.28f), 0.2f);
            Flat("asphalt", new Color(0.32f, 0.33f, 0.36f), 0.2f);
            Flat("canvasBlue", new Color(0.28f, 0.45f, 0.72f), 0.1f);
            Flat("canvasSunset", new Color(0.95f, 0.55f, 0.35f), 0.1f);
            Flat("canvasGreen", new Color(0.35f, 0.6f, 0.45f), 0.1f);
            Flat("rubber", new Color(0.08f, 0.08f, 0.08f), 0.2f);
            Flat("plastic", new Color(0.9f, 0.9f, 0.88f), 0.55f);

            // --- Glas
            Flat("sidewalk", new Color(0.66f, 0.66f, 0.74f), 0.2f);
            Flat("water", new Color(0.18f, 0.26f, 0.2f), 0.95f, 0f, new Color(0.02f, 0.05f, 0.03f));
            Flat("rubble", new Color(0.55f, 0.52f, 0.48f), 0.1f);
            Flat("graffiti", new Color(1f, 0.3f, 0.7f), 0.3f);
            Flat("emergency", new Color(1f, 0.2f, 0.1f), 0.5f, 0f, new Color(2f, 0.2f, 0.1f));
            Flat("carGlass", new Color(0.06f, 0.08f, 0.11f), 0.95f, 0.5f);
            Flat("glass", new Color(0.72f, 0.86f, 0.95f, 0.1f), 0.86f, 0f, null, true);
            Flat("glassTint", new Color(0.45f, 0.6f, 0.7f, 0.3f), 0.88f, 0f, null, true);

            // --- Leuchtend (HDR-Emission → Bloom)
            Flat("lampGlow", new Color(1f, 0.93f, 0.8f), 0.5f, 0f, new Color(2.4f, 1.9f, 1.3f));
            Flat("lampOff", new Color(0.85f, 0.83f, 0.8f), 0.5f);
            Flat("lampCold", new Color(0.9f, 0.97f, 1f), 0.5f, 0f, new Color(1.8f, 2.1f, 2.4f));
            Flat("windowWarm", new Color(1f, 0.82f, 0.55f), 0.2f, 0f, new Color(1.3f, 0.85f, 0.45f));
            Flat("windowDim", new Color(0.35f, 0.38f, 0.45f), 0.6f);
            Flat("curtain", new Color(0.92f, 0.78f, 0.58f), 0.1f, 0f, new Color(0.55f, 0.36f, 0.18f));
            Flat("screen", new Color(0.3f, 0.7f, 1f), 0.9f, 0f, new Color(0.6f, 1.5f, 2.4f));
            Flat("screenOff", new Color(0.04f, 0.05f, 0.06f), 0.9f);
            Flat("tvScreen", new Color(0.5f, 0.6f, 0.8f), 0.9f, 0f, new Color(1.2f, 1.4f, 1.8f));
            Flat("signGlow", new Color(1f, 0.85f, 0.5f), 0.5f, 0f, new Color(3f, 2.1f, 0.8f));
            Flat("neonPink", new Color(1f, 0.3f, 0.6f), 0.5f, 0f, new Color(4f, 0.6f, 1.8f));
            Flat("neonCyan", new Color(0.3f, 1f, 1f), 0.5f, 0f, new Color(0.5f, 3.2f, 3.6f));
            Flat("alarmOn", new Color(1f, 0.15f, 0.1f), 0.5f, 0f, new Color(6f, 0.4f, 0.2f));
            Flat("alarmOff", new Color(0.5f, 0.1f, 0.08f), 0.5f);
            Flat("ledRed", new Color(1f, 0.15f, 0.1f), 0.5f, 0f, new Color(3f, 0.2f, 0.1f));
            Flat("ledGreen", new Color(0.2f, 1f, 0.3f), 0.5f, 0f, new Color(0.3f, 3f, 0.4f));
            Flat("sigRed", new Color(1f, 0.1f, 0.05f), 0.6f, 0f, new Color(7f, 0.5f, 0.2f));
            Flat("sigYellow", new Color(1f, 0.75f, 0.1f), 0.6f, 0f, new Color(6f, 3.6f, 0.3f));
            Flat("sigGreen", new Color(0.2f, 1f, 0.5f), 0.6f, 0f, new Color(0.4f, 6f, 2f));
            Flat("sigOff", new Color(0.1f, 0.1f, 0.1f), 0.7f);
            Flat("headlight", new Color(1f, 0.97f, 0.85f), 0.8f, 0f, new Color(4f, 3.8f, 3f));
            Flat("taillight", new Color(0.9f, 0.1f, 0.08f), 0.8f, 0f, new Color(3f, 0.2f, 0.1f));
            Flat("fridgeGlow", new Color(0.9f, 0.97f, 1f), 0.5f, 0f, new Color(1.4f, 1.7f, 2f));
            Flat("adPanel", new Color(1f, 0.95f, 0.85f), 0.3f, 0f, new Color(1.6f, 1.5f, 1.3f));
            Flat("gem", new Color(0.4f, 0.9f, 1f), 0.95f, 0.2f, new Color(0.3f, 1.2f, 1.6f));
            Flat("gemRed", new Color(1f, 0.2f, 0.3f), 0.95f, 0.2f, new Color(1.4f, 0.1f, 0.2f));

            // Autolack: Kenney-Colormap mit Glanz
            var carSrc = AssetDatabase.LoadAssetAtPath<Texture2D>(Kenney + "Cars/Textures/colormap.png");
            var car = Flat("carPaint", Color.white, 0.78f, 0.15f);
            if (carSrc != null) car.SetTexture("_BaseMap", carSrc);
        }

        static Material GetOrCreate(string name)
        {
            string path = $"{MatDir}/M_{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shaderKeywords = new string[0];
            mat.enableInstancing = true; // viele gleiche Meshes (Boxen, Möbel) → weniger Draw Calls
            return mat;
        }

        static Material Flat(string name, Color color, float smooth, float metal = 0f, Color? emission = null,
            bool transparent = false)
        {
            var mat = GetOrCreate(name);
            mat.SetTexture("_BaseMap", null);
            mat.SetTexture("_BumpMap", null);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", metal);
            mat.SetColor("_EmissionColor", Color.black);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            mat.SetFloat("_Surface", transparent ? 1f : 0f);
            if (transparent)
            {
                mat.SetFloat("_Blend", 0f);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_ZWrite", 0f);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent;
            }
            else
            {
                mat.SetOverrideTag("RenderType", "Opaque");
                mat.SetFloat("_SrcBlend", (float)BlendMode.One);
                mat.SetFloat("_DstBlend", (float)BlendMode.Zero);
                mat.SetFloat("_ZWrite", 1f);
                mat.renderQueue = -1;
            }
            EditorUtility.SetDirty(mat);
            s_Mats[name] = mat;
            return mat;
        }

        static void Tex(string name, string texId, float tileMeters, Color tint, float smooth, float metal = 0f)
        {
            var mat = Flat(name, tint, smooth, metal);
            var color = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}{texId}/{texId}_1K-JPG_Color.jpg");
            string nPath = $"{TexDir}{texId}/{texId}_1K-JPG_NormalGL.jpg";
            var imp = AssetImporter.GetAtPath(nPath) as TextureImporter;
            if (imp != null && imp.textureType != TextureImporterType.NormalMap)
            {
                imp.textureType = TextureImporterType.NormalMap;
                imp.SaveAndReimport();
            }
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(nPath);
            if (color == null) { Debug.LogWarning($"[Mockup] Textur fehlt: {texId}"); return; }
            mat.SetTexture("_BaseMap", color);
            var scale = new Vector2(1f / tileMeters, 1f / tileMeters);
            mat.SetTextureScale("_BaseMap", scale);
            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.SetTextureScale("_BumpMap", scale);
                mat.SetFloat("_BumpScale", 0.8f);
                mat.EnableKeyword("_NORMALMAP");
            }
            EditorUtility.SetDirty(mat);
        }

        // ================================================================ Boxen mit Meter-UVs

        /// <summary>Würfel-Mesh mit UVs in Metern → Texturen kacheln überall gleich groß.</summary>
        static Mesh BoxMesh(Vector3 size)
        {
            string key = $"{size.x:F2}_{size.y:F2}_{size.z:F2}";
            if (s_Meshes.TryGetValue(key, out var mesh)) return mesh;
            var h = size * 0.5f;
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            void Face(Vector3 normal, Vector3 u, Vector3 w, float su, float sw)
            {
                int i = v.Count;
                var c = Vector3.Scale(normal, h);
                var du = Vector3.Scale(u, h); var dw = Vector3.Scale(w, h);
                v.Add(c - du - dw); v.Add(c + du - dw); v.Add(c + du + dw); v.Add(c - du + dw);
                for (int k = 0; k < 4; k++) n.Add(normal);
                uv.Add(new Vector2(0, 0)); uv.Add(new Vector2(su, 0)); uv.Add(new Vector2(su, sw)); uv.Add(new Vector2(0, sw));
                // Unity: sichtbare Seite = cross(b-a, c-a). Wicklung so wählen, dass sie nach außen zeigt.
                if (Vector3.Dot(Vector3.Cross(u, w), normal) > 0) tri.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
                else tri.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
            }
            Face(Vector3.right, Vector3.back, Vector3.up, size.z, size.y);
            Face(Vector3.left, Vector3.forward, Vector3.up, size.z, size.y);
            Face(Vector3.up, Vector3.right, Vector3.forward, size.x, size.z);
            Face(Vector3.down, Vector3.right, Vector3.back, size.x, size.z);
            Face(Vector3.forward, Vector3.left, Vector3.up, size.x, size.y);
            Face(Vector3.back, Vector3.right, Vector3.up, size.x, size.y);
            mesh = new Mesh { name = "Box_" + key };
            mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            AssetDatabase.AddObjectToAsset(mesh, s_MeshContainer);
            s_Meshes[key] = mesh;
            return mesh;
        }

        /// <summary>RenderTexture als Asset (für Überwachungskameras).</summary>
        public static RenderTexture RenderTex(string name, int w, int h)
        {
            EnsureFolder(Root + "/Art/RenderTextures");
            string path = $"{Root}/Art/RenderTextures/{name}.renderTexture";
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (rt == null)
            {
                rt = new RenderTexture(w, h, 16, RenderTextureFormat.ARGB32) { name = name };
                AssetDatabase.CreateAsset(rt, path);
            }
            return rt;
        }

        /// <summary>Unlit-Material mit Textur (Monitore).</summary>
        public static Material UnlitMat(string name, Texture tex)
        {
            string path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, path); }
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", new Color(0.85f, 0.95f, 0.85f));
            EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>Selbst erzeugtes Mesh dauerhaft speichern (sonst geht es beim Speichern von Prefab/Szene verloren).</summary>
        public static void SaveMesh(Mesh m) => AssetDatabase.AddObjectToAsset(m, s_MeshContainer);

        public static GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, string mat,
            bool collider = true)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = center;
            g.AddComponent<MeshFilter>().sharedMesh = BoxMesh(size);
            var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = M(mat);
            if (mat == "glass" || mat == "glassTint") r.shadowCastingMode = ShadowCastingMode.Off;
            if (collider) g.AddComponent<BoxCollider>().size = size;
            return g;
        }

        public static GameObject BoxMM(Transform parent, string name, Vector3 a, Vector3 b, string mat, bool collider = true)
        {
            var min = Vector3.Min(a, b);
            var max = Vector3.Max(a, b);
            return Box(parent, name, (min + max) / 2f, max - min, mat, collider);
        }

        public static GameObject Cyl(Transform parent, string name, Vector3 center, float radius, float height,
            string mat, bool collider = true, Vector3? euler = null)
        {
            return Prim(PrimitiveType.Cylinder, parent, name, center, new Vector3(radius * 2f, height / 2f, radius * 2f), mat, collider, euler);
        }

        public static GameObject Sphere(Transform parent, string name, Vector3 center, Vector3 size, string mat, bool collider = false)
        {
            return Prim(PrimitiveType.Sphere, parent, name, center, size, mat, collider, null);
        }

        static GameObject Prim(PrimitiveType type, Transform parent, string name, Vector3 center, Vector3 scale,
            string mat, bool collider, Vector3? euler)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = center;
            g.transform.localRotation = Quaternion.Euler(euler ?? Vector3.zero);
            g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = M(mat);
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        public static Transform Group(Transform parent, string name, Vector3 pos, float rotY = 0f)
        {
            var g = new GameObject(name).transform;
            g.SetParent(parent, false);
            g.localPosition = pos;
            g.localRotation = Quaternion.Euler(0, rotY, 0);
            return g;
        }

        // ================================================================ Wände

        public enum HoleKind { Window, Door, Shop, Open }

        public struct Hole
        {
            public float a0, a1, y0, y1;
            public HoleKind kind;
            public Hole(float a0, float a1, float y0, float y1, HoleKind kind)
            { this.a0 = a0; this.a1 = a1; this.y0 = y0; this.y1 = y1; this.kind = kind; }
        }

        public static Hole Win(float a0, float a1, float y0, float y1) => new Hole(a0, a1, y0, y1, HoleKind.Window);
        public static Hole Shop(float a0, float a1, float y0, float y1) => new Hole(a0, a1, y0, y1, HoleKind.Shop);
        public static Hole DoorHole(float a0, float a1, float y0, float y1) => new Hole(a0, a1, y0, y1, HoleKind.Door);
        public static Hole Opening(float a0, float a1, float y0, float y1) => new Hole(a0, a1, y0, y1, HoleKind.Open);

        /// <summary>
        /// Wand entlang X (alongX) bzw. Z mit Öffnungen. innerMat = Kern + Innenseite, outerMat = Fassadenhaut auf
        /// der Seite outerSign (+1/-1 entlang der Normalen; 0 = keine Haut, z. B. Innenwände).
        /// </summary>
        public static Transform Wall(Transform parent, string name, bool alongX, float from, float to, float fixedC,
            float thick, float y0, float y1, string innerMat, string outerMat = null, int outerSign = 0,
            params Hole[] holes)
        {
            var w = new GameObject(name).transform;
            w.SetParent(parent, false);
            Vector3 V(float a, float y, float c) => alongX ? new Vector3(a, y, c) : new Vector3(c, y, a);
            System.Array.Sort(holes, (p, q) => p.a0.CompareTo(q.a0));
            float c0 = fixedC - thick / 2f, c1 = fixedC + thick / 2f;

            void Slab(string mat, float s0, float s1, bool col)
            {
                float cur = from;
                foreach (var h in holes)
                {
                    if (h.a0 > cur) BoxMM(w, "Seg", V(cur, y0, s0), V(h.a0, y1, s1), mat, col);
                    if (h.y0 > y0) BoxMM(w, "Below", V(h.a0, y0, s0), V(h.a1, h.y0, s1), mat, col);
                    if (h.y1 < y1) BoxMM(w, "Above", V(h.a0, h.y1, s0), V(h.a1, y1, s1), mat, col);
                    cur = Mathf.Max(cur, h.a1);
                }
                if (cur < to) BoxMM(w, "Seg", V(cur, y0, s0), V(to, y1, s1), mat, col);
            }

            Slab(innerMat, c0, c1, true);
            if (outerMat != null && outerSign != 0)
            {
                float s0 = outerSign > 0 ? c1 : c0 - 0.03f;
                float s1 = outerSign > 0 ? c1 + 0.03f : c0;
                Slab(outerMat, s0, s1, false);
            }

            foreach (var h in holes)
            {
                float mid = (h.a0 + h.a1) / 2f;
                float fo = outerSign >= 0 ? c1 + 0.04f : c0 - 0.04f;  // Außenseite
                switch (h.kind)
                {
                    case HoleKind.Window:
                    case HoleKind.Shop:
                        bool shop = h.kind == HoleKind.Shop;
                        BoxMM(w, "Glass", V(h.a0, h.y0, fixedC - 0.02f), V(h.a1, h.y1, fixedC + 0.02f), "glass");
                        string fm = shop ? "steelDark" : "white";
                        float ft = 0.07f;
                        BoxMM(w, "Frame_B", V(h.a0, h.y0, c0 - 0.02f), V(h.a1, h.y0 + ft, c1 + 0.02f), fm, false);
                        BoxMM(w, "Frame_T", V(h.a0, h.y1 - ft, c0 - 0.02f), V(h.a1, h.y1, c1 + 0.02f), fm, false);
                        BoxMM(w, "Frame_L", V(h.a0, h.y0, c0 - 0.02f), V(h.a0 + ft, h.y1, c1 + 0.02f), fm, false);
                        BoxMM(w, "Frame_R", V(h.a1 - ft, h.y0, c0 - 0.02f), V(h.a1, h.y1, c1 + 0.02f), fm, false);
                        if (!shop || h.a1 - h.a0 > 3f)
                        {
                            int n = shop ? Mathf.Max(1, Mathf.RoundToInt((h.a1 - h.a0) / 2.2f) - 1) : 1;
                            for (int k = 1; k <= n; k++)
                            {
                                float m = Mathf.Lerp(h.a0, h.a1, k / (float)(n + 1));
                                BoxMM(w, "Mullion", V(m - 0.03f, h.y0, fixedC - 0.04f), V(m + 0.03f, h.y1, fixedC + 0.04f), fm, false);
                            }
                            if (!shop)
                                BoxMM(w, "Transom", V(h.a0, h.y1 - (h.y1 - h.y0) * 0.3f - 0.03f, fixedC - 0.04f),
                                    V(h.a1, h.y1 - (h.y1 - h.y0) * 0.3f + 0.03f, fixedC + 0.04f), fm, false);
                        }
                        if (outerSign != 0)
                        {
                            float so = outerSign > 0 ? c1 : c0;
                            float sd = outerSign > 0 ? 0.14f : -0.14f;
                            BoxMM(w, "Sill", V(h.a0 - 0.08f, h.y0 - 0.06f, so), V(h.a1 + 0.08f, h.y0 + 0.02f, so + sd), "stoneDark", false);
                            if (!shop)
                                BoxMM(w, "Lintel", V(h.a0 - 0.1f, h.y1, so), V(h.a1 + 0.1f, h.y1 + 0.16f, so + sd * 0.6f), "trim", false);
                        }
                        break;
                    case HoleKind.Door:
                        float jt = 0.08f;
                        BoxMM(w, "Jamb_L", V(h.a0 - jt, h.y0, c0 - 0.03f), V(h.a0, h.y1 + jt, c1 + 0.03f), "trim", false);
                        BoxMM(w, "Jamb_R", V(h.a1, h.y0, c0 - 0.03f), V(h.a1 + jt, h.y1 + jt, c1 + 0.03f), "trim", false);
                        BoxMM(w, "Header", V(h.a0, h.y1, c0 - 0.03f), V(h.a1, h.y1 + jt, c1 + 0.03f), "trim", false);
                        break;
                }
            }
            return w;
        }

        // ================================================================ Licht

        public static Light Spot(Transform parent, string name, Vector3 pos, Vector3 euler, Color color, float range,
            float angle, float intensity, bool shadows = true, int tier = 0)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(euler);
            var l = g.AddComponent<Light>();
            l.type = LightType.Spot;
            l.color = color;
            l.range = range;
            l.spotAngle = angle;
            l.innerSpotAngle = angle * 0.45f;
            l.intensity = intensity;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            l.shadowNearPlane = 0.1f;
            // Schattenauflösung: 0 = niedrig, 1 = mittel, 2 = hoch (Property ist read-only → serialisiert setzen)
            var data = l.GetUniversalAdditionalLightData();
            var dso = new SerializedObject(data);
            var tierProp = dso.FindProperty("m_AdditionalLightsShadowResolutionTier");
            if (tierProp != null) { tierProp.intValue = tier; dso.ApplyModifiedPropertiesWithoutUndo(); }
            return l;
        }

        public static Light Point(Transform parent, string name, Vector3 pos, Color color, float range, float intensity)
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

        /// <summary>Faktor für alle Innenraum-Lampen (Spots verlieren mit Abstand² stark an Helligkeit).</summary>
        public const float InteriorBoost = 3f;

        public static readonly Color Warm = new Color(1f, 0.82f, 0.62f);
        public static readonly Color WarmWhite = new Color(1f, 0.9f, 0.78f);
        public static readonly Color Cold = new Color(0.86f, 0.94f, 1f);

        /// <summary>Deckenleuchte: Leuchtkörper + Spot nach unten (mit Schatten → kein Durchscheinen durch Wände).</summary>
        public static (Light light, Renderer glow) CeilingLight(Transform parent, Vector3 ceilingPos, Color color,
            float intensity, float range = 7f, bool round = true, bool shadows = true)
        {
            Renderer glow;
            if (round)
            {
                Cyl(parent, "LampBase", ceilingPos + Vector3.down * 0.03f, 0.28f, 0.05f, "white", false);
                glow = Sphere(parent, "LampGlow", ceilingPos + Vector3.down * 0.1f, new Vector3(0.45f, 0.16f, 0.45f), "lampGlow").GetComponent<Renderer>();
            }
            else
            {
                Box(parent, "LampRim", ceilingPos + Vector3.down * 0.04f, new Vector3(1.3f, 0.06f, 0.35f), "white", false);
                glow = Box(parent, "LampGlow", ceilingPos + Vector3.down * 0.08f, new Vector3(1.2f, 0.04f, 0.25f), "lampGlow", false).GetComponent<Renderer>();
            }
            glow.shadowCastingMode = ShadowCastingMode.Off;
            var l = Spot(parent, "CeilingLight", ceilingPos + Vector3.down * 0.15f, new Vector3(90, 0, 0), color, range * 1.3f, 150f, intensity * InteriorBoost, shadows);
            // Schwaches Fülllicht nach oben → Decke/Wände nicht pechschwarz (simuliert indirektes Licht)
            var fill = Point(l.transform, "Fill", new Vector3(0, 0, -0.5f), color, 4.5f, 0.45f * intensity);
            fill.transform.localPosition = new Vector3(0, 0, 0.45f); // lokal +Z = nach unten
            return (l, glow);
        }

        /// <summary>Pendelleuchte (Café, Esstisch) mit Kabel.</summary>
        public static (Light light, Renderer glow) Pendant(Transform parent, Vector3 ceilingPos, float drop, Color color,
            float intensity, string shadeMat = "black")
        {
            Cyl(parent, "Cable", ceilingPos + Vector3.down * drop / 2f, 0.008f, drop, "black", false);
            var shadePos = ceilingPos + Vector3.down * drop;
            Cyl(parent, "Shade", shadePos, 0.2f, 0.18f, shadeMat, false);
            var glow = Sphere(parent, "Bulb", shadePos + Vector3.down * 0.1f, Vector3.one * 0.12f, "lampGlow").GetComponent<Renderer>();
            glow.shadowCastingMode = ShadowCastingMode.Off;
            var l = Spot(parent, "PendantLight", shadePos + Vector3.down * 0.12f, new Vector3(90, 0, 0), color, 6f, 120f, intensity * InteriorBoost, false);
            Point(l.transform, "Fill", Vector3.zero, color, 3.5f, 0.35f * intensity);
            return (l, glow);
        }

        // ================================================================ Schrift (TextMeshPro)

        static void CreateFonts()
        {
            s_Fonts.Clear();
            Font("serif", "Assets/ThirdParty/Fonts/Cinzel.ttf");
            Font("sans", "Assets/ThirdParty/Fonts/BebasNeue-Regular.ttf");
            Font("script", "Assets/ThirdParty/Fonts/Pacifico-Regular.ttf");
        }

        static void Font(string key, string ttfPath)
        {
            string assetPath = $"{FontDir}/TMP_{key}.asset";
            var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (fa == null)
            {
                var font = AssetDatabase.LoadAssetAtPath<UnityEngine.Font>(ttfPath);
                if (font == null) { Debug.LogWarning($"[Mockup] Font fehlt: {ttfPath}"); return; }
                fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
                    AtlasPopulationMode.Dynamic, false);
                fa.name = "TMP_" + key;
                AssetDatabase.CreateAsset(fa, assetPath);
                fa.material.name = fa.name + " Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
                fa.atlasTexture.name = fa.name + " Atlas";
                AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
                fa.TryAddCharacters(" ABCDEFGHIJKLMNOPQRSTUVWXYZÄÖÜabcdefghijklmnopqrstuvwxyzäöüß0123456789.,:;-–+$€&!?'\"/()#%*@", out _);
                EditorUtility.SetDirty(fa);
                AssetDatabase.SaveAssets();
            }
            s_Fonts[key] = fa;
        }

        /// <summary>
        /// 3D-Text (TextMeshPro), lesbar von -Z. depth > 0 erzeugt eine "Extrusion" aus dunkleren Kopien →
        /// wirkt wie echte Metall-/Leuchtbuchstaben.
        /// </summary>
        public static TextMeshPro Text(Transform parent, string name, string text, Vector3 pos, float height,
            Color color, string font = "sans", float depth = 0f, Color? sideColor = null, float rotY = 0f,
            TextAlignmentOptions align = TextAlignmentOptions.Center, float maxWidth = 30f)
        {
            var root = Group(parent, name, pos, rotY);
            TextMeshPro front = null;
            int layers = depth > 0f ? Mathf.Clamp(Mathf.CeilToInt(depth / 0.012f), 2, 10) : 0;
            for (int i = layers; i >= 0; i--)
            {
                var g = new GameObject(i == 0 ? "Face" : "Side" + i);
                g.transform.SetParent(root, false);
                g.transform.localPosition = new Vector3(0, 0, i * depth / Mathf.Max(1, layers));
                var tmp = g.AddComponent<TextMeshPro>();
                if (s_Fonts.TryGetValue(font, out var fa)) tmp.font = fa;
                tmp.text = text;
                tmp.fontSize = height * 10f;   // TMP 3D: fontSize 10 ≈ 1 m Zeilenhöhe
                tmp.alignment = align;
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
                tmp.rectTransform.sizeDelta = new Vector2(maxWidth, height * 1.6f);
                tmp.color = i == 0 ? color : (sideColor ?? color * 0.55f);
                tmp.GetComponent<MeshRenderer>().shadowCastingMode = i == layers && depth > 0 ? ShadowCastingMode.On : ShadowCastingMode.Off;
                if (i == 0) front = tmp;
            }
            return front;
        }

        // ================================================================ Kenney-Modelle

        /// <summary>
        /// Kenney-Modell platzieren. center=true: Grundfläche wird auf pos zentriert (Kits haben verschiedene
        /// Pivots), Unterkante auf pos.y. collider: MeshCollider je Teilmesh.
        /// </summary>
        public static GameObject Place(string model, Transform parent, Vector3 pos, float rotY, float scale,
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

        public static GameObject Furn(string model, Transform parent, Vector3 pos, float rotY, bool collider = true, float scale = 1f)
            => Place("Furniture/" + model, parent, pos, rotY, FurnScale * scale, collider);

        public static Bounds WorldBounds(GameObject g)
        {
            var rs = g.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(g.transform.position, Vector3.zero);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        public static GameObject Instance(GameObject prefab, Transform parent, Vector3 pos, float rotY)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, rotY, 0);
            return g;
        }

        public static GameObject SavePrefab(GameObject root, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabDir}/{name}.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        public static void SetStatic(GameObject go, bool isStatic)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
                t.gameObject.isStatic = isStatic;
        }

        /// <summary>Statisch markieren, aber alles Bewegliche (Türen, Loot, Geräte, Verkehr) auslassen.</summary>
        public static void SetStaticSmart(GameObject root)
        {
            SetStatic(root, true);
            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                if (mb is Interactable || mb is AutoDoor || mb is AlarmSystem || mb is TrafficCar || mb is Spinner ||
                    mb is Sway || mb is BirdFlock || mb is ClockHands || mb is TrafficSignal)
                    SetStatic(mb.gameObject, false);
        }

        // ================================================================ Komponenten setzen

        /// <summary>Serialisierte Felder per Name setzen (auch private [SerializeField]).</summary>
        public static T Set<T>(T comp, params (string field, object value)[] values) where T : Component
        {
            var so = new SerializedObject(comp);
            foreach (var (field, value) in values)
            {
                var p = so.FindProperty(field);
                if (p == null) { Debug.LogWarning($"[Mockup] {typeof(T).Name}.{field} nicht gefunden"); continue; }
                switch (value)
                {
                    case float f: p.floatValue = f; break;
                    case int i when p.propertyType == SerializedPropertyType.Enum: p.enumValueIndex = i; break;
                    case int i: p.intValue = i; break;
                    case bool b: p.boolValue = b; break;
                    case string s: p.stringValue = s; break;
                    case Vector3 v: p.vector3Value = v; break;
                    case Color c: p.colorValue = c; break;
                    case System.Enum e: p.enumValueIndex = System.Convert.ToInt32(e); break;
                    case Object o: p.objectReferenceValue = o; break;
                    case Object[] arr:
                        p.arraySize = arr.Length;
                        for (int k = 0; k < arr.Length; k++) p.GetArrayElementAtIndex(k).objectReferenceValue = arr[k];
                        break;
                    case Vector3[] varr:
                        p.arraySize = varr.Length;
                        for (int k = 0; k < varr.Length; k++) p.GetArrayElementAtIndex(k).vector3Value = varr[k];
                        break;
                    case null: p.objectReferenceValue = null; break;
                    default: Debug.LogWarning($"[Mockup] Typ {value.GetType()} für {field} nicht unterstützt"); break;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return comp;
        }

        /// <summary>Neues vernetztes Objekt (NetworkObject + Interactable) an pos.</summary>
        public static (GameObject go, T comp) Net<T>(Transform parent, string name, Vector3 pos, float rotY = 0f)
            where T : NetworkBehaviour
        {
            var g = Group(parent, name, pos, rotY).gameObject;
            var no = g.AddComponent<NetworkObject>();
            no.AutoObjectParentSync = false;
            no.SynchronizeTransform = false;
            var comp = g.AddComponent<T>();
            return (g, comp);
        }
    }
}
