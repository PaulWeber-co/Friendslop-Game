using System;
using System.Collections.Generic;
using UnityEngine;

namespace Friendslop.Gameplay
{
    public enum MinigameType { None, Lockpick, SafeDial, Drill, Wires, GlassCut, KeyCode, Fuses, Screws, Lotto, Scratch }

    /// <summary>Eingaben eines Frames (vom <see cref="MinigameRunner"/> eingesammelt). Mausposition in GUI-Koordinaten.</summary>
    public struct MgInput
    {
        public Vector2 Mouse;
        public bool MouseDown, MouseHeld, MouseUp;
        public bool Action, ActionHeld;   // Leertaste / E
        public float Wheel;
        public float Axis;                // A/D oder Pfeiltasten
        public int Digit;                 // 0–9, sonst -1
        public char Letter;               // W/A/S/D gedrückt, sonst '\0'
    }

    /// <summary>
    /// Basis aller Minispiele (Among-Us-Stil): kurze, spaßige Geschicklichkeits-Aufgaben statt "E gedrückt halten".
    /// Logik in <see cref="Tick"/> (Update), Zeichnen in <see cref="Draw"/> (OnGUI). Rein lokal beim Spieler –
    /// das Ergebnis geht als normale Interaktion an den Server.
    /// </summary>
    public abstract class Minigame
    {
        public string Title = "";
        public string Hint = "";
        public float Difficulty;
        public System.Random Rng = new System.Random();
        public bool Done, Success;
        public Action<float> Noise;           // Lärm (0..1), z. B. bei Fehlversuchen
        public Rect Area;                     // Spielfläche (vom Runner gesetzt)
        public object SubmitPayload;          // != null → Runner schickt es an den Server (Lotto)
        public string Status = "";
        protected float StatusTime = -10f;

        public abstract void Tick(float dt, in MgInput i);
        public abstract void Draw();

        protected void Flash(string s) { Status = s; StatusTime = Time.time; }
        protected void Win() { Done = true; Success = true; Flash("Geschafft!"); }
        protected float Rand() => (float)Rng.NextDouble();
        protected bool StatusVisible => Time.time - StatusTime < 1.4f;

        public static Minigame Create(MinigameType type, float difficulty, string context)
        {
            Minigame g = type switch
            {
                MinigameType.Lockpick => new LockpickGame(),
                MinigameType.SafeDial => new SafeDialGame(),
                MinigameType.Drill => new DrillGame(),
                MinigameType.Wires => new WiresGame(),
                MinigameType.GlassCut => new GlassCutGame(),
                MinigameType.KeyCode => new KeyCodeGame(context),
                MinigameType.Fuses => new FusesGame(),
                MinigameType.Screws => new ScrewsGame(),
                MinigameType.Lotto => new LottoGame(),
                _ => null
            };
            if (g == null) return null;
            g.Difficulty = Mathf.Clamp01(difficulty);
            g.Setup();
            return g;
        }

        protected virtual void Setup() { }
    }

    // ===================================================================== Zeichen-Helfer

    public static class MgDraw
    {
        static Texture2D s_Circle, s_Ring;
        static GUIStyle s_Label;

        public static readonly Color Panel = new Color(0.09f, 0.1f, 0.13f, 0.96f);
        public static readonly Color Gold = new Color(1f, 0.82f, 0.35f);
        public static readonly Color Green = new Color(0.45f, 0.9f, 0.5f);
        public static readonly Color Red = new Color(1f, 0.35f, 0.3f);
        public static readonly Color Grey = new Color(0.35f, 0.37f, 0.42f);

        public static void Box(Rect r, Color c)
        {
            var old = GUI.color; GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        public static void Text(Rect r, string s, int size, Color c, TextAnchor a = TextAnchor.MiddleCenter, bool bold = true)
        {
            s_Label ??= new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true };
            s_Label.fontSize = size; s_Label.alignment = a; s_Label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            var old = GUI.color; GUI.color = c;
            GUI.Label(r, s, s_Label);
            GUI.color = old;
        }

        static Texture2D MakeCircle(bool ring)
        {
            const int n = 128;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                float a = ring ? Mathf.Clamp01(1f - Mathf.Abs(d - 0.9f) * 18f) : Mathf.Clamp01((1f - d) * 40f);
                t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            t.Apply();
            return t;
        }

        public static void Circle(Vector2 c, float r, Color col)
        {
            s_Circle ??= MakeCircle(false);
            var old = GUI.color; GUI.color = col;
            GUI.DrawTexture(new Rect(c.x - r, c.y - r, r * 2, r * 2), s_Circle);
            GUI.color = old;
        }

        public static void Ring(Vector2 c, float r, Color col)
        {
            s_Ring ??= MakeCircle(true);
            var old = GUI.color; GUI.color = col;
            GUI.DrawTexture(new Rect(c.x - r, c.y - r, r * 2, r * 2), s_Ring);
            GUI.color = old;
        }

        public static void Line(Vector2 a, Vector2 b, float w, Color col)
        {
            var d = b - a;
            float len = d.magnitude;
            if (len < 0.5f) return;
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            var m = GUI.matrix;
            GUIUtility.RotateAroundPivot(ang, a);
            Box(new Rect(a.x, a.y - w / 2f, len, w), col);
            GUI.matrix = m;
        }

        public static bool Button(Rect r, string label, in MgInput i, Color col, bool enabled = true)
        {
            bool hover = r.Contains(i.Mouse) && enabled;
            Box(r, enabled ? (hover ? col * 1.15f : col) : Grey);
            Text(r, label, 15, enabled ? Color.black : new Color(0.15f, 0.15f, 0.15f));
            return hover && i.MouseDown;
        }

