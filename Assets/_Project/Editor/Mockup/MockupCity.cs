using Friendslop.Gameplay;
using UnityEngine;
using static Friendslop.EditorTools.Mockup.Kit;

namespace Friendslop.EditorTools.Mockup
{
    /// <summary>Straßen, Häuser-Kulisse, Laternen, Ampeln, Verkehr und Leben auf der Straße.</summary>
    public static class City
    {
        public static float TileH { get; private set; }

        public static void MeasureTile()
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(Kenney + "CityRoads/tile-low.fbx");
            var g = Object.Instantiate(asset);
            g.transform.localScale = Vector3.one * CityScale;
            TileH = WorldBounds(g).max.y;
            Object.DestroyImmediate(g);
        }

        public static void Build(Transform level)
        {
            var city = Group(level, "City", Vector3.zero);
            var roads = Group(city, "Roads", Vector3.zero);
            var fill = Group(city, "FillerBuildings", Vector3.zero);
            var props = Group(city, "StreetProps", Vector3.zero);
            var lamps = Group(city, "StreetLamps", Vector3.zero);
            var backdrop = Group(city, "Backdrop", Vector3.zero);
            var life = Group(city, "Life", Vector3.zero);
            float y = TileH;

            BoxMM(city, "Ground", new Vector3(-150, -0.2f, -150), new Vector3(150, -0.01f, 150), "grass");
            for (int i = -9; i <= 9; i++)
            for (int j = -9; j <= 9; j++)
            {
                var p = new Vector3(i * CityScale, 0, j * CityScale);
                bool inner = Mathf.Abs(i) <= 6 && Mathf.Abs(j) <= 6;
                if (i == 0 && j == 0) Place("CityRoads/road-crossroad-path", roads, p, 0, CityScale, true, false);
                else if (j == 0) Place("CityRoads/road-straight", roads, p, 0, CityScale, true, false);
                else if (i == 0) Place("CityRoads/road-straight", roads, p, 90, CityScale, true, false);
                else if (inner) Place("CityRoads/tile-low", roads, p, 0, CityScale, true, false);
            }

            // --- Lückenfüller (nicht begehbar), realistischer Maßstab
            void B(string m, float x, float z, float r) => Place("CityCommercial/" + m, fill, new Vector3(x, y, z), r, BuildingScale);
            void S(string m, float x, float z, float r) => Place("CitySuburban/" + m, fill, new Vector3(x, y, z), r, BuildingScale);
            B("building-c", -39f, 11.5f, 0f);
            B("building-h", -10.5f, 24f, -90f); B("building-b", -10.5f, 31f, -90f); B("building-k", -10.5f, 38f, -90f);
            B("building-d", -39f, -11.5f, 180f);
            B("building-j", -10.5f, -24f, -90f); B("building-l", -10.5f, -31f, -90f); B("building-m", -10.5f, -38f, -90f);
            B("building-e", -30f, 24f, 0f); B("building-g", -22f, 26f, 0f); B("building-f", -30f, -26f, 180f); B("building-i", -22f, -26f, 180f);
            S("building-type-f", 31.5f, -15f, 180f); S("building-type-k", 40.5f, -15f, 180f);
            S("building-type-m", 13f, -31f, 90f); S("building-type-p", 13f, -40.5f, 90f);
            S("building-type-c", 28f, -31f, 180f); S("building-type-a", 37f, -33f, 180f);
            foreach (var (x, z) in new[] { (31.5f, -9.5f), (40.5f, -9.5f) })
            {
                Place("CitySuburban/fence-1x3", props, new Vector3(x, y, z), 0f, BuildingScale);
                Place("CitySuburban/tree-small", props, new Vector3(x + 3.5f, y, z - 2f), x * 7f, BuildingScale * 1.2f, false);
            }

            // --- Parkplatz neben der Bank
            BoxMM(props, "ParkingLot", new Vector3(34f, y, 6f), new Vector3(44f, y + 0.03f, 30f), "asphalt", false);
            for (int k = 0; k < 5; k++)
                BoxMM(props, "ParkingLine", new Vector3(34.5f, y + 0.03f, 8f + k * 5f), new Vector3(43.5f, y + 0.04f, 8.12f + k * 5f), "white", false);
            Props.Car(props, "suv-luxury", new Vector3(39f, y + 0.03f, 10.5f), 90f, false, out _);
            Props.Car(props, "sedan-sports", new Vector3(39.5f, y + 0.03f, 15.5f), -90f, false, out _);
            Props.Car(props, "police", new Vector3(39f, y + 0.03f, 20.5f), 90f, false, out _);
            Props.Car(props, "taxi", new Vector3(39.5f, y + 0.03f, 25.5f), -90f, false, out _);
            // Fluchtwagen der Räuber: halb auf dem Gehweg (SW)
            Props.Car(props, "van", new Vector3(-28f, y, -5.7f), 90f, false, out _).name = "GetawayVan";

            // --- Laternen
            foreach (float x in new[] { -40f, -27f, -14f, 36f }) Props.StreetLamp(lamps, new Vector3(x, y, 4.6f), 0f);
            foreach (float x in new[] { -38f, -19f, -12f, 12f, 26f, 40f }) Props.StreetLamp(lamps, new Vector3(x, y, -4.6f), 180f);
            foreach (float z in new[] { 18f, 30f, 42f, -18f, -32f }) Props.StreetLamp(lamps, new Vector3(4.6f, y, z), 90f);
            foreach (float z in new[] { 22f, 36f, -26f, -40f }) Props.StreetLamp(lamps, new Vector3(-4.6f, y, z), -90f);

            // --- Ampeln (Phasen laufen über die WorldClock)
            Props.TrafficLight(props, new Vector3(-5.2f, y, -5.2f), 90f, TrafficAxis.X);
            Props.TrafficLight(props, new Vector3(5.2f, y, 5.2f), -90f, TrafficAxis.X);
            Props.TrafficLight(props, new Vector3(5.2f, y, -5.2f), 0f, TrafficAxis.Z);
            Props.TrafficLight(props, new Vector3(-5.2f, y, 5.2f), 180f, TrafficAxis.Z);

            // --- Verkehr
            string[] models = { "sedan", "taxi", "hatchback-sports", "suv", "van", "delivery", "sedan-sports", "garbage-truck", "police", "suv-luxury", "sedan", "taxi" };
            var lanes = new[]
            {
                (TrafficAxis.X, new Vector3(0, 0.02f, -1.6f), Vector3.right),
                (TrafficAxis.X, new Vector3(0, 0.02f, 1.6f), Vector3.left),
                (TrafficAxis.Z, new Vector3(1.6f, 0.02f, 0), Vector3.forward),
                (TrafficAxis.Z, new Vector3(-1.6f, 0.02f, 0), Vector3.back),
            };
            var traffic = Group(life, "Traffic", Vector3.zero);
            int m = 0;
            for (int l = 0; l < lanes.Length; l++)
            {
                var (axis, center, dir) = lanes[l];
                for (int k = 0; k < 3; k++)
                {
                    var holder = Group(traffic, $"TrafficCar_{l}_{k}", center);
                    var car = Props.Car(holder, models[m++ % models.Length], Vector3.zero, 0f, true, out var wheels);
                    foreach (var c in car.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                    var tc = holder.gameObject.AddComponent<TrafficCar>();
                    Set(tc, ("axis", axis), ("laneCenter", center), ("direction", dir), ("speed", 8.5f + (k + l) % 3),
                        ("crossOffset", 2.8f + k * 2.6f + l * 0.4f), ("wheels", wheels), ("visual", car));
                    tc.Apply(5.0 + l * 7.0 + k * 3.0);
                }
            }

            // --- Straßenmöblierung
            BusStop(props, new Vector3(5.6f, y, 20f));
            foreach (var p in new[] { new Vector3(-5.6f, y, -6.5f), new Vector3(6.5f, y, -5.6f), new Vector3(-6.4f, y, 5.6f) })
                Hydrant(props, p);
            foreach (var p in new[] { new Vector3(-7f, y, -4.6f), new Vector3(4.6f, y, 7f), new Vector3(-20f, y, 4.6f), new Vector3(30f, y, -4.6f) })
                TrashBin(props, p);
            for (int i = 0; i < 4; i++)
            {
                Cyl(props, "Bollard", new Vector3(-4.6f, y + 0.45f, -6.5f - i * 1.2f), 0.09f, 0.9f, "steelDark");
                Cyl(props, "Bollard", new Vector3(6.5f + i * 1.2f, y + 0.45f, 4.6f), 0.09f, 0.9f, "steelDark");
            }
            var postbox = Group(props, "PostBox", new Vector3(-8f, y, -5.2f));
            Cyl(postbox, "Post", new Vector3(0, 0.45f, 0), 0.05f, 0.9f, "steelDark", false);
            BoxMM(postbox, "Box", new Vector3(-0.25f, 0.9f, -0.2f), new Vector3(0.25f, 1.5f, 0.2f), "yellow");
            Construction(props, new Vector3(9f, y, -6f));

            // --- Bäume (wiegen sich leicht)
            foreach (var (x, z) in new[] { (-6.2f, 27.5f), (-6.2f, 34.5f), (-6.2f, 41f), (-6.2f, -27.5f), (-6.2f, -34.5f), (-6.2f, -41f),
                         (6.2f, 36f), (6.2f, 42f), (6.2f, -28f), (6.2f, -36f), (6.2f, -43f), (35f, 32f), (43f, 32f), (-44f, 6f), (-44f, -6f) })
            {
                var tree = Place("CitySuburban/tree-large", props, new Vector3(x, y, z), x * 13f + z * 7f, BuildingScale * 1.1f, false);
                Set(tree.AddComponent<Sway>(), ("amplitude", 1.2f), ("frequency", 0.25f));
            }
            foreach (var (x, z) in new[] { (-17f, 5.8f), (-30f, 5.8f), (-15f, -5.8f), (-31f, -5.8f) })
                Place("CitySuburban/planter", props, new Vector3(x, y, z), 0f, BuildingScale);

            // --- Leben: Dampf aus Gullys, Vögel
            Props.Steam(life, new Vector3(14f, 0.05f, 0.4f), 1.6f, 0.9f, 7f, true);
            Props.Steam(life, new Vector3(-0.4f, 0.05f, -16f), 1.6f, 0.9f, 7f, true);
            foreach (var p in new[] { new Vector3(14f, 0.04f, 0.4f), new Vector3(-0.4f, 0.04f, -16f) })
                Cyl(life, "Manhole", p, 0.4f, 0.02f, "steelDark", false);
            Birds(life, new Vector3(0, 19f, 0), 22f, 9);
            Birds(life, new Vector3(18f, 14f, 22f), 12f, 6);

            // --- Kulisse rundherum
            var rnd = new System.Random(42);
            string[] low = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n" };
            for (int side = 0; side < 4; side++)
            for (float a = -60f; a <= 60f; a += 8f)
            {
                if (Mathf.Abs(a) < 7f) continue;
                bool tall = rnd.Next(3) == 0;
                string model = tall ? "CityCommercial/building-skyscraper-" + "abcde"[rnd.Next(5)]
                    : "CityCommercial/low-detail-building-" + low[rnd.Next(low.Length)];
                float dist = 54f + rnd.Next(3) * 4f;
                Vector3 pos; float rot;
                switch (side)
                {
                    case 0: pos = new Vector3(a, 0, dist); rot = 0f; break;
                    case 1: pos = new Vector3(a, 0, -dist); rot = 180f; break;
                    case 2: pos = new Vector3(dist, 0, a); rot = 90f; break;
                    default: pos = new Vector3(-dist, 0, a); rot = -90f; break;
                }
                Place(model, backdrop, pos, rot, tall ? 7f : 8f, false);
            }

            // Grenzen
            var bounds = Group(city, "MapBounds", Vector3.zero);
            const float e = 45f, h = 40f;
            foreach (var (pos, size) in new[] { (new Vector3(0, h / 2, e), new Vector3(2 * e, h, 1)), (new Vector3(0, h / 2, -e), new Vector3(2 * e, h, 1)),
                         (new Vector3(e, h / 2, 0), new Vector3(1, h, 2 * e)), (new Vector3(-e, h / 2, 0), new Vector3(1, h, 2 * e)) })
            {
                var b = Group(bounds, "Bound", pos).gameObject;
                b.AddComponent<BoxCollider>().size = size;
            }

            SetStaticSmart(city.gameObject);
        }

        static void BusStop(Transform parent, Vector3 pos)
        {
            var t = Group(parent, "BusStop", pos, 90f);
            foreach (float x in new[] { -1.6f, 1.6f })
                Cyl(t, "Post", new Vector3(x, 1.25f, 0.6f), 0.05f, 2.5f, "steelDark");
            BoxMM(t, "Roof", new Vector3(-1.8f, 2.5f, -0.4f), new Vector3(1.8f, 2.6f, 0.8f), "steelDark");
            BoxMM(t, "Back", new Vector3(-1.6f, 0.2f, 0.55f), new Vector3(1.6f, 2.4f, 0.6f), "glass");
            BoxMM(t, "AdFrame", new Vector3(1.0f, 0.3f, -0.4f), new Vector3(1.75f, 2.3f, 0.6f), "steelDark");
            BoxMM(t, "AdPanel", new Vector3(1.0f, 0.45f, -0.42f), new Vector3(1.75f, 2.15f, -0.4f), "adPanel", false);
            Text(t, "Ad1", "STADTBANK", new Vector3(1.375f, 1.6f, -0.43f), 0.12f, new Color(0.1f, 0.35f, 0.4f), "serif");
            Text(t, "Ad2", "Ihr Geld ist\nbei uns sicher.", new Vector3(1.375f, 1.2f, -0.43f), 0.07f, new Color(0.2f, 0.2f, 0.2f), "serif");
            Furn("bench", t, new Vector3(-0.4f, 0, 0.2f), 0f, true, 1.2f);
            Cyl(t, "SignPole", new Vector3(-2.2f, 1.4f, -0.2f), 0.04f, 2.8f, "steel", false);
            Cyl(t, "SignDisc", new Vector3(-2.2f, 2.6f, -0.2f), 0.25f, 0.03f, "yellow", false, new Vector3(90, 0, 0));
            Text(t, "SignH", "H", new Vector3(-2.2f, 2.5f, -0.23f), 0.25f, new Color(0.1f, 0.5f, 0.2f), "sans");
            Point(t, "ShelterLight", new Vector3(0, 2.4f, 0.1f), Cold, 4f, 1.5f);
        }

        static void Hydrant(Transform p, Vector3 pos)
        {
            var t = Group(p, "Hydrant", pos);
            Cyl(t, "Body", new Vector3(0, 0.35f, 0), 0.13f, 0.7f, "red");
            Sphere(t, "Cap", new Vector3(0, 0.72f, 0), new Vector3(0.28f, 0.16f, 0.28f), "red");
            Cyl(t, "Nozzle", new Vector3(0, 0.45f, 0), 0.06f, 0.42f, "red", false, new Vector3(0, 0, 90));
        }

        static void TrashBin(Transform p, Vector3 pos)
        {
            var t = Group(p, "TrashBin", pos);
            Cyl(t, "Pole", new Vector3(0, 0.5f, 0), 0.04f, 1f, "steelDark", false);
            Cyl(t, "Bin", new Vector3(0, 0.75f, -0.18f), 0.2f, 0.55f, "orange");
        }

        static void Construction(Transform p, Vector3 pos)
        {
            var t = Group(p, "Construction", pos);
            Place("CityRoads/construction-barrier", t, new Vector3(-2f, 0, -0.5f), 0f, BuildingScale);
            Place("CityRoads/construction-barrier", t, new Vector3(1f, 0, -0.5f), 0f, BuildingScale);
            Place("CityRoads/construction-light", t, new Vector3(3f, 0, -0.5f), 0f, BuildingScale, false);
            for (int k = 0; k < 4; k++)
                Place("CityRoads/construction-cone", t, new Vector3(-3f + k * 1.3f, 0, 1.0f), k * 20f, BuildingScale, false);
            Point(t, "WarningLight", new Vector3(3f, 1.3f, -0.5f), new Color(1f, 0.6f, 0.1f), 3f, 1.5f);
        }

        static void Birds(Transform parent, Vector3 center, float radius, int count)
        {
            var flock = Group(parent, "BirdFlock", center);
            var birds = new Object[count];
            for (int i = 0; i < count; i++)
            {
                var b = Group(flock, "Bird", Vector3.zero);
                var wl = Group(b, "WingL", Vector3.zero);
                Box(wl, "W", new Vector3(-0.22f, 0, 0), new Vector3(0.42f, 0.02f, 0.16f), "black", false);
                var wr = Group(b, "WingR", Vector3.zero);
                Box(wr, "W", new Vector3(0.22f, 0, 0), new Vector3(0.42f, 0.02f, 0.16f), "black", false);
                Box(b, "Body", Vector3.zero, new Vector3(0.09f, 0.08f, 0.3f), "black", false);
                birds[i] = b;
            }
            Set(flock.gameObject.AddComponent<BirdFlock>(), ("birds", birds), ("radius", radius));
        }
    }
}
