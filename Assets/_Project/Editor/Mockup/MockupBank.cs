using System.Collections.Generic;
using Friendslop.Gameplay;
using UnityEngine;
using static Friendslop.EditorTools.Mockup.Kit;

namespace Friendslop.EditorTools.Mockup
{
    /// <summary>
    /// Die Bank (Hauptziel). Lokal: Ursprung vordere linke Ecke, Front (Portikus) nach -Z.
    /// Zonen: Schalterhalle (z 0–10) · Schalter/Personal (10–13) · Büro (x 0–8) · Wachraum/Flur (8–15) · Tresor (15–24).
    /// </summary>
    public static class Bank
    {
        const float F = 0.3f, H = 6f, W = 24f, D = 20f, T = 0.4f;

        public static GameObject Build()
        {
            var root = new GameObject("Bank");
            var t = root.transform;
            float top = F + H;

            // ---------------------------------------------------------------- Boden
            BoxMM(t, "Slab", new Vector3(0, 0, 0), new Vector3(W, F - 0.01f, D), "concrete");
            BoxMM(t, "Floor_Hall", new Vector3(0.2f, F - 0.01f, 0.2f), new Vector3(W - 0.2f, F, 13f), "marble", false);
            BoxMM(t, "Floor_Office", new Vector3(0.2f, F - 0.01f, 13f), new Vector3(8f, F, D - 0.2f), "carpetBlue", false);
            BoxMM(t, "Floor_Corridor", new Vector3(8f, F - 0.01f, 13f), new Vector3(15f, F, D - 0.2f), "tiles", false);
            BoxMM(t, "Floor_Vault", new Vector3(15f, F - 0.01f, 13f), new Vector3(W - 0.2f, F, D - 0.2f), "metalPlate", false);
            BoxMM(t, "Portico", new Vector3(4.6f, 0, -4.4f), new Vector3(19.4f, F, 0), "stone");
            BoxMM(t, "Step", new Vector3(5.2f, 0, -5.0f), new Vector3(18.8f, 0.15f, -4.4f), "stoneDark");
            BoxMM(t, "Runner", new Vector3(11f, F, 0.3f), new Vector3(13f, F + 0.012f, 9.4f), "carpet", false);
            BoxMM(t, "Doormat", new Vector3(10.8f, F, -1.4f), new Vector3(13.2f, F + 0.012f, -0.4f), "carpetGrey", false);

            // ---------------------------------------------------------------- Außenwände
            float wy0 = F + 1.0f, wy1 = F + 4.4f;
            Wall(t, "Wall_Front", true, 0, W, 0, T, 0, top, "plasterWarm", "stone", -1,
                Win(6f, 8.5f, wy0, wy1), Opening(10.5f, 13.5f, F, F + 3.4f), Win(15.5f, 18f, wy0, wy1), Win(20f, 22.5f, wy0, wy1));
            Wall(t, "Wall_Back", true, 0, W, D, T, 0, top, "plasterWarm", "stone", +1,
                Win(2f, 5f, wy0, wy1), DoorHole(10.4f, 11.6f, F, F + 2.4f));
            Wall(t, "Wall_Left", false, 0, D, 0, T, 0, top, "plasterWarm", "stone", -1,
                Win(2.5f, 5f, wy0, wy1), Win(6.5f, 9f, wy0, wy1), Win(15f, 18f, wy0, wy1));
            Wall(t, "Wall_Right", false, 0, D, W, T, 0, top, "plasterWarm", "stone", +1,
                Win(2.5f, 5f, wy0, wy1), Win(6.5f, 9f, wy0, wy1));
            // Sockel außen (dunkler Stein)
            BoxMM(t, "Plinth_L", new Vector3(-0.25f, 0, -0.25f), new Vector3(-0.2f, 0.9f, D + 0.25f), "stoneDark", false);
            BoxMM(t, "Plinth_R", new Vector3(W + 0.2f, 0, -0.25f), new Vector3(W + 0.25f, 0.9f, D + 0.25f), "stoneDark", false);
            // Lisenen (Pilaster) an den Ecken
            foreach (var (x, z) in new[] { (-0.3f, -0.3f), (W - 0.3f, -0.3f), (-0.3f, D - 0.3f), (W - 0.3f, D - 0.3f) })
                BoxMM(t, "Pilaster", new Vector3(x, 0, z), new Vector3(x + 0.6f, top, z + 0.6f), "stoneDark", false);

            // Holzvertäfelung Halle
            BoxMM(t, "Panel_L", new Vector3(0.2f, F, 0.2f), new Vector3(0.26f, F + 1.0f, 13f), "woodDark", false);
            BoxMM(t, "Panel_R", new Vector3(W - 0.26f, F, 0.2f), new Vector3(W - 0.2f, F + 1.0f, 13f), "woodDark", false);
            BoxMM(t, "Panel_F1", new Vector3(0.2f, F, 0.2f), new Vector3(10.5f, F + 1.0f, 0.26f), "woodDark", false);
            BoxMM(t, "Panel_F2", new Vector3(13.5f, F, 0.2f), new Vector3(W - 0.2f, F + 1.0f, 0.26f), "woodDark", false);

            // ---------------------------------------------------------------- Decke & Dach
            BoxMM(t, "Ceiling", new Vector3(-0.2f, top, -0.2f), new Vector3(W + 0.2f, top + 0.3f, D + 0.2f), "plaster");
            for (float x = 4f; x < W; x += 4f) // Kassettendecke (Unterzüge)
                BoxMM(t, "Beam", new Vector3(x - 0.15f, top - 0.35f, 0.2f), new Vector3(x + 0.15f, top, 13f), "trim", false);
            BoxMM(t, "BeamCross", new Vector3(0.2f, top - 0.35f, 6.4f), new Vector3(W - 0.2f, top, 6.7f), "trim", false);
            BoxMM(t, "Roof", new Vector3(-0.4f, top + 0.3f, -0.4f), new Vector3(W + 0.4f, top + 0.45f, D + 0.4f), "roof");
            BoxMM(t, "Cornice_F", new Vector3(-0.6f, top - 0.5f, -0.6f), new Vector3(W + 0.6f, top + 0.3f, -0.2f), "trim", false);
            BoxMM(t, "Cornice_B", new Vector3(-0.6f, top - 0.5f, D + 0.2f), new Vector3(W + 0.6f, top + 0.3f, D + 0.6f), "trim", false);
            BoxMM(t, "Cornice_L", new Vector3(-0.6f, top - 0.5f, -0.2f), new Vector3(-0.2f, top + 0.3f, D + 0.2f), "trim", false);
            BoxMM(t, "Cornice_R", new Vector3(W + 0.2f, top - 0.5f, -0.2f), new Vector3(W + 0.6f, top + 0.3f, D + 0.2f), "trim", false);
            BoxMM(t, "Parapet_F", new Vector3(-0.4f, top + 0.45f, -0.4f), new Vector3(W + 0.4f, top + 1.1f, -0.1f), "stoneDark");
            BoxMM(t, "Parapet_B", new Vector3(-0.4f, top + 0.45f, D + 0.1f), new Vector3(W + 0.4f, top + 1.1f, D + 0.4f), "stoneDark");
            BoxMM(t, "Parapet_L", new Vector3(-0.4f, top + 0.45f, -0.1f), new Vector3(-0.1f, top + 1.1f, D + 0.1f), "stoneDark");
            BoxMM(t, "Parapet_R", new Vector3(W + 0.1f, top + 0.45f, -0.1f), new Vector3(W + 0.4f, top + 1.1f, D + 0.1f), "stoneDark");
            RoofUnit(t, new Vector3(4f, top + 0.45f, 15f));
            RoofUnit(t, new Vector3(7f, top + 0.45f, 15f));
            BoxMM(t, "RoofHatch", new Vector3(11f, top + 0.45f, 16f), new Vector3(12.4f, top + 0.8f, 17.4f), "steelDark");
            Cyl(t, "Antenna", new Vector3(20f, top + 2.5f, 17f), 0.04f, 4f, "steel", false);

            // ---------------------------------------------------------------- Portikus
            foreach (float x in new[] { 6f, 10f, 14f, 18f })
            {
                Cyl(t, "Column", new Vector3(x, F + H / 2f, -3.5f), 0.45f, H, "stone");
                for (int r = 0; r < 8; r++) // Kanneluren
                {
                    float a = r * Mathf.PI / 4f;
                    Box(t, "Flute", new Vector3(x + Mathf.Cos(a) * 0.44f, F + H / 2f, -3.5f + Mathf.Sin(a) * 0.44f),
                        new Vector3(0.06f, H - 0.7f, 0.06f), "trim", false);
                }
                BoxMM(t, "ColumnBase", new Vector3(x - 0.62f, F, -4.12f), new Vector3(x + 0.62f, F + 0.32f, -2.88f), "stoneDark");
                BoxMM(t, "ColumnCap", new Vector3(x - 0.62f, top - 0.32f, -4.12f), new Vector3(x + 0.62f, top, -2.88f), "stoneDark", false);
                // Fassadenstrahler am Säulenfuß (Golden-Hour-Look)
                Spot(t, "Uplight", new Vector3(x, F + 0.35f, -4.3f), new Vector3(-80, 0, 0), new Color(1f, 0.8f, 0.55f), 8f, 30f, 6f, false);
            }
            BoxMM(t, "Entablature", new Vector3(4.6f, top, -4.4f), new Vector3(19.4f, top + 1.2f, -0.2f), "stone");
            BoxMM(t, "Entablature_Band", new Vector3(4.55f, top + 0.95f, -4.45f), new Vector3(19.45f, top + 1.2f, -0.2f), "trim", false);
            BoxMM(t, "Pediment_1", new Vector3(5.0f, top + 1.2f, -4.2f), new Vector3(19.0f, top + 1.6f, -0.2f), "trim");
            BoxMM(t, "Pediment_2", new Vector3(6.6f, top + 1.6f, -4.1f), new Vector3(17.4f, top + 2.0f, -0.2f), "stone");
            BoxMM(t, "Pediment_3", new Vector3(8.4f, top + 2.0f, -4.0f), new Vector3(15.6f, top + 2.4f, -0.2f), "stone");
            BoxMM(t, "Pediment_4", new Vector3(10.2f, top + 2.4f, -3.9f), new Vector3(13.8f, top + 2.75f, -0.2f), "trim");
            Text(t, "Sign_Bank", "STADTBANK", new Vector3(12f, top + 0.45f, -4.47f), 0.72f, new Color(1f, 0.82f, 0.45f), "serif",
                0.06f, new Color(0.45f, 0.3f, 0.1f));
            Text(t, "Sign_Since", "SEIT 1887", new Vector3(12f, top + 1.62f, -4.22f), 0.22f, new Color(0.35f, 0.28f, 0.2f), "serif");
            Text(t, "Sign_Side", "STADTBANK", new Vector3(-0.3f, top - 1.6f, 11f), 0.55f, new Color(1f, 0.82f, 0.45f), "serif",
                0.05f, new Color(0.45f, 0.3f, 0.1f), 90f);
            Spot(t, "SignLight", new Vector3(12f, top - 0.4f, -6.5f), new Vector3(-20, 0, 0), new Color(1f, 0.85f, 0.6f), 9f, 40f, 10f, false);

            foreach (float x in new[] { 3.5f, 20.5f })
            {
                Cyl(t, "FlagPole", new Vector3(x, 4.6f, -1.2f), 0.05f, 9.2f, "chrome", false);
                Sphere(t, "PoleTop", new Vector3(x, 9.25f, -1.2f), Vector3.one * 0.14f, "gold");
                var flag = Group(t, "Flag", new Vector3(x + 0.05f, 7.6f, -1.2f));
                BoxMM(flag, "Cloth", new Vector3(0, -1.1f, -0.03f), new Vector3(1.7f, 1.0f, 0.03f), "teal", false);
                BoxMM(flag, "Stripe", new Vector3(0, -0.1f, -0.035f), new Vector3(1.7f, 0.1f, 0.035f), "yellow", false);
                Set(flag.gameObject.AddComponent<Sway>(), ("axis", Vector3.up), ("amplitude", 9f), ("frequency", 0.35f));
            }
            foreach (float x in new[] { 9.3f, 14.7f })
            {
                Box(t, "WallLamp", new Vector3(x, F + 2.9f, -0.32f), new Vector3(0.28f, 0.42f, 0.24f), "lampGlow", false);
                Box(t, "WallLampCap", new Vector3(x, F + 3.15f, -0.32f), new Vector3(0.34f, 0.06f, 0.3f), "brass", false);
                Spot(t, "WallLampLight", new Vector3(x, F + 2.7f, -0.6f), new Vector3(70, 0, 0), Warm, 7f, 100f, 4f, false);
            }

            // ---------------------------------------------------------------- Eingang & ATM außen
            var entrance = Group(t, "EntranceDoor", new Vector3(12f, F, -0.3f));
            var leafL = GlassLeaf(entrance, "Leaf_L", new Vector3(-0.75f, 0, 0), 1.5f, 3.4f);
            var leafR = GlassLeaf(entrance, "Leaf_R", new Vector3(0.75f, 0, 0), 1.5f, 3.4f);
            Set(entrance.gameObject.AddComponent<AutoDoor>(), ("mode", AutoDoor.Mode.Slide), ("triggerRadius", 3f),
                ("leaves", new Object[] { leafL, leafR }), ("openOffsets", new[] { new Vector3(-1.4f, 0, 0), new Vector3(1.4f, 0, 0) }));
            Text(t, "OpeningHours", "MO–FR 9–18 UHR", new Vector3(12f, F + 2.6f, -0.36f), 0.09f, Color.white, "sans");

            Props.Atm(t, "ATM_Outside", new Vector3(2.6f, 0, -0.2f), 0f);
            BoxMM(t, "ATM_Canopy", new Vector3(1.6f, 2.75f, -1.3f), new Vector3(3.6f, 2.9f, -0.2f), "teal", false);
            Spot(t, "ATM_Light", new Vector3(2.6f, 2.7f, -0.9f), new Vector3(80, 0, 0), new Color(0.8f, 0.92f, 1f), 5f, 90f, 3f, false);

            // ---------------------------------------------------------------- Schalterhalle
            BoxMM(t, "Counter_A", new Vector3(0.2f, F, 9.6f), new Vector3(21f, F + 1.05f, 10.4f), "woodDark");
            BoxMM(t, "CounterTop_A", new Vector3(0.2f, F + 1.05f, 9.48f), new Vector3(21f, F + 1.15f, 10.5f), "marbleDark");
            BoxMM(t, "Counter_B", new Vector3(22.6f, F, 9.6f), new Vector3(W - 0.2f, F + 1.05f, 10.4f), "woodDark");
            BoxMM(t, "CounterTop_B", new Vector3(22.6f, F + 1.05f, 9.48f), new Vector3(W - 0.2f, F + 1.15f, 10.5f), "marbleDark");
            for (float x = 1f; x < 21f; x += 1.5f) // Kassetten im Tresen
                BoxMM(t, "CounterPanel", new Vector3(x, F + 0.15f, 9.58f), new Vector3(x + 1.2f, F + 0.9f, 9.6f), "wood", false);
            Wall(t, "CounterGlass", true, 0.2f, 21f, 10f, 0.05f, F + 1.15f, F + 2.5f, "glass", null, 0,
                Opening(4.5f, 5.5f, F + 1.15f, F + 1.5f), Opening(10f, 11f, F + 1.15f, F + 1.5f), Opening(15.5f, 16.5f, F + 1.15f, F + 1.5f));
            BoxMM(t, "CounterRail", new Vector3(0.2f, F + 2.5f, 9.94f), new Vector3(21f, F + 2.58f, 10.06f), "brass", false);

            float[] tellers = { 5f, 10.5f, 16f };
            for (int i = 0; i < tellers.Length; i++)
            {
                float x = tellers[i];
                Furn("computerScreen", t, new Vector3(x + 0.4f, F + 1.15f, 10.2f), 160f, false, 0.8f);
                Furn("computerKeyboard", t, new Vector3(x + 0.3f, F + 1.15f, 10.35f), 180f, false);
                Furn("chairDesk", t, new Vector3(x, F, 11.4f), 0f);
                BoxMM(t, "TellerSign", new Vector3(x - 0.55f, F + 2.75f, 9.96f), new Vector3(x + 0.55f, F + 3.25f, 10.04f), "tealDark", false);
                Text(t, "TellerNo", $"KASSE {i + 1}", new Vector3(x, F + 3.0f, 9.94f), 0.26f, Color.white, "sans");
                Cyl(t, "Rod", new Vector3(x, F + 3.25f + (top - F - 3.25f) / 2f, 10f), 0.015f, top - F - 3.25f, "brass", false);
                Props.Drawer(t, $"TellerDrawer_{i + 1}", new Vector3(x - 0.6f, F, 10.68f), 180f, 380 + i * 60, "Kassenschublade",
                    0.6f, 0.75f, 0.5f, "woodDark");
                Box(t, "Brochures", new Vector3(x - 0.7f, F + 1.2f, 9.75f), new Vector3(0.2f, 0.1f, 0.15f), "teal", false);
            }

            // Stiller Alarm: Knopf unter Kasse 2, Rundumleuchten
            var alarm = BuildAlarm(t, top);
            var (btnGo, btn) = Net<AlarmButton>(t, "AlarmButton", new Vector3(11.4f, F + 0.85f, 10.45f), 180f);
            Box(btnGo.transform, "Housing", Vector3.zero, new Vector3(0.12f, 0.08f, 0.06f), "black");
            Cyl(btnGo.transform, "Button", new Vector3(0, 0, -0.035f), 0.03f, 0.02f, "alarmOn", false, new Vector3(90, 0, 0));
            Set(btn, ("displayName", "Stiller Alarm"), ("alarm", alarm), ("holdTime", 0.4f));

            // Schranke im Tresen
            var gate = Group(t, "StaffGate", new Vector3(21f, F, 10f));
            var gateLeaf = Group(gate, "Leaf", Vector3.zero);
            BoxMM(gateLeaf, "Panel", new Vector3(0.05f, 0, -0.05f), new Vector3(1.55f, 1.05f, 0.05f), "woodDark");
            Set(gate.gameObject.AddComponent<AutoDoor>(), ("mode", AutoDoor.Mode.Swing), ("triggerRadius", 1.6f),
                ("leaves", new Object[] { gateLeaf }), ("openOffsets", new[] { new Vector3(90f, 0, 0) }));

            // Kordel-Absperrungen
            foreach (float x in tellers)
            {
                float zr = 7.6f;
                foreach (float dx in new[] { -1.4f, -0.6f, 0.6f, 1.4f })
                {
                    Cyl(t, "Post", new Vector3(x + dx, F + 0.5f, zr), 0.045f, 1f, "brass", false);
                    Sphere(t, "PostTop", new Vector3(x + dx, F + 1.02f, zr), Vector3.one * 0.08f, "brass");
                    Cyl(t, "PostFoot", new Vector3(x + dx, F + 0.02f, zr), 0.15f, 0.04f, "brass", false);
                }
                BoxMM(t, "Rope", new Vector3(x - 1.4f, F + 0.86f, zr - 0.025f), new Vector3(x - 0.6f, F + 0.92f, zr + 0.025f), "velvet", false);
                BoxMM(t, "Rope", new Vector3(x + 0.6f, F + 0.86f, zr - 0.025f), new Vector3(x + 1.4f, F + 0.92f, zr + 0.025f), "velvet", false);
            }

            Cyl(t, "HallColumn", new Vector3(7f, F + H / 2f, 4.8f), 0.4f, H, "marble");
            Cyl(t, "HallColumn", new Vector3(17f, F + H / 2f, 4.8f), 0.4f, H, "marble");
            Furn("benchCushion", t, new Vector3(0.75f, F, 3.8f), -90f);
            Furn("benchCushion", t, new Vector3(0.75f, F, 7.2f), -90f);
            Furn("tableCoffee", t, new Vector3(1.9f, F, 5.5f), 90f, true, 0.8f);
            Box(t, "Magazines", new Vector3(1.9f, F + 0.38f, 5.5f), new Vector3(0.3f, 0.03f, 0.22f), "red", false);
            foreach (var p in new[] { new Vector3(0.8f, F, 0.8f), new Vector3(23.2f, F, 0.8f), new Vector3(0.8f, F, 9f), new Vector3(9.5f, F, 0.8f), new Vector3(14.5f, F, 0.8f) })
                Props.Plant(t, p);
            BoxMM(t, "InfoDesk", new Vector3(18.5f, F, 3f), new Vector3(21.5f, F + 1.0f, 4.2f), "woodDark");
            BoxMM(t, "InfoDeskTop", new Vector3(18.4f, F + 1.0f, 2.9f), new Vector3(21.6f, F + 1.08f, 4.3f), "marbleDark");
            Text(t, "InfoSign", "INFORMATION", new Vector3(20f, F + 0.6f, 2.88f), 0.18f, new Color(1f, 0.85f, 0.5f), "sans");
            Furn("laptop", t, new Vector3(20f, F + 1.08f, 3.7f), 180f, false);
            Furn("trashcan", t, new Vector3(22.8f, F, 4.8f), 0f, true, 0.8f);
            Props.Atm(t, "ATM_Inside", new Vector3(W - 0.2f, F, 5.75f), 90f);

            // Wanduhr (läuft nach WorldClock)
            var clock = Group(t, "Clock", new Vector3(12f, F + 4.6f, 12.86f));
            Cyl(clock, "Rim", new Vector3(0, 0, 0.03f), 0.62f, 0.07f, "brass", false, new Vector3(90, 0, 0));
            Cyl(clock, "Face", new Vector3(0, 0, -0.01f), 0.55f, 0.02f, "white", false, new Vector3(90, 0, 0));
            for (int h = 0; h < 12; h++)
            {
                float a = h * Mathf.PI / 6f;
                Box(clock, "Tick", new Vector3(Mathf.Sin(a) * 0.46f, Mathf.Cos(a) * 0.46f, -0.025f), new Vector3(0.03f, 0.08f, 0.01f), "black", false)
                    .transform.localRotation = Quaternion.Euler(0, 0, -h * 30f);
            }
            var hourHand = Group(clock, "HourHand", new Vector3(0, 0, -0.035f));
            BoxMM(hourHand, "H", new Vector3(-0.02f, -0.05f, -0.005f), new Vector3(0.02f, 0.28f, 0.005f), "black", false);
            var minHand = Group(clock, "MinuteHand", new Vector3(0, 0, -0.045f));
            BoxMM(minHand, "M", new Vector3(-0.012f, -0.06f, -0.005f), new Vector3(0.012f, 0.42f, 0.005f), "black", false);
            Set(clock.gameObject.AddComponent<ClockHands>(), ("hourHand", hourHand), ("minuteHand", minHand));
            Text(t, "Logo", "STADTBANK", new Vector3(5.5f, F + 4.2f, 12.84f), 0.45f, new Color(1f, 0.8f, 0.4f), "serif", 0.04f);
            Text(t, "Slogan", "Ihr Geld ist bei uns sicher.", new Vector3(18.5f, F + 4.25f, 12.84f), 0.22f, new Color(0.3f, 0.25f, 0.2f), "serif");
            Props.Picture(t, new Vector3(0.24f, F + 2.8f, 11.5f), -90f, 1.4f, 1f, "canvasSunset");

            // Licht Halle + Schalter (Schalter am Eingang)
            var hallLamps = new List<(Light, Renderer)>();
            foreach (float x in new[] { 2f, 6f, 10f, 14f, 18f, 22f })
            foreach (float z in new[] { 3.2f, 9.6f })
            {
                if (z > 9f && (x < 3f || x > 21f)) continue;
                hallLamps.Add(CeilingLight(t, new Vector3(x, top - 0.35f, z), WarmWhite, 7f, 8f, true, x % 8f < 1f));
            }
            foreach (float x in tellers)
                hallLamps.Add(CeilingLight(t, new Vector3(x, top - 0.35f, 11.7f), WarmWhite, 4f, 6f, false, false));
            Props.LightSwitch(t, new Vector3(9.9f, F + 1.3f, 0.21f), 180f, hallLamps, "Licht Schalterhalle");

            SecurityCam(t, new Vector3(0.5f, top - 0.6f, 0.5f), 45f);
            SecurityCam(t, new Vector3(W - 0.5f, top - 0.6f, 0.5f), -45f);
            SecurityCam(t, new Vector3(12f, top - 0.6f, 12.6f), 180f);

            // Personalbereich hinter dem Tresen
            for (int i = 0; i < 4; i++) Furn("bookcaseClosedDoors", t, new Vector3(1.5f + i * 1.0f, F, 12.55f), 0f);
            Furn("sideTableDrawers", t, new Vector3(8.6f, F, 12.6f), 0f);
            Furn("cardboardBoxClosed", t, new Vector3(23f, F, 11.2f), 15f, true, 1.2f);
            Furn("cardboardBoxClosed", t, new Vector3(23.1f, F + 0.56f, 11.2f), -10f, true, 1.0f);
            Props.CoffeeMachine(t, new Vector3(8.6f, F + 0.77f, 12.6f), 180f);

            // ---------------------------------------------------------------- Innenwände
            Wall(t, "Wall_Partition", true, 0.2f, 15f, 13f, 0.25f, F, top, "plasterWarm", null, 0,
                DoorHole(2.5f, 3.7f, F, F + 2.4f), Opening(10f, 12f, F, F + 2.8f));
            Wall(t, "Wall_VaultFront", true, 15f, W - 0.2f, 13f, 0.8f, F, top, "concrete", null, 0,
                Opening(18.2f, 20.8f, F, F + 2.7f));
            Wall(t, "Wall_VaultSide", false, 13.4f, D - 0.2f, 15f, 0.8f, F, top, "concrete");
            Wall(t, "Wall_Office", false, 13.1f, D - 0.2f, 8f, 0.2f, F, top, "wallpaper");
            BoxMM(t, "VaultFrame_T", new Vector3(17.9f, F + 2.7f, 12.5f), new Vector3(21.1f, F + 3.0f, 13.5f), "steelDark");
            BoxMM(t, "VaultFrame_L", new Vector3(17.9f, F, 12.5f), new Vector3(18.2f, F + 2.7f, 13.5f), "steelDark");
            BoxMM(t, "VaultFrame_R", new Vector3(20.8f, F, 12.5f), new Vector3(21.1f, F + 3.0f, 13.5f), "steelDark");
            Text(t, "VaultSign", "TRESOR", new Vector3(19.5f, F + 3.3f, 12.48f), 0.28f, new Color(1f, 0.8f, 0.4f), "serif", 0.03f);
            VaultDoor(t, new Vector3(18.2f, F, 12.55f));

            Props.Door(t, "OfficeDoor", new Vector3(2.5f, F, 13f), 0f, 1.2f, 2.4f, -95f, "woodDark", false, "Bürotür");
            Props.Door(t, "BackDoor", new Vector3(10.4f, F, D), 0f, 1.2f, 2.4f, -95f, "steelDark", true, "Hintertür", false, 4f);
            Box(t, "BackDoorLamp", new Vector3(11f, F + 2.8f, D + 0.32f), new Vector3(0.3f, 0.2f, 0.25f), "lampGlow", false);
            Spot(t, "BackDoorLight", new Vector3(11f, F + 2.7f, D + 0.6f), new Vector3(70, 0, 0), Warm, 8f, 110f, 5f, true);
            Text(t, "StaffOnly", "NUR PERSONAL", new Vector3(11f, F + 2.55f, D + 0.25f), 0.12f, Color.white, "sans", 0f, null, 180f);

            BuildOffice(t, top);
            BuildGuardRoom(t, top, alarm);
            BuildVault(t, top);

            // Gasse hinter der Bank
            Place("CityRoads/dumpster", t, new Vector3(15f, 0, D + 2.3f), 90f, CityScale);
            Place("CityRoads/dumpster", t, new Vector3(18f, 0, D + 2.3f), 90f, CityScale);
            Furn("cardboardBoxClosed", t, new Vector3(7f, 0, D + 1.2f), 20f, true, 1.3f);
            Furn("cardboardBoxClosed", t, new Vector3(7.7f, 0, D + 1.6f), -15f, true, 1.3f);
            Furn("cardboardBoxOpen", t, new Vector3(7.3f, 0.58f, D + 1.4f), 40f, true, 1.1f);

            SetStaticSmart(root);
            return root;
        }