        public static bool Hit(Rect r, in MgInput i) => r.Contains(i.Mouse) && i.MouseDown;
    }

    // ===================================================================== 1) Schloss knacken

    /// <summary>Pins setzen: Der Stift wippt hoch und runter – im goldenen Bereich Leertaste/Klick drücken.</summary>
    public class LockpickGame : Minigame
    {
        int m_Pins, m_Set;
        float m_T, m_Speed, m_Width;
        float[] m_Zone;
        float m_Shake;

        protected override void Setup()
        {
            Title = "Schloss knacken";
            Hint = "Leertaste/Klick, wenn der Stift im goldenen Bereich ist. Daneben = ein Pin fällt zurück (Lärm!).";
            m_Pins = 3 + Mathf.RoundToInt(Difficulty * 3f);
            m_Speed = 1.2f + Difficulty * 1.4f;
            m_Width = 0.22f - Difficulty * 0.1f;
            m_Zone = new float[m_Pins];
            for (int k = 0; k < m_Pins; k++) m_Zone[k] = 0.55f + Rand() * 0.3f;
        }

        float Marker => 0.5f + 0.5f * Mathf.Sin(m_T * m_Speed * Mathf.PI);

        public override void Tick(float dt, in MgInput i)
        {
            m_T += dt;
            m_Shake = Mathf.MoveTowards(m_Shake, 0f, dt * 4f);
            if (!(i.Action || i.MouseDown)) return;
            if (Mathf.Abs(Marker - m_Zone[m_Set]) <= m_Width / 2f)
            {
                m_Set++;
                m_T += Rand() * 2f; // neuer Rhythmus für den nächsten Pin
                Flash("Klick!");
                if (m_Set >= m_Pins) Win();
            }
            else
            {
                if (m_Set > 0) m_Set--;
                m_Shake = 1f;
                Noise?.Invoke(0.15f);
                Flash("Abgerutscht!");
            }
        }

        public override void Draw()
        {
            var a = Area;
            float colW = Mathf.Min(70f, (a.width - 80f) / m_Pins);
            float x0 = a.center.x - colW * m_Pins / 2f + m_Shake * Mathf.Sin(Time.time * 80f) * 6f;
            float top = a.y + 30f, h = 210f;
            MgDraw.Box(new Rect(x0 - 16, top - 14, colW * m_Pins + 32, h + 50), new Color(0.75f, 0.6f, 0.3f));   // Schlosskörper
            for (int k = 0; k < m_Pins; k++)
            {
                var col = new Rect(x0 + k * colW + 8, top, colW - 16, h);
                MgDraw.Box(col, new Color(0.15f, 0.13f, 0.1f));
                if (k == m_Set && !Done)
                {
                    float zc = 1f - m_Zone[k];
                    MgDraw.Box(new Rect(col.x, col.y + (zc - m_Width / 2f) * h, col.width, m_Width * h), new Color(1f, 0.82f, 0.35f, 0.55f));
                    float my = col.y + (1f - Marker) * h;
                    MgDraw.Box(new Rect(col.x - 4, my - 5, col.width + 8, 10), Color.white);
                }
                else if (k < m_Set)
                    MgDraw.Box(new Rect(col.x, col.y, col.width, 26), MgDraw.Green);
                else
                    MgDraw.Box(new Rect(col.x + 6, col.y + h - 60, col.width - 12, 60), MgDraw.Grey);
                MgDraw.Text(new Rect(col.x, col.yMax + 4, col.width, 24), (k + 1).ToString(), 13, Color.black);
            }
            if (StatusVisible) MgDraw.Text(new Rect(a.x, a.yMax - 40, a.width, 30), Status, 20, Status == "Klick!" || Done ? MgDraw.Green : MgDraw.Red);
        }
    }

    // ===================================================================== 2) Safe-Wählscheibe

    /// <summary>Drei Zahlen finden: Scheibe mit A/D, Mausrad oder Ziehen drehen. Das Stethoskop schlägt aus,
    /// je näher man ist – bei "KLICK" Leertaste drücken.</summary>
    public class SafeDialGame : Minigame
    {
        int[] m_Targets;
        int m_Idx;
        float m_Value, m_Tol, m_LastMouseX;
        bool m_Dragging;

        protected override void Setup()
        {
            Title = "Safe knacken";
            Hint = "A/D, Mausrad oder Ziehen dreht die Scheibe. Stethoskop beobachten – bei KLICK Leertaste.";
            m_Targets = new[] { Rng.Next(100), Rng.Next(100), Rng.Next(100) };
            m_Tol = 3f - 1.8f * Difficulty;
            m_Value = Rng.Next(100);
        }

        float Dist => Mathf.Abs(Mathf.DeltaAngle(m_Value * 3.6f, m_Targets[m_Idx] * 3.6f)) / 3.6f;

        public override void Tick(float dt, in MgInput i)
        {
            m_Value += i.Axis * 22f * dt + i.Wheel * 1f;
            if (i.MouseDown) { m_Dragging = true; m_LastMouseX = i.Mouse.x; }
            if (i.MouseUp) m_Dragging = false;
            if (m_Dragging && i.MouseHeld) { m_Value += (i.Mouse.x - m_LastMouseX) * 0.12f; m_LastMouseX = i.Mouse.x; }
            m_Value = Mathf.Repeat(m_Value, 100f);
            if (!i.Action) return;
            if (Dist <= m_Tol)
            {
                m_Idx++;
                Flash("Klack – Zahl gefunden!");
                if (m_Idx >= 3) Win();
            }
            else
            {
                m_Idx = 0;
                Noise?.Invoke(0.1f);
                Flash("Falsch – alles von vorn!");
            }
        }

