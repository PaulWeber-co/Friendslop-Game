using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static Friendslop.EditorTools.Mockup.Kit;

namespace Friendslop.EditorTools.Mockup
{
    /// <summary>
    /// Prozedurale Autos mit glatten, gerundeten Karosserien (Loft aus Superellipsen-Querschnitten) statt der
    /// klobigen Kenney-Modelle. Front = +Z, Ursprung = Boden-Mitte. Varianten: sedan, hatch, suv, van, taxi, police.
    /// </summary>
    public static class Cars
    {
        struct Station { public float z, yb, yt, hw, topScale; }

        struct Spec
        {
            public float L, W, wheelR, wheelBase, belt, beltRear, nose, roofH, zWind, zRoofF, zRoofR, zRear, clearance;
            public bool van;
        }

        static readonly Dictionary<string, Mesh> s_Meshes = new Dictionary<string, Mesh>();
        static readonly Dictionary<string, Material> s_Paints = new Dictionary<string, Material>();

        public static void Begin() { s_Meshes.Clear(); s_Paints.Clear(); }

        static Spec GetSpec(string kind)
        {
            switch (kind)
            {
                case "hatch":
                    return new Spec { L = 4.0f, W = 1.76f, wheelR = 0.32f, wheelBase = 2.5f, belt = 0.9f, beltRear = 0.95f, nose = 0.62f,
                        roofH = 1.48f, zWind = 0.75f, zRoofF = 0.15f, zRoofR = -1.45f, zRear = -1.9f, clearance = 0.26f };
                case "suv":
                    return new Spec { L = 4.7f, W = 1.92f, wheelR = 0.39f, wheelBase = 2.8f, belt = 1.08f, beltRear = 1.12f, nose = 0.85f,
                        roofH = 1.8f, zWind = 0.95f, zRoofF = 0.3f, zRoofR = -1.85f, zRear = -2.2f, clearance = 0.34f };
                case "van":
                    return new Spec { L = 5.0f, W = 1.96f, wheelR = 0.36f, wheelBase = 3.1f, belt = 1.0f, beltRear = 1.0f, nose = 0.75f,
                        roofH = 2.2f, zWind = 1.75f, zRoofF = 1.05f, zRoofR = -2.4f, zRear = -2.48f, clearance = 0.3f, van = true };
                default: // sedan, taxi, police
                    return new Spec { L = 4.55f, W = 1.8f, wheelR = 0.33f, wheelBase = 2.75f, belt = 0.86f, beltRear = 0.96f, nose = 0.62f,
                        roofH = 1.44f, zWind = 0.9f, zRoofF = 0.25f, zRoofR = -0.8f, zRear = -1.5f, clearance = 0.27f };
            }
        }

        static Material Paint(string name, Color c)
        {
            if (s_Paints.TryGetValue(name, out var m)) return m;
            string path = $"{MatDir}/M_car_{name}.mat";
            m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", 0.82f);
            m.SetFloat("_Metallic", 0.35f);
            EditorUtility.SetDirty(m);
            s_Paints[name] = m;
            return m;
        }

        public static readonly (string name, Color color)[] Palette =
        {
            ("red", new Color(0.72f, 0.08f, 0.07f)), ("blue", new Color(0.1f, 0.25f, 0.6f)), ("white", new Color(0.92f, 0.92f, 0.9f)),
            ("black", new Color(0.05f, 0.05f, 0.06f)), ("silver", new Color(0.62f, 0.64f, 0.67f)), ("green", new Color(0.12f, 0.38f, 0.25f)),
            ("orange", new Color(0.9f, 0.42f, 0.08f)), ("teal", new Color(0.1f, 0.5f, 0.52f)), ("beige", new Color(0.78f, 0.7f, 0.55f))
        };

        // ================================================================ Mesh-Erzeugung

