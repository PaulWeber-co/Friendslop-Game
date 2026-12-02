using System.Collections.Generic;
using Friendslop.Gameplay;
using UnityEngine;
using static Friendslop.EditorTools.Mockup.Kit;

namespace Friendslop.EditorTools.Mockup
{
    /// <summary>
    /// Begehbare Gebäude an der Kreuzung – jedes mit eigenem, "bewohntem" Interieur und Beute.
    /// Lokal: Ursprung vordere linke Ecke, Front nach -Z, x = Breite, z = Tiefe.
    /// </summary>
    public static class Houses
    {
        const float T = 0.3f; // Außenwandstärke

        // ================================================================ Helfer

        static Transform Shell(Transform t, float W, float D, float F, float H, string inner, string outer,
            Hole[] front, Hole[] back, Hole[] left, Hole[] right)
        {
            BoxMM(t, "Slab", new Vector3(0, 0, 0), new Vector3(W, F - 0.01f, D), "concrete");
            Wall(t, "Wall_Front", true, 0, W, 0, T, 0, F + H, inner, outer, -1, front);
            Wall(t, "Wall_Back", true, 0, W, D, T, 0, F + H, inner, outer, +1, back);
            Wall(t, "Wall_Left", false, T / 2, D - T / 2, 0, T, 0, F + H, inner, outer, -1, left);
            Wall(t, "Wall_Right", false, T / 2, D - T / 2, W, T, 0, F + H, inner, outer, +1, right);
            BoxMM(t, "Ceiling", new Vector3(-0.15f, F + H, -0.15f), new Vector3(W + 0.15f, F + H + 0.25f, D + 0.15f), "plaster");
            return t;
        }

        static void FloorFinish(Transform t, float x0, float z0, float x1, float z1, float F, string mat)
            => BoxMM(t, "Floor_" + mat, new Vector3(x0, F - 0.012f, z0), new Vector3(x1, F, z1), mat, false);

        /// <summary>Obere (nicht begehbare) Stockwerke: Block mit Fenstern, teils beleuchtet, mit Gardinen.</summary>
        static void UpperFloors(Transform t, float W, float D, float y0, int floors, float floorH, string outer,
            float[] frontX, float[] sideZ, bool leftSide, bool rightSide, int seed, string roofMat = "roof")
        {
            float y1 = y0 + floors * floorH;
            BoxMM(t, "Upper", new Vector3(-0.15f, y0, -0.15f), new Vector3(W + 0.15f, y1, D + 0.15f), outer);
            BoxMM(t, "Band", new Vector3(-0.22f, y0 - 0.05f, -0.22f), new Vector3(W + 0.22f, y0 + 0.2f, D + 0.22f), "trim", false);
            var rnd = new System.Random(seed);
            for (int f = 0; f < floors; f++)
            {
                float wy = y0 + f * floorH + 0.85f;
                foreach (float x in frontX)
                    FacadeWindow(t, new Vector3(x, wy, -0.15f), 0f, 1.1f, 1.5f, rnd.Next(3) > 0, rnd.Next(4) == 0);
                foreach (float z in sideZ)
                {
                    if (leftSide) FacadeWindow(t, new Vector3(-0.15f, wy, z), 90f, 1.1f, 1.5f, rnd.Next(3) > 0, false);
                    if (rightSide) FacadeWindow(t, new Vector3(W + 0.15f, wy, z), -90f, 1.1f, 1.5f, rnd.Next(3) > 0, false);
                }
                foreach (float x in frontX)
                    FacadeWindow(t, new Vector3(x, wy, D + 0.15f), 180f, 1.1f, 1.5f, rnd.Next(2) > 0, false);
            }
            BoxMM(t, "Cornice", new Vector3(-0.35f, y1 - 0.3f, -0.35f), new Vector3(W + 0.35f, y1, D + 0.35f), "trim", false);
            BoxMM(t, "Roof", new Vector3(-0.15f, y1, -0.15f), new Vector3(W + 0.15f, y1 + 0.15f, D + 0.15f), roofMat);
            BoxMM(t, "Parapet_F", new Vector3(-0.15f, y1, -0.15f), new Vector3(W + 0.15f, y1 + 0.6f, 0.1f), "stoneDark", false);
            BoxMM(t, "Parapet_B", new Vector3(-0.15f, y1, D - 0.1f), new Vector3(W + 0.15f, y1 + 0.6f, D + 0.15f), "stoneDark", false);
            BoxMM(t, "Chimney", new Vector3(W * 0.7f, y1, D * 0.6f), new Vector3(W * 0.7f + 0.6f, y1 + 1.4f, D * 0.6f + 0.6f), "bricksDark", false);
            if (seed % 2 == 0) Props.Steam(t, new Vector3(W * 0.7f + 0.3f, y1 + 1.45f, D * 0.6f + 0.3f), 2.5f, 0.5f, 5f, true);
            BoxMM(t, "RoofBox", new Vector3(1f, y1 + 0.15f, D * 0.5f), new Vector3(2.5f, y1 + 1.0f, D * 0.5f + 1.2f), "steel", false);
        }

        /// <summary>Fenster-Attrappe auf einer Fassade (zeigt nach -Z lokal). lit = warm beleuchtetes Zimmer.</summary>
        static void FacadeWindow(Transform parent, Vector3 pos, float rotY, float w, float h, bool lit, bool flowers)
        {
            var t = Group(parent, "Window", pos, rotY);
            BoxMM(t, "Inside", new Vector3(-w / 2, 0, -0.02f), new Vector3(w / 2, h, 0.0f), lit ? "windowWarm" : "windowDim", false);
            if (lit)
            {
                BoxMM(t, "CurtainL", new Vector3(-w / 2, 0.05f, -0.035f), new Vector3(-w / 2 + 0.22f, h - 0.05f, -0.025f), "curtain", false);
                BoxMM(t, "CurtainR", new Vector3(w / 2 - 0.22f, 0.05f, -0.035f), new Vector3(w / 2, h - 0.05f, -0.025f), "curtain", false);
            }
            BoxMM(t, "Glass", new Vector3(-w / 2, 0, -0.05f), new Vector3(w / 2, h, -0.04f), "glass", false);
            BoxMM(t, "FrameL", new Vector3(-w / 2 - 0.06f, -0.02f, -0.08f), new Vector3(-w / 2, h + 0.02f, -0.02f), "white", false);
            BoxMM(t, "FrameR", new Vector3(w / 2, -0.02f, -0.08f), new Vector3(w / 2 + 0.06f, h + 0.02f, -0.02f), "white", false);
            BoxMM(t, "FrameT", new Vector3(-w / 2 - 0.06f, h, -0.08f), new Vector3(w / 2 + 0.06f, h + 0.06f, -0.02f), "white", false);
            BoxMM(t, "Mullion", new Vector3(-0.03f, 0, -0.07f), new Vector3(0.03f, h, -0.04f), "white", false);
            BoxMM(t, "Transom", new Vector3(-w / 2, h * 0.7f, -0.07f), new Vector3(w / 2, h * 0.7f + 0.05f, -0.04f), "white", false);
            BoxMM(t, "Sill", new Vector3(-w / 2 - 0.1f, -0.08f, -0.16f), new Vector3(w / 2 + 0.1f, 0f, -0.0f), "stoneDark", false);
            BoxMM(t, "Lintel", new Vector3(-w / 2 - 0.12f, h + 0.06f, -0.12f), new Vector3(w / 2 + 0.12f, h + 0.22f, 0f), "trim", false);
            if (flowers)
            {
                BoxMM(t, "FlowerBox", new Vector3(-w / 2, -0.28f, -0.32f), new Vector3(w / 2, -0.08f, -0.12f), "woodDark", false);
                for (int i = 0; i < 5; i++)
                    Sphere(t, "Flower", new Vector3(-w / 2 + 0.12f + i * (w - 0.24f) / 4f, -0.02f, -0.22f), Vector3.one * 0.18f,
                        i % 2 == 0 ? "pink" : "leaf");
            }
        }