        public override void Draw()
        {
            var a = Area;
            var c = new Vector2(a.x + 170, a.center.y - 10);
            float r = 120f;
            MgDraw.Circle(c, r + 14, new Color(0.25f, 0.26f, 0.3f));
            MgDraw.Circle(c, r, new Color(0.55f, 0.57f, 0.62f));
            MgDraw.Circle(c, r * 0.45f, new Color(0.3f, 0.31f, 0.35f));
            for (int n = 0; n < 100; n += 5)
            {
                float ang = (n - m_Value) / 100f * Mathf.PI * 2f;
                var dir = new Vector2(Mathf.Sin(ang), -Mathf.Cos(ang));
                if (n % 10 == 0)
                    MgDraw.Text(new Rect(c.x + dir.x * r * 0.75f - 18, c.y + dir.y * r * 0.75f - 12, 36, 24), n.ToString(), 13, Color.black);
                MgDraw.Line(c + dir * r * 0.9f, c + dir * r, 2f, Color.black);
            }
            MgDraw.Box(new Rect(c.x - 3, c.y - r - 24, 6, 20), MgDraw.Red);
            MgDraw.Text(new Rect(c.x - 40, c.y - 16, 80, 32), Mathf.RoundToInt(m_Value) % 100 + "", 24, Color.white);

            // Stethoskop
            bool done = m_Idx >= 3;
            float close = done ? 1f : Mathf.Clamp01(1f - Dist / 22f);
            float jitter = done ? 0f : Mathf.PerlinNoise(Time.time * 8f, 0f) * 0.08f;
            var bar = new Rect(a.x + 340, a.y + 40, 40, 200);
            MgDraw.Box(bar, new Color(0.15f, 0.15f, 0.17f));
            float fill = Mathf.Clamp01(close * close + jitter);
            MgDraw.Box(new Rect(bar.x + 4, bar.yMax - 4 - (bar.height - 8) * fill, bar.width - 8, (bar.height - 8) * fill),
                Color.Lerp(new Color(0.3f, 0.5f, 1f), MgDraw.Gold, fill));
            MgDraw.Text(new Rect(bar.x - 30, bar.yMax + 4, 100, 22), "Stethoskop", 12, Color.white);
            if (!done && Dist <= m_Tol)
                MgDraw.Text(new Rect(bar.xMax + 6, bar.y + Mathf.Sin(Time.time * 40f) * 3f, 90, 30), "KLICK!", 20, MgDraw.Gold);
            for (int k = 0; k < 3; k++)
            {
                var slot = new Rect(a.x + 420, a.y + 50 + k * 60, 90, 46);
                MgDraw.Box(slot, k < m_Idx ? MgDraw.Green : MgDraw.Grey);
                MgDraw.Text(slot, k < m_Idx ? m_Targets[k].ToString() : "?", 22, Color.black);
            }
            if (StatusVisible) MgDraw.Text(new Rect(a.x, a.yMax - 34, a.width, 30), Status, 18, Status.StartsWith("Falsch") ? MgDraw.Red : MgDraw.Green);
        }
    }

    // ===================================================================== 3) Bohren

    /// <summary>Leertaste/Maus halten = bohren. Hitze im Blick behalten, bei "verkantet" schnell die Taste drücken.</summary>
    public class DrillGame : Minigame
    {
        float m_Total, m_Progress, m_Heat, m_Jam, m_NextQte, m_QteTimer;
        char m_Qte;

        protected override void Setup()
        {
            Title = "Aufbohren";
            Hint = "Leertaste oder Maustaste HALTEN. Nicht überhitzen! Wenn eine Taste erscheint: sofort drücken.";
            m_Total = 6f + 12f * Difficulty;
            m_NextQte = 2.5f + Rand() * 2f;
        }

        public override void Tick(float dt, in MgInput i)
        {
            if (m_Jam > 0f) { m_Jam -= dt; m_Heat = Mathf.Max(0f, m_Heat - dt * 0.4f); return; }
            if (m_Qte != '\0')
            {
                m_QteTimer -= dt;
                if (i.Letter == m_Qte) { m_Qte = '\0'; Flash("Sauber!"); }
                else if (m_QteTimer <= 0f || i.Letter != '\0') Jam("Bohrer verkantet!");
                return;
            }
            bool drilling = i.ActionHeld || i.MouseHeld;
            if (drilling)
            {
                m_Progress += dt / m_Total;
                m_Heat += dt * (0.2f + 0.18f * Difficulty);
                m_NextQte -= dt;
                if (m_NextQte <= 0f)
                {
                    m_Qte = "WASD"[Rng.Next(4)];
                    m_QteTimer = 1.4f - 0.5f * Difficulty;
                    m_NextQte = 2.5f + Rand() * 3f;
                }
                if (m_Heat >= 1f) Jam("Überhitzt! Abkühlen lassen …");
                if (Time.frameCount % 20 == 0) Noise?.Invoke(0.25f);
            }
            else m_Heat = Mathf.Max(0f, m_Heat - dt * 0.45f);
            if (m_Progress >= 1f) Win();
        }

