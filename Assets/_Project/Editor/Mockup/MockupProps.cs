using System.Collections.Generic;
using Friendslop.Gameplay;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static Friendslop.EditorTools.Mockup.Kit;

namespace Friendslop.EditorTools.Mockup
{
    /// <summary>
    /// Wiederverwendbare Requisiten – viele davon vernetzt interaktiv (Türen, ATM, Safes, Kassen, Loot, Geräte).
    /// Alle bekommen lokale Koordinaten, Front nach -Z.
    /// </summary>
    public static class Props
    {
        // ================================================================ Türen

        /// <summary>
        /// Drehtür in einer Wandöffnung. hinge = Scharnierpunkt am Boden. rotY dreht die ganze Tür
        /// (0 = Türblatt entlang +X, für Wände entlang X; 90 = entlang -Z …). openAngle: Vorzeichen = Richtung.
        /// </summary>
        public static InteractableDoor Door(Transform parent, string name, Vector3 hinge, float rotY, float width,
            float height, float openAngle, string mat = "woodLight", bool locked = false, string label = "Tür",
            bool glass = false, float lockpick = 3f)
        {
            var (go, door) = Net<InteractableDoor>(parent, name, hinge, rotY);
            var leaf = Group(go.transform, "Leaf", Vector3.zero);
            float t = 0.05f;
            if (glass)
            {
                BoxMM(leaf, "Glass", new Vector3(0.08f, 0.1f, -t / 2), new Vector3(width - 0.08f, height - 0.1f, t / 2), "glass");
                BoxMM(leaf, "Frame_L", new Vector3(0.01f, 0, -t), new Vector3(0.09f, height, t), mat, false);
                BoxMM(leaf, "Frame_R", new Vector3(width - 0.09f, 0, -t), new Vector3(width - 0.01f, height, t), mat, false);
                BoxMM(leaf, "Frame_B", new Vector3(0.01f, 0, -t), new Vector3(width - 0.01f, 0.12f, t), mat, false);
                BoxMM(leaf, "Frame_T", new Vector3(0.01f, height - 0.1f, -t), new Vector3(width - 0.01f, height, t), mat, false);
                BoxMM(leaf, "Bar", new Vector3(0.2f, 1.0f, -t - 0.05f), new Vector3(width - 0.2f, 1.04f, -t - 0.03f), "chrome", false);
            }
            else
            {
                BoxMM(leaf, "Panel", new Vector3(0.01f, 0, -t / 2), new Vector3(width - 0.01f, height, t / 2), mat);
                // Kassetten (Füllungen) für mehr Tiefe
                BoxMM(leaf, "Inset_T", new Vector3(0.15f, height * 0.55f, -t / 2 - 0.012f), new Vector3(width - 0.15f, height - 0.15f, -t / 2), mat, false);
                BoxMM(leaf, "Inset_B", new Vector3(0.15f, 0.15f, -t / 2 - 0.012f), new Vector3(width - 0.15f, height * 0.5f, -t / 2), mat, false);
                BoxMM(leaf, "Inset_T2", new Vector3(0.15f, height * 0.55f, t / 2), new Vector3(width - 0.15f, height - 0.15f, t / 2 + 0.012f), mat, false);
                BoxMM(leaf, "Inset_B2", new Vector3(0.15f, 0.15f, t / 2), new Vector3(width - 0.15f, height * 0.5f, t / 2 + 0.012f), mat, false);
            }
            Box(leaf, "Handle", new Vector3(width - 0.12f, 1.02f, -t / 2 - 0.05f), new Vector3(0.14f, 0.025f, 0.025f), "chrome", false);
            Box(leaf, "Handle2", new Vector3(width - 0.12f, 1.02f, t / 2 + 0.05f), new Vector3(0.14f, 0.025f, 0.025f), "chrome", false);
            Box(leaf, "Lock", new Vector3(width - 0.12f, 0.9f, -t / 2 - 0.01f), new Vector3(0.04f, 0.07f, 0.02f), "brass", false);
            Set(door, ("leaf", leaf), ("openAngle", openAngle), ("startLocked", locked), ("displayName", label),
                ("lockpickTime", lockpick));
            return door;
        }

        // ================================================================ Lichtschalter & Geräte

        /// <summary>Lichtschalter an der Wand (Front = -Z der Wandseite). Schaltet Lampen + Leuchtkörper.</summary>
        public static DeviceToggle LightSwitch(Transform parent, Vector3 pos, float rotY, IList<(Light light, Renderer glow)> lamps,
            string label = "Licht")
        {
            var (go, dev) = Net<DeviceToggle>(parent, "LightSwitch", pos, rotY);
            Box(go.transform, "Plate", new Vector3(0, 0, 0.0f), new Vector3(0.09f, 0.09f, 0.015f), "white", true);
            Box(go.transform, "Rocker", new Vector3(0, 0, -0.012f), new Vector3(0.045f, 0.05f, 0.012f), "plastic", false);
            var lights = new List<Light>(); var glows = new List<Renderer>();
            foreach (var (l, g) in lamps) { if (l) lights.Add(l); if (g) glows.Add(g); }
            Set(dev, ("displayName", label), ("onVerb", "einschalten"), ("offVerb", "ausschalten"), ("startOn", true),
                ("lights", lights.ToArray()), ("emissiveRenderers", glows.ToArray()),
                ("onMaterial", M("lampGlow")), ("offMaterial", M("lampOff")));
            return dev;
        }

        /// <summary>Fernseher (Kenney-Gehäuse + leuchtender Bildschirm + flackerndes Licht), an/aus per E.</summary>
        public static void Television(Transform parent, Vector3 pos, float rotY, bool on = true, bool withCabinet = true)
        {
            var (go, dev) = Net<DeviceToggle>(parent, "Television", pos, rotY);
            var t = go.transform;
            float baseY = 0f;
            if (withCabinet) { Furn("cabinetTelevision", t, Vector3.zero, 0f); baseY = 0.62f; }
            Furn("televisionModern", t, new Vector3(0, baseY, 0.05f), 0f, false);
            var screen = Box(t, "Screen", new Vector3(0, baseY + 0.5f, -0.03f), new Vector3(1.22f, 0.68f, 0.01f), "tvScreen", false);
            var glow = Spot(t, "TvGlow", new Vector3(0, baseY + 0.5f, -0.3f), new Vector3(10, 180, 0), new Color(0.6f, 0.7f, 1f), 6f, 140f, 2.2f, false);
            var fl = glow.gameObject.AddComponent<LightFlicker>();
            Set(fl, ("style", LightFlicker.Style.Television), ("targetLight", glow), ("targetRenderer", screen.GetComponent<Renderer>()),
                ("emission", new Color(1.2f, 1.4f, 1.8f)));
            Set(dev, ("displayName", "Fernseher"), ("startOn", on), ("activeWhenOn", new Object[] { screen, glow.gameObject }));
            var box = go.AddComponent<BoxCollider>();
            box.center = new Vector3(0, baseY + 0.45f, 0.05f);
            box.size = new Vector3(1.4f, 0.95f, 0.3f);
        }