        static void RoofUnit(Transform t, Vector3 pos)
        {
            var g = Group(t, "AC_Unit", pos);
            BoxMM(g, "Body", new Vector3(-1, 0, -1.2f), new Vector3(1, 1.1f, 1.2f), "steel");
            Cyl(g, "FanRing", new Vector3(0, 1.12f, 0), 0.7f, 0.05f, "steelDark", false);
            var fan = Group(g, "Fan", new Vector3(0, 1.15f, 0));
            for (int i = 0; i < 3; i++)
                Box(Group(fan, "Blade", Vector3.zero, i * 120f), "B", new Vector3(0.32f, 0, 0), new Vector3(0.55f, 0.02f, 0.18f), "black", false);
            Set(fan.gameObject.AddComponent<Spinner>(), ("degreesPerSecond", 420f));
        }

        static Transform GlassLeaf(Transform parent, string name, Vector3 center, float width, float height)
        {
            var leaf = Group(parent, name, center);
            Box(leaf, "Glass", new Vector3(0, height / 2f, 0), new Vector3(width, height, 0.04f), "glass");
            Box(leaf, "Frame_T", new Vector3(0, height - 0.05f, 0), new Vector3(width, 0.1f, 0.07f), "brass", false);
            Box(leaf, "Frame_B", new Vector3(0, 0.07f, 0), new Vector3(width, 0.14f, 0.07f), "brass", false);
            Box(leaf, "Frame_S1", new Vector3(-width / 2f + 0.03f, height / 2f, 0), new Vector3(0.06f, height, 0.07f), "brass", false);
            Box(leaf, "Frame_S2", new Vector3(width / 2f - 0.03f, height / 2f, 0), new Vector3(0.06f, height, 0.07f), "brass", false);
            Box(leaf, "Handle", new Vector3(0, 1.1f, -0.07f), new Vector3(0.6f, 0.04f, 0.03f), "brass", false);
            Text(leaf, "Logo", "STADTBANK", new Vector3(0, 1.6f, -0.03f), 0.12f, new Color(1f, 0.85f, 0.5f), "serif");
            return leaf;
        }

