using Friendslop.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Zeigt ein Minispiel als Overlay über dem Spiel (nur beim lokalen Spieler). Sperrt Bewegung/Kamera, gibt die
    /// Maus frei, sammelt Eingaben und meldet Erfolg (→ Interaktion am Server) bzw. Lärm (→ NoiseEmitter).
    /// Abbruch mit Esc oder wenn man sich zu weit entfernt.
    /// </summary>
    public class MinigameRunner : MonoBehaviour
    {
        public static MinigameRunner Local { get; private set; }
        public static bool IsOpen => Local != null && Local.m_Game != null;
        /// <summary>Frame, in dem zuletzt geschlossen wurde (damit Esc nicht gleich die Maus freigibt).</summary>
        public static int LastCloseFrame { get; private set; } = -10;

        Minigame m_Game;
        Interactable m_Target;
        Transform m_Player;
        NoiseEmitter m_Noise;
        int m_OpenFrame;
        float m_CloseAt = -1f;
        Vector2 m_PanelSize => new Vector2(Mathf.Min(600, Screen.width - 8), Mathf.Min(400, Screen.height - 30));

        public void Init(Transform player, NoiseEmitter noise)
        {
            Local = this;
            m_Player = player;
            m_Noise = noise;
        }

        void OnDestroy()
        {
            if (Local == this) { Close(); Local = null; }
        }

        public void Open(Interactable target, Minigame game)
        {
            if (game == null) return;
            m_Game = game;
            m_Target = target;
            m_OpenFrame = Time.frameCount;
            m_CloseAt = -1f;
            game.Noise = loud => { if (m_Noise != null) m_Noise.Emit(NoiseType.Impact, loud); };
            PlayerController.UiBlocked = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Close()
        {
            if (m_Game == null) return;
            m_Game = null;
            m_Target = null;
            LastCloseFrame = Time.frameCount;
            PlayerController.UiBlocked = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        /// <summary>Ergebnis einer Lotto-Ziehung vom Server.</summary>
        public void DeliverLotto(ulong drawn, int matches, int win, bool ok) => (m_Game as LottoGame)?.Deliver(drawn, matches, win, ok);

        /// <summary>Rubbellos vom Server erhalten → Rubbel-Overlay öffnen.</summary>
        public void OpenScratch(int[] cells, int win) => Open(null, new ScratchGame(cells, win));

        void Update()
        {
            if (m_Game == null) return;
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) { Close(); return; }
            if (m_Target != null && (!m_Target.IsSpawned ||
                Vector3.Distance(m_Player.position + Vector3.up, m_Target.transform.position) > 5f)) { Close(); return; }
            if (m_CloseAt > 0f) { if (Time.time >= m_CloseAt) Close(); return; }
            if (Time.frameCount == m_OpenFrame) return; // E-Druck vom Öffnen nicht mitzählen

            var size = m_PanelSize;
            var panel = new Rect((Screen.width - size.x) / 2f, (Screen.height - size.y) / 2f, size.x, size.y);
            m_Game.Area = new Rect(panel.x + 20, panel.y + 70, panel.width - 40, panel.height - 90);
            m_Game.Tick(Time.deltaTime, ReadInput());

            if (m_Game.SubmitPayload != null && m_Target != null)
            {
                m_Target.SubmitMinigame(m_Game.SubmitPayload);
                m_Game.SubmitPayload = null;
            }
            if (m_Game.Done)
            {
                if (m_Game.Success && m_Target != null)
                {
                    if (m_Target.NoiseLoudness > 0f && m_Noise != null) m_Noise.Emit(NoiseType.Impact, m_Target.NoiseLoudness);
                    m_Target.OnMinigameSuccess();
                }
                m_CloseAt = Time.time + (m_Game.Success ? 0.6f : 0.1f);
            }
        }

        static MgInput ReadInput()
        {
            var i = new MgInput { Digit = -1, Letter = '\0' };
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (mouse != null)
            {
                var p = mouse.position.ReadValue();
                i.Mouse = new Vector2(p.x, Screen.height - p.y);
                i.MouseDown = mouse.leftButton.wasPressedThisFrame;
                i.MouseHeld = mouse.leftButton.isPressed;
                i.MouseUp = mouse.leftButton.wasReleasedThisFrame;
                i.Wheel = Mathf.Clamp(mouse.scroll.ReadValue().y, -1f, 1f);
            }
            if (kb != null)
            {
                i.Action = kb.spaceKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame;
                i.ActionHeld = kb.spaceKey.isPressed || kb.eKey.isPressed;
                i.Axis = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
                if (kb.wKey.wasPressedThisFrame) i.Letter = 'W';
                else if (kb.aKey.wasPressedThisFrame) i.Letter = 'A';
                else if (kb.sKey.wasPressedThisFrame) i.Letter = 'S';
                else if (kb.dKey.wasPressedThisFrame) i.Letter = 'D';
                Key[] digits = { Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
                Key[] numpad = { Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9 };
                for (int d = 0; d < 10; d++)
                    if (kb[digits[d]].wasPressedThisFrame || kb[numpad[d]].wasPressedThisFrame) i.Digit = d;
            }
            return i;
        }

        void OnGUI()
        {
            if (m_Game == null) return;
            GUI.depth = -10;
            MgDraw.Box(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.45f));
            var size = m_PanelSize;
            var panel = new Rect((Screen.width - size.x) / 2f, (Screen.height - size.y) / 2f, size.x, size.y);
            MgDraw.Box(new Rect(panel.x - 4, panel.y - 4, panel.width + 8, panel.height + 8), MgDraw.Gold);
            MgDraw.Box(panel, MgDraw.Panel);
            MgDraw.Text(new Rect(panel.x, panel.y + 8, panel.width, 32), m_Game.Title, 22, MgDraw.Gold);
            MgDraw.Text(new Rect(panel.x + 20, panel.y + 38, panel.width - 40, 30), m_Game.Hint, 12, new Color(0.85f, 0.87f, 0.9f), TextAnchor.MiddleCenter, false);
            m_Game.Area = new Rect(panel.x + 20, panel.y + 70, panel.width - 40, panel.height - 90);
            m_Game.Draw();
            MgDraw.Text(new Rect(panel.x, panel.yMax + 6, panel.width, 22), "Esc = abbrechen", 12, new Color(1, 1, 1, 0.6f));
        }
    }
}