        /// <summary>Siebträger-/Kaffeemaschine: E = Kaffee kochen (dampft ein paar Sekunden).</summary>
        public static void CoffeeMachine(Transform parent, Vector3 pos, float rotY, bool big = false)
        {
            var (go, dev) = Net<DeviceToggle>(parent, "CoffeeMachine", pos, rotY);
            var t = go.transform;
            float w = big ? 0.7f : 0.32f;
            Box(t, "Body", new Vector3(0, 0.22f, 0), new Vector3(w, 0.44f, 0.4f), big ? "chrome" : "black");
            Box(t, "Top", new Vector3(0, 0.46f, 0), new Vector3(w + 0.02f, 0.04f, 0.42f), "steel", false);
            Box(t, "Tray", new Vector3(0, 0.03f, -0.2f), new Vector3(w * 0.8f, 0.03f, 0.12f), "steelDark", false);
            Cyl(t, "Cup", new Vector3(0, 0.09f, -0.2f), 0.04f, 0.08f, "white", false);
            var led = Box(t, "Led", new Vector3(w * 0.35f, 0.38f, -0.205f), new Vector3(0.02f, 0.02f, 0.01f), "ledGreen", false);
            var steam = Steam(t, new Vector3(0, 0.2f, -0.2f), 0.6f, 0.15f);
            Set(dev, ("displayName", big ? "Espressomaschine" : "Kaffeemaschine"), ("onVerb", "einschalten (Kaffee kochen)"),
                ("offVerb", "ausschalten"), ("startOn", false), ("autoOffAfter", 6f),
                ("activeWhenOn", new Object[] { steam, led }));
        }

        /// <summary>Ventilator an der Decke (dreht sich).</summary>
        public static void CeilingFan(Transform parent, Vector3 ceilingPos)
        {
            var g = Group(parent, "CeilingFan", ceilingPos);
            Cyl(g, "Rod", new Vector3(0, -0.15f, 0), 0.02f, 0.3f, "brass", false);
            var rotor = Group(g, "Rotor", new Vector3(0, -0.32f, 0));
            Cyl(rotor, "Hub", Vector3.zero, 0.09f, 0.08f, "brass", false);
            for (int i = 0; i < 4; i++)
            {
                var blade = Group(rotor, "Blade", Vector3.zero, i * 90f);
                Box(blade, "B", new Vector3(0.38f, 0, 0), new Vector3(0.6f, 0.012f, 0.13f), "woodDark", false);
            }
            Set(rotor.gameObject.AddComponent<Spinner>(), ("degreesPerSecond", 140f));
        }

        // ================================================================ Partikel

        public static GameObject Steam(Transform parent, Vector3 pos, float height, float width, float rate = 12f, bool active = false)
        {
            var g = new GameObject("Steam");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(-90, 0, 0);
            var ps = g.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 1.6f + height;
            main.startSpeed = height * 0.6f;
            main.startSize = new ParticleSystem.MinMaxCurve(width, width * 2.2f);
            main.startColor = new Color(1f, 1f, 1f, 0.22f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 200;
            var em = ps.emission; em.rateOverTime = rate;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 12f; sh.radius = width * 0.3f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.35f, 0.2f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;
            var size = ps.sizeOverLifetime; size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 0.5f, 1, 2.2f));
            var noise = ps.noise; noise.enabled = true; noise.strength = 0.3f; noise.frequency = 0.6f;
            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = SmokeMaterial();
            r.shadowCastingMode = ShadowCastingMode.Off;
            if (!active) g.SetActive(false);
            return g;
        }

        static Material s_Smoke;
        static Material SmokeMaterial()
        {
            if (s_Smoke != null) return s_Smoke;
            string path = MatDir + "/M_Smoke.mat";
            s_Smoke = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
            if (s_Smoke == null)
            {
                s_Smoke = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                UnityEditor.AssetDatabase.CreateAsset(s_Smoke, path);
            }
            var tex = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd");
            s_Smoke.SetTexture("_BaseMap", tex);
            s_Smoke.SetFloat("_Surface", 1f);
            s_Smoke.SetFloat("_Blend", 0f);
            s_Smoke.SetOverrideTag("RenderType", "Transparent");
            s_Smoke.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            s_Smoke.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            s_Smoke.SetFloat("_ZWrite", 0f);
            s_Smoke.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            s_Smoke.renderQueue = (int)RenderQueue.Transparent;
            s_Smoke.SetColor("_BaseColor", new Color(0.92f, 0.92f, 0.95f, 0.5f));
            UnityEditor.EditorUtility.SetDirty(s_Smoke);
            return s_Smoke;
        }