        static void SecurityCam(Transform parent, Vector3 pos, float rotY)
        {
            var cam = Group(parent, "SecurityCam", pos, rotY);
            cam.localRotation = Quaternion.Euler(25f, rotY, 0f);
            Box(cam, "Body", new Vector3(0, 0, 0.15f), new Vector3(0.22f, 0.2f, 0.45f), "white", false);
            Cyl(cam, "Lens", new Vector3(0, 0, 0.4f), 0.07f, 0.06f, "black", false, new Vector3(90, 0, 0));
            Box(cam, "LED", new Vector3(0.07f, 0.07f, 0.38f), new Vector3(0.03f, 0.03f, 0.03f), "ledRed", false);
            Box(cam, "Mount", new Vector3(0, 0.15f, 0), new Vector3(0.06f, 0.2f, 0.06f), "steelDark", false);
        }

        static AlarmSystem BuildAlarm(Transform t, float top)
        {
            var (go, alarm) = Net<AlarmSystem>(t, "AlarmSystem", new Vector3(12f, top, 6f));
            var heads = new List<Object>(); var lights = new List<Object>(); var domes = new List<Object>();
            void Beacon(Vector3 localPos, bool hanging)
            {
                var b = Group(go.transform, "Beacon", go.transform.InverseTransformPoint(t.TransformPoint(localPos)));
                Cyl(b, "Base", new Vector3(0, hanging ? -0.05f : 0.05f, 0), 0.14f, 0.1f, "black", false);
                var dome = Sphere(b, "Dome", new Vector3(0, hanging ? -0.18f : 0.18f, 0), new Vector3(0.22f, 0.26f, 0.22f), "alarmOff");
                var head = Group(b, "Rotor", new Vector3(0, hanging ? -0.18f : 0.18f, 0));
                var l = Spot(head, "AlarmLight", Vector3.zero, new Vector3(10, 0, 0), new Color(1f, 0.1f, 0.05f), 14f, 50f, 30f, false);
                heads.Add(head); lights.Add(l); domes.Add(dome.GetComponent<Renderer>());
            }
            Beacon(new Vector3(6f, top - 0.05f, 6f), true);
            Beacon(new Vector3(18f, top - 0.05f, 6f), true);
            Beacon(new Vector3(12f, F + 3.6f, -0.4f), false);
            Beacon(new Vector3(19.5f, top - 0.05f, 16.5f), true);
            Set(alarm, ("beacons", heads.ToArray()), ("beaconLights", lights.ToArray()), ("beaconRenderers", domes.ToArray()),
                ("onMaterial", M("alarmOn")), ("offMaterial", M("alarmOff")));
            return alarm;
        }