        static Mesh Loft(string key, List<Station> st, int ring, float exp)
        {
            if (s_Meshes.TryGetValue(key, out var cached)) return cached;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int s = 0; s < st.Count; s++)
            {
                var a = st[s];
                float cy = (a.yb + a.yt) / 2f, hh = Mathf.Max(0.001f, (a.yt - a.yb) / 2f);
                for (int k = 0; k <= ring; k++)
                {
                    float t = k / (float)ring * Mathf.PI * 2f;
                    float c = Mathf.Cos(t), sn = Mathf.Sin(t);
                    float x = Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 2f / exp);
                    float y = Mathf.Sign(sn) * Mathf.Pow(Mathf.Abs(sn), 2f / exp);
                    float up = (y + 1f) / 2f;
                    float hw = a.hw * Mathf.Lerp(1f, a.topScale, up * up);
                    v.Add(new Vector3(x * hw, cy + y * hh, a.z));
                    uv.Add(new Vector2(k / (float)ring, s / (float)(st.Count - 1)));
                }
            }
            int w = ring + 1;
            for (int s = 0; s < st.Count - 1; s++)
            for (int k = 0; k < ring; k++)
            {
                int i0 = s * w + k, i1 = i0 + 1, i2 = i0 + w, i3 = i2 + 1;
                // Stationen laufen von -Z nach +Z, Ring gegen den Uhrzeigersinn (von +Z gesehen) → Normale nach außen
                tri.AddRange(new[] { i0, i1, i2, i1, i3, i2 });
            }
            // Deckel vorn/hinten
            foreach (int s in new[] { 0, st.Count - 1 })
            {
                int center = v.Count;
                var a = st[s];
                v.Add(new Vector3(0, (a.yb + a.yt) / 2f, a.z));
                uv.Add(new Vector2(0.5f, 0.5f));
                for (int k = 0; k < ring; k++)
                {
                    int i0 = s * w + k, i1 = i0 + 1;
                    if (s == 0) tri.AddRange(new[] { center, i1, i0 });
                    else tri.AddRange(new[] { center, i0, i1 });
                }
            }
            var m = new Mesh { name = "Car_" + key };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(tri, 0);
            m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
            SaveMesh(m);
            s_Meshes[key] = m;
            return m;
        }

        static float Belt(in Spec sp, float z)
        {
            // Motorhaube vorn leicht abfallend, Heck etwas höher
            float front = sp.L / 2f;
            if (z > sp.zWind) return Mathf.Lerp(sp.belt, sp.nose, Mathf.InverseLerp(sp.zWind, front, z));
            if (z < sp.zRear) return Mathf.Lerp(sp.beltRear, sp.beltRear - 0.06f, Mathf.InverseLerp(sp.zRear, -front, z));
            return Mathf.Lerp(sp.beltRear, sp.belt, Mathf.InverseLerp(sp.zRear, sp.zWind, z));
        }

        static Mesh BodyMesh(string kind, in Spec sp)
        {
            var st = new List<Station>();
            float half = sp.L / 2f, r = 0.42f;
            int n = 22;
            for (int i = 0; i <= n; i++)
            {
                float z = Mathf.Lerp(-half, half, i / (float)n);
                float endT = Mathf.Clamp01((Mathf.Abs(z) - (half - r)) / r);
                float round = Mathf.Sqrt(Mathf.Max(0.04f, 1f - endT * endT));
                float yt = sp.van && z < sp.zWind ? Belt(sp, z) : Belt(sp, z);
                float yb = sp.clearance + endT * 0.12f;
                yt = Mathf.Lerp(yb + 0.05f, yt, Mathf.Sqrt(round));
                st.Add(new Station { z = z, yb = yb, yt = yt, hw = sp.W / 2f * Mathf.Lerp(0.82f, 1f, round), topScale = 0.93f });
            }
            return Loft("body_" + kind, st, 28, 3.6f);
        }

        static Mesh CabinMesh(string kind, in Spec sp, float grow, float yOffset, string suffix, float zMin = float.NaN, float zMax = float.NaN)
        {
            var st = new List<Station>();
            int n = 18;
            float z0 = float.IsNaN(zMin) ? sp.zRear : zMin, z1 = float.IsNaN(zMax) ? sp.zWind : zMax;
            for (int i = 0; i <= n; i++)
            {
                float z = Mathf.Lerp(z0, z1, i / (float)n);
                float yb = Belt(sp, z) - 0.04f;
                float hRoof = sp.roofH - yb;
                float h;
                if (z > sp.zRoofF) h = hRoof * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(sp.zWind, sp.zRoofF, z));
                else if (z < sp.zRoofR) h = hRoof * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(sp.zRear, sp.zRoofR, z));
                else h = hRoof;
                h = Mathf.Max(0.02f, h);
                st.Add(new Station { z = z, yb = yb + yOffset, yt = yb + h + yOffset + grow, hw = sp.W / 2f * 0.9f + grow, topScale = 0.86f });
            }
            return Loft("cabin_" + kind + suffix, st, 24, 4.2f);
        }

        /// <summary>Lackiertes Dachpanel, das die Glaskabine oben abdeckt.</summary>
        static Mesh RoofMesh(string kind, in Spec sp)
        {
            var st = new List<Station>();
            float z0 = sp.zRoofR - 0.08f, z1 = sp.zRoofF + 0.08f;
            float hw = sp.W / 2f * 0.9f * 0.86f + 0.03f;
            for (int i = 0; i <= 8; i++)
            {
                float t = i / 8f;
                float z = Mathf.Lerp(z0, z1, t);
                float edge = Mathf.Sin(t * Mathf.PI);
                st.Add(new Station { z = z, yb = sp.roofH - 0.1f, yt = sp.roofH + 0.04f + 0.02f * edge, hw = hw * Mathf.Lerp(0.9f, 1f, Mathf.Sqrt(edge)), topScale = 0.97f });
            }
            return Loft("roof_" + kind, st, 20, 4f);
        }

        // ================================================================ Auto zusammenbauen

        public static GameObject Build(Transform parent, string kind, string paintName, Vector3 pos, float rotY, bool lightsOn,
            out Transform[] wheels, bool collider = true)
        {
            var sp = GetSpec(kind);
            var root = Group(parent, $"Car_{kind}_{paintName}", pos, rotY);
            Color pc = Color.white;
            foreach (var (n, c) in Palette) if (n == paintName) pc = c;
            if (kind == "taxi") pc = new Color(0.98f, 0.78f, 0.12f);
            if (kind == "police") pc = new Color(0.93f, 0.94f, 0.95f);
            var paint = Paint(kind == "taxi" ? "taxi" : kind == "police" ? "police" : paintName, pc);
            string meshKind = kind == "taxi" || kind == "police" ? "sedan" : kind;

            MeshObj(root, "Body", BodyMesh(meshKind, sp), paint);
            // Kabine: Glas, darüber ein Dach in Lackfarbe
            var cabin = MeshObj(root, "Cabin", CabinMesh(meshKind, sp, 0f, 0f, ""), sp.van ? paint : M("carGlass"));
            if (!sp.van)
            {
                MeshObj(root, "Roof", RoofMesh(meshKind, sp), paint);
            }
            else
            {
                // Van: Glasschale nur über dem vorderen Teil (Frontscheibe + erste Seitenfenster)
                MeshObj(root, "FrontGlass", CabinMesh(meshKind, sp, 0.012f, 0.0f, "_glass", sp.zRoofF - 0.9f, sp.zWind), M("carGlass"));
            }

            // Räder
            var wl = new List<Transform>();
            foreach (int sx in new[] { -1, 1 })
            foreach (int sz in new[] { -1, 1 })
            {
                var w = Group(root, $"Wheel_{(sz > 0 ? "F" : "R")}{(sx > 0 ? "R" : "L")}", new Vector3(sx * (sp.W / 2f - 0.08f), sp.wheelR, sz * sp.wheelBase / 2f));
                Cyl(w, "Tire", Vector3.zero, sp.wheelR, 0.24f, "rubber", false, new Vector3(0, 0, 90));
                Cyl(w, "Rim", new Vector3(sx * 0.01f, 0, 0), sp.wheelR * 0.62f, 0.25f, "silver", false, new Vector3(0, 0, 90));
                Cyl(w, "Hub", new Vector3(sx * 0.02f, 0, 0), sp.wheelR * 0.2f, 0.25f, "steelDark", false, new Vector3(0, 0, 90));
                for (int k = 0; k < 5; k++)
                {
                    var spoke = Box(w, "Spoke", new Vector3(sx * 0.125f, 0, 0), new Vector3(0.02f, sp.wheelR * 1.1f, 0.05f), "steel", false);
                    spoke.transform.localRotation = Quaternion.Euler(k * 72f, 0, 0);
                }
                wl.Add(w);
            }
            wheels = wl.ToArray();

            // Front & Heck
            float front = sp.L / 2f, rear = -sp.L / 2f;
            float ly = sp.nose - 0.1f;
            foreach (int s in new[] { -1, 1 })
            {
                var hl = Sphere(root, "Headlight", new Vector3(s * sp.W * 0.33f, ly, front - 0.12f), new Vector3(0.34f, 0.14f, 0.2f), lightsOn ? "headlight" : "chrome");
                hl.transform.localRotation = Quaternion.Euler(0, s * 15f, 0);
                BoxMM(root, "Taillight", new Vector3(s * sp.W * 0.42f - 0.17f, sp.beltRear - 0.2f, rear + 0.02f),
                    new Vector3(s * sp.W * 0.42f + 0.17f, sp.beltRear - 0.08f, rear + 0.1f), lightsOn ? "taillight" : "red", false);
                Box(root, "Mirror", new Vector3(s * (sp.W / 2f + 0.06f), sp.belt + 0.12f, sp.zWind - 0.15f), new Vector3(0.12f, 0.1f, 0.16f), "black", false);
                Box(root, "Handle", new Vector3(s * (sp.W / 2f - 0.0f), sp.belt - 0.08f, 0.1f), new Vector3(0.03f, 0.025f, 0.14f), "chrome", false);
                Box(root, "Handle", new Vector3(s * (sp.W / 2f - 0.0f), sp.belt - 0.08f, -0.85f), new Vector3(0.03f, 0.025f, 0.14f), "chrome", false);
                BoxMM(root, "Skirt", new Vector3(s * (sp.W / 2f - 0.04f) - 0.03f, sp.clearance - 0.02f, -sp.wheelBase / 2f + sp.wheelR + 0.1f),
                    new Vector3(s * (sp.W / 2f - 0.04f) + 0.03f, sp.clearance + 0.08f, sp.wheelBase / 2f - sp.wheelR - 0.1f), "black", false);
            }
            BoxMM(root, "Grille", new Vector3(-sp.W * 0.2f, ly - 0.12f, front - 0.1f), new Vector3(sp.W * 0.2f, ly + 0.03f, front - 0.02f), "black", false);
            BoxMM(root, "BumperF", new Vector3(-sp.W * 0.46f, sp.clearance + 0.05f, front - 0.16f), new Vector3(sp.W * 0.46f, sp.clearance + 0.22f, front + 0.02f), "black", false);
            BoxMM(root, "BumperR", new Vector3(-sp.W * 0.46f, sp.clearance + 0.05f, rear - 0.02f), new Vector3(sp.W * 0.46f, sp.clearance + 0.22f, rear + 0.16f), "black", false);
            Box(root, "PlateF", new Vector3(0, sp.clearance + 0.14f, front + 0.03f), new Vector3(0.52f, 0.12f, 0.02f), "white", false);
            Box(root, "PlateR", new Vector3(0, sp.beltRear - 0.28f, rear - 0.01f), new Vector3(0.52f, 0.12f, 0.02f), "white", false);
            Text(root, "PlateTxt", "B-FS 1887", new Vector3(0, sp.clearance + 0.105f, front + 0.045f), 0.08f, Color.black, "sans", 0f, null, 180f);

            if (kind == "taxi")
            {
                var sign = Group(root, "TaxiSign", new Vector3(0, sp.roofH + 0.02f, (sp.zRoofF + sp.zRoofR) / 2f));
                Box(sign, "Box", new Vector3(0, 0.09f, 0), new Vector3(0.6f, 0.18f, 0.25f), lightsOn ? "lampGlow" : "yellow", false);
                Text(sign, "T", "TAXI", new Vector3(0, 0.05f, -0.13f), 0.13f, Color.black, "sans");
                Text(sign, "T2", "TAXI", new Vector3(0, 0.05f, 0.13f), 0.13f, Color.black, "sans", 0f, null, 180f);
                foreach (int s in new[] { -1, 1 })
                    BoxMM(root, "Checker", new Vector3(s * (sp.W / 2f) - 0.015f, sp.belt - 0.2f, -0.9f), new Vector3(s * (sp.W / 2f) + 0.015f, sp.belt - 0.12f, 0.5f), "black", false);
            }
            if (kind == "police")
            {
                var bar = Group(root, "LightBar", new Vector3(0, sp.roofH + 0.02f, (sp.zRoofF + sp.zRoofR) / 2f));
                Box(bar, "Base", new Vector3(0, 0.04f, 0), new Vector3(1.1f, 0.08f, 0.28f), "black", false);
                Box(bar, "Blue", new Vector3(-0.28f, 0.11f, 0), new Vector3(0.45f, 0.1f, 0.24f), lightsOn ? "neonCyan" : "blue", false);
                Box(bar, "Blue2", new Vector3(0.28f, 0.11f, 0), new Vector3(0.45f, 0.1f, 0.24f), lightsOn ? "neonCyan" : "blue", false);
                foreach (int s in new[] { -1, 1 })
                {
                    BoxMM(root, "Stripe", new Vector3(s * (sp.W / 2f) - 0.02f, sp.belt - 0.32f, -1.9f), new Vector3(s * (sp.W / 2f) + 0.02f, sp.belt - 0.14f, 1.9f), "blue", false);
                    Text(root, "Polizei", "POLIZEI", new Vector3(s * (sp.W / 2f + 0.03f), sp.belt - 0.12f + 0.0f, -0.4f), 0.2f,
                        new Color(0.1f, 0.25f, 0.6f), "sans", 0f, null, s > 0 ? -90f : 90f);
                }
            }

            if (lightsOn)
                Spot(root, "Beam", new Vector3(0, ly, front + 0.2f), new Vector3(8, 0, 0), new Color(1f, 0.95f, 0.85f), 16f, 70f, 5f, false);
            if (collider)
            {
                var col = root.gameObject.AddComponent<BoxCollider>();
                col.center = new Vector3(0, sp.roofH / 2f + 0.05f, 0);
                col.size = new Vector3(sp.W, sp.roofH - 0.1f, sp.L);
            }
            return root.gameObject;
        }

        static GameObject MeshObj(Transform parent, string name, Mesh mesh, Material mat)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            g.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return g;
        }

        static void Pillars(Transform root, in Spec sp, Material paint)
        {
            float topHW = sp.W / 2f * 0.9f * 0.8f, botHW = sp.W / 2f * 0.9f;
            foreach (int s in new[] { -1, 1 })
            {
                Strut(root, new Vector3(s * botHW * 0.98f, Belt(sp, sp.zWind) - 0.02f, sp.zWind - 0.05f), new Vector3(s * topHW, sp.roofH - 0.02f, sp.zRoofF), paint);
                Strut(root, new Vector3(s * botHW * 0.99f, Belt(sp, sp.zRear) - 0.02f, sp.zRear + 0.05f), new Vector3(s * topHW, sp.roofH - 0.02f, sp.zRoofR), paint);
                float zb = (sp.zRoofF + sp.zRoofR) / 2f + 0.1f;
                Strut(root, new Vector3(s * botHW * 1.0f, Belt(sp, zb) - 0.02f, zb), new Vector3(s * topHW * 1.02f, sp.roofH - 0.02f, zb), paint);
            }
        }

        static void Strut(Transform parent, Vector3 a, Vector3 b, Material mat)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.name = "Pillar";
            g.transform.SetParent(parent, false);
            g.transform.localPosition = (a + b) / 2f;
            g.transform.localRotation = Quaternion.LookRotation(b - a);
            g.transform.localScale = new Vector3(0.07f, 0.07f, Vector3.Distance(a, b));
            g.GetComponent<Renderer>().sharedMaterial = mat;
        }
    }
}