        void Jam(string why)
        {
            m_Jam = 2.2f;
            m_Heat = Mathf.Min(m_Heat, 0.7f);
            m_Progress = Mathf.Max(0f, m_Progress - 0.06f);
            m_Qte = '\0';
            Noise?.Invoke(0.5f);
            Flash(why);
        }

        public override void Draw()
        {
            var a = Area;
            var c = new Vector2(a.x + 150, a.center.y - 10);
            MgDraw.Circle(c, 110, new Color(0.45f, 0.47f, 0.5f));
            MgDraw.Circle(c, 110 * Mathf.Clamp01(m_Progress) + 4, new Color(0.08f, 0.08f, 0.09f));
            float spin = Time.time * (m_Jam > 0 ? 0f : 900f);
            for (int k = 0; k < 3; k++)
            {
                float ang = (spin + k * 120f) * Mathf.Deg2Rad;
                MgDraw.Line(c, c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * 30f, 8f, MgDraw.Gold);
            }
            MgDraw.Text(new Rect(c.x - 60, c.y + 116, 120, 24), $"{Mathf.RoundToInt(m_Progress * 100)} %", 18, Color.white);
            var heat = new Rect(a.x + 330, a.y + 40, 44, 210);
            MgDraw.Box(heat, new Color(0.15f, 0.15f, 0.17f));
            float h = Mathf.Clamp01(m_Heat);
            MgDraw.Box(new Rect(heat.x + 4, heat.yMax - 4 - (heat.height - 8) * h, heat.width - 8, (heat.height - 8) * h),
                Color.Lerp(MgDraw.Green, MgDraw.Red, h));
            MgDraw.Text(new Rect(heat.x - 20, heat.yMax + 4, 90, 22), "Hitze", 13, Color.white);
            if (m_Qte != '\0')
            {
                var k = new Rect(a.x + 410, a.y + 80, 110, 110);
                MgDraw.Box(k, MgDraw.Gold);
                MgDraw.Text(k, m_Qte.ToString(), 64, Color.black);
                MgDraw.Box(new Rect(k.x, k.yMax + 6, k.width * Mathf.Clamp01(m_QteTimer / 1.4f), 8), MgDraw.Red);
            }
            if (m_Jam > 0f) MgDraw.Text(new Rect(a.x + 390, a.y + 210, 160, 40), "BLOCKIERT", 20, MgDraw.Red);
            if (StatusVisible) MgDraw.Text(new Rect(a.x, a.yMax - 34, a.width, 30), Status, 18, Done || Status == "Sauber!" ? MgDraw.Green : MgDraw.Red);
        }
    }

    // ===================================================================== 4) Kabel verbinden

    /// <summary>Among-Us-Klassiker: Kabel links mit der gleichen Farbe rechts verbinden (ziehen).</summary>
    public class WiresGame : Minigame
    {
        static readonly Color[] s_Cols = { new Color(1f, 0.3f, 0.3f), new Color(0.3f, 0.55f, 1f), new Color(1f, 0.9f, 0.2f), new Color(1f, 0.4f, 0.9f), new Color(0.35f, 0.95f, 0.45f) };
        int m_N;
        int[] m_Right;
        bool[] m_Connected;
        int m_Drag = -1;

        protected override void Setup()
        {
            Title = "Kabel umverdrahten";
            Hint = "Kabel links anklicken, gedrückt halten und auf die gleiche Farbe rechts ziehen.";
            m_N = Difficulty > 0.6f ? 5 : 4;
            m_Right = new int[m_N];
            for (int k = 0; k < m_N; k++) m_Right[k] = k;
            for (int k = m_N - 1; k > 0; k--) { int j = Rng.Next(k + 1); (m_Right[k], m_Right[j]) = (m_Right[j], m_Right[k]); }
            m_Connected = new bool[m_N];
        }

        Vector2 L(int k) => new Vector2(Area.x + 70, Area.y + 40 + k * (220f / (m_N - 1)));
        Vector2 R(int j) => new Vector2(Area.xMax - 70, Area.y + 40 + j * (220f / (m_N - 1)));

        public override void Tick(float dt, in MgInput i)
        {
            if (i.MouseDown)
                for (int k = 0; k < m_N; k++)
                    if (!m_Connected[k] && Vector2.Distance(i.Mouse, L(k)) < 28f) m_Drag = k;
            if (i.MouseUp && m_Drag >= 0)
            {
                for (int j = 0; j < m_N; j++)
                    if (Vector2.Distance(i.Mouse, R(j)) < 30f)
                    {
                        if (m_Right[j] == m_Drag) { m_Connected[m_Drag] = true; Flash("Verbunden"); }
                        else { Flash("Funken! Falsche Farbe"); Noise?.Invoke(0.1f); }
                    }
                m_Drag = -1;
                bool all = true;
                foreach (var c in m_Connected) all &= c;
                if (all) Win();
            }
        }

        public override void Draw()
        {
            MgDraw.Box(new Rect(Area.x + 20, Area.y + 10, Area.width - 40, 280), new Color(0.2f, 0.21f, 0.24f));
            for (int k = 0; k < m_N; k++)
            {
                MgDraw.Box(new Rect(L(k).x - 50, L(k).y - 9, 50, 18), s_Cols[k]);
                MgDraw.Box(new Rect(R(k).x, R(k).y - 9, 50, 18), s_Cols[m_Right[k]]);
                MgDraw.Circle(L(k), 12, s_Cols[k]);
                MgDraw.Circle(R(k), 12, s_Cols[m_Right[k]]);
                if (m_Connected[k])
                {
                    int j = Array.IndexOf(m_Right, k);
                    MgDraw.Line(L(k), R(j), 10f, s_Cols[k]);
                }
            }
            if (m_Drag >= 0)
            {
                var m = Event.current != null ? Event.current.mousePosition : L(m_Drag);
                MgDraw.Line(L(m_Drag), m, 10f, s_Cols[m_Drag]);
            }
            if (StatusVisible) MgDraw.Text(new Rect(Area.x, Area.yMax - 34, Area.width, 30), Status, 18, Status == "Verbunden" || Done ? MgDraw.Green : MgDraw.Red);
        }
    }