        static void VaultDoor(Transform t, Vector3 hinge)
        {
            var (go, door) = Net<InteractableDoor>(t, "VaultDoor", hinge, 0f);
            var leaf = Group(go.transform, "Leaf", Vector3.zero);
            var c = new Vector3(1.3f, 1.35f, -0.25f);
            Cyl(leaf, "Rim", c, 1.38f, 0.42f, "steelDark", true, new Vector3(90, 0, 0));
            Cyl(leaf, "Disc", c + new Vector3(0, 0, -0.05f), 1.22f, 0.42f, "steel", false, new Vector3(90, 0, 0));
            Cyl(leaf, "Hub", c + new Vector3(0, 0, -0.3f), 0.28f, 0.2f, "brass", false, new Vector3(90, 0, 0));
            for (int i = 0; i < 3; i++)
                Cyl(leaf, "Spoke", c + new Vector3(0, 0, -0.42f), 0.05f, 1.5f, "brass", false, new Vector3(0, 0, i * 60f));
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI * 2f / 12f;
                Cyl(leaf, "Bolt", c + new Vector3(Mathf.Cos(a) * 1.05f, Mathf.Sin(a) * 1.05f, -0.29f), 0.07f, 0.06f, "chrome", false, new Vector3(90, 0, 0));
            }
            Box(leaf, "Hinge", new Vector3(0.05f, 1.35f, -0.25f), new Vector3(0.25f, 1.6f, 0.3f), "steelDark", false);
            Set(door, ("leaf", leaf), ("openAngle", 100f), ("startLocked", true), ("lockpickTime", 12f),
                ("displayName", "Tresortür"), ("speed", 0.6f));
        }