        static void Awning(Transform parent, float x0, float x1, float y, float depth, string a, string b)
        {
            var t = Group(parent, "Awning", new Vector3(0, y, 0));
            t.localRotation = Quaternion.Euler(-18f, 0, 0);
            int n = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 0.5f));
            float sw = (x1 - x0) / n;
            for (int i = 0; i < n; i++)
            {
                BoxMM(t, "Stripe", new Vector3(x0 + i * sw, 0, -depth), new Vector3(x0 + (i + 1) * sw, 0.04f, 0), i % 2 == 0 ? a : b, false);
                BoxMM(t, "Valance", new Vector3(x0 + i * sw, -0.25f, -depth - 0.02f), new Vector3(x0 + (i + 1) * sw, 0.02f, -depth), i % 2 == 0 ? a : b, false);
            }
            BoxMM(t, "Bar", new Vector3(x0, -0.03f, -0.05f), new Vector3(x1, 0.06f, 0.02f), "steelDark", false);
        }

        static void SignBoard(Transform parent, Vector3 center, float w, float h, string bg, string text, string font,
            Color color, float textH, float depth = 0.025f)
        {
            Box(parent, "SignBoard", center + new Vector3(0, 0, 0.0f), new Vector3(w, h, 0.08f), bg, false);
            Text(parent, "SignText", text, center + new Vector3(0, -textH * 0.08f, -0.06f), textH, color, font, depth, color * 0.5f);
        }

        static void TileSkin(Transform t, float x0, float z0, float x1, float z1, float y0, float h)
            => BoxMM(t, "TileSkin", new Vector3(x0, y0, z0), new Vector3(x1, y0 + h, z1), "tilesWall", false);

        static void Neon(Transform parent, string text, Vector3 pos, float h, Color color, float rotY = 0f)
        {
            var txt = Text(parent, "Neon_" + text, text, pos, h, color * 1.0f, "sans", 0f, null, rotY);
            var l = Point(parent, "NeonGlow", pos + Quaternion.Euler(0, rotY, 0) * new Vector3(0, h * 0.4f, -0.3f), color, 3.5f, 1.8f);
            Set(l.gameObject.AddComponent<LightFlicker>(), ("style", LightFlicker.Style.Neon), ("targetLight", l));
        }

        static List<(Light, Renderer)> Lamps(params (Light, Renderer)[] l) => new List<(Light, Renderer)>(l);

        // ================================================================ 1) Café Kiez (NW-Ecke)

        public static GameObject Cafe()
        {
            const float W = 14f, D = 12f, F = 0.25f, H = 3.3f;
            var root = new GameObject("Cafe_Kiez");
            var t = root.transform;
            float top = F + H;
            Shell(t, W, D, F, H, "plasterWarm", "bricks",
                new[] { Shop(0.6f, 5.6f, F + 0.45f, F + 2.8f), DoorHole(6.2f, 7.6f, F, F + 2.4f), Shop(8.2f, 13.4f, F + 0.45f, F + 2.8f) },
                new[] { Win(2f, 3.5f, F + 1.2f, F + 2.4f), DoorHole(11.4f, 12.4f, F, F + 2.2f) },
                new[] { Win(9f, 10.5f, F + 1.2f, F + 2.4f) },
                new[] { Shop(1f, 3.5f, F + 0.45f, F + 2.8f), Shop(4.2f, 6.8f, F + 0.45f, F + 2.8f), Win(9f, 11f, F + 1.2f, F + 2.4f) });
            FloorFinish(t, 0.15f, 0.15f, W - 0.15f, 7.5f, F, "parquet");
            FloorFinish(t, 7f, 7.5f, W - 0.15f, D - 0.15f, F, "tiles");
            FloorFinish(t, 0.15f, 7.5f, 7f, D - 0.15f, F, "concrete");
            UpperFloors(t, W, D, top + 0.25f, 2, 2.9f, "plasterOchre", new[] { 1.6f, 4.4f, 7.2f, 10f, 12.6f }, new[] { 2f, 6f, 10f }, false, true, 11);

            // Innenwände
            Wall(t, "Wall_Back", true, 0.15f, W - 0.15f, 7.5f, 0.15f, F, top, "wallpaperGreen", null, 0,
                DoorHole(2f, 3f, F, F + 2.2f), DoorHole(10f, 11f, F, F + 2.2f));
            Wall(t, "Wall_Kitchen", false, 7.6f, D - 0.15f, 7f, 0.15f, F, top, "plaster");
            Props.Door(t, "StorageDoor", new Vector3(2f, F, 7.5f), 0f, 1f, 2.2f, -95f, "woodDark", true, "Lager", false, 2.5f);
            Props.Door(t, "KitchenDoor", new Vector3(10f, F, 7.5f), 0f, 1f, 2.2f, -95f, "steel", false, "Küchentür");
            Props.Door(t, "FrontDoor", new Vector3(6.2f, F, 0f), 0f, 1.4f, 2.4f, 95f, "teal", false, "Café-Tür", true);
            Props.Door(t, "BackDoor", new Vector3(11.4f, F, D), 0f, 1f, 2.2f, -95f, "steelDark", true, "Hintertür");

            // --- Gastraum
            BoxMM(t, "Bar", new Vector3(8.5f, F, 5.0f), new Vector3(12.8f, F + 1.05f, 5.7f), "woodDark");
            BoxMM(t, "BarTop", new Vector3(8.4f, F + 1.05f, 4.95f), new Vector3(12.9f, F + 1.12f, 5.75f), "marbleDark");
            for (float x = 8.7f; x < 12.6f; x += 0.7f)
                BoxMM(t, "BarSlat", new Vector3(x, F + 0.08f, 4.97f), new Vector3(x + 0.5f, F + 0.97f, 5.0f), "wood", false);
            Props.CashRegister(t, new Vector3(9.2f, F + 1.12f, 5.35f), 180f, 180, "Café-Kasse");
            Props.CoffeeMachine(t, new Vector3(10.6f, F + 1.12f, 5.4f), 0f, true);
            Props.TipJar(t, new Vector3(11.4f, F + 1.12f, 5.15f), 0f, 25);
            // Kuchenvitrine
            var cake = Group(t, "CakeVitrine", new Vector3(12.2f, F + 1.12f, 5.35f));
            BoxMM(cake, "Glass", new Vector3(-0.5f, 0, -0.3f), new Vector3(0.5f, 0.45f, 0.3f), "glass", false);
            string[] cakeCols = { "pink", "cream", "woodDark", "yellow" };
            for (int i = 0; i < 4; i++)
            {
                Cyl(cake, "Cake", new Vector3(-0.3f + i * 0.2f, 0.07f, 0), 0.08f, 0.12f, cakeCols[i], false);
                Sphere(cake, "Cherry", new Vector3(-0.3f + i * 0.2f, 0.15f, 0), Vector3.one * 0.03f, "red");
            }
            Point(cake, "CakeLight", new Vector3(0, 0.4f, 0), new Color(1f, 0.95f, 0.85f), 1f, 0.6f);
            // Rückwand: Regal + Kreidetafel
            BoxMM(t, "BackShelf", new Vector3(8.6f, F + 1.4f, 7.15f), new Vector3(13.4f, F + 1.44f, 7.42f), "woodDark", false);
            for (int i = 0; i < 10; i++)
                Props.Cup(t, new Vector3(8.8f + i * 0.45f, F + 1.44f, 7.28f));
            for (int i = 0; i < 6; i++)
                BoxMM(t, "CoffeeBag", new Vector3(8.8f + i * 0.75f, F + 1.0f, 7.2f), new Vector3(9.1f + i * 0.75f, F + 1.35f, 7.4f), i % 2 == 0 ? "woodDark" : "teal", false);
            BoxMM(t, "Chalkboard", new Vector3(8.6f, F + 1.75f, 7.36f), new Vector3(13.4f, F + 3.05f, 7.42f), "chalkboard", false);
            BoxMM(t, "ChalkFrame", new Vector3(8.55f, F + 1.7f, 7.4f), new Vector3(13.45f, F + 3.1f, 7.43f), "wood", false);
            Text(t, "Menu1", "Kaffee ........ 2,80", new Vector3(11f, F + 2.7f, 7.34f), 0.16f, new Color(0.95f, 0.95f, 0.9f), "sans");
            Text(t, "Menu2", "Cappuccino ... 3,40", new Vector3(11f, F + 2.45f, 7.34f), 0.16f, new Color(0.95f, 0.95f, 0.9f), "sans");
            Text(t, "Menu3", "Kuchen ........ 3,90", new Vector3(11f, F + 2.2f, 7.34f), 0.16f, new Color(1f, 0.75f, 0.8f), "sans");
            Text(t, "Menu4", "Heute: Apfelstrudel!", new Vector3(11f, F + 1.92f, 7.34f), 0.15f, new Color(0.7f, 0.95f, 1f), "script");
            // Tische
            var cafeLamps = new List<(Light, Renderer)>();
            foreach (var (x, z) in new[] { (1.6f, 1.7f), (4.2f, 1.7f), (1.6f, 4.5f), (4.2f, 4.5f), (12.6f, 2.0f) })
            {
                Props.RoundTable(t, new Vector3(x, F, z), 0.42f);
                Furn("chair", t, new Vector3(x - 0.7f, F, z), -90f);
                Furn("chair", t, new Vector3(x + 0.7f, F, z), 90f);
                Props.Cup(t, new Vector3(x - 0.15f, F + 0.75f, z + 0.1f));
                if (x < 5f) Props.Cup(t, new Vector3(x + 0.18f, F + 0.75f, z - 0.05f));
                cafeLamps.Add(Pendant(t, new Vector3(x, top, z), 1.4f, Warm, 3.5f, "tealDark"));
            }
            Props.Phone(t, new Vector3(4.35f, F + 0.75f, 1.55f), 40f, 180);
            Box(t, "Newspaper", new Vector3(1.4f, F + 0.76f, 4.6f), new Vector3(0.35f, 0.01f, 0.25f), "cream", false);
            Props.Plant(t, new Vector3(0.6f, F, 6.8f));
            Props.Plant(t, new Vector3(7.3f, F, 6.6f), 0.8f);
            Props.Plant(t, new Vector3(13.4f, F, 6.8f));
            Furn("plantSmall2", t, new Vector3(9.2f, F + 1.12f, 5.6f), 0f, false);
            Props.Picture(t, new Vector3(0.17f, F + 1.9f, 3f), -90f, 1.0f, 0.7f, "canvasSunset");
            Props.Picture(t, new Vector3(0.17f, F + 1.9f, 5.2f), -90f, 0.7f, 0.9f, "canvasGreen");
            cafeLamps.Add(CeilingLight(t, new Vector3(10.6f, top, 6.4f), Warm, 4f, 6f, false));
            Props.LightSwitch(t, new Vector3(5.9f, F + 1.3f, 0.16f), 180f, cafeLamps, "Licht Café");
            Neon(t, "OPEN", new Vector3(3.1f, F + 2.25f, 0.22f), 0.35f, new Color(1f, 0.35f, 0.65f));

            // --- Lager / Büro der Besitzerin
            for (int i = 0; i < 3; i++) Furn("bookcaseOpen", t, new Vector3(0.45f, F, 8.3f + i * 0.85f), -90f);
            for (int i = 0; i < 5; i++)
                Furn("cardboardBoxClosed", t, new Vector3(1.2f + (i % 3) * 0.55f, F + (i / 3) * 0.56f, 11.4f), i * 17f, true, 1.1f);
            Furn("desk", t, new Vector3(4.5f, F, 11.4f), 180f);
            Furn("chairDesk", t, new Vector3(4.5f, F, 10.6f), 0f);
            Props.Laptop(t, new Vector3(4.3f, F + 0.77f, 11.4f), 180f, 350);
            Props.Wallet(t, new Vector3(5.1f, F + 0.77f, 11.6f), 30f, 45);
            Props.Safe(t, "CafeSafe", new Vector3(6.4f, F, 8.3f), 90f, 0.65f, 650, 5f, "Tresor (Tagesumsatz)");
            Furn("coatRackStanding", t, new Vector3(6.5f, F, 11.5f), 0f);
            var storeLamp = CeilingLight(t, new Vector3(3.5f, top, 9.8f), Cold, 4f, 6f, false);
            Props.LightSwitch(t, new Vector3(3.3f, F + 1.3f, 7.59f), 0f, Lamps(storeLamp), "Licht Lager");

            // --- Küche
            string[] kitchen = { "kitchenCabinet", "kitchenSink", "kitchenCabinet", "kitchenStove", "kitchenStove", "kitchenCabinet", "kitchenCabinetDrawer" };
            for (int i = 0; i < kitchen.Length; i++)
                Furn(kitchen[i], t, new Vector3(7.6f + i * 0.86f, F, D - 0.6f), 0f);
            BoxMM(t, "Backsplash", new Vector3(7.2f, F + 0.9f, D - 0.17f), new Vector3(13.85f, F + 1.7f, D - 0.15f), "tilesWall", false);
            BoxMM(t, "Hood", new Vector3(10.1f, F + 2.0f, D - 0.75f), new Vector3(11.9f, F + 2.5f, D - 0.15f), "chrome", false);
            Cyl(t, "Pot", new Vector3(10.4f, F + 1.0f, D - 0.6f), 0.15f, 0.2f, "steel", false);
            Cyl(t, "Pan", new Vector3(11.2f, F + 0.93f, D - 0.6f), 0.18f, 0.05f, "black", false);
            Props.Steam(t, new Vector3(10.4f, F + 1.12f, D - 0.6f), 0.6f, 0.15f, 6f, true);
            Furn("kitchenFridgeLarge", t, new Vector3(13.4f, F, 8.6f), 90f);
            BoxMM(t, "PrepTable", new Vector3(9.3f, F, 8.7f), new Vector3(12.2f, F + 0.9f, 9.5f), "chrome");
            Furn("kitchenMicrowave", t, new Vector3(9.6f, F + 0.9f, 9.1f), 0f, false);
            Furn("kitchenBlender", t, new Vector3(11.8f, F + 0.9f, 9.1f), 0f, false);
            var kLamps = Lamps(CeilingLight(t, new Vector3(9.5f, top, 9.8f), Cold, 4f, 6f, false),
                CeilingLight(t, new Vector3(12.2f, top, 9.8f), Cold, 4f, 6f, false));
            Props.LightSwitch(t, new Vector3(11.3f, F + 1.3f, 7.59f), 0f, kLamps, "Licht Küche");

            // --- Außen: Markise, Schild, Sitzplätze
            Awning(t, 0.3f, 13.7f, F + 3.05f, 1.6f, "teal", "cream");
            SignBoard(t, new Vector3(7f, F + 3.25f + 0.55f, -0.2f), 5f, 0.9f, "tealDark", "Café Kiez", "script", new Color(1f, 0.93f, 0.8f), 0.55f);
            Spot(t, "SignLight", new Vector3(7f, F + 4.6f, -0.9f), new Vector3(50, 0, 0), Warm, 5f, 70f, 4f, false);
            foreach (float x in new[] { 2.2f, 5.0f, 9.5f, 12.2f })
            {
                Props.RoundTable(t, new Vector3(x, 0, -2.6f), 0.4f);
                Furn("chair", t, new Vector3(x - 0.65f, 0, -2.6f), -90f);
                Furn("chair", t, new Vector3(x + 0.65f, 0, -2.6f), 90f);
                Props.Cup(t, new Vector3(x, 0.75f, -2.6f));
            }
            Place("CityCommercial/detail-parasol-a", t, new Vector3(3.6f, 0, -2.6f), 0f, BuildingScale, false);
            Place("CityCommercial/detail-parasol-b", t, new Vector3(10.85f, 0, -2.6f), 0f, BuildingScale, false);
            var aframe = Group(t, "MenuStand", new Vector3(7.9f, 0, -1.2f), 15f);
            Box(aframe, "Board", new Vector3(0, 0.5f, 0), new Vector3(0.6f, 1f, 0.05f), "chalkboard", false).transform.localRotation = Quaternion.Euler(-12, 0, 0);
            Text(aframe, "Chalk", "Kaffee\n& Kuchen", new Vector3(0, 0.55f, -0.12f), 0.13f, Color.white, "script");
            Props.Plant(t, new Vector3(0.3f, 0, -0.6f), 0.9f);
            Props.Plant(t, new Vector3(13.7f, 0, -0.6f), 0.9f);

            SetStaticSmart(root);
            return root;
        }

        // ================================================================ 2) Juwelier Glanz (NW)

        public static GameObject Jeweler()
        {
            const float W = 10f, D = 10f, F = 0.25f, H = 3.3f;
            var root = new GameObject("Juwelier_Glanz");
            var t = root.transform;
            float top = F + H;
            Shell(t, W, D, F, H, "wallpaper", "stoneDark",
                new[] { Shop(0.5f, 3.9f, F + 0.6f, F + 2.7f), DoorHole(4.4f, 5.6f, F, F + 2.4f), Shop(6.1f, 9.5f, F + 0.6f, F + 2.7f) },
                new[] { Win(2f, 3.2f, F + 1.3f, F + 2.3f), DoorHole(8f, 9f, F, F + 2.2f) },
                new Hole[0],
                new[] { Win(7.2f, 8.6f, F + 1.2f, F + 2.4f) });
            FloorFinish(t, 0.15f, 0.15f, W - 0.15f, 6.5f, F, "marbleDark");
            FloorFinish(t, 0.15f, 6.5f, W - 0.15f, D - 0.15f, F, "parquet");
            UpperFloors(t, W, D, top + 0.25f, 2, 2.9f, "plasterRose", new[] { 1.5f, 3.8f, 6.2f, 8.5f }, new[] { 2.5f, 7f }, false, true, 22);
            Props.Rug(t, new Vector3(5f, F, 3.4f), new Vector2(3.2f, 4.2f), "velvet");

            Wall(t, "Wall_Workshop", true, 0.15f, W - 0.15f, 6.5f, 0.15f, F, top, "wallpaper", null, 0, DoorHole(1f, 2f, F, F + 2.2f));
            Props.Door(t, "FrontDoor", new Vector3(4.4f, F, 0f), 0f, 1.2f, 2.4f, 95f, "brass", true, "Ladentür", true, 4f);
            Props.Door(t, "WorkshopDoor", new Vector3(1f, F, 6.5f), 0f, 1f, 2.2f, -95f, "woodDark", true, "Werkstatt", false, 3f);
            Props.Door(t, "BackDoor", new Vector3(8f, F, D), 0f, 1f, 2.2f, -95f, "steelDark", true, "Hintertür", false, 4f);

            // Schaufensterauslage
            var showLamps = new List<(Light, Renderer)>();
            foreach (float cx in new[] { 2.2f, 7.8f })
            {
                BoxMM(t, "Podium", new Vector3(cx - 1.3f, F, 0.35f), new Vector3(cx + 1.3f, F + 0.6f, 1.0f), "velvetBlue");
                Props.Necklace(t, new Vector3(cx - 0.6f, F + 0.6f, 0.65f), 0f, 650);
                Props.Ring(t, new Vector3(cx, F + 0.6f, 0.6f), 0f, 450);
                Props.Watch(t, new Vector3(cx + 0.6f, F + 0.6f, 0.65f), 0f, 900, "silver");
                showLamps.Add((Spot(t, "WindowSpot", new Vector3(cx, top - 0.3f, 1.2f), new Vector3(70, 180, 0), new Color(1f, 0.96f, 0.9f), 4f, 45f, 5f, false), null));
            }
            // Vitrinen mit Schmuck
            Props.Vitrine(t, "Vitrine_L", new Vector3(1.0f, F, 3.4f), 90f, 2.4f, 0.7f);
            Props.Ring(t, new Vector3(1.0f, F + 0.87f, 2.6f), 0f, 400);
            Props.Ring(t, new Vector3(1.0f, F + 0.87f, 3.1f), 0f, 520, "gemRed");
            Props.Watch(t, new Vector3(1.0f, F + 0.87f, 3.7f), 0f, 1100, "gold");
            Props.Watch(t, new Vector3(1.0f, F + 0.87f, 4.2f), 0f, 850, "silver");
            Props.Vitrine(t, "Vitrine_R", new Vector3(9.0f, F, 3.4f), 90f, 2.4f, 0.7f);
            Props.Necklace(t, new Vector3(9.0f, F + 0.87f, 2.7f), -90f, 700);
            Props.Necklace(t, new Vector3(9.0f, F + 0.87f, 3.5f), -90f, 620);
            Props.Ring(t, new Vector3(9.0f, F + 0.87f, 4.2f), 0f, 480);
            Props.Vitrine(t, "Vitrine_C", new Vector3(5f, F, 3.2f), 0f, 1.8f, 0.7f);
            Props.Diamonds(t, new Vector3(4.6f, F + 0.87f, 3.2f), 0f, 1800);
            Props.Ring(t, new Vector3(5.4f, F + 0.87f, 3.15f), 0f, 950, "gem");
            // Verkaufstresen
            BoxMM(t, "Counter", new Vector3(3.3f, F, 5.2f), new Vector3(7.2f, F + 1.0f, 5.8f), "woodDark");
            BoxMM(t, "CounterTop", new Vector3(3.25f, F + 1.0f, 5.15f), new Vector3(7.25f, F + 1.06f, 5.85f), "marble");
            Props.CashRegister(t, new Vector3(6.4f, F + 1.06f, 5.5f), 180f, 120, "Kasse");
            Cyl(t, "Mirror", new Vector3(4.2f, F + 1.25f, 5.5f), 0.12f, 0.02f, "chrome", false, new Vector3(70, 0, 0));
            Furn("lampSquareTable", t, new Vector3(3.6f, F + 1.06f, 5.6f), 0f, false);
            Furn("loungeChair", t, new Vector3(4.2f, F, 4.3f), 180f, true, 0.8f);
            Furn("loungeChair", t, new Vector3(6.2f, F, 4.3f), 180f, true, 0.8f);
            Props.Plant(t, new Vector3(0.6f, F, 0.6f));
            Props.Plant(t, new Vector3(9.4f, F, 5.9f));
            // Kronleuchter
            var chand = Group(t, "Chandelier", new Vector3(5f, top - 0.5f, 3.2f));
            Cyl(chand, "Chain", new Vector3(0, 0.25f, 0), 0.01f, 0.5f, "brass", false);
            Cyl(chand, "Ring", Vector3.zero, 0.45f, 0.04f, "brass", false);
            var chGlows = new List<Renderer>();
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                var c = Sphere(chand, "Candle", new Vector3(Mathf.Cos(a) * 0.42f, 0.08f, Mathf.Sin(a) * 0.42f), new Vector3(0.06f, 0.12f, 0.06f), "lampGlow");
                chGlows.Add(c.GetComponent<Renderer>());
            }
            var chLight = Point(chand, "ChandelierLight", new Vector3(0, -0.1f, 0), WarmWhite, 7f, 4f);
            var jl = new List<(Light, Renderer)>(showLamps) { (chLight, chGlows[0]) };
            foreach (var g in chGlows) jl.Add((null, g));
            foreach (var (x, z) in new[] { (1.0f, 3.4f), (9.0f, 3.4f), (5f, 3.2f) })
                jl.Add((Spot(t, "VitrineSpot", new Vector3(x, top - 0.1f, z), new Vector3(90, 0, 0), new Color(1f, 0.97f, 0.92f), 4f, 40f, 6f, true, 1), null));
            Props.LightSwitch(t, new Vector3(4.1f, F + 1.3f, 0.16f), 180f, jl, "Licht Laden");
            Bank_SecurityCam(t, new Vector3(9.5f, top - 0.4f, 0.5f), -40f);

            // Werkstatt
            BoxMM(t, "Workbench", new Vector3(0.3f, F, 8.9f), new Vector3(4f, F + 0.9f, D - 0.2f), "woodLight");
            Furn("lampSquareTable", t, new Vector3(0.8f, F + 0.9f, 9.3f), 0f, false);
            for (int i = 0; i < 6; i++)
                Box(t, "Tool", new Vector3(1.4f + i * 0.35f, F + 0.92f, 9.2f), new Vector3(0.05f, 0.03f, 0.2f), i % 2 == 0 ? "steel" : "woodDark", false);
            Cyl(t, "Loupe", new Vector3(3.2f, F + 0.95f, 9.3f), 0.05f, 0.1f, "black", false, new Vector3(90, 0, 0));
            Props.Watch(t, new Vector3(2.6f, F + 0.9f, 9.25f), 30f, 750, "silver");
            Furn("stoolBar", t, new Vector3(2.2f, F, 8.3f), 0f);
            Props.Safe(t, "JewelerSafe", new Vector3(9.1f, F, 8.6f), 90f, 1.1f, 1200, 7f, "Juwelier-Safe");
            Props.GoldBar(t, new Vector3(9.1f, F + 0.22f, 8.6f), 90f, 1500);
            Props.Diamonds(t, new Vector3(9.1f, F + 0.7f, 8.6f), 0f, 2400);
            Furn("bookcaseClosedDoors", t, new Vector3(6f, F, D - 0.4f), 0f);
            Furn("desk", t, new Vector3(6.8f, F, 7.2f), 0f, true, 0.85f);
            Props.Laptop(t, new Vector3(6.8f, F + 0.65f, 7.3f), 0f, 300);
            var wl = CeilingLight(t, new Vector3(4f, top, 8.3f), WarmWhite, 4f, 6f, false);
            Props.LightSwitch(t, new Vector3(2.4f, F + 1.3f, 6.59f), 0f, Lamps(wl), "Licht Werkstatt");

            // Außen
            BoxMM(t, "SignBack", new Vector3(0.3f, F + 2.95f, -0.25f), new Vector3(W - 0.3f, F + 3.55f, -0.15f), "velvetBlue", false);
            Text(t, "Sign", "JUWELIER GLANZ", new Vector3(W / 2f, F + 3.06f, -0.3f), 0.42f, new Color(1f, 0.83f, 0.45f), "serif", 0.03f);
            Text(t, "SignSub", "Uhren · Schmuck · Gold", new Vector3(W / 2f, F + 2.82f, -0.2f), 0.13f, new Color(0.95f, 0.9f, 0.8f), "serif");
            Spot(t, "SignLight", new Vector3(W / 2f, F + 4.2f, -1.2f), new Vector3(45, 0, 0), WarmWhite, 5f, 70f, 4f, false);
            Box(t, "Bell", new Vector3(5.9f, F + 1.3f, -0.18f), new Vector3(0.08f, 0.12f, 0.03f), "brass", false);

            SetStaticSmart(root);
            return root;
        }

        static void Bank_SecurityCam(Transform parent, Vector3 pos, float rotY)
        {
            var cam = Group(parent, "SecurityCam", pos, rotY);
            cam.localRotation = Quaternion.Euler(25f, rotY, 0f);
            Box(cam, "Body", new Vector3(0, 0, 0.12f), new Vector3(0.16f, 0.15f, 0.35f), "white", false);
            Cyl(cam, "Lens", new Vector3(0, 0, 0.31f), 0.05f, 0.05f, "black", false, new Vector3(90, 0, 0));
            Box(cam, "LED", new Vector3(0.05f, 0.05f, 0.3f), Vector3.one * 0.02f, "ledRed", false);
        }

        // ================================================================ 3) Späti 24/7 (SW-Ecke)

        public static GameObject Spaeti()
        {
            const float W = 12f, D = 10f, F = 0.2f, H = 3.2f;
            var root = new GameObject("Spaeti_247");
            var t = root.transform;
            float top = F + H;
            Shell(t, W, D, F, H, "plaster", "bricks",
                new[] { DoorHole(1.0f, 2.2f, F, F + 2.3f), Shop(2.8f, 11.4f, F + 0.5f, F + 2.6f) },
                new[] { DoorHole(4f, 5f, F, F + 2.2f) },
                new[] { Shop(1.2f, 5.5f, F + 0.5f, F + 2.6f) },
                new Hole[0]);
            FloorFinish(t, 0.15f, 0.15f, W - 0.15f, 6.5f, F, "tiles");
            FloorFinish(t, 0.15f, 6.5f, W - 0.15f, D - 0.15f, F, "concrete");
            UpperFloors(t, W, D, top + 0.25f, 3, 2.8f, "plasterOchre", new[] { 1.6f, 4.2f, 6.8f, 9.4f }, new[] { 2f, 5f, 8f }, true, false, 33);

            Wall(t, "Wall_Back", true, 0.15f, W - 0.15f, 6.5f, 0.15f, F, top, "plaster", null, 0,
                DoorHole(4.4f, 5.4f, F, F + 2.2f), DoorHole(9.5f, 10.5f, F, F + 2.2f));
            Wall(t, "Wall_WC", false, 6.6f, D - 0.15f, 8.5f, 0.15f, F, top, "tilesWall");
            Props.Door(t, "FrontDoor", new Vector3(1.0f, F, 0f), 0f, 1.2f, 2.3f, 95f, "steelDark", false, "Ladentür", true);
            Props.Door(t, "StorageDoor", new Vector3(4.4f, F, 6.5f), 0f, 1f, 2.2f, -95f, "steelDark", true, "Lager", false, 2.5f);
            Props.Door(t, "WCDoor", new Vector3(9.5f, F, 6.5f), 0f, 1f, 2.2f, -95f, "white", false, "WC-Tür");
            Props.Door(t, "BackDoor", new Vector3(4f, F, D), 0f, 1f, 2.2f, -95f, "steelDark", true, "Hintertür");

            // Tresen mit Kasse
            BoxMM(t, "Counter", new Vector3(0.15f, F, 4.4f), new Vector3(3.4f, F + 1.0f, 5.1f), "woodLight");
            BoxMM(t, "CounterTop", new Vector3(0.15f, F + 1.0f, 4.35f), new Vector3(3.45f, F + 1.05f, 5.15f), "steelDark");
            Props.CashRegister(t, new Vector3(1.6f, F + 1.05f, 4.75f), 180f, 220, "Späti-Kasse");
            Props.LottoKiosk(t, new Vector3(2.75f, F + 1.05f, 4.62f), 0f, true, "Lotto-Terminal");
            Props.ScratchMachine(t, new Vector3(4.3f, F, 0.45f), 180f);
            for (int i = 0; i < 4; i++)
                BoxMM(t, "Candy", new Vector3(0.4f + i * 0.25f, F + 1.05f, 4.4f), new Vector3(0.6f + i * 0.25f, F + 1.2f, 4.6f), new[] { "red", "yellow", "blue", "pink" }[i], false);
            Props.Shelf(t, new Vector3(1.8f, F, 6.15f), 0f, 3.2f, 2.2f, false, 5);
            Props.Bottle(t, new Vector3(0.6f, F + 1.05f, 4.95f), 0f, "Wodka", 40);
            Props.Phone(t, new Vector3(2.2f, F + 1.05f, 4.95f), -15f, 150);
            Furn("stoolBar", t, new Vector3(1.2f, F, 5.7f), 0f);
            // Gänge
            Props.Shelf(t, new Vector3(7f, F, 2.0f), 0f, 4.5f, 1.6f, true, 1);
            Props.Shelf(t, new Vector3(7f, F, 3.9f), 0f, 4.5f, 1.6f, true, 2);
            for (int i = 0; i < 3; i++) Props.DrinkFridge(t, new Vector3(11.45f, F, 1.0f + i * 0.9f), 90f);
            Props.Atm(t, "ATM_Spaeti", new Vector3(W - 0.15f, F, 5.5f), 90f);
            // Eistruhe
            BoxMM(t, "Freezer", new Vector3(3.8f, F, 5.2f), new Vector3(5.4f, F + 0.85f, 6.0f), "white");
            BoxMM(t, "FreezerGlass", new Vector3(3.85f, F + 0.85f, 5.25f), new Vector3(5.35f, F + 0.87f, 5.95f), "glass", false);
            for (int i = 0; i < 6; i++)
                BoxMM(t, "IceCream", new Vector3(3.95f + i * 0.23f, F + 0.6f, 5.4f), new Vector3(4.15f + i * 0.23f, F + 0.8f, 5.8f), new[] { "pink", "cream", "woodDark", "yellow", "green", "blue" }[i], false);
            // Zeitungsständer
            var news = Group(t, "Newsstand", new Vector3(2.6f, F, 0.6f));
            BoxMM(news, "Rack", new Vector3(-0.4f, 0, -0.15f), new Vector3(0.4f, 1.1f, 0.15f), "steelDark");
            for (int i = 0; i < 3; i++)
                BoxMM(news, "Paper", new Vector3(-0.36f, 0.3f + i * 0.28f, -0.18f), new Vector3(0.36f, 0.5f + i * 0.28f, -0.15f), new[] { "cream", "red", "blue" }[i], false);
            // Leuchtstoffröhren
            var tubes = new List<(Light, Renderer)>();
            foreach (var p in new[] { new Vector3(2.5f, top, 2.5f), new Vector3(7f, top, 1.4f), new Vector3(7f, top, 4.4f), new Vector3(10.5f, top, 3f) })
                tubes.Add(CeilingLight(t, p, Cold, 5f, 6f, false, p.x > 6.9f && p.x < 7.1f && p.z < 2f));
            Props.LightSwitch(t, new Vector3(0.6f, F + 1.3f, 6.41f), 0f, tubes, "Licht Laden");
            Neon(t, "24/7", new Vector3(5.5f, F + 2.2f, 0.25f), 0.45f, new Color(0.3f, 1f, 1f));
            Neon(t, "OPEN", new Vector3(9.5f, F + 2.25f, 0.25f), 0.3f, new Color(1f, 0.35f, 0.6f));
            Bank_SecurityCam(t, new Vector3(0.4f, top - 0.4f, 6.2f), 150f);

            // Lager
            for (int i = 0; i < 8; i++)
                Furn("cardboardBoxClosed", t, new Vector3(0.6f + (i % 4) * 0.6f, F + (i / 4) * 0.56f, D - 0.6f), i * 23f, true, 1.1f);
            for (int s = 0; s < 3; s++)
            for (int l = 0; l < 3; l++)
                BoxMM(t, "Crate", new Vector3(5.6f + s * 0.45f, F + l * 0.32f, 7.2f), new Vector3(6.0f + s * 0.45f, F + 0.3f + l * 0.32f, 7.6f), new[] { "red", "yellow", "green" }[s], false);
            Furn("desk", t, new Vector3(2f, F, 7.4f), 180f, true, 0.9f);
            Furn("chair", t, new Vector3(2f, F, 8.1f), 180f);
            Furn("computerScreen", t, new Vector3(2f, F + 0.7f, 7.3f), 180f, false, 0.8f);
            Props.Safe(t, "CashBox", new Vector3(3.2f, F + 0.7f, 7.25f), 180f, 0.35f, 400, 2f, "Geldkassette");
            Cyl(t, "Bucket", new Vector3(7.9f, F + 0.2f, 9.5f), 0.18f, 0.4f, "blue", false);
            var sl = CeilingLight(t, new Vector3(4f, top, 8.3f), Cold, 3.5f, 6f, false);
            Props.LightSwitch(t, new Vector3(5.8f, F + 1.3f, 6.59f), 0f, Lamps(sl), "Licht Lager");
            // WC
            Furn("toilet", t, new Vector3(11.4f, F, 9.2f), 90f);
            Furn("bathroomSink", t, new Vector3(9.0f, F, 9.5f), -90f);
            Furn("bathroomMirror", t, new Vector3(8.7f, F + 1.1f, 9.5f), -90f, false);
            TileSkin(t, 8.6f, 6.6f, W - 0.15f, D - 0.15f, F, 0.01f);
            var wc = CeilingLight(t, new Vector3(10.3f, top, 8.3f), Cold, 2.5f, 4f, true);
            Props.LightSwitch(t, new Vector3(9.3f, F + 1.3f, 6.41f), 180f, Lamps(wc), "Licht WC");

            // Außen
            SignBoard(t, new Vector3(6.5f, F + 3.0f, -0.2f), 7.5f, 0.75f, "red", "SPÄTI · KIOSK", "sans", new Color(1f, 0.95f, 0.6f), 0.55f, 0.03f);
            Spot(t, "SignLight", new Vector3(6.5f, F + 4.3f, -1.2f), new Vector3(45, 0, 0), Warm, 5f, 80f, 4f, false);
            for (int s = 0; s < 2; s++)
            for (int l = 0; l < 3; l++)
                BoxMM(t, "BeerCrate", new Vector3(10.6f + s * 0.45f, l * 0.3f, -0.8f), new Vector3(11.0f + s * 0.45f, 0.28f + l * 0.3f, -0.45f), "green", false);
            Furn("bench", t, new Vector3(4.5f, 0, -0.6f), 0f, true, 1.2f);
            Box(t, "Poster", new Vector3(0.6f, F + 1.5f, -0.18f), new Vector3(0.7f, 1f, 0.01f), "adPanel", false);

            SetStaticSmart(root);
            return root;
        }

        // ================================================================ 4) Wohnung Heinz (SW)

        public static GameObject Apartment()
        {
            const float W = 12f, D = 12f, F = 0.3f, H = 2.9f;
            var root = new GameObject("Wohnung_Heinz");
            var t = root.transform;
            float top = F + H;
            float wy0 = F + 0.9f, wy1 = F + 2.3f;
            Shell(t, W, D, F, H, "wallpaper", "plasterRose",
                new[] { Win(1f, 3f, wy0, wy1), Win(4f, 6f, wy0, wy1), DoorHole(7.4f, 8.5f, F, F + 2.2f), Win(9.7f, 11.3f, wy0, wy1) },
                new[] { Win(1.5f, 3.5f, wy0, wy1), Win(4.5f, 6f, wy0, wy1), Win(10f, 11f, F + 1.4f, wy1) },
                new[] { Win(2f, 4f, wy0, wy1), Win(8f, 10f, wy0, wy1) },
                new[] { Win(2f, 3.5f, F + 1.2f, wy1) });
            FloorFinish(t, 0.15f, 0.15f, 7f, 6f, F, "parquet");
            FloorFinish(t, 7f, 0.15f, 9f, D - 0.15f, F, "parquet");
            FloorFinish(t, 9f, 0.15f, W - 0.15f, 6f, F, "tiles");
            FloorFinish(t, 0.15f, 6f, 7f, D - 0.15f, F, "carpetBlue");
            FloorFinish(t, 9f, 6f, W - 0.15f, D - 0.15f, F, "tiles");
            UpperFloors(t, W, D, top + 0.25f, 2, 2.9f, "plasterRose", new[] { 2f, 5f, 8f, 10.5f }, new[] { 3f, 9f }, true, true, 44);

            Wall(t, "Wall_Hall_L", false, 0.15f, D - 0.15f, 7f, 0.15f, F, top, "wallpaper", null, 0,
                DoorHole(2f, 3f, F, F + 2.1f), DoorHole(8f, 9f, F, F + 2.1f));
            Wall(t, "Wall_Hall_R", false, 0.15f, D - 0.15f, 9f, 0.15f, F, top, "plaster", null, 0,
                DoorHole(2f, 3f, F, F + 2.1f), DoorHole(8.5f, 9.5f, F, F + 2.1f));
            Wall(t, "Wall_Mid_L", true, 0.15f, 7f, 6f, 0.15f, F, top, "wallpaperGreen");
            Wall(t, "Wall_Mid_R", true, 9f, W - 0.15f, 6f, 0.15f, F, top, "tilesWall");
            Props.Door(t, "FrontDoor", new Vector3(7.4f, F, 0f), 0f, 1.1f, 2.2f, -95f, "woodDark", true, "Wohnungstür", false, 3f);
            Props.Door(t, "LivingDoor", new Vector3(7f, F, 2f), -90f, 1f, 2.1f, -95f, "white", false, "Wohnzimmertür", true);
            Props.Door(t, "BedroomDoor", new Vector3(7f, F, 8f), -90f, 1f, 2.1f, -95f, "white", false, "Schlafzimmertür");
            Props.Door(t, "KitchenDoor", new Vector3(9f, F, 2f), -90f, 1f, 2.1f, 95f, "white", false, "Küchentür");
            Props.Door(t, "BathDoor", new Vector3(9f, F, 8.5f), -90f, 1f, 2.1f, 95f, "white", false, "Badtür");

            // Wohnzimmer – Heinz schaut gerade fern
            Props.Television(t, new Vector3(3.5f, F, 5.65f), 0f, true);
            Props.Console(t, new Vector3(4.3f, F + 0.62f, 5.6f), 0f, 260);
            Furn("loungeSofa", t, new Vector3(3.5f, F, 1.6f), 180f);
            Furn("pillow", t, new Vector3(2.9f, F + 0.45f, 1.5f), 170f, false);
            Furn("tableCoffee", t, new Vector3(3.5f, F, 3.2f), 0f);
            Props.Bottle(t, new Vector3(3.2f, F + 0.46f, 3.2f), 0f, "Bierflasche", 2);
            Props.Phone(t, new Vector3(3.8f, F + 0.46f, 3.1f), 70f, 160);
            Box(t, "Remote", new Vector3(3.6f, F + 0.47f, 3.4f), new Vector3(0.05f, 0.02f, 0.16f), "black", false);
            Furn("loungeChair", t, new Vector3(6.2f, F, 3f), 90f);
            Furn("bookcaseOpen", t, new Vector3(0.45f, F, 4.6f), -90f);
            Furn("books", t, new Vector3(0.45f, F + 1.0f, 4.6f), -90f, false);
            Furn("lampRoundFloor", t, new Vector3(6.4f, F, 4.8f), 0f);
            var floorLamp = Point(t, "FloorLampLight", new Vector3(6.4f, F + 1.6f, 4.8f), Warm, 4f, 1.5f);
            Props.Rug(t, new Vector3(3.5f, F, 3f), new Vector2(3f, 2.2f), "carpet");
            Props.Plant(t, new Vector3(0.6f, F, 0.6f));
            Props.Picture(t, new Vector3(3.5f, F + 1.9f, 0.16f), 180f, 1.2f, 0.8f, "canvasGreen");
            Props.Painting(t, new Vector3(0.18f, F + 1.7f, 1.2f), -90f, "canvasSunset", 300, 0.7f, 0.55f);
            Props.Curtains(t, new Vector3(2f, F + 1.6f, 0.22f), 180f, 2f, 1.5f, "fabricGreen");
            Props.Curtains(t, new Vector3(5f, F + 1.6f, 0.22f), 180f, 2f, 1.5f, "fabricGreen");
            var living = Lamps(CeilingLight(t, new Vector3(3.5f, top, 3f), Warm, 4f, 6f), (floorLamp, null));
            Props.LightSwitch(t, new Vector3(6.85f, F + 1.3f, 1.6f), 90f, living, "Licht Wohnzimmer");

            // Flur
            Furn("coatRackStanding", t, new Vector3(8.6f, F, 1.0f), 0f);
            BoxMM(t, "ShoeRack", new Vector3(7.2f, F, 0.4f), new Vector3(7.5f, F + 0.45f, 1.4f), "woodLight");
            Box(t, "Shoes", new Vector3(7.55f, F + 0.05f, 0.7f), new Vector3(0.12f, 0.08f, 0.28f), "black", false);
            Box(t, "Mirror", new Vector3(7.1f, F + 1.5f, 4.5f), new Vector3(0.02f, 1.0f, 0.5f), "chrome", false);
            Props.Wallet(t, new Vector3(7.35f, F + 0.46f, 1.2f), 10f, 70);
            Props.Rug(t, new Vector3(8f, F, 3f), new Vector2(1.4f, 4f), "carpet");
            var hall = Lamps(CeilingLight(t, new Vector3(8f, top, 2.5f), Warm, 3f, 5f), CeilingLight(t, new Vector3(8f, top, 8.5f), Warm, 3f, 5f));
            Props.LightSwitch(t, new Vector3(8.75f, F + 1.3f, 0.16f), 180f, hall, "Licht Flur");

            // Küche
            float kx = W - 0.6f;
            string[] kitchen = { "kitchenCabinet", "kitchenSink", "kitchenCabinet", "kitchenStove", "kitchenCabinetDrawer" };
            for (int i = 0; i < kitchen.Length; i++) Furn(kitchen[i], t, new Vector3(kx, F, 0.8f + i * 0.86f), 90f);
            Furn("kitchenFridge", t, new Vector3(kx, F, 5.4f), 90f);
            for (int i = 0; i < 2; i++) Furn("kitchenCabinetUpper", t, new Vector3(W - 0.37f, F + 1.5f, 4.0f + i * 0.86f), 90f, false);
            Props.CoffeeMachine(t, new Vector3(kx, F + 0.9f, 0.8f), 90f);
            Furn("toaster", t, new Vector3(kx, F + 0.9f, 3.4f), 90f, false);
            Furn("table", t, new Vector3(10f, F, 4.4f), 90f, true, 0.6f);
            Furn("chair", t, new Vector3(9.6f, F, 4.4f), -90f);
            Furn("chair", t, new Vector3(10.4f, F, 3.6f), 180f);
            Props.Cup(t, new Vector3(10f, F + 0.39f, 4.5f));
            Props.Loot(t, "Haushaltskasse", 80, new Vector3(kx, F + 0.9f, 2.6f), 0f, tr =>
            {
                Cyl(tr, "Tin", new Vector3(0, 0.07f, 0), 0.07f, 0.14f, "red", false);
                Cyl(tr, "Lid", new Vector3(0, 0.145f, 0), 0.072f, 0.01f, "steel", false);
            });
            var kl = CeilingLight(t, new Vector3(10.5f, top, 3f), WarmWhite, 3.5f, 5f, false);
            Props.LightSwitch(t, new Vector3(9.15f, F + 1.3f, 3.4f), -90f, Lamps(kl), "Licht Küche");

            // Schlafzimmer
            Furn("bedDouble", t, new Vector3(3.5f, F, D - 1.3f), 0f);
            Props.Drawer(t, "Nightstand_L", new Vector3(2.0f, F, D - 0.45f), 0f, 60, "Nachttisch");
            Props.Drawer(t, "Nightstand_R", new Vector3(5.0f, F, D - 0.45f), 0f, 40, "Nachttisch");
            Props.Watch(t, new Vector3(5.0f, F + 0.58f, D - 0.4f), 20f, 800, "gold");
            Furn("lampSquareTable", t, new Vector3(2.0f, F + 0.58f, D - 0.35f), 0f, false);
            Furn("bookcaseClosedWide", t, new Vector3(6.7f, F, 10.6f), 90f);
            Furn("sideTable", t, new Vector3(2.5f, F, 6.35f), 180f);
            Props.JewelryBox(t, new Vector3(2.3f, F + 0.77f, 6.35f), 180f, 450);
            Props.Picture(t, new Vector3(3.5f, F + 1.9f, D - 0.17f), 0f, 1.4f, 0.6f, "canvasBlue");
            Props.Rug(t, new Vector3(3.5f, F, 9f), new Vector2(2.6f, 1.6f), "fabric");
            var bl = CeilingLight(t, new Vector3(3.5f, top, 9f), Warm, 3.5f, 5f);
            Props.LightSwitch(t, new Vector3(6.85f, F + 1.3f, 9.4f), 90f, Lamps(bl), "Licht Schlafzimmer");

            // Bad
            Furn("bathtub", t, new Vector3(10.5f, F, D - 0.7f), 0f);
            Furn("toilet", t, new Vector3(W - 0.55f, F, 7.0f), 90f);
            Furn("bathroomSink", t, new Vector3(W - 0.45f, F, 8.6f), 90f);
            Furn("bathroomMirror", t, new Vector3(W - 0.22f, F + 1.1f, 8.6f), 90f, false);
            TileSkin(t, 9.08f, 6.08f, W - 0.15f, D - 0.15f, F, 0.01f);
            var bathL = CeilingLight(t, new Vector3(10.5f, top, 8.5f), Cold, 2.5f, 4f, true);
            Props.LightSwitch(t, new Vector3(9.15f, F + 1.3f, 10f), -90f, Lamps(bathL), "Licht Bad");

            // Außen
            BoxMM(t, "Steps", new Vector3(7.2f, 0, -0.7f), new Vector3(8.7f, F - 0.1f, 0f), "stoneDark");
            var bell = Group(t, "Doorbells", new Vector3(8.9f, F + 1.3f, -0.17f));
            Box(bell, "Plate", Vector3.zero, new Vector3(0.18f, 0.4f, 0.02f), "brass", false);
            for (int i = 0; i < 4; i++) Box(bell, "Btn", new Vector3(0, -0.13f + i * 0.09f, -0.015f), new Vector3(0.06f, 0.04f, 0.01f), "white", false);
            Text(t, "HouseNo", "17", new Vector3(8f, F + 2.45f, -0.18f), 0.22f, Color.white, "serif");
            Spot(t, "DoorLight", new Vector3(8f, F + 2.7f, -0.4f), new Vector3(70, 0, 0), Warm, 5f, 100f, 3f, false);
            Box(t, "DoorLamp", new Vector3(8f, F + 2.75f, -0.2f), new Vector3(0.2f, 0.25f, 0.15f), "lampGlow", false);

            SetStaticSmart(root);
            return root;
        }

        // ================================================================ 5) Einfamilienhaus Becker (SE)

        public static GameObject FamilyHouse()
        {
            const float W = 12f, D = 10f, F = 0.3f, H1 = 2.8f;
            const float F2 = 3.4f, H2 = 2.6f;
            var root = new GameObject("Haus_Becker");
            var t = root.transform;
            float wy = 0.8f, wh = 2.2f;

            // --- Erdgeschoss
            BoxMM(t, "Slab", Vector3.zero, new Vector3(W, F - 0.01f, D), "concrete");
            Wall(t, "Wall_Front", true, 0, W, 0, T, 0, F2, "plaster", "plasterBlue", -1,
                Win(1f, 3f, F + wy, F + wh), DoorHole(5f, 6.1f, F, F + 2.2f), Win(8f, 11f, F + wy, F + wh));
            Wall(t, "Wall_Back", true, 0, W, D, T, 0, F2, "plaster", "plasterBlue", +1,
                Win(1f, 3.5f, F + wy, F + wh), Win(7.4f, 8.6f, F + 1.1f, F + wh), DoorHole(9f, 10f, F, F + 2.2f));
            Wall(t, "Wall_Left", false, T / 2, D - T / 2, 0, T, 0, F2, "plaster", "plasterBlue", -1, Win(4f, 6f, F + wy, F + wh));
            Wall(t, "Wall_Right", false, T / 2, D - T / 2, W, T, 0, F2, "plaster", "plasterBlue", +1, Win(6.5f, 8.5f, F + wy, F + wh));
            FloorFinish(t, 0.15f, 0.15f, 4f, D - 0.15f, F, "parquet");
            FloorFinish(t, 4f, 0.15f, 7f, D - 0.15f, F, "tiles");
            FloorFinish(t, 7f, 0.15f, W - 0.15f, 5f, F, "carpetGrey");
            FloorFinish(t, 7f, 5f, W - 0.15f, D - 0.15f, F, "tiles");
            Wall(t, "Wall_Living", false, 0.15f, D - 0.15f, 4f, 0.15f, F, F + H1, "wallpaper", null, 0, DoorHole(0.6f, 1.6f, F, F + 2.1f));
            Wall(t, "Wall_Office", false, 0.15f, D - 0.15f, 7f, 0.15f, F, F + H1, "plaster", null, 0,
                DoorHole(1f, 2f, F, F + 2.1f), DoorHole(6f, 7f, F, F + 2.1f));
            Wall(t, "Wall_Kitchen", true, 7f, W - 0.15f, 5f, 0.15f, F, F + H1, "plaster");
            Props.Door(t, "FrontDoor", new Vector3(5f, F, 0f), 0f, 1.1f, 2.2f, -95f, "red", true, "Haustür", false, 3.5f);
            Props.Door(t, "LivingDoor", new Vector3(4f, F, 0.6f), -90f, 1f, 2.1f, 95f, "white", false, "Wohnzimmertür", true);
            Props.Door(t, "OfficeDoor", new Vector3(7f, F, 1f), -90f, 1f, 2.1f, -95f, "white", false, "Arbeitszimmer", false);
            Props.Door(t, "KitchenDoor", new Vector3(7f, F, 6f), -90f, 1f, 2.1f, -95f, "white", false, "Küchentür");
            Props.Door(t, "GardenDoor", new Vector3(9f, F, D), 0f, 1f, 2.2f, 95f, "white", false, "Terrassentür", true);

            // Zwischendecke mit Treppenloch (x 4–5.2, z 1.9–7.2)
            BoxMM(t, "Floor2_A", new Vector3(0, F + H1, 0), new Vector3(4f, F2, D), "concrete");
            BoxMM(t, "Floor2_B", new Vector3(5.2f, F + H1, 0), new Vector3(W, F2, D), "concrete");
            BoxMM(t, "Floor2_C", new Vector3(4f, F + H1, 0), new Vector3(5.2f, F2, 1.9f), "concrete");
            BoxMM(t, "Floor2_D", new Vector3(4f, F + H1, 7.2f), new Vector3(5.2f, F2, D), "concrete");
            // Treppe (17 Stufen, Steigung ~18 cm)
            int steps = 17;
            float rise = (F2 - F) / steps;
            for (int i = 0; i < steps; i++)
                BoxMM(t, "Step", new Vector3(4.05f, F, 2.0f + i * 0.3f), new Vector3(5.15f, F + (i + 1) * rise, 2.0f + (i + 1) * 0.3f), i % 2 == 0 ? "wood" : "woodDark");
            var rail = Group(t, "Handrail", new Vector3(5.15f, F + 0.9f + (F2 - F) / 2f, 2.0f + steps * 0.15f));
            rail.localRotation = Quaternion.Euler(-Mathf.Atan2(F2 - F, steps * 0.3f) * Mathf.Rad2Deg, 0, 0);
            Box(rail, "Rail", Vector3.zero, new Vector3(0.05f, 0.05f, Mathf.Sqrt(Mathf.Pow(steps * 0.3f, 2) + Mathf.Pow(F2 - F, 2))), "woodDark", false);
            for (int i = 0; i < steps; i += 2)
                Cyl(t, "Baluster", new Vector3(5.12f, F + (i + 1) * rise + 0.45f, 2.15f + i * 0.3f), 0.015f, 0.9f, "white", false);

            // Wohnzimmer + Essbereich
            Props.Television(t, new Vector3(0.35f, F, 3f), -90f, false);
            Furn("loungeSofaCorner", t, new Vector3(3.0f, F, 2.4f), 90f);
            Furn("tableCoffee", t, new Vector3(1.8f, F, 3f), 90f, true, 0.8f);
            Props.Rug(t, new Vector3(2f, F, 3f), new Vector2(2.4f, 3f), "carpetBlue");
            Furn("bookcaseOpen", t, new Vector3(0.45f, F, 0.8f), -90f);
            Furn("lampRoundFloor", t, new Vector3(3.6f, F, 4.8f), 0f);
            Props.Console(t, new Vector3(0.45f, F + 0.65f, 3.5f), -90f, 300);
            Furn("table", t, new Vector3(2f, F, 8f), 90f);
            foreach (var (x, z, r) in new[] { (1.4f, 7.3f, 0f), (2.6f, 7.3f, 0f), (1.4f, 8.7f, 180f), (2.6f, 8.7f, 180f) })
                Furn("chairCushion", t, new Vector3(x, F, z), r);
            Props.Bottle(t, new Vector3(2f, F + 0.65f, 8f), 0f, "Rotwein", 45);
            Sphere(t, "FruitBowl", new Vector3(2.3f, F + 0.7f, 7.8f), new Vector3(0.3f, 0.1f, 0.3f), "orange");
            Furn("sideTable", t, new Vector3(0.45f, F, 8f), -90f);
            Props.Painting(t, new Vector3(2f, F + 1.7f, D - 0.17f), 0f, "canvasGreen", 650, 1.2f, 0.8f);
            Props.Plant(t, new Vector3(3.6f, F, 9.5f));
            var liv = Lamps(CeilingLight(t, new Vector3(2f, F + H1, 3f), Warm, 4f, 6f), Pendant(t, new Vector3(2f, F + H1, 8f), 0.9f, Warm, 3f, "white"));
            Props.LightSwitch(t, new Vector3(3.9f, F + 1.3f, 2.0f), 90f, liv, "Licht Wohnzimmer");

            // Flur
            Furn("coatRackStanding", t, new Vector3(6.5f, F, 0.6f), 0f);
            Props.Loot(t, "Autoschlüssel", 150, new Vector3(6.6f, F + 0.9f, 2.2f), 0f, tr =>
            {
                Cyl(tr, "Bowl", new Vector3(0, 0.03f, 0), 0.1f, 0.06f, "woodDark", false);
                Box(tr, "Key", new Vector3(0, 0.07f, 0), new Vector3(0.05f, 0.02f, 0.08f), "black", false);
            });
            BoxMM(t, "Sideboard", new Vector3(6.3f, F, 1.8f), new Vector3(6.85f, F + 0.9f, 2.7f), "woodLight");
            Box(t, "Mirror", new Vector3(6.84f, F + 1.5f, 2.25f), new Vector3(0.02f, 0.8f, 0.6f), "chrome", false);
            var hallL = CeilingLight(t, new Vector3(6f, F + H1, 5f), Warm, 3f, 5f);
            Props.LightSwitch(t, new Vector3(6.3f, F + 1.3f, 0.16f), 180f, Lamps(hallL), "Licht Flur");

            // Arbeitszimmer
            Furn("desk", t, new Vector3(9.5f, F, 0.7f), 180f);
            Furn("chairDesk", t, new Vector3(9.5f, F, 1.6f), 0f);
            Props.Laptop(t, new Vector3(9.4f, F + 0.77f, 0.75f), 180f, 450);
            Furn("lampSquareTable", t, new Vector3(10.3f, F + 0.77f, 0.6f), 0f, false);
            Box(t, "Papers", new Vector3(8.9f, F + 0.78f, 0.8f), new Vector3(0.3f, 0.02f, 0.22f), "white", false);
            Furn("bookcaseClosedWide", t, new Vector3(W - 0.4f, F, 2.5f), 90f);
            Props.Drawer(t, "FilingCabinet", new Vector3(7.6f, F, 4.4f), 90f, 150, "Aktenschrank", 0.5f, 1.1f, 0.6f, "steel");
            var offL = CeilingLight(t, new Vector3(9.5f, F + H1, 2.5f), WarmWhite, 3.5f, 5f, false);
            Props.LightSwitch(t, new Vector3(7.15f, F + 1.3f, 2.4f), -90f, Lamps(offL), "Licht Arbeitszimmer");

            // Küche
            Furn("kitchenCabinet", t, new Vector3(7.6f, F, D - 0.6f), 0f);
            Furn("kitchenCabinetDrawer", t, new Vector3(8.46f, F, D - 0.6f), 0f);
            Furn("kitchenSink", t, new Vector3(10.6f, F, D - 0.6f), 0f);
            Furn("kitchenStove", t, new Vector3(11.46f, F, D - 0.6f), 0f);
            Furn("kitchenFridgeLarge", t, new Vector3(W - 0.55f, F, 5.8f), 90f);
            BoxMM(t, "Island", new Vector3(8.6f, F, 6.8f), new Vector3(10.6f, F + 0.92f, 7.6f), "woodLight");
            BoxMM(t, "IslandTop", new Vector3(8.55f, F + 0.92f, 6.75f), new Vector3(10.65f, F + 0.97f, 7.65f), "marble");
            Furn("stoolBar", t, new Vector3(9.1f, F, 6.3f), 0f);
            Furn("stoolBar", t, new Vector3(10.1f, F, 6.3f), 0f);
            Props.CoffeeMachine(t, new Vector3(7.6f, F + 0.9f, D - 0.55f), 0f);
            Sphere(t, "Apples", new Vector3(9.6f, F + 1.02f, 7.2f), new Vector3(0.25f, 0.08f, 0.25f), "red");
            Props.PiggyBank(t, new Vector3(8.4f, F + 0.9f, D - 0.5f), 0f, 40);
            var kl = Lamps(Pendant(t, new Vector3(9.1f, F + H1, 7.2f), 0.8f, WarmWhite, 2.5f, "white"),
                Pendant(t, new Vector3(10.1f, F + H1, 7.2f), 0.8f, WarmWhite, 2.5f, "white"));
            Props.LightSwitch(t, new Vector3(7.15f, F + 1.3f, 7.4f), -90f, kl, "Licht Küche");

            // --- Obergeschoss
            Wall(t, "Wall2_Front", true, 0, W, 0, T, F2, F2 + H2, "plaster", "plasterBlue", -1,
                Win(1f, 3f, F2 + wy, F2 + 2.0f), Win(5.4f, 6.6f, F2 + wy, F2 + 2.0f), Win(8f, 11f, F2 + wy, F2 + 2.0f));
            Wall(t, "Wall2_Back", true, 0, W, D, T, F2, F2 + H2, "plaster", "plasterBlue", +1,
                Win(1.5f, 3f, F2 + wy, F2 + 2.0f), Win(8f, 10f, F2 + wy, F2 + 2.0f));
            Wall(t, "Wall2_Left", false, T / 2, D - T / 2, 0, T, F2, F2 + H2, "plaster", "plasterBlue", -1, Win(6f, 8f, F2 + wy, F2 + 2.0f));
            Wall(t, "Wall2_Right", false, T / 2, D - T / 2, W, T, F2, F2 + H2, "plaster", "plasterBlue", +1, Win(2f, 3.5f, F2 + wy, F2 + 2.0f));
            FloorFinish(t, 0.15f, 4f, 4f, D - 0.15f, F2, "carpet");
            FloorFinish(t, 0.15f, 0.15f, 4f, 4f, F2, "tiles");
            FloorFinish(t, 5.2f, 0.15f, 7f, D - 0.15f, F2, "parquet");
            FloorFinish(t, 4f, 7.2f, 5.2f, D - 0.15f, F2, "parquet");
            FloorFinish(t, 7f, 0.15f, W - 0.15f, 5f, F2, "carpetBlue");
            FloorFinish(t, 7f, 5f, W - 0.15f, D - 0.15f, F2, "parquet");
            Wall(t, "Wall2_Master", false, 0.15f, D - 0.15f, 4f, 0.15f, F2, F2 + H2, "wallpaperGreen", null, 0, DoorHole(8f, 9f, F2, F2 + 2.1f));
            Wall(t, "Wall2_Bath", true, 0.15f, 4f, 4f, 0.15f, F2, F2 + H2, "tilesWall", null, 0, DoorHole(1f, 2f, F2, F2 + 2.1f));
            Wall(t, "Wall2_Kids", false, 0.15f, D - 0.15f, 7f, 0.15f, F2, F2 + H2, "plaster", null, 0,
                DoorHole(1f, 2f, F2, F2 + 2.1f), DoorHole(8f, 9f, F2, F2 + 2.1f));
            Wall(t, "Wall2_KidsHobby", true, 7f, W - 0.15f, 5f, 0.15f, F2, F2 + H2, "wallpaper");
            BoxMM(t, "Ceiling2", new Vector3(-0.15f, F2 + H2, -0.15f), new Vector3(W + 0.15f, F2 + H2 + 0.2f, D + 0.15f), "plaster");
            // Geländer am Treppenloch
            BoxMM(t, "RailTop_Side", new Vector3(5.17f, F2 + 0.9f, 1.9f), new Vector3(5.23f, F2 + 0.95f, 7.2f), "woodDark", false);
            BoxMM(t, "RailTop_Front", new Vector3(4f, F2 + 0.9f, 1.87f), new Vector3(5.2f, F2 + 0.95f, 1.93f), "woodDark", false);
            BoxMM(t, "RailCol_Side", new Vector3(5.18f, F2, 1.9f), new Vector3(5.22f, F2 + 0.9f, 7.2f), "glass");
            BoxMM(t, "RailCol_Front", new Vector3(4f, F2, 1.88f), new Vector3(5.2f, F2 + 0.9f, 1.92f), "glass");
            Props.Door(t, "MasterDoor", new Vector3(4f, F2, 8f), -90f, 1f, 2.1f, 95f, "white", false, "Schlafzimmertür");
            Props.Door(t, "BathDoor2", new Vector3(1f, F2, 4f), 0f, 1f, 2.1f, 95f, "white", false, "Badtür");
            Props.Door(t, "KidsDoor", new Vector3(7f, F2, 1f), -90f, 1f, 2.1f, -95f, "yellow", false, "Kinderzimmer");
            Props.Door(t, "HobbyDoor", new Vector3(7f, F2, 8f), -90f, 1f, 2.1f, -95f, "white", false, "Hobbyraum");

            // Schlafzimmer der Eltern
            Furn("bedDouble", t, new Vector3(2f, F2, D - 1.3f), 0f);
            Props.Drawer(t, "Nightstand_L", new Vector3(0.6f, F2, D - 0.45f), 0f, 80, "Nachttisch");
            Props.Drawer(t, "Nightstand_R", new Vector3(3.4f, F2, D - 0.45f), 0f, 50, "Nachttisch");
            Props.Watch(t, new Vector3(3.4f, F2 + 0.58f, D - 0.4f), -15f, 950, "silver");
            Furn("bookcaseClosedWide", t, new Vector3(2f, F2, 4.4f), 180f);
            Props.Safe(t, "BedroomSafe", new Vector3(3.55f, F2, 5.3f), 90f, 0.55f, 900, 5f, "Wandtresor");
            Props.JewelryBox(t, new Vector3(3.55f, F2 + 0.35f, 5.3f), 90f, 500);
            Props.Rug(t, new Vector3(2f, F2, 7f), new Vector2(2.2f, 1.4f), "fabric");
            Props.Curtains(t, new Vector3(0.2f, F2 + 1.4f, 7f), -90f, 2f, 1.2f, "fabric");
            var ml = CeilingLight(t, new Vector3(2f, F2 + H2, 7f), Warm, 3.5f, 5f);
            Props.LightSwitch(t, new Vector3(3.9f, F2 + 1.3f, 7.6f), 90f, Lamps(ml), "Licht Schlafzimmer");

            // Bad oben
            Furn("bathtub", t, new Vector3(2f, F2, 0.75f), 180f);
            Furn("toilet", t, new Vector3(3.5f, F2, 2.6f), 90f);
            Furn("bathroomSink", t, new Vector3(0.45f, F2, 2.6f), -90f);
            Furn("bathroomMirror", t, new Vector3(0.22f, F2 + 1.1f, 2.6f), -90f, false);
            TileSkin(t, 0.15f, 0.15f, 4f, 4f, F2, 0.01f);
            var bth = CeilingLight(t, new Vector3(2f, F2 + H2, 2f), Cold, 2.5f, 4f, true);
            Props.LightSwitch(t, new Vector3(2.4f, F2 + 1.3f, 4.09f), 0f, Lamps(bth), "Licht Bad");

            // Kinderzimmer
            Furn("bedBunk", t, new Vector3(10.9f, F2, 3.85f), 0f);
            Furn("bear", t, new Vector3(10.9f, F2 + 0.42f, 3.4f), 160f, false, 0.35f);
            Furn("desk", t, new Vector3(8.4f, F2, 0.6f), 180f, true, 0.8f);
            Furn("chair", t, new Vector3(8.4f, F2, 1.3f), 0f, true, 0.85f);
            Props.Console(t, new Vector3(8.2f, F2 + 0.62f, 0.6f), 180f, 280);
            Props.PiggyBank(t, new Vector3(8.9f, F2 + 0.62f, 0.5f), 200f, 35);
            Furn("rugRound", t, new Vector3(9.3f, F2, 2.8f), 0f, false);
            string[] toyCols = { "red", "yellow", "blue", "green", "orange" };
            for (int i = 0; i < 7; i++)
                Box(t, "Toy", new Vector3(8.2f + (i * 0.47f) % 2.4f, F2 + 0.08f, 2.3f + (i * 0.31f) % 1.2f), Vector3.one * 0.16f, toyCols[i % 5], false)
                    .transform.localRotation = Quaternion.Euler(0, i * 37f, 0);
            Props.Picture(t, new Vector3(9.5f, F2 + 1.7f, 4.92f), 180f, 0.6f, 0.8f, "canvasSunset");
            Props.Picture(t, new Vector3(10.5f, F2 + 1.6f, 4.92f), 180f, 0.5f, 0.5f, "canvasBlue");
            var kidL = CeilingLight(t, new Vector3(9.5f, F2 + H2, 2.5f), Warm, 3f, 5f);
            Props.LightSwitch(t, new Vector3(7.15f, F2 + 1.3f, 2.4f), -90f, Lamps(kidL), "Licht Kinderzimmer");

            // Hobbyraum
            Furn("washerDryerStacked", t, new Vector3(W - 0.5f, F2, 9.3f), 90f);
            Furn("washer", t, new Vector3(W - 0.5f, F2, 8.4f), 90f);
            for (int i = 0; i < 4; i++) Furn("cardboardBoxClosed", t, new Vector3(7.6f + i * 0.5f, F2, D - 0.5f), i * 25f, true, 1.1f);
            BoxMM(t, "IroningBoard", new Vector3(8.5f, F2 + 0.85f, 6.5f), new Vector3(9.9f, F2 + 0.88f, 6.9f), "fabric", false);
            Furn("loungeChair", t, new Vector3(10.2f, F2, 5.8f), 180f, true, 0.9f);
            Props.Bottle(t, new Vector3(9.9f, F2 + 0.88f, 6.6f), 0f, "Whisky (Versteck)", 120);
            var hob = CeilingLight(t, new Vector3(9.5f, F2 + H2, 7.5f), WarmWhite, 3f, 5f, false);
            Props.LightSwitch(t, new Vector3(7.15f, F2 + 1.3f, 7.4f), -90f, Lamps(hob), "Licht Hobbyraum");
            var landing = CeilingLight(t, new Vector3(6f, F2 + H2, 5f), Warm, 3f, 5f);
            Props.LightSwitch(t, new Vector3(6.85f, F2 + 1.3f, 9.84f), 0f, Lamps(landing), "Licht Flur oben");
            Props.Plant(t, new Vector3(6.6f, F2, 9.4f), 0.8f);

            // --- Satteldach
            float eaveY = F2 + H2 + 0.2f, ridgeH = 2.4f;
            float half = D / 2f + 0.5f;
            float len = Mathf.Sqrt(half * half + ridgeH * ridgeH);
            float ang = Mathf.Atan2(ridgeH, half) * Mathf.Rad2Deg;
            var roofF = Group(t, "RoofFront", new Vector3(W / 2f, eaveY + ridgeH / 2f, D / 2f - half / 2f));
            roofF.localRotation = Quaternion.Euler(-ang, 0, 0);
            Box(roofF, "Tiles", Vector3.zero, new Vector3(W + 0.8f, 0.18f, len), "roofTiles");
            var roofB = Group(t, "RoofBack", new Vector3(W / 2f, eaveY + ridgeH / 2f, D / 2f + half / 2f));
            roofB.localRotation = Quaternion.Euler(ang, 0, 0);
            Box(roofB, "Tiles", Vector3.zero, new Vector3(W + 0.8f, 0.18f, len), "roofTiles");
            Box(t, "Ridge", new Vector3(W / 2f, eaveY + ridgeH + 0.05f, D / 2f), new Vector3(W + 0.9f, 0.14f, 0.3f), "roofTiles", false);
            for (int i = 0; i < 10; i++)
            {
                float y0 = eaveY + i * ridgeH / 10f;
                float hw = (D / 2f) * (1f - (i + 0.5f) / 10f);
                foreach (float gx in new[] { 0f, W - T })
                    BoxMM(t, "Gable", new Vector3(gx, y0 - 0.2f, D / 2f - hw), new Vector3(gx + T, y0 + ridgeH / 10f, D / 2f + hw), "plasterBlue", false);
            }
            BoxMM(t, "Gutter_F", new Vector3(-0.4f, eaveY - 0.25f, -0.62f), new Vector3(W + 0.4f, eaveY - 0.12f, -0.45f), "steel", false);
            BoxMM(t, "Gutter_B", new Vector3(-0.4f, eaveY - 0.25f, D + 0.45f), new Vector3(W + 0.4f, eaveY - 0.12f, D + 0.62f), "steel", false);
            BoxMM(t, "Chimney", new Vector3(9f, eaveY, 6.5f), new Vector3(9.7f, eaveY + ridgeH + 0.8f, 7.2f), "bricksDark", false);
            Props.Steam(t, new Vector3(9.35f, eaveY + ridgeH + 0.9f, 6.85f), 2.5f, 0.45f, 6f, true);

            // --- Außen: Vordach, Klingel, Vorgarten, Einfahrt, Garten
            BoxMM(t, "Porch", new Vector3(4.6f, F + 2.5f, -1.1f), new Vector3(6.5f, F + 2.62f, 0f), "white", false);
            Box(t, "PorchLamp", new Vector3(6.4f, F + 2.0f, -0.2f), new Vector3(0.18f, 0.28f, 0.15f), "lampGlow", false);
            Spot(t, "PorchLight", new Vector3(5.5f, F + 2.45f, -0.6f), new Vector3(90, 0, 0), Warm, 5f, 110f, 3f, true);
            Text(t, "HouseNo", "12", new Vector3(4.6f, F + 2.0f, -0.18f), 0.25f, Color.white, "serif");
            Text(t, "NamePlate", "Fam. Becker", new Vector3(6.6f, F + 1.35f, -0.17f), 0.07f, new Color(0.2f, 0.2f, 0.2f), "serif");
            Box(t, "Doormat", new Vector3(5.55f, 0.01f + F * 0f, -0.5f), new Vector3(1f, 0.02f, 0.55f), "carpetGrey", false);
            BoxMM(t, "Steps", new Vector3(4.8f, 0, -0.9f), new Vector3(6.3f, F - 0.12f, 0f), "stoneDark");
            BoxMM(t, "YardGrass", new Vector3(-0.2f, 0, -1.9f), new Vector3(W + 0.2f, 0.03f, -0.05f), "grass", false);
            BoxMM(t, "Path", new Vector3(5f, 0.03f, -1.9f), new Vector3(6.1f, 0.05f, -0.9f), "stone", false);
            Picket(t, new Vector3(-0.2f, 0, -1.95f), new Vector3(5f, 0, -1.95f));
            Picket(t, new Vector3(6.2f, 0, -1.95f), new Vector3(W + 0.2f, 0, -1.95f));
            Props.Door(t, "GardenGate", new Vector3(5f, 0, -1.95f), 0f, 1.2f, 1.0f, -95f, "white", false, "Gartentor");
            var mb = Group(t, "Mailbox", new Vector3(6.6f, 0, -1.7f));
            Cyl(mb, "Post", new Vector3(0, 0.5f, 0), 0.04f, 1f, "black", false);
            Box(mb, "Box", new Vector3(0, 1.1f, 0), new Vector3(0.25f, 0.3f, 0.4f), "red", false);
            Props.Plant(t, new Vector3(4.6f, F, -0.4f), 0.8f);
            // Einfahrt + Auto
            BoxMM(t, "Driveway", new Vector3(-3.6f, 0.0f, -2f), new Vector3(-0.3f, 0.03f, 8f), "concrete", false);
            Cars.Build(t, "suv", "green", new Vector3(-1.95f, 0.03f, 3f), 180f, false, out _);
            // Garten hinten
            BoxMM(t, "Garden", new Vector3(-0.2f, 0, D + 0.05f), new Vector3(W + 0.2f, 0.03f, D + 6f), "grass", false);
            Picket(t, new Vector3(-0.2f, 0, D + 6f), new Vector3(W + 0.2f, 0, D + 6f));
            Picket(t, new Vector3(-0.2f, 0, D), new Vector3(-0.2f, 0, D + 6f));
            Picket(t, new Vector3(W + 0.2f, 0, D), new Vector3(W + 0.2f, 0, D + 6f));
            var tramp = Group(t, "Trampoline", new Vector3(3f, 0, D + 3f));
            Cyl(tramp, "Mat", new Vector3(0, 0.75f, 0), 1.4f, 0.05f, "black");
            Cyl(tramp, "Rim", new Vector3(0, 0.74f, 0), 1.5f, 0.04f, "blue", false);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                Cyl(tramp, "Leg", new Vector3(Mathf.Cos(a) * 1.4f, 0.37f, Mathf.Sin(a) * 1.4f), 0.03f, 0.75f, "steel", false);
            }
            Place("CitySuburban/tree-large", t, new Vector3(9.5f, 0, D + 3.8f), 40f, BuildingScale, false);
            BoxMM(t, "Shed", new Vector3(10.2f, 0, D + 4.2f), new Vector3(11.8f, 2.0f, D + 5.8f), "wood");
            BoxMM(t, "ShedRoof", new Vector3(10.0f, 2.0f, D + 4.0f), new Vector3(12.0f, 2.12f, D + 6.0f), "roof", false);
            BoxMM(t, "Patio", new Vector3(7f, 0, D + 0.05f), new Vector3(11.5f, 0.05f, D + 2f), "stone", false);
            Furn("chair", t, new Vector3(7.8f, 0.05f, D + 1.2f), 200f);
            Props.RoundTable(t, new Vector3(8.6f, 0.05f, D + 1.1f), 0.45f, 0.72f, "white");

            SetStaticSmart(root);
            return root;
        }

        // ================================================================ 6) Waschsalon (neben der Bank)

        /// <summary>
        /// Waschsalon "Sauber & Co." direkt an der Ostwand der Bank. Vorne rund um die Uhr offen, hinten ein
        /// Lagerraum – dort hat jemand schon angefangen, die Wand zur Bank aufzustemmen ("Plan B").
        /// </summary>
        public static GameObject Laundromat()
        {
            const float W = 8f, D = 18f, F = 0.3f, H = 3.2f;
            var root = new GameObject("Waschsalon");
            var t = root.transform;
            float top = F + H;
            Shell(t, W, D, F, H, "tilesWall", "plasterSage",
                new[] { Shop(0.4f, 3.4f, F + 0.5f, F + 2.6f), DoorHole(3.9f, 5.1f, F, F + 2.3f), Shop(5.6f, 7.6f, F + 0.5f, F + 2.6f) },
                new[] { DoorHole(6f, 7f, F, F + 2.2f) },
                new[] { Opening(14.6f, 16.2f, F, F + 2.4f) },
                new[] { Win(2f, 4f, F + 1.0f, F + 2.3f), Win(6f, 8f, F + 1.0f, F + 2.3f), Win(13f, 15f, F + 1.2f, F + 2.3f) });
            FloorFinish(t, 0.15f, 0.15f, W - 0.15f, 11f, F, "tiles");
            FloorFinish(t, 0.15f, 11f, W - 0.15f, D - 0.15f, F, "concrete");
            UpperFloors(t, W, D, top + 0.25f, 2, 2.9f, "plasterSage", new[] { 1.5f, 4f, 6.5f }, new[] { 3f, 8f, 13f }, false, true, 66);
            Wall(t, "Wall_Back", true, 0.15f, W - 0.15f, 11f, 0.15f, F, top, "plaster", null, 0, DoorHole(5.5f, 6.5f, F, F + 2.2f));
            Props.Door(t, "FrontDoor", new Vector3(3.9f, F, 0f), 0f, 1.2f, 2.3f, 95f, "steelDark", false, "Eingang", true);
            Props.Door(t, "StorageDoor", new Vector3(5.5f, F, 11f), 0f, 1f, 2.2f, -95f, "steel", true, "Personal", false, 2.5f);
            Props.Door(t, "BackDoor", new Vector3(6f, F, D), 0f, 1f, 2.2f, -95f, "steelDark", true, "Hintertür");

            // Waschmaschinen + Trockner
            for (int i = 0; i < 8; i++)
            {
                var wm = Furn("washer", t, new Vector3(W - 0.55f, F, 1.2f + i * 0.85f), 90f);
                Cyl(t, "Porthole", new Vector3(W - 0.94f, F + 0.5f, 1.2f + i * 0.85f), 0.2f, 0.02f, "glassTint", false, new Vector3(0, 0, 90));
            }
            for (int i = 0; i < 4; i++)
                Furn("washerDryerStacked", t, new Vector3(0.55f, F, 2.0f + i * 0.85f), -90f);
            BoxMM(t, "FoldTable", new Vector3(3f, F, 4.5f), new Vector3(5f, F + 0.9f, 7.5f), "white");
            for (int i = 0; i < 5; i++)
                BoxMM(t, "Laundry", new Vector3(3.2f + (i % 2) * 0.8f, F + 0.9f, 4.8f + i * 0.5f), new Vector3(3.8f + (i % 2) * 0.8f, F + 1.0f + (i % 3) * 0.04f, 5.2f + i * 0.5f),
                    new[] { "pink", "blue", "white", "yellow", "teal" }[i], false);
            Cyl(t, "Basket", new Vector3(4.6f, F + 1.05f, 7.1f), 0.25f, 0.3f, "white", false);
            for (int i = 0; i < 3; i++) Furn("chair", t, new Vector3(1.2f + i * 0.6f, F, 0.7f), 180f);
            Props.Television(t, new Vector3(4f, F + 2.0f, 10.85f), 0f, true, false);
            // Getränkeautomat + Münzwechsler
            BoxMM(t, "Vending", new Vector3(0.3f, F, 9.2f), new Vector3(1.2f, F + 1.9f, 10.8f), "red");
            BoxMM(t, "VendingGlass", new Vector3(1.2f, F + 0.6f, 9.4f), new Vector3(1.22f, F + 1.7f, 10.4f), "fridgeGlow", false);
            Props.CashRegister(t, new Vector3(1.0f, F + 1.0f, 8.5f), -90f, 90, "Münzwechsler");
            BoxMM(t, "ChangerStand", new Vector3(0.6f, F, 8.2f), new Vector3(1.4f, F + 1.0f, 8.8f), "steelDark");
            Neon(t, "WASCHSALON 24h", new Vector3(1.9f, F + 2.25f, 0.25f), 0.22f, new Color(0.3f, 0.95f, 1f));
            var tubes = new List<(Light, Renderer)>();
            foreach (float z in new[] { 2.5f, 6f, 9.5f })
                tubes.Add(CeilingLight(t, new Vector3(4f, top, z), Cold, 4.5f, 6f, false, z > 5f && z < 7f));
            Props.LightSwitch(t, new Vector3(3.6f, F + 1.3f, 0.16f), 180f, tubes, "Licht Waschsalon");
            Text(t, "Notice", "Bitte Maschinen nach Gebrauch\nleeren! – Die Geschäftsführung", new Vector3(4.5f, F + 1.5f, 10.92f), 0.09f, new Color(0.2f, 0.2f, 0.2f), "sans");

            // Lagerraum: angefangener Durchbruch zur Bank
            Cyl(t, "Boiler", new Vector3(6.8f, F + 1.0f, 16.8f), 0.5f, 2f, "steel");
            for (int i = 0; i < 3; i++) Furn("bookcaseOpen", t, new Vector3(W - 0.45f, F, 12.0f + i * 0.85f), 90f);
            for (int i = 0; i < 9; i++)
                Cyl(t, "Detergent", new Vector3(W - 0.45f + ((i % 3) - 1) * 0.2f, F + 0.95f + (i / 3) * 0.42f, 12.0f), 0.06f, 0.22f, new[] { "blue", "orange", "green" }[i % 3], false);
            BoxMM(t, "Cart", new Vector3(3f, F + 0.15f, 12f), new Vector3(4f, F + 0.85f, 13f), "steel");
            foreach (var (rx, rz, s) in new[] { (0.6f, 14.4f, 0.35f), (0.9f, 15.0f, 0.25f), (0.5f, 16.3f, 0.3f), (1.1f, 15.8f, 0.2f), (0.7f, 15.4f, 0.4f) })
                Box(t, "Rubble", new Vector3(rx, F + s / 2f, rz), Vector3.one * s, "rubble", false).transform.localRotation = Quaternion.Euler(rz * 30f, rx * 50f, 0);
            Box(t, "Drill", new Vector3(1.3f, F + 0.12f, 14.2f), new Vector3(0.45f, 0.18f, 0.15f), "orange", false);
            BoxMM(t, "PlanPaper", new Vector3(0.16f, F + 1.4f, 12.6f), new Vector3(0.18f, F + 2.1f, 13.6f), "cream", false);
            Text(t, "Plan", "PLAN B:\nTRESOR →", new Vector3(0.19f, F + 1.75f, 13.1f), 0.12f, new Color(0.7f, 0.1f, 0.1f), "sans", 0f, null, -90f);
            var bulb = Sphere(t, "Bulb", new Vector3(3f, top - 0.4f, 15f), Vector3.one * 0.12f, "lampGlow").GetComponent<Renderer>();
            Cyl(t, "BulbCable", new Vector3(3f, top - 0.17f, 15f), 0.008f, 0.35f, "black", false);
            var bl = Point(t, "StorageBulb", new Vector3(3f, top - 0.55f, 15f), Warm, 6f, 2.5f);
            Set(bl.gameObject.AddComponent<LightFlicker>(), ("style", LightFlicker.Style.Neon), ("targetLight", bl));
            Props.LightSwitch(t, new Vector3(6.75f, F + 1.3f, 11.09f), 0f, Lamps((bl, bulb)), "Licht Lager");

            // Außen
            SignBoard(t, new Vector3(W / 2f, F + 3.0f, -0.2f), 6.5f, 0.7f, "teal", "WASCHSALON", "sans", Color.white, 0.5f, 0.03f);
            Awning(t, 0.2f, W - 0.2f, F + 2.7f, 1.1f, "teal", "white");
            Box(t, "Downpipe", new Vector3(-0.05f, (F + top) / 2f, -0.05f), new Vector3(0.12f, top + 3f, 0.12f), "steel", false);

            SetStaticSmart(root);
            return root;
        }

        static void Picket(Transform t, Vector3 a, Vector3 b)
        {
            var g = Group(t, "Fence", Vector3.zero);
            float len = Vector3.Distance(a, b);
            var dir = (b - a).normalized;
            var rot = Quaternion.LookRotation(Vector3.Cross(dir, Vector3.up));
            var rail = Box(g, "Rail", (a + b) / 2f + Vector3.up * 0.55f, new Vector3(0.04f, 0.06f, 0.04f), "white", false);
            rail.transform.localScale = Vector3.one;
            var railObj = Group(g, "RailGroup", (a + b) / 2f);
            railObj.localRotation = Quaternion.LookRotation(dir);
            Box(railObj, "RailTop", new Vector3(0, 0.75f, 0), new Vector3(0.04f, 0.06f, len), "white");
            Box(railObj, "RailBottom", new Vector3(0, 0.3f, 0), new Vector3(0.04f, 0.06f, len), "white", false);
            int n = Mathf.Max(2, Mathf.RoundToInt(len / 0.15f));
            for (int i = 0; i <= n; i++)
                Box(railObj, "Picket", new Vector3(0, 0.45f, -len / 2f + i * len / n), new Vector3(0.025f, 0.9f, 0.08f), "white", false);
            Object.DestroyImmediate(rail);
        }
    }
}