    // ===================================================================== 5) Glas schneiden

    /// <summary>Maus gedrückt halten und dem Glasschneider-Punkt einmal im Kreis folgen.</summary>
    public class GlassCutGame : Minigame
    {
        float m_Angle, m_Crack, m_Speed, m_Tol;
        const float R = 105f;

        protected override void Setup()
        {
            Title = "Glas schneiden";
            Hint = "Maustaste halten und mit dem Cursor dem goldenen Punkt folgen – einmal rundherum. Nicht abrutschen!";
            m_Speed = 1.1f + Difficulty * 1.3f;
            m_Tol = 34f - 14f * Difficulty;
        }

        Vector2 C => new Vector2(Area.center.x, Area.center.y - 15);
        Vector2 Dot => C + new Vector2(Mathf.Sin(m_Angle), -Mathf.Cos(m_Angle)) * R;

        public override void Tick(float dt, in MgInput i)
        {
            if (!i.MouseHeld) return;
            if (Vector2.Distance(i.Mouse, Dot) <= m_Tol)
            {
                m_Angle += m_Speed * dt;
                if (m_Angle >= Mathf.PI * 2f) Win();
            }
            else
            {
                m_Crack += dt;
                if (m_Crack > 0.6f)
                {
                    m_Crack = 0f;
                    m_Angle = Mathf.Max(0f, m_Angle - 0.5f);
                    Noise?.Invoke(0.3f);
                    Flash("Knirsch! Abgerutscht");
                }
            }
        }

        public override void Draw()
        {
            MgDraw.Box(new Rect(C.x - 150, C.y - 140, 300, 280), new Color(0.6f, 0.8f, 0.9f, 0.35f));
            MgDraw.Ring(C, R + 3, new Color(1f, 1f, 1f, 0.35f));
            int steps = Mathf.CeilToInt(m_Angle / 0.05f);
            for (int s = 0; s < steps; s++)
            {
                float a = s * 0.05f;
                MgDraw.Circle(C + new Vector2(Mathf.Sin(a), -Mathf.Cos(a)) * R, 4f, Color.white);
            }
            MgDraw.Circle(Dot, m_Tol, new Color(1f, 0.82f, 0.35f, 0.18f));
            MgDraw.Circle(Dot, 10f, MgDraw.Gold);
            MgDraw.Text(new Rect(C.x - 50, C.y - 12, 100, 24), $"{Mathf.RoundToInt(m_Angle / (Mathf.PI * 2f) * 100)} %", 18, Color.white);
            if (StatusVisible) MgDraw.Text(new Rect(Area.x, Area.yMax - 34, Area.width, 30), Status, 18, Done ? MgDraw.Green : MgDraw.Red);
        }
    }

    // ===================================================================== 6) Zahlencode (PIN / Kasse)

    /// <summary>Zahlencode eintippen (Tastatur oder Ziffernblock anklicken). Der Code steht – natürlich – auf einem Zettel.</summary>
    public class KeyCodeGame : Minigame
    {
        readonly string m_Context;
        int[] m_Code;
        int m_Pos;
        float m_Shake;

        public KeyCodeGame(string context) { m_Context = context ?? ""; }

        protected override void Setup()
        {
            bool atm = m_Context.Contains("ATM");
            Title = atm ? "PIN eingeben" : "Notöffnungs-Code";
            Hint = atm ? "Die PIN klebt auf dem Zettel. Ziffern tippen oder anklicken." : "Code vom Zettel unter der Kasse eintippen – schnell, bevor jemand guckt!";
            int len = 4 + Mathf.RoundToInt(Difficulty * 2f);
            m_Code = new int[len];
            for (int k = 0; k < len; k++) m_Code[k] = Rng.Next(10);
        }

        Rect Key(int n)
        {
            int idx = n == 0 ? 10 : n - 1;
            int r = idx / 3, c = idx % 3;
            if (n == 0) c = 1;
            return new Rect(Area.x + 300 + c * 66, Area.y + 30 + r * 58, 58, 50);
        }

        public override void Tick(float dt, in MgInput i)
        {
            m_Shake = Mathf.MoveTowards(m_Shake, 0f, dt * 4f);
            int d = i.Digit;
            if (d < 0 && i.MouseDown)
                for (int n = 0; n <= 9; n++) if (Key(n).Contains(i.Mouse)) d = n;
            if (d < 0) return;
            if (d == m_Code[m_Pos])
            {
                m_Pos++;
                if (m_Pos >= m_Code.Length) Win();
            }
            else
            {
                m_Pos = 0;
                m_Shake = 1f;
                Noise?.Invoke(0.05f);
                Flash("Falscher Code!");
            }
        }