        static void BuildOffice(Transform t, float top)
        {
            Furn("desk", t, new Vector3(4f, F, 16.8f), 180f);
            Furn("chairDesk", t, new Vector3(4f, F, 18f), 180f);
            Furn("lampSquareTable", t, new Vector3(4.8f, F + 0.77f, 16.9f), 0f, false);
            Props.Laptop(t, new Vector3(3.8f, F + 0.77f, 16.8f), 180f, 400);
            Props.Phone(t, new Vector3(4.5f, F + 0.77f, 16.5f), 20f, 220);
            Furn("bookcaseClosedDoors", t, new Vector3(0.6f, F, 17.5f), -90f);
            Furn("bookcaseClosedDoors", t, new Vector3(0.6f, F, 16.5f), -90f);
            Furn("bookcaseOpen", t, new Vector3(0.6f, F, 15.2f), -90f);
            Props.Plant(t, new Vector3(7.3f, F, 13.7f));
            Props.Rug(t, new Vector3(4f, F, 16.6f), new Vector2(3.4f, 2.4f), "carpet");
            Furn("loungeChair", t, new Vector3(6.8f, F, 18.8f), 135f);
            var safe = Props.Safe(t, "OfficeSafe", new Vector3(7.2f, F, 15.6f), 90f, 0.8f, 900, 5f, "Büro-Safe");
            Props.Watch(t, new Vector3(7.2f, F + 0.51f, 15.6f), 90f, 1200, "gold");
            Props.Painting(t, new Vector3(4f, F + 2.3f, D - 0.24f), 0f, "canvasBlue", 1400, 1.6f, 1.1f);
            var lamps = new List<(Light, Renderer)> { CeilingLight(t, new Vector3(4f, top, 16.5f), WarmWhite, 6f, 7f) };
            Props.LightSwitch(t, new Vector3(3.95f, F + 1.3f, 13.14f), 180f, lamps, "Licht Büro");
            Props.CeilingFan(t, new Vector3(4f, top, 18.5f));
        }