        static GameObject CashBurst(Transform parent, Vector3 pos)
        {
            var g = new GameObject("CashBurst");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var ps = g.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.5f;
            main.startLifetime = 1.6f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 2.4f);
            main.startSize3D = true;
            main.startSizeX = 0.14f; main.startSizeY = 0.07f; main.startSizeZ = 0.01f;
            main.startRotation3D = true;
            main.startRotationX = new ParticleSystem.MinMaxCurve(0, 6.28f);
            main.startRotationY = new ParticleSystem.MinMaxCurve(0, 6.28f);
            main.gravityModifier = 0.6f;
            main.startColor = new Color(0.55f, 0.85f, 0.5f);
            var em = ps.emission; em.rateOverTime = 0; em.SetBursts(new[] { new ParticleSystem.Burst(0f, 14) });
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 25f; sh.radius = 0.05f;
            var rot = ps.rotationOverLifetime; rot.enabled = true; rot.separateAxes = true;
            rot.x = new ParticleSystem.MinMaxCurve(-4f, 4f); rot.y = new ParticleSystem.MinMaxCurve(-4f, 4f);
            var r = g.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Mesh;
            r.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            r.sharedMaterial = M("money");
            return g;
        }

        // ================================================================ ATM

        public static GameObject Atm(Transform parent, string name, Vector3 pos, float rotY)
        {
            var (go, atm) = Net<AtmMachine>(parent, name, pos, rotY);
            var t = go.transform;
            BoxMM(t, "Body", new Vector3(-0.5f, 0, -0.62f), new Vector3(0.5f, 1.95f, 0), "steelDark");
            BoxMM(t, "Face", new Vector3(-0.43f, 0.55f, -0.66f), new Vector3(0.43f, 1.75f, -0.62f), "steel", false);
            BoxMM(t, "Hood", new Vector3(-0.45f, 1.55f, -0.8f), new Vector3(0.45f, 1.62f, -0.62f), "steelDark", false);
            var scr = Box(t, "Screen", new Vector3(0, 1.32f, -0.675f), new Vector3(0.44f, 0.32f, 0.02f), "screen", false);
            scr.transform.localRotation = Quaternion.Euler(-10f, 0, 0);
            Text(t, "ScreenText", "BITTE KARTE\nEINFÜHREN", new Vector3(0, 1.30f, -0.69f), 0.045f, new Color(0.9f, 1f, 1f), "sans");
            var keys = Box(t, "Keypad", new Vector3(0, 1.0f, -0.74f), new Vector3(0.34f, 0.04f, 0.18f), "black", false);
            keys.transform.localRotation = Quaternion.Euler(18f, 0, 0);
            for (int r = 0; r < 4; r++)
            for (int c = 0; c < 3; c++)
                Box(keys.transform, "Key", new Vector3(-0.09f + c * 0.09f, 0.025f, -0.06f + r * 0.04f), new Vector3(0.06f, 0.012f, 0.03f), "steel", false);
            Box(t, "CardSlot", new Vector3(0.28f, 1.12f, -0.67f), new Vector3(0.12f, 0.03f, 0.03f), "ledGreen", false);
            Box(t, "CashSlot", new Vector3(0, 0.82f, -0.67f), new Vector3(0.42f, 0.05f, 0.03f), "black", false);
            BoxMM(t, "Header", new Vector3(-0.55f, 1.95f, -0.78f), new Vector3(0.55f, 2.35f, 0.02f), "teal");
            Text(t, "Label", "GELDAUTOMAT", new Vector3(0, 2.07f, -0.8f), 0.18f, Color.white, "sans");
            var burst = CashBurst(t, new Vector3(0, 0.84f, -0.7f));
            Set(atm, ("displayName", "Geldautomat"), ("holdTime", 1.2f), ("screen", scr.GetComponent<Renderer>()),
                ("minigame", MinigameType.KeyCode), ("difficulty", 0.1f),
                ("cashBurst", burst.GetComponent<ParticleSystem>()));
            return go;
        }

        // ================================================================ Behälter (Loot)

        /// <summary>Tresor/Safe mit schwenkbarer Tür; Inhalt (LootItems) separat hineinlegen.</summary>
        public static LootContainer Safe(Transform parent, string name, Vector3 pos, float rotY, float scale, int cash,
            float hold, string label = "Safe")
        {
            var (go, safe) = Net<LootContainer>(parent, name, pos, rotY);
            var t = Group(go.transform, "Body", Vector3.zero);
            t.localScale = Vector3.one * scale;
            float w = 0.9f, h = 1.1f, d = 0.8f, wall = 0.08f;
            BoxMM(t, "Back", new Vector3(-w / 2, 0.12f, d / 2 - wall), new Vector3(w / 2, h, d / 2), "steelDark");
            BoxMM(t, "Left", new Vector3(-w / 2, 0.12f, -d / 2), new Vector3(-w / 2 + wall, h, d / 2), "steelDark");
            BoxMM(t, "Right", new Vector3(w / 2 - wall, 0.12f, -d / 2), new Vector3(w / 2, h, d / 2), "steelDark");
            BoxMM(t, "Top", new Vector3(-w / 2, h - wall, -d / 2), new Vector3(w / 2, h, d / 2), "steelDark");
            BoxMM(t, "Bottom", new Vector3(-w / 2, 0.12f, -d / 2), new Vector3(w / 2, 0.12f + wall, d / 2), "steelDark");
            BoxMM(t, "Shelf", new Vector3(-w / 2 + wall, h * 0.55f, -d / 2 + 0.05f), new Vector3(w / 2 - wall, h * 0.55f + 0.03f, d / 2 - wall), "steel", false);
            BoxMM(t, "Plinth", new Vector3(-w / 2 + 0.03f, 0, -d / 2 + 0.03f), new Vector3(w / 2 - 0.03f, 0.12f, d / 2 - 0.03f), "black");
            // Tür (Scharnier links)
            var hinge = Group(t, "DoorHinge", new Vector3(-w / 2, 0.12f, -d / 2));
            BoxMM(hinge, "Door", new Vector3(0, 0, -0.07f), new Vector3(w, h - 0.12f, 0), "steel");
            Cyl(hinge, "Dial", new Vector3(w * 0.62f, (h - 0.12f) * 0.6f, -0.1f), 0.1f, 0.05f, "chrome", false, new Vector3(90, 0, 0));
            Cyl(hinge, "DialRing", new Vector3(w * 0.62f, (h - 0.12f) * 0.6f, -0.08f), 0.13f, 0.02f, "black", false, new Vector3(90, 0, 0));
            BoxMM(hinge, "Handle", new Vector3(w * 0.3f, (h - 0.12f) * 0.42f, -0.13f), new Vector3(w * 0.34f, (h - 0.12f) * 0.62f, -0.08f), "chrome", false);
            BoxMM(hinge, "Plate", new Vector3(w * 0.15f, (h - 0.12f) * 0.85f, -0.08f), new Vector3(w * 0.85f, (h - 0.12f) * 0.93f, -0.07f), "brass", false);
            Set(safe, ("displayName", label), ("verb", "knacken"), ("holdTime", hold), ("noiseLoudness", 0.5f),
                ("minigame", MinigameType.SafeDial), ("difficulty", Mathf.Clamp01(hold / 8f)),
                ("movingPart", hinge), ("openEuler", new Vector3(0, -105f, 0)), ("cash", cash));
            return safe;
        }

        /// <summary>Registrierkasse mit Schublade (aufbrechen → Bargeld).</summary>
        public static LootContainer CashRegister(Transform parent, Vector3 pos, float rotY, int cash, string label = "Kasse")
        {
            var (go, reg) = Net<LootContainer>(parent, "CashRegister", pos, rotY);
            var t = go.transform;
            BoxMM(t, "Base", new Vector3(-0.24f, 0, -0.2f), new Vector3(0.24f, 0.12f, 0.22f), "black");
            var drawer = Group(t, "Drawer", Vector3.zero);
            BoxMM(drawer, "Tray", new Vector3(-0.22f, 0.01f, -0.22f), new Vector3(0.22f, 0.1f, 0.2f), "steelDark");
            for (int i = 0; i < 4; i++)
                BoxMM(drawer, "Notes", new Vector3(-0.19f + i * 0.1f, 0.08f, -0.05f), new Vector3(-0.12f + i * 0.1f, 0.105f, 0.15f), "money", false);
            BoxMM(t, "Top", new Vector3(-0.22f, 0.12f, -0.12f), new Vector3(0.22f, 0.2f, 0.2f), "black");
            var disp = BoxMM(t, "Display", new Vector3(-0.15f, 0.2f, 0.05f), new Vector3(0.15f, 0.34f, 0.08f), "screen", false);
            disp.transform.localRotation = Quaternion.Euler(-15, 0, 0);
            BoxMM(t, "Keys", new Vector3(-0.18f, 0.2f, -0.12f), new Vector3(0.18f, 0.22f, 0.02f), "plastic", false);
            Set(reg, ("displayName", label), ("verb", "aufbrechen"), ("holdTime", 1.5f), ("noiseLoudness", 0.3f),
                ("minigame", MinigameType.KeyCode), ("difficulty", 0.3f),
                ("movingPart", drawer), ("openOffset", new Vector3(0, 0, -0.3f)), ("cash", cash));
            return reg;
        }

        /// <summary>Schublade/Nachttisch/Schreibtisch-Rollcontainer – durchsuchen.</summary>
        public static LootContainer Drawer(Transform parent, string name, Vector3 pos, float rotY, int cash, string label,
            float w = 0.5f, float h = 0.55f, float d = 0.42f, string mat = "woodLight")
        {
            var (go, c) = Net<LootContainer>(parent, name, pos, rotY);
            var t = go.transform;
            BoxMM(t, "Body", new Vector3(-w / 2, 0, -d / 2 + 0.03f), new Vector3(w / 2, h, d / 2), mat);
            BoxMM(t, "Top", new Vector3(-w / 2 - 0.01f, h, -d / 2), new Vector3(w / 2 + 0.01f, h + 0.03f, d / 2 + 0.01f), mat, false);
            var dr = Group(t, "Drawer", Vector3.zero);
            BoxMM(dr, "Front", new Vector3(-w / 2 + 0.02f, h * 0.55f, -d / 2), new Vector3(w / 2 - 0.02f, h - 0.03f, -d / 2 + 0.03f), mat);
            Box(dr, "Knob", new Vector3(0, h * 0.77f, -d / 2 - 0.02f), new Vector3(0.08f, 0.02f, 0.02f), "brass", false);
            BoxMM(t, "Front2", new Vector3(-w / 2 + 0.02f, 0.04f, -d / 2), new Vector3(w / 2 - 0.02f, h * 0.52f, -d / 2 + 0.03f), mat, false);
            Set(c, ("displayName", label), ("verb", "durchsuchen"), ("holdTime", 1.0f), ("noiseLoudness", 0.1f),
                ("movingPart", dr), ("openOffset", new Vector3(0, 0, -d * 0.6f)), ("cash", cash));
            return c;
        }

        /// <summary>Glasvitrine (Juwelier/Bank). Deckel hebt sich beim Aufbrechen; Schmuck als LootItems hineinlegen.</summary>
        public static LootContainer Vitrine(Transform parent, string name, Vector3 pos, float rotY, float w, float d, int cash = 0)
        {
            var (go, c) = Net<LootContainer>(parent, name, pos, rotY);
            var t = go.transform;
            BoxMM(t, "Cabinet", new Vector3(-w / 2, 0, -d / 2), new Vector3(w / 2, 0.85f, d / 2), "woodDark");
            BoxMM(t, "Velvet", new Vector3(-w / 2 + 0.04f, 0.85f, -d / 2 + 0.04f), new Vector3(w / 2 - 0.04f, 0.87f, d / 2 - 0.04f), "velvet", false);
            BoxMM(t, "Trim", new Vector3(-w / 2 - 0.01f, 0.8f, -d / 2 - 0.01f), new Vector3(w / 2 + 0.01f, 0.85f, d / 2 + 0.01f), "brass", false);
            var lid = Group(t, "Lid", Vector3.zero);
            float gh = 0.38f;
            BoxMM(lid, "GlassTop", new Vector3(-w / 2, 0.85f + gh, -d / 2), new Vector3(w / 2, 0.86f + gh, d / 2), "glass");
            BoxMM(lid, "GlassF", new Vector3(-w / 2, 0.86f, -d / 2), new Vector3(w / 2, 0.85f + gh, -d / 2 + 0.01f), "glass");
            BoxMM(lid, "GlassB", new Vector3(-w / 2, 0.86f, d / 2 - 0.01f), new Vector3(w / 2, 0.85f + gh, d / 2), "glass");
            BoxMM(lid, "GlassL", new Vector3(-w / 2, 0.86f, -d / 2), new Vector3(-w / 2 + 0.01f, 0.85f + gh, d / 2), "glass");
            BoxMM(lid, "GlassR", new Vector3(w / 2 - 0.01f, 0.86f, -d / 2), new Vector3(w / 2, 0.85f + gh, d / 2), "glass");
            foreach (var (x, z) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
                BoxMM(lid, "Edge", new Vector3(x * w / 2 - 0.012f, 0.86f, z * d / 2 - 0.012f), new Vector3(x * w / 2 + 0.012f, 0.86f + gh, z * d / 2 + 0.012f), "brass", false);
            var l = Point(t, "VitrineLight", new Vector3(0, 0.85f + gh - 0.05f, 0), new Color(1f, 0.95f, 0.88f), 1.4f, 0.8f);
            Set(c, ("displayName", "Vitrine"), ("verb", "aufschneiden"), ("holdTime", 2f), ("noiseLoudness", 0.4f),
                ("minigame", MinigameType.GlassCut), ("difficulty", 0.4f),
                ("movingPart", lid), ("openOffset", new Vector3(0, 0.32f, 0.12f)), ("openEuler", new Vector3(-25f, 0, 0)), ("cash", cash));
            return c;
        }

        /// <summary>Getränkekühlschrank mit Glastür (Späti), innen beleuchtet.</summary>
        public static void DrinkFridge(Transform parent, Vector3 pos, float rotY)
        {
            var (go, c) = Net<LootContainer>(parent, "DrinkFridge", pos, rotY);
            var t = go.transform;
            float w = 0.85f, h = 2.0f, d = 0.7f;
            BoxMM(t, "Back", new Vector3(-w / 2, 0, d / 2 - 0.05f), new Vector3(w / 2, h, d / 2), "white");
            BoxMM(t, "L", new Vector3(-w / 2, 0, -d / 2), new Vector3(-w / 2 + 0.05f, h, d / 2), "white");
            BoxMM(t, "R", new Vector3(w / 2 - 0.05f, 0, -d / 2), new Vector3(w / 2, h, d / 2), "white");
            BoxMM(t, "Top", new Vector3(-w / 2, h - 0.25f, -d / 2), new Vector3(w / 2, h, d / 2), "red");
            BoxMM(t, "Bottom", new Vector3(-w / 2, 0, -d / 2), new Vector3(w / 2, 0.15f, d / 2), "black");
            Text(t, "Brand", "COLD DRINKS", new Vector3(0, h - 0.17f, -d / 2 - 0.01f), 0.13f, Color.white, "sans");
            BoxMM(t, "GlowPanel", new Vector3(-w / 2 + 0.05f, 0.15f, d / 2 - 0.07f), new Vector3(w / 2 - 0.05f, h - 0.25f, d / 2 - 0.05f), "fridgeGlow", false);
            string[] cols = { "red", "orange", "green", "blue", "yellow", "white", "purple" };
            int k = 0;
            for (int s = 0; s < 4; s++)
            {
                float y = 0.2f + s * 0.42f;
                BoxMM(t, "Shelf", new Vector3(-w / 2 + 0.05f, y, -d / 2 + 0.05f), new Vector3(w / 2 - 0.05f, y + 0.02f, d / 2 - 0.07f), "glass", false);
                for (int i = 0; i < 6; i++)
                {
                    string col = cols[(k++ * 3 + s) % cols.Length];
                    Cyl(t, "Bottle", new Vector3(-0.3f + i * 0.12f, y + 0.14f, 0.05f), 0.04f, 0.24f, col, false);
                    Cyl(t, "Bottle", new Vector3(-0.3f + i * 0.12f, y + 0.14f, -0.12f), 0.04f, 0.24f, col, false);
                }
            }
            Point(t, "FridgeLight", new Vector3(0, h * 0.5f, -0.1f), new Color(0.85f, 0.95f, 1f), 2.2f, 1.2f);
            var door = Group(t, "DoorHinge", new Vector3(-w / 2, 0.15f, -d / 2));
            BoxMM(door, "Glass", new Vector3(0.04f, 0.04f, -0.03f), new Vector3(w - 0.04f, h - 0.44f, 0f), "glass");
            BoxMM(door, "FrameL", new Vector3(0, 0, -0.04f), new Vector3(0.05f, h - 0.4f, 0f), "steelDark", false);
            BoxMM(door, "FrameR", new Vector3(w - 0.05f, 0, -0.04f), new Vector3(w, h - 0.4f, 0f), "steelDark", false);
            BoxMM(door, "FrameT", new Vector3(0, h - 0.44f, -0.04f), new Vector3(w, h - 0.4f, 0f), "steelDark", false);
            BoxMM(door, "FrameB", new Vector3(0, 0, -0.04f), new Vector3(w, 0.04f, 0f), "steelDark", false);
            BoxMM(door, "Handle", new Vector3(w - 0.1f, 0.6f, -0.09f), new Vector3(w - 0.07f, 1.2f, -0.04f), "chrome", false);
            Set(c, ("displayName", "Kühlschrank"), ("verb", "öffnen"), ("canClose", true), ("movingPart", door),
                ("openEuler", new Vector3(0, -100f, 0)));
        }

        /// <summary>Supermarkt-/Späti-Regal mit bunten Produkten.</summary>
        public static void Shelf(Transform parent, Vector3 pos, float rotY, float w, float h, bool doubleSided, int seed)
        {
            var t = Group(parent, "Shelf", pos, rotY);
            float d = doubleSided ? 0.8f : 0.45f;
            BoxMM(t, "Base", new Vector3(-w / 2, 0, -d / 2), new Vector3(w / 2, 0.12f, d / 2), "steelDark");
            BoxMM(t, "Back", new Vector3(-w / 2, 0.12f, doubleSided ? -0.02f : d / 2 - 0.04f),
                new Vector3(w / 2, h, doubleSided ? 0.02f : d / 2), "white");
            BoxMM(t, "EndL", new Vector3(-w / 2, 0, -d / 2), new Vector3(-w / 2 + 0.03f, h, d / 2), "white");
            BoxMM(t, "EndR", new Vector3(w / 2 - 0.03f, 0, -d / 2), new Vector3(w / 2, h, d / 2), "white");
            var rnd = new System.Random(seed);
            string[] cols = { "red", "orange", "yellow", "green", "blue", "purple", "white", "pink", "teal", "cream" };
            int levels = Mathf.FloorToInt((h - 0.2f) / 0.4f);
            for (int side = 0; side < (doubleSided ? 2 : 1); side++)
            {
                float z0 = side == 0 ? -d / 2 : 0.02f, z1 = side == 0 ? (doubleSided ? -0.02f : d / 2 - 0.04f) : d / 2;
                for (int l = 0; l < levels; l++)
                {
                    float y = 0.12f + l * 0.4f;
                    BoxMM(t, "Board", new Vector3(-w / 2 + 0.03f, y, z0), new Vector3(w / 2 - 0.03f, y + 0.025f, z1), "white", false);
                    float x = -w / 2 + 0.06f;
                    while (x < w / 2 - 0.12f)
                    {
                        float pw = 0.08f + (float)rnd.NextDouble() * 0.1f;
                        float ph = 0.12f + (float)rnd.NextDouble() * 0.2f;
                        string c = cols[rnd.Next(cols.Length)];
                        int n = 1 + rnd.Next(3);
                        if (rnd.Next(5) == 0)
                            Cyl(t, "Can", new Vector3(x + pw / 2, y + 0.025f + ph / 2, (z0 + z1) / 2), pw * 0.45f, ph, c, false);
                        else
                            BoxMM(t, "Product", new Vector3(x, y + 0.025f, z0 + 0.03f), new Vector3(x + pw, y + 0.025f + ph, z1 - 0.03f), c, false);
                        x += pw + 0.015f;
                        if (n > 1) x += 0.0f;
                    }
                }
            }
        }

        // ================================================================ Loot-Modelle

        /// <summary>Loot-Objekt: NetworkObject + LootItem + Trigger-Collider; Optik über build-Callback.</summary>
        public static LootItem Loot(Transform parent, string label, int value, Vector3 pos, float rotY,
            System.Action<Transform> build, float hold = 0.35f)
        {
            var (go, item) = Net<LootItem>(parent, "Loot_" + label.Replace(" ", ""), pos, rotY);
            build(go.transform);
            // Trigger über die Optik (Optik selbst ohne Collider → man stolpert nicht über Ringe)
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            var b = WorldBounds(go);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = go.transform.InverseTransformPoint(b.center);
            box.size = Vector3.Max(go.transform.InverseTransformVector(b.size).Abs(), Vector3.one * 0.12f);
            Set(item, ("displayName", label), ("value", value), ("holdTime", hold));
            return item;
        }

        static Vector3 Abs(this Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        public static LootItem CashStack(Transform p, Vector3 pos, float rotY, int value = 250, int bundles = 3) =>
            Loot(p, "Geldbündel", value, pos, rotY, t =>
            {
                for (int i = 0; i < bundles; i++)
                {
                    Box(t, "Bundle", new Vector3(0, 0.025f + i * 0.05f, 0), new Vector3(0.16f, 0.048f, 0.08f), "money", false);
                    Box(t, "Band", new Vector3(0, 0.025f + i * 0.05f, 0), new Vector3(0.03f, 0.05f, 0.082f), "moneyBand", false);
                }
            });

        public static LootItem GoldBar(Transform p, Vector3 pos, float rotY, int value = 1500) =>
            Loot(p, "Goldbarren", value, pos, rotY, t =>
            {
                Box(t, "Bar", new Vector3(0, 0.035f, 0), new Vector3(0.25f, 0.07f, 0.11f), "gold", false);
                Box(t, "Top", new Vector3(0, 0.075f, 0), new Vector3(0.2f, 0.012f, 0.08f), "gold", false);
            }, 0.6f);

        public static LootItem Ring(Transform p, Vector3 pos, float rotY, int value = 400, string gem = "gem") =>
            Loot(p, "Ring", value, pos, rotY, t =>
            {
                Box(t, "Stand", new Vector3(0, 0.03f, 0), new Vector3(0.06f, 0.06f, 0.04f), "velvetBlue", false);
                Cyl(t, "Band", new Vector3(0, 0.07f, 0), 0.025f, 0.008f, "gold", false, new Vector3(90, 0, 0));
                Box(t, "Gem", new Vector3(0, 0.1f, 0), new Vector3(0.018f, 0.018f, 0.018f), gem, false).transform.localRotation = Quaternion.Euler(45, 45, 0);
            });

        public static LootItem Necklace(Transform p, Vector3 pos, float rotY, int value = 650) =>
            Loot(p, "Halskette", value, pos, rotY, t =>
            {
                Box(t, "Bust", new Vector3(0, 0.12f, 0), new Vector3(0.14f, 0.24f, 0.06f), "velvet", false);
                for (int i = 0; i < 9; i++)
                {
                    float a = Mathf.Lerp(-1.1f, 1.1f, i / 8f);
                    Sphere(t, "Pearl", new Vector3(Mathf.Sin(a) * 0.05f, 0.2f - Mathf.Cos(a) * 0.06f, -0.035f), Vector3.one * 0.014f, "gold");
                }
                Box(t, "Pendant", new Vector3(0, 0.13f, -0.04f), new Vector3(0.022f, 0.022f, 0.01f), "gemRed", false).transform.localRotation = Quaternion.Euler(0, 0, 45);
            });

        public static LootItem Watch(Transform p, Vector3 pos, float rotY, int value = 800, string mat = "gold") =>
            Loot(p, "Armbanduhr", value, pos, rotY, t =>
            {
                Box(t, "Cushion", new Vector3(0, 0.025f, 0), new Vector3(0.07f, 0.05f, 0.06f), "cream", false);
                Cyl(t, "Case", new Vector3(0, 0.06f, 0), 0.022f, 0.012f, mat, false);
                Cyl(t, "Face", new Vector3(0, 0.067f, 0), 0.018f, 0.003f, "white", false);
                Box(t, "Strap", new Vector3(0, 0.052f, 0), new Vector3(0.022f, 0.008f, 0.075f), mat, false);
            });

        public static LootItem Laptop(Transform p, Vector3 pos, float rotY, int value = 350) =>
            Loot(p, "Laptop", value, pos, rotY, t => Furn("laptop", t, Vector3.zero, 0f, false, 0.62f), 0.6f);

        public static LootItem Phone(Transform p, Vector3 pos, float rotY, int value = 200) =>
            Loot(p, "Smartphone", value, pos, rotY, t =>
            {
                Box(t, "Body", new Vector3(0, 0.005f, 0), new Vector3(0.075f, 0.01f, 0.15f), "black", false);
                Box(t, "Screen", new Vector3(0, 0.011f, 0), new Vector3(0.068f, 0.002f, 0.14f), "screen", false);
            });

        public static LootItem Console(Transform p, Vector3 pos, float rotY, int value = 280) =>
            Loot(p, "Spielkonsole", value, pos, rotY, t =>
            {
                Box(t, "Body", new Vector3(0, 0.04f, 0), new Vector3(0.3f, 0.08f, 0.22f), "white", false);
                Box(t, "Stripe", new Vector3(0, 0.081f, 0), new Vector3(0.3f, 0.004f, 0.03f), "black", false);
                Box(t, "Led", new Vector3(0.12f, 0.04f, -0.111f), new Vector3(0.02f, 0.01f, 0.003f), "neonCyan", false);
                Box(t, "Pad", new Vector3(0.26f, 0.02f, -0.05f), new Vector3(0.14f, 0.04f, 0.08f), "black", false);
            }, 0.5f);

        public static LootItem Wallet(Transform p, Vector3 pos, float rotY, int value = 60) =>
            Loot(p, "Portemonnaie", value, pos, rotY, t =>
            {
                Box(t, "Body", new Vector3(0, 0.012f, 0), new Vector3(0.11f, 0.024f, 0.09f), "woodDark", false);
                Box(t, "Note", new Vector3(0.01f, 0.026f, 0), new Vector3(0.09f, 0.004f, 0.06f), "money", false);
            });

        public static LootItem PiggyBank(Transform p, Vector3 pos, float rotY, int value = 35) =>
            Loot(p, "Sparschwein", value, pos, rotY, t =>
            {
                Sphere(t, "Body", new Vector3(0, 0.08f, 0), new Vector3(0.18f, 0.14f, 0.13f), "pink");
                Sphere(t, "Snout", new Vector3(0.09f, 0.08f, 0), new Vector3(0.04f, 0.05f, 0.05f), "pink");
                Box(t, "Slot", new Vector3(0, 0.15f, 0), new Vector3(0.05f, 0.005f, 0.008f), "black", false);
                foreach (var (x, z) in new[] { (-0.05f, -0.04f), (0.05f, -0.04f), (-0.05f, 0.04f), (0.05f, 0.04f) })
                    Cyl(t, "Leg", new Vector3(x, 0.02f, z), 0.015f, 0.04f, "pink", false);
            });

        public static LootItem Painting(Transform p, Vector3 pos, float rotY, string canvas, int value = 900, float w = 1.0f, float h = 0.75f) =>
            Loot(p, "Gemälde", value, pos, rotY, t =>
            {
                Box(t, "Frame", new Vector3(0, 0, 0.02f), new Vector3(w, h, 0.04f), "gold", false);
                Box(t, "Canvas", new Vector3(0, 0, -0.002f), new Vector3(w - 0.12f, h - 0.12f, 0.01f), canvas, false);
                Sphere(t, "Sun", new Vector3(w * 0.15f, h * 0.12f, -0.01f), new Vector3(h * 0.25f, h * 0.25f, 0.01f), "yellow");
                Box(t, "Hill", new Vector3(-w * 0.1f, -h * 0.25f, -0.009f), new Vector3(w * 0.7f, h * 0.18f, 0.01f), "green", false);
            }, 1.2f);

        public static LootItem JewelryBox(Transform p, Vector3 pos, float rotY, int value = 450) =>
            Loot(p, "Schmuckkästchen", value, pos, rotY, t =>
            {
                Box(t, "Box", new Vector3(0, 0.04f, 0), new Vector3(0.2f, 0.08f, 0.14f), "velvet", false);
                Box(t, "Lid", new Vector3(0, 0.09f, 0), new Vector3(0.21f, 0.02f, 0.15f), "woodDark", false);
                Box(t, "Clasp", new Vector3(0, 0.07f, -0.072f), new Vector3(0.03f, 0.025f, 0.005f), "gold", false);
            });

        public static LootItem Diamonds(Transform p, Vector3 pos, float rotY, int value = 2200) =>
            Loot(p, "Diamanten", value, pos, rotY, t =>
            {
                Box(t, "Pouch", new Vector3(0, 0.03f, 0), new Vector3(0.12f, 0.06f, 0.1f), "velvetBlue", false);
                for (int i = 0; i < 5; i++)
                    Box(t, "Diamond", new Vector3(-0.04f + i * 0.02f, 0.07f, (i % 2) * 0.02f), Vector3.one * 0.02f, "gem", false)
                        .transform.localRotation = Quaternion.Euler(45, 45 + i * 20, 0);
            }, 0.5f);

        public static LootItem Bottle(Transform p, Vector3 pos, float rotY, string label = "Whisky", int value = 90) =>
            Loot(p, label, value, pos, rotY, t =>
            {
                Cyl(t, "Glass", new Vector3(0, 0.12f, 0), 0.045f, 0.24f, "orange", false);
                Cyl(t, "Neck", new Vector3(0, 0.27f, 0), 0.015f, 0.06f, "orange", false);
                Box(t, "Label", new Vector3(0, 0.12f, -0.045f), new Vector3(0.06f, 0.07f, 0.004f), "cream", false);
            });

        public static LootItem TipJar(Transform p, Vector3 pos, float rotY, int value = 25) =>
            Loot(p, "Trinkgeldglas", value, pos, rotY, t =>
            {
                Cyl(t, "Jar", new Vector3(0, 0.08f, 0), 0.06f, 0.16f, "glass", false);
                Cyl(t, "Coins", new Vector3(0, 0.03f, 0), 0.055f, 0.05f, "brass", false);
                Box(t, "Note", new Vector3(0.01f, 0.07f, 0), new Vector3(0.06f, 0.06f, 0.004f), "money", false);
            });

        // ================================================================ Möbel (eigene)

        public static void RoundTable(Transform parent, Vector3 pos, float r = 0.4f, float h = 0.75f, string top = "woodLight")
        {
            var t = Group(parent, "RoundTable", pos);
            Cyl(t, "Top", new Vector3(0, h - 0.02f, 0), r, 0.04f, top);
            Cyl(t, "Leg", new Vector3(0, h / 2f, 0), 0.04f, h, "black", false);
            Cyl(t, "Foot", new Vector3(0, 0.015f, 0), r * 0.55f, 0.03f, "black", false);
        }

        public static void Cup(Transform parent, Vector3 pos)
        {
            Cyl(parent, "Saucer", pos + new Vector3(0, 0.005f, 0), 0.06f, 0.01f, "white", false);
            Cyl(parent, "Cup", pos + new Vector3(0, 0.045f, 0), 0.035f, 0.07f, "white", false);
            Cyl(parent, "Coffee", pos + new Vector3(0, 0.078f, 0), 0.03f, 0.004f, "woodDark", false);
        }

        /// <summary>Zimmerpflanze (~1 m hoch bei size 1).</summary>
        public static void Plant(Transform parent, Vector3 pos, float size = 1f)
        {
            Furn("pottedPlant", parent, pos, pos.x * 37f % 360f, true, 0.75f * size);
        }

        public static void Rug(Transform parent, Vector3 center, Vector2 size, string mat)
        {
            Box(parent, "Rug", center + new Vector3(0, 0.006f, 0), new Vector3(size.x, 0.012f, size.y), mat, false);
        }

        /// <summary>Wandbild (nur Deko).</summary>
        public static void Picture(Transform parent, Vector3 pos, float rotY, float w, float h, string canvas)
        {
            var t = Group(parent, "Picture", pos, rotY);
            Box(t, "Frame", new Vector3(0, 0, 0.015f), new Vector3(w, h, 0.03f), "woodDark", false);
            Box(t, "Canvas", new Vector3(0, 0, -0.001f), new Vector3(w - 0.08f, h - 0.08f, 0.01f), canvas, false);
        }

        /// <summary>Gardinen/Vorhänge links+rechts eines Fensters (Innenseite).</summary>
        public static void Curtains(Transform parent, Vector3 center, float rotY, float width, float height, string mat = "fabric")
        {
            var t = Group(parent, "Curtains", center, rotY);
            Box(t, "Rod", new Vector3(0, height / 2 + 0.1f, 0), new Vector3(width + 0.5f, 0.03f, 0.03f), "brass", false);
            for (int s = -1; s <= 1; s += 2)
            {
                var c = Group(t, "Curtain", new Vector3(s * (width / 2 + 0.05f), 0, 0));
                for (int f = 0; f < 3; f++)
                    Box(c, "Fold", new Vector3(f * 0.09f * -s, 0, (f % 2) * 0.03f), new Vector3(0.1f, height + 0.15f, 0.025f), mat, false);
                c.gameObject.AddComponent<Sway>();
                Set(c.GetComponent<Sway>(), ("amplitude", 0.8f), ("axis", Vector3.right), ("frequency", 0.2f));
            }
        }

        // ================================================================ Glücksspiel, Strom, Leitern, Kameras

        /// <summary>Lotto-Terminal (6 aus 49) mit Jackpot-Anzeige. countertop = kleines Gerät auf dem Tresen.</summary>
        public static LottoTerminal LottoKiosk(Transform parent, Vector3 pos, float rotY, bool countertop, string label = "Lotto")
        {
            var (go, term) = Net<LottoTerminal>(parent, "LottoTerminal", pos, rotY);
            var t = go.transform;
            float baseY = 0f;
            if (!countertop)
            {
                BoxMM(t, "Stand", new Vector3(-0.35f, 0, -0.25f), new Vector3(0.35f, 1.05f, 0.25f), "red");
                BoxMM(t, "Desk", new Vector3(-0.4f, 1.05f, -0.35f), new Vector3(0.4f, 1.1f, 0.3f), "white", false);
                for (int i = 0; i < 4; i++)
                    Box(t, "Slip", new Vector3(-0.25f + i * 0.16f, 1.11f, -0.15f), new Vector3(0.12f, 0.004f, 0.18f), "cream", false);
                baseY = 1.1f;
            }
            BoxMM(t, "Body", new Vector3(-0.22f, baseY, -0.05f), new Vector3(0.22f, baseY + 0.42f, 0.18f), "yellow");
            var scr = Box(t, "Screen", new Vector3(0, baseY + 0.25f, -0.055f), new Vector3(0.36f, 0.24f, 0.01f), "screen", false);
            var jack = Text(t, "Jackpot", "JACKPOT\n$1.000.000", new Vector3(0, baseY + 0.19f, -0.065f), 0.06f, Color.white, "sans");
            BoxMM(t, "Header", new Vector3(-0.3f, baseY + 0.42f, -0.08f), new Vector3(0.3f, baseY + 0.62f, 0.2f), "red", false);
            Text(t, "Title", "LOTTO 6 aus 49", new Vector3(0, baseY + 0.47f, -0.09f), 0.09f, new Color(1f, 0.95f, 0.5f), "sans");
            Point(t, "Glow", new Vector3(0, baseY + 0.3f, -0.4f), new Color(1f, 0.9f, 0.6f), 1.6f, 0.6f);
            Set(term, ("displayName", label), ("jackpotText", jack));
            return term;
        }

        /// <summary>Rubbellos-Automat.</summary>
        public static void ScratchMachine(Transform parent, Vector3 pos, float rotY)
        {
            var (go, m) = Net<ScratchCardMachine>(parent, "ScratchMachine", pos, rotY);
            var t = go.transform;
            BoxMM(t, "Body", new Vector3(-0.3f, 0, -0.22f), new Vector3(0.3f, 1.55f, 0.22f), "teal");
            BoxMM(t, "Window", new Vector3(-0.22f, 0.8f, -0.23f), new Vector3(0.22f, 1.35f, -0.21f), "adPanel", false);
            for (int i = 0; i < 6; i++)
                Box(t, "Card", new Vector3(-0.15f + (i % 3) * 0.15f, 0.95f + (i / 3) * 0.22f, -0.235f), new Vector3(0.12f, 0.18f, 0.005f), i % 2 == 0 ? "yellow" : "pink", false);
            Text(t, "Title", "RUBBELLOSE", new Vector3(0, 1.4f, -0.23f), 0.09f, Color.white, "sans");
            Text(t, "Sub", "$1 · bis zu $500!", new Vector3(0, 0.66f, -0.23f), 0.06f, new Color(1f, 0.95f, 0.5f), "sans");
            Box(t, "Slot", new Vector3(0, 0.5f, -0.225f), new Vector3(0.2f, 0.03f, 0.01f), "black", false);
            Set(m, ("displayName", "Rubbellos-Automat"), ("holdTime", 0.3f));
        }

        /// <summary>Stromkasten (grau, Warnschild). Kappt den Strom der Bank (Sicherungs-Minispiel).</summary>
        public static FuseBox FuseBoxProp(Transform parent, Vector3 pos, float rotY, BankPower power, string label)
        {
            var (go, fb) = Net<FuseBox>(parent, "FuseBox", pos, rotY);
            var t = go.transform;
            BoxMM(t, "Cabinet", new Vector3(-0.35f, 0, -0.18f), new Vector3(0.35f, 0.95f, 0f), "steel");
            BoxMM(t, "DoorL", new Vector3(-0.33f, 0.02f, -0.2f), new Vector3(-0.005f, 0.93f, -0.18f), "steel", false);
            BoxMM(t, "DoorR", new Vector3(0.005f, 0.02f, -0.2f), new Vector3(0.33f, 0.93f, -0.18f), "steel", false);
            Box(t, "Warn", new Vector3(0, 0.72f, -0.205f), new Vector3(0.16f, 0.14f, 0.005f), "yellow", false);
            Text(t, "WarnTxt", "400 V", new Vector3(0, 0.69f, -0.21f), 0.05f, Color.black, "sans");
            Box(t, "Handle", new Vector3(0.05f, 0.45f, -0.22f), new Vector3(0.03f, 0.12f, 0.03f), "black", false);
            Set(fb, ("displayName", label), ("power", power));
            return fb;
        }

        /// <summary>
        /// Leiter: unten bei pos, Höhe height, Sprossen in der lokalen XY-Ebene; Spieler steht bei -Z und klettert
        /// Richtung +Z (rotY so wählen, dass +Z in die Wand zeigt).
        /// </summary>
        public static GameObject Ladder(Transform parent, Vector3 pos, float rotY, float height, float extraTop = 1f, string mat = "steel")
        {
            var t = Group(parent, "Ladder", pos, rotY);
            float h = height + extraTop;
            foreach (float x in new[] { -0.25f, 0.25f })
                Box(t, "Rail", new Vector3(x, h / 2f, 0.1f), new Vector3(0.05f, h, 0.05f), mat, false);
            for (float y = 0.3f; y < h - 0.05f; y += 0.3f)
                Cyl(t, "Rung", new Vector3(0, y, 0.1f), 0.02f, 0.5f, mat, false, new Vector3(0, 0, 90));
            var trigger = Group(t, "ClimbZone", Vector3.zero);
            var box = trigger.gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0, (height + 1.2f) / 2f, -0.3f);
            box.size = new Vector3(0.9f, height + 1.2f, 0.8f);
            trigger.gameObject.AddComponent<Friendslop.Gameplay.Ladder>();
            return t.gameObject;
        }

        /// <summary>Überwachungskamera mit Live-Bild (RenderTexture) für die Monitore im Wachraum.</summary>
        public static (SecurityCameraFeed feed, RenderTexture rt) SecurityCam(Transform parent, Vector3 pos, float rotY, int index, float pitch = 25f)
        {
            var cam = Group(parent, "SecurityCam_" + index, pos, rotY);
            cam.localRotation = Quaternion.Euler(pitch, rotY, 0f);
            Box(cam, "Body", new Vector3(0, 0, 0.15f), new Vector3(0.22f, 0.2f, 0.45f), "white", false);
            Box(cam, "Hood", new Vector3(0, 0.12f, 0.2f), new Vector3(0.26f, 0.03f, 0.5f), "white", false);
            Cyl(cam, "Lens", new Vector3(0, 0, 0.4f), 0.07f, 0.06f, "black", false, new Vector3(90, 0, 0));
            var led = Box(cam, "LED", new Vector3(0.07f, 0.07f, 0.38f), new Vector3(0.03f, 0.03f, 0.03f), "ledRed", false);
            Box(cam, "Mount", new Vector3(0, 0.15f, 0), new Vector3(0.06f, 0.2f, 0.06f), "steelDark", false);
            var rt = RenderTex("RT_SecurityCam_" + index, 256, 160);
            var camGo = new GameObject("FeedCamera");
            camGo.transform.SetParent(cam, false);
            camGo.transform.localPosition = new Vector3(0, 0, 0.46f);
            var c = camGo.AddComponent<Camera>();
            c.fieldOfView = 80f; c.nearClipPlane = 0.1f; c.farClipPlane = 28f;
            c.targetTexture = rt; c.allowHDR = false; c.allowMSAA = false; c.enabled = false;
            var data = c.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = false; data.renderShadows = false;
            var feed = cam.gameObject.AddComponent<SecurityCameraFeed>();
            Set(feed, ("cam", c), ("frameOffset", index), ("pivot", cam), ("led", led.GetComponent<Renderer>()), ("panDegrees", 22f));
            return (feed, rt);
        }

        /// <summary>Monitor mit Live-Bild (Quad mit UV 0..1), Bildschirm zeigt nach -Z (lokal).</summary>
        public static Renderer Monitor(Transform parent, Vector3 pos, float rotY, RenderTexture rt, string label)
        {
            var t = Group(parent, "Monitor_" + label, pos, rotY);
            Box(t, "Case", new Vector3(0, 0, 0.04f), new Vector3(0.62f, 0.4f, 0.06f), "black", false);
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.name = "Screen";
            q.transform.SetParent(t, false);
            q.transform.localPosition = new Vector3(0, 0, 0.005f);
            q.transform.localScale = new Vector3(0.56f, 0.34f, 1f);
            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = UnlitMat("M_Feed_" + label, rt);
            r.shadowCastingMode = ShadowCastingMode.Off;
            Text(t, "Label", label, new Vector3(-0.2f, 0.13f, -0.002f), 0.035f, new Color(1f, 1f, 1f, 0.85f), "sans", 0f, null, 0f, TMPro.TextAlignmentOptions.Left, 0.3f);
            return r;
        }

        // ================================================================ Straße

        /// <summary>Ampel: Mast + Ausleger + Signalkopf (3 Linsen). Kopf zeigt nach -Z (lokal).</summary>
        public static GameObject TrafficLight(Transform parent, Vector3 pos, float rotY, TrafficAxis axis)
        {
            var t = Group(parent, "TrafficLight", pos, rotY);
            Cyl(t, "Pole", new Vector3(0, 2.4f, 0), 0.08f, 4.8f, "steelDark");
            Cyl(t, "Base", new Vector3(0, 0.1f, 0), 0.16f, 0.2f, "steelDark", false);
            Box(t, "Arm", new Vector3(-1.4f, 4.6f, 0), new Vector3(2.8f, 0.1f, 0.1f), "steelDark", false);
            var head = Group(t, "Head", new Vector3(-2.6f, 4.0f, 0));
            Box(head, "Housing", new Vector3(0, 0, 0), new Vector3(0.36f, 1.05f, 0.28f), "black", false);
            Box(head, "Backplate", new Vector3(0, 0, 0.16f), new Vector3(0.55f, 1.25f, 0.03f), "yellow", false);
            Renderer Lens(string n, float y, string mat)
            {
                Box(head, "Visor", new Vector3(0, y + 0.13f, -0.2f), new Vector3(0.3f, 0.03f, 0.14f), "black", false);
                var lens = Cyl(head, n, new Vector3(0, y, -0.15f), 0.11f, 0.04f, mat, false, new Vector3(90, 0, 0));
                return lens.GetComponent<Renderer>();
            }
            var red = Lens("Red", 0.32f, "sigOff");
            var yellow = Lens("Yellow", 0f, "sigOff");
            var green = Lens("Green", -0.32f, "sigOff");
            // Fußgängerampel am Mast
            Box(t, "PedBox", new Vector3(0, 2.6f, -0.15f), new Vector3(0.25f, 0.45f, 0.15f), "black", false);
            Box(t, "PedButton", new Vector3(0, 1.1f, -0.12f), new Vector3(0.12f, 0.18f, 0.08f), "yellow", false);
            var sig = t.gameObject.AddComponent<TrafficSignal>();
            Set(sig, ("axis", axis), ("red", red), ("yellow", yellow), ("green", green),
                ("redOn", M("sigRed")), ("yellowOn", M("sigYellow")), ("greenOn", M("sigGreen")), ("off", M("sigOff")));
            return t.gameObject;
        }

        /// <summary>Kenney-Auto mit glänzendem Lack, Scheinwerfern, Rücklichtern und Glas-Andeutung.</summary>
        public static GameObject Car(Transform parent, string model, Vector3 pos, float rotY, bool lightsOn, out Transform[] wheels)
        {
            var root = Group(parent, "Car_" + model, pos, rotY);
            var g = Place("Cars/" + model, root, Vector3.zero, 0f, CarScale, true);
            var paint = M("carPaint");
            foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterial = paint;
            var b = WorldBounds(g);
            var min = root.InverseTransformPoint(b.min); var max = root.InverseTransformPoint(b.max);
            var lo = Vector3.Min(min, max); var hi = Vector3.Max(min, max);
            float hy = lo.y + (hi.y - lo.y) * 0.38f;
            float wx = (hi.x - lo.x) * 0.32f;
            for (int s = -1; s <= 1; s += 2)
            {
                Box(root, "Headlight", new Vector3(s * wx, hy, hi.z - 0.03f), new Vector3(0.28f, 0.12f, 0.06f), lightsOn ? "headlight" : "chrome", false);
                Box(root, "Taillight", new Vector3(s * wx, hy + 0.05f, lo.z + 0.03f), new Vector3(0.3f, 0.1f, 0.06f), lightsOn ? "taillight" : "red", false);
            }
            Box(root, "PlateF", new Vector3(0, lo.y + 0.32f, hi.z - 0.01f), new Vector3(0.45f, 0.12f, 0.02f), "white", false);
            Box(root, "PlateR", new Vector3(0, lo.y + 0.38f, lo.z + 0.01f), new Vector3(0.45f, 0.12f, 0.02f), "white", false);
            if (lightsOn)
                Spot(root, "Beam", new Vector3(0, hy, hi.z + 0.1f), new Vector3(8, 0, 0), new Color(1f, 0.95f, 0.85f), 14f, 70f, 4f, false);
            var ws = new List<Transform>();
            foreach (var tr in g.GetComponentsInChildren<Transform>())
                if (tr.name.ToLower().Contains("wheel")) ws.Add(tr);
            wheels = ws.ToArray();
            return root.gameObject;
        }

        public static GameObject StreetLamp(Transform parent, Vector3 pos, float rotY)
        {
            var root = Group(parent, "StreetLamp", pos, rotY);
            var model = Place("CityRoads/light-curved", root, Vector3.zero, 0f, CityScale, true, center: false);
            var b = WorldBounds(model);
            var headW = new Vector3(b.center.x, b.max.y - 0.3f, b.min.z + 0.45f);
            // Kopf liegt lokal bei -Z; in lokale Koordinaten umrechnen
            var head = root.InverseTransformPoint(headW);
            head = new Vector3(0, head.y, Mathf.Min(head.z, -1.2f));
            var bulb = Box(root, "Bulb", head, new Vector3(0.4f, 0.1f, 0.65f), "lampGlow", false).GetComponent<Renderer>();
            bulb.shadowCastingMode = ShadowCastingMode.Off;
            Spot(root, "LampLight", head + Vector3.down * 0.2f, new Vector3(90, 0, 0), new Color(1f, 0.78f, 0.5f), 12f, 120f, 18f, false, 0);
            return root.gameObject;
        }
    }
}