        public override void Draw()
        {
            var note = new Rect(Area.x + 40, Area.y + 40, 200, 150);
            var m = GUI.matrix;
            GUIUtility.RotateAroundPivot(-6f, note.center);
            MgDraw.Box(note, new Color(1f, 0.93f, 0.45f));
            MgDraw.Text(new Rect(note.x, note.y + 10, note.width, 30), m_Context.Contains("ATM") ? "PIN von Oma:" : "Notcode (geheim!):", 15, new Color(0.2f, 0.2f, 0.4f), TextAnchor.MiddleCenter, false);
            MgDraw.Text(new Rect(note.x, note.y + 50, note.width, 60), string.Join(" ", m_Code), 30, new Color(0.15f, 0.15f, 0.5f));
            GUI.matrix = m;
            var disp = new Rect(Area.x + 300 + m_Shake * Mathf.Sin(Time.time * 70f) * 8f, Area.y - 2, 190, 28);
            MgDraw.Box(disp, new Color(0.1f, 0.25f, 0.15f));
            MgDraw.Text(disp, new string('*', m_Pos) + new string('_', m_Code.Length - m_Pos), 20, MgDraw.Green);
            for (int n = 0; n <= 9; n++)
            {
                var r = Key(n);
                MgDraw.Box(r, new Color(0.8f, 0.8f, 0.82f));
                MgDraw.Text(r, n.ToString(), 22, Color.black);
            }
            if (StatusVisible) MgDraw.Text(new Rect(Area.x, Area.yMax - 34, Area.width, 30), Status, 18, Done ? MgDraw.Green : MgDraw.Red);
        }
    }

    // ===================================================================== 7) Sicherungen (Lights-Out)

    /// <summary>Alle Sicherungen auf AUS bringen. Jeder Schalter kippt sich selbst und seine Nachbarn.</summary>
    public class FusesGame : Minigame
    {
        const int Cols = 3, Rows = 2;
        bool[] m_On = new bool[Cols * Rows];

        protected override void Setup()
        {
            Title = "Sicherungskasten";
            Hint = "Alle Lämpchen AUS machen. Achtung: Jeder Schalter kippt auch seine Nachbarn mit.";
            for (int k = 0; k < m_On.Length; k++) m_On[k] = false;
            int presses = 2 + Mathf.RoundToInt(Difficulty * 3f);
            for (int p = 0; p < presses; p++) Toggle(Rng.Next(m_On.Length));
            bool any = false;
            foreach (var b in m_On) any |= b;
            if (!any) Toggle(0);
        }

        void Toggle(int k)
        {
            int r = k / Cols, c = k % Cols;
            void T(int rr, int cc) { if (rr >= 0 && rr < Rows && cc >= 0 && cc < Cols) m_On[rr * Cols + cc] ^= true; }
            T(r, c); T(r - 1, c); T(r + 1, c); T(r, c - 1); T(r, c + 1);
        }

        Rect Sw(int k) => new Rect(Area.x + 110 + (k % Cols) * 120, Area.y + 40 + (k / Cols) * 120, 90, 100);

        public override void Tick(float dt, in MgInput i)
        {
            if (!i.MouseDown) return;
            for (int k = 0; k < m_On.Length; k++)
                if (Sw(k).Contains(i.Mouse)) { Toggle(k); Noise?.Invoke(0.05f); }
            bool any = false;
            foreach (var b in m_On) any |= b;
            if (!any) Win();
        }

        public override void Draw()
        {
            MgDraw.Box(new Rect(Area.x + 80, Area.y + 15, 400, 270), new Color(0.55f, 0.57f, 0.6f));
            for (int k = 0; k < m_On.Length; k++)
            {
                var r = Sw(k);
                MgDraw.Box(r, new Color(0.25f, 0.26f, 0.28f));
                MgDraw.Circle(new Vector2(r.center.x, r.y + 20), 12, m_On[k] ? MgDraw.Green : new Color(0.1f, 0.15f, 0.1f));
                MgDraw.Box(new Rect(r.center.x - 14, r.y + (m_On[k] ? 40 : 62), 28, 30), Color.white);
                MgDraw.Text(new Rect(r.x, r.yMax - 22, r.width, 20), $"F{k + 1}", 12, Color.white);
            }
            if (StatusVisible && Done) MgDraw.Text(new Rect(Area.x, Area.yMax - 34, Area.width, 30), "Strom aus!", 20, MgDraw.Green);
        }
    }

    // ===================================================================== 8) Schrauben lösen

    /// <summary>Lüftungsgitter: Jede Schraube durch Kreisen mit gedrückter Maus herausdrehen.</summary>
    public class ScrewsGame : Minigame
    {
        readonly float[] m_Turn = new float[4];
        float m_LastAngle;
        bool m_Tracking;
        float m_Need;

        protected override void Setup()
        {
            Title = "Lüftungsgitter abschrauben";
            Hint = "Maustaste halten und um die markierte Schraube kreisen, bis sie herausfällt.";
            m_Need = 360f * (1.5f + Difficulty * 1.5f);
        }

        int Active { get { for (int k = 0; k < 4; k++) if (m_Turn[k] < m_Need) return k; return -1; } }
        Vector2 P(int k) => new Vector2(Area.center.x + (k % 2 == 0 ? -150 : 150), Area.center.y - 15 + (k < 2 ? -95 : 95));

        public override void Tick(float dt, in MgInput i)
        {
            int k = Active;
            if (k < 0) return;
            var d = i.Mouse - P(k);
            if (!i.MouseHeld || d.magnitude > 110f) { m_Tracking = false; return; }
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            if (m_Tracking) m_Turn[k] += Mathf.Abs(Mathf.DeltaAngle(m_LastAngle, ang));
            m_LastAngle = ang;
            m_Tracking = true;
            if (m_Turn[k] >= m_Need)
            {
                m_Tracking = false;
                Flash("Klirr – Schraube raus!");
                if (Active < 0) Win();
            }
        }