        static void BuildGuardRoom(Transform t, float top, AlarmSystem alarm)
        {
            BoxMM(t, "GuardDesk", new Vector3(8.4f, F, 15.2f), new Vector3(9.3f, F + 0.78f, 18.8f), "woodLight");
            var monitors = new List<Object>();
            for (int i = 0; i < 4; i++)
            {
                var m = Box(t, "Monitor", new Vector3(8.62f, F + 1.15f + (i % 2) * 0.42f, 15.9f + (i / 2) * 1.6f + (i % 2) * 0.4f),
                    new Vector3(0.06f, 0.38f, 0.62f), "screen", false);
                Box(t, "MonitorBack", m.transform.localPosition + new Vector3(-0.05f, 0, 0), new Vector3(0.05f, 0.42f, 0.66f), "black", false);
                monitors.Add(m);
            }
            var (devGo, dev) = Net<DeviceToggle>(t, "Monitors", new Vector3(8.9f, F + 0.9f, 17f), 0f);
            var col = devGo.AddComponent<BoxCollider>(); col.size = new Vector3(0.4f, 0.2f, 1.2f);
            Box(devGo.transform, "Console", Vector3.zero, new Vector3(0.35f, 0.08f, 1.1f), "black", false);
            Set(dev, ("displayName", "Überwachungsmonitore"), ("activeWhenOn", monitors.ToArray()));
            Furn("chairDesk", t, new Vector3(10.1f, F, 17f), -90f);
            for (int i = 0; i < 4; i++) Furn("bookcaseClosedDoors", t, new Vector3(14.35f, F, 14.2f + i * 0.85f), 90f);
            Furn("sideTableDrawers", t, new Vector3(13.6f, F, 19.4f), 0f);
            Props.CoffeeMachine(t, new Vector3(13.4f, F + 0.77f, 19.4f), 0f);
            Props.Wallet(t, new Vector3(9f, F + 0.78f, 18.3f), 30f, 70);
            Cup(t, new Vector3(8.9f, F + 0.78f, 15.6f));

            // Alarm-Panel zum Zurücksetzen
            var (pGo, panel) = Net<AlarmButton>(t, "AlarmPanel", new Vector3(12f, F + 1.4f, 13.14f), 180f);
            Box(pGo.transform, "Panel", Vector3.zero, new Vector3(0.4f, 0.5f, 0.06f), "white");
            Box(pGo.transform, "Screen", new Vector3(0, 0.08f, -0.035f), new Vector3(0.3f, 0.15f, 0.01f), "screen", false);
            Box(pGo.transform, "Key", new Vector3(0, -0.12f, -0.04f), new Vector3(0.06f, 0.06f, 0.02f), "ledRed", false);
            Text(pGo.transform, "Label", "ALARMANLAGE", new Vector3(0, 0.2f, -0.04f), 0.05f, new Color(0.2f, 0.2f, 0.2f), "sans");
            Set(panel, ("displayName", "Alarmanlage"), ("alarm", alarm), ("canReset", true), ("holdTime", 1f));

            var lamps = new List<(Light, Renderer)> { CeilingLight(t, new Vector3(11.5f, top, 16.5f), Cold, 5f, 7f, false) };
            Props.LightSwitch(t, new Vector3(13f, F + 1.3f, 13.14f), 180f, lamps, "Licht Wachraum");
        }

        static void Cup(Transform t, Vector3 p) => Props.Cup(t, p);

        static void BuildVault(Transform t, float top)
        {
            var boxes = Group(t, "DepositBoxes", Vector3.zero);
            BoxMM(boxes, "Back_Backing", new Vector3(15.6f, F, 19.35f), new Vector3(23.6f, F + 2.7f, 19.8f), "steelDark");
            BoxMM(boxes, "Side_Backing", new Vector3(23.35f, F, 13.6f), new Vector3(23.8f, F + 2.7f, 19.35f), "steelDark");
            var rnd = new System.Random(7);
            for (int r = 0; r < 6; r++)
            {
                float y = F + 0.35f + r * 0.38f;
                for (int c = 0; c < 15; c++)
                {
                    var p = new Vector3(15.9f + c * 0.5f, y, 19.33f);
                    if ((r * 15 + c) % 9 == 4) DepositBox(t, p, 0f, 200 + rnd.Next(9) * 100);
                    else
                    {
                        Box(boxes, "Box", p, new Vector3(0.46f, 0.34f, 0.04f), "steel", false);
                        Box(boxes, "Keyhole", p + new Vector3(0.15f, 0, -0.025f), new Vector3(0.04f, 0.04f, 0.01f), "brass", false);
                    }
                }
                for (int c = 0; c < 11; c++)
                {
                    var p = new Vector3(23.33f, y, 13.9f + c * 0.5f);
                    if ((r * 11 + c) % 8 == 3) DepositBox(t, p, -90f, 200 + rnd.Next(9) * 100);
                    else
                    {
                        Box(boxes, "Box", p, new Vector3(0.04f, 0.34f, 0.46f), "steel", false);
                        Box(boxes, "Keyhole", p + new Vector3(-0.025f, 0, 0.15f), new Vector3(0.01f, 0.04f, 0.04f), "brass", false);
                    }
                }
            }
            // Geldpaletten (Stapel einzeln einsteckbar)
            foreach (var (pp, rot) in new[] { (new Vector3(17.2f, F, 17.6f), 0f), (new Vector3(19f, F, 17.6f), 8f), (new Vector3(21.2f, F, 16.2f), -5f) })
            {
                var pal = Group(t, "MoneyPallet", pp, rot);
                BoxMM(pal, "Pallet", new Vector3(-0.6f, 0, -0.5f), new Vector3(0.6f, 0.14f, 0.5f), "woodLight");
                for (int layer = 0; layer < 3; layer++)
                for (int x = 0; x < 4; x++)
                for (int z = 0; z < 3; z++)
                {
                    var bp = new Vector3(-0.42f + x * 0.28f, 0.2f + layer * 0.13f, -0.32f + z * 0.32f);
                    Box(pal, "Bundle", bp, new Vector3(0.26f, 0.12f, 0.3f), "money", false);
                    Box(pal, "Band", bp, new Vector3(0.265f, 0.125f, 0.06f), "moneyBand", false);
                }
                var col = pal.gameObject.AddComponent<BoxCollider>();
                col.center = new Vector3(0, 0.3f, 0); col.size = new Vector3(1.2f, 0.6f, 1.0f);
                for (int k = 0; k < 4; k++)
                    Props.CashStack(pal, new Vector3(-0.3f + (k % 2) * 0.6f, 0.6f, -0.2f + (k / 2) * 0.4f), k * 20f, 1000, 4);
            }
            BoxMM(t, "GoldTable", new Vector3(16.2f, F, 14.0f), new Vector3(18.0f, F + 0.85f, 15.0f), "steel");
            for (int i = 0; i < 6; i++)
                Props.GoldBar(t, new Vector3(16.5f + (i % 3) * 0.55f, F + 0.85f, 14.3f + (i / 3) * 0.4f), (i * 13) % 20 - 10);
            Props.Safe(t, "VaultSafe", new Vector3(22.4f, F, 14.3f), -90f, 1.3f, 2500, 8f, "Großer Safe");
            Props.Diamonds(t, new Vector3(22.4f, F + 0.83f, 14.3f), 0f, 3000);
            Props.GoldBar(t, new Vector3(22.4f, F + 0.27f, 14.3f), 90f, 1500);

            var lamps = new List<(Light, Renderer)>
            {
                CeilingLight(t, new Vector3(17.5f, top - 1.0f, 16.5f), Cold, 6f, 7f, false),
                CeilingLight(t, new Vector3(21.5f, top - 1.0f, 16.5f), Cold, 6f, 7f, false)
            };
            BoxMM(t, "VaultCeiling", new Vector3(15.4f, top - 1.0f, 13.4f), new Vector3(W - 0.2f, top - 0.95f, D - 0.2f), "concrete", false);
            Props.LightSwitch(t, new Vector3(17.5f, F + 1.3f, 13.41f), 180f, lamps, "Licht Tresor");
            SecurityCam(t, new Vector3(15.6f, top - 1.4f, 13.6f), 135f);
        }

        static void DepositBox(Transform t, Vector3 p, float rotY, int cash)
        {
            var (go, c) = Net<LootContainer>(t, "DepositBox", p, rotY);
            var hinge = Group(go.transform, "Door", new Vector3(-0.23f, 0, -0.02f));
            BoxMM(hinge, "Plate", new Vector3(0, -0.17f, -0.02f), new Vector3(0.46f, 0.17f, 0.02f), "chrome");
            Box(hinge, "Keyhole", new Vector3(0.38f, 0, -0.025f), new Vector3(0.04f, 0.04f, 0.01f), "brass", false);
            Box(go.transform, "Inside", new Vector3(0, 0, 0.03f), new Vector3(0.42f, 0.3f, 0.02f), "black", false);
            Box(go.transform, "Notes", new Vector3(0, -0.1f, 0.0f), new Vector3(0.2f, 0.06f, 0.04f), "money", false);
            Set(c, ("displayName", "Schließfach"), ("verb", "aufbohren"), ("holdTime", 2.5f), ("noiseLoudness", 0.45f),
                ("movingPart", hinge), ("openEuler", new Vector3(0, -110f, 0)), ("cash", cash));
        }
    }
}