        public override void Draw()
        {
            var plate = new Rect(Area.center.x - 210, Area.center.y - 145, 420, 260);
            MgDraw.Box(plate, new Color(0.62f, 0.64f, 0.68f));
            for (int s = 0; s < 9; s++)
                MgDraw.Box(new Rect(plate.x + 40, plate.y + 30 + s * 24, plate.width - 80, 10), new Color(0.2f, 0.21f, 0.24f));
            int act = Active;
            for (int k = 0; k < 4; k++)
            {
                if (m_Turn[k] >= m_Need) { MgDraw.Circle(P(k), 9, Color.black); continue; }
                if (k == act) MgDraw.Ring(P(k), 60, new Color(1f, 0.82f, 0.35f, 0.7f));
                MgDraw.Circle(P(k), 20, new Color(0.85f, 0.85f, 0.88f));
                float rot = m_Turn[k];
                var dir = new Vector2(Mathf.Cos(rot * Mathf.Deg2Rad), Mathf.Sin(rot * Mathf.Deg2Rad));
                MgDraw.Line(P(k) - dir * 14f, P(k) + dir * 14f, 4f, Color.black);
                if (k == act) MgDraw.Text(new Rect(P(k).x - 40, P(k).y + 24, 80, 20), $"{Mathf.RoundToInt(m_Turn[k] / m_Need * 100)}%", 13, Color.black);
            }
            if (StatusVisible) MgDraw.Text(new Rect(Area.x, Area.yMax - 34, Area.width, 30), Status, 18, MgDraw.Green);
        }
    }

    // ===================================================================== 9) Lotto 6 aus 49

    /// <summary>
    /// Echtes Lotto: 6 aus 49 ankreuzen, Server zieht (Wahrscheinlichkeit für 6 Richtige 1 : 13.983.816).
    /// 3 Richtige $10 · 4 Richtige $100 · 5 Richtige $5.000 · 6 Richtige = Jackpot.
    /// </summary>
    public class LottoGame : Minigame
    {
        readonly HashSet<int> m_Picks = new HashSet<int>();
        int m_Stage; // 0 tippen, 1 warten, 2 Ziehung, 3 Ergebnis
        ulong m_Drawn;
        int m_Matches, m_Win;
        float m_RevealT;
        readonly List<int> m_Balls = new List<int>();

        protected override void Setup()
        {
            Title = "LOTTO 6 aus 49";
            Hint = "6 Zahlen ankreuzen und Tippschein abgeben ($2). Esc = Schluss.";
        }

        Rect Cell(int n) { int idx = n - 1; return new Rect(Area.x + 20 + (idx % 7) * 44, Area.y + 10 + (idx / 7) * 38, 40, 34); }
        Rect SubmitRect => new Rect(Area.x + 345, Area.y + 210, 190, 44);
        Rect QuickRect => new Rect(Area.x + 345, Area.y + 160, 190, 40);

        public void Deliver(ulong drawn, int matches, int win, bool ok)
        {
            if (!ok) { m_Stage = 0; Flash("Nicht genug Geld! Erst zum Geldautomaten."); return; }
            m_Drawn = drawn; m_Matches = matches; m_Win = win;
            m_Balls.Clear();
            for (int n = 1; n <= 49; n++) if ((drawn & (1UL << n)) != 0) m_Balls.Add(n);
            for (int k = m_Balls.Count - 1; k > 0; k--) { int j = Rng.Next(k + 1); (m_Balls[k], m_Balls[j]) = (m_Balls[j], m_Balls[k]); }
            m_Stage = 2;
            m_RevealT = 0f;
        }

        int Revealed => Mathf.Clamp(Mathf.FloorToInt(m_RevealT / 0.7f), 0, 6);

        public override void Tick(float dt, in MgInput i)
        {
            switch (m_Stage)
            {
                case 0:
                    if (!i.MouseDown) return;
                    for (int n = 1; n <= 49; n++)
                        if (Cell(n).Contains(i.Mouse))
                        {
                            if (m_Picks.Contains(n)) m_Picks.Remove(n);
                            else if (m_Picks.Count < 6) m_Picks.Add(n);
                        }
                    if (QuickRect.Contains(i.Mouse))
                    {
                        m_Picks.Clear();
                        while (m_Picks.Count < 6) m_Picks.Add(1 + Rng.Next(49));
                    }
                    if (SubmitRect.Contains(i.Mouse) && m_Picks.Count == 6)
                    {
                        ulong mask = 0;
                        foreach (var n in m_Picks) mask |= 1UL << n;
                        SubmitPayload = mask;
                        m_Stage = 1;
                    }
                    break;
                case 2:
                    m_RevealT += dt;
                    if (m_RevealT > 6 * 0.7f + 0.4f) m_Stage = 3;
                    break;
                case 3:
                    if (i.MouseDown && SubmitRect.Contains(i.Mouse)) m_Stage = 0;
                    break;
            }
        }

        public override void Draw()
        {
            for (int n = 1; n <= 49; n++)
            {
                var r = Cell(n);
                bool pick = m_Picks.Contains(n);
                bool drawn = m_Stage >= 2 && m_Balls.IndexOf(n) is int bi && bi >= 0 && bi < Revealed;
                MgDraw.Box(r, drawn ? (pick ? MgDraw.Green : MgDraw.Gold) : pick ? new Color(1f, 0.4f, 0.35f) : new Color(0.93f, 0.93f, 0.9f));
                MgDraw.Text(r, n.ToString(), 15, Color.black);
            }
            var side = new Rect(Area.x + 345, Area.y + 10, 190, 140);
            MgDraw.Text(new Rect(side.x, side.y, side.width, 26), $"Getippt: {m_Picks.Count}/6", 16, Color.white, TextAnchor.MiddleLeft);
            MgDraw.Text(new Rect(side.x, side.y + 28, side.width, 90),
                "3 Richtige  $10\n4 Richtige  $100\n5 Richtige  $5.000\n6 Richtige  JACKPOT", 13, new Color(0.8f, 0.85f, 0.9f), TextAnchor.UpperLeft, false);
            var dummy = new MgInput { Mouse = Event.current != null ? Event.current.mousePosition : Vector2.zero };
            switch (m_Stage)
            {
                case 0:
                    MgDraw.Button(QuickRect, "Quicktipp", dummy, new Color(0.6f, 0.75f, 1f));
                    MgDraw.Button(SubmitRect, "Tippschein abgeben ($2)", dummy, MgDraw.Gold, m_Picks.Count == 6);
                    break;
                case 1:
                    MgDraw.Text(SubmitRect, "Ziehung läuft …", 16, Color.white);
                    break;
                case 2:
                case 3:
                    for (int k = 0; k < Revealed; k++)
                    {
                        var c = new Vector2(Area.x + 368 + (k % 3) * 52, Area.y + 140 + (k / 3) * 48);
                        MgDraw.Circle(c, 20, m_Picks.Contains(m_Balls[k]) ? MgDraw.Green : MgDraw.Gold);
                        MgDraw.Text(new Rect(c.x - 20, c.y - 12, 40, 24), m_Balls[k].ToString(), 15, Color.black);
                    }
                    if (m_Stage == 3)
                    {
                        string res = m_Win >= 1000000 ? $"JACKPOT!!! ${m_Win:N0}" : m_Win > 0 ? $"{m_Matches} Richtige! +${m_Win:N0}" : $"{m_Matches} Richtige – leider nichts.";
                        MgDraw.Text(new Rect(Area.x + 330, Area.yMax - 60, 220, 50), res, m_Win > 0 ? 20 : 15, m_Win > 0 ? MgDraw.Green : Color.white);
                        MgDraw.Button(SubmitRect, "Neuer Tipp", dummy, MgDraw.Gold);
                    }
                    break;
            }
            if (StatusVisible && m_Stage == 0) MgDraw.Text(new Rect(Area.x + 330, Area.yMax - 50, 220, 40), Status, 14, MgDraw.Red);
        }
    }

    // ===================================================================== 10) Rubbellos

    /// <summary>Rubbellos: Felder mit gedrückter Maus freirubbeln. 3 gleiche Symbole = Gewinn (vom Server entschieden).</summary>
    public class ScratchGame : Minigame
    {
        static readonly string[] s_Sym = { "7", "★", "♣", "♦", "$" };
        static readonly Color[] s_Col = { new Color(0.9f, 0.2f, 0.2f), new Color(1f, 0.75f, 0.1f), new Color(0.2f, 0.7f, 0.3f), new Color(0.2f, 0.7f, 0.95f), new Color(0.3f, 0.8f, 0.4f) };
        readonly int[] m_Cells;
        readonly int m_Win;
        readonly float[] m_Scratch = new float[9];

        public ScratchGame(int[] cells, int win)
        {
            m_Cells = cells; m_Win = win;
            Title = "Rubbellos – Glückskiez";
            Hint = "Maustaste halten und über die Felder rubbeln. 3 gleiche Symbole gewinnen!";
        }

        Rect Cell(int k) => new Rect(Area.x + 110 + (k % 3) * 115, Area.y + 15 + (k / 3) * 90, 105, 80);
        bool AllRevealed { get { foreach (var s in m_Scratch) if (s < 1f) return false; return true; } }

        public override void Tick(float dt, in MgInput i)
        {
            if (AllRevealed)
            {
                if (i.MouseDown || i.Action) { Done = true; Success = true; }
                return;
            }
            if (!i.MouseHeld) return;
            for (int k = 0; k < 9; k++)
                if (Cell(k).Contains(i.Mouse)) m_Scratch[k] = Mathf.Min(1f, m_Scratch[k] + dt * 2.5f);
        }

        public override void Draw()
        {
            MgDraw.Box(new Rect(Area.x + 90, Area.y, 390, 300), new Color(0.95f, 0.85f, 0.4f));
            for (int k = 0; k < 9; k++)
            {
                var r = Cell(k);
                MgDraw.Box(r, Color.white);
                MgDraw.Text(r, s_Sym[m_Cells[k]], 40, s_Col[m_Cells[k]]);
                if (m_Scratch[k] < 1f)
                    MgDraw.Box(new Rect(r.x, r.y, r.width, r.height * (1f - m_Scratch[k])), new Color(0.72f, 0.73f, 0.76f));
            }
            if (AllRevealed)
                MgDraw.Text(new Rect(Area.x, Area.yMax - 40, Area.width, 36),
                    m_Win > 0 ? $"GEWONNEN: ${m_Win}!  (Klick zum Schließen)" : "Leider kein Gewinn. (Klick zum Schließen)", 18,
                    m_Win > 0 ? MgDraw.Green : Color.white);
        }
    }
}
