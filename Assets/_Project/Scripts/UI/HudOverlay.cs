using Friendslop.Gameplay;
using Friendslop.Player;
using Friendslop.Teams;
using Friendslop.Voice;
using UnityEngine;

namespace Friendslop.UI
{
    /// <summary>
    /// Minimales HUD (Platzhalter): Fadenkreuz + Voice-Status. Später durch UI Toolkit / uGUI ersetzen.
    /// </summary>
    public class HudOverlay : MonoBehaviour
    {
        GUIStyle m_Style;

        void OnGUI()
        {
            if (PlayerController.Local == null) return;
            if (m_Style == null) m_Style = new GUIStyle(GUI.skin.label) { richText = true, fontSize = 13 };

            // Fadenkreuz
            float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
            GUI.Label(new Rect(cx - 5, cy - 11, 20, 20), "+", m_Style);

            // Voice-Status oben links
            var v = VoiceManager.Instance;
            string voice;
            if (v == null) voice = "Voice: –";
            else if (v.State == VoiceManager.VoiceState.Connected)
            {
                string mic = v.IsMuted ? "<color=#ff6666>stumm (M)</color>"
                    : v.PushToTalk ? (v.IsTransmitting ? "<color=#66ff66>sendet</color>" : "PTT: V halten")
                    : "<color=#66ff66>offen</color>";
                voice = $"Voice: verbunden · Mikro {mic} · P = PTT {(v.PushToTalk ? "an" : "aus")}";
            }
            else if (v.State == VoiceManager.VoiceState.Error) voice = $"<color=#ff6666>Voice-Fehler:</color> {v.LastError}";
            else voice = $"Voice: {v.State}";

            GUI.Label(new Rect(12, 10, 700, 22), voice, m_Style);
            GUI.Label(new Rect(12, 30, 700, 22),
                "<color=#ffffff88>WASD · Maus · Leertaste · Shift sprinten · Strg/C ducken · E benutzen · Esc Maus frei</color>", m_Style);

            DrawInteraction(cx, cy);
            DrawLoot();
            DrawRound();
        }

        GUIStyle m_RoundStyle, m_EndStyle;

        /// <summary>Runden-Timer + Beute-Fortschritt oben Mitte, Endergebnis als Overlay.</summary>
        void DrawRound()
        {
            var rm = RoundManager.Instance;
            if (rm == null) return;
            m_RoundStyle ??= new GUIStyle(GUI.skin.label) { richText = true, fontSize = 15, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            var phase = rm.Phase;
            if (phase == RoundPhase.Waiting)
            {
                GUI.Label(new Rect(Screen.width * 0.5f - 200, 8, 400, 22),
                    "<color=#ffffff88>Runde startet, sobald alle da sind …</color>", m_RoundStyle);
                return;
            }

            // Timer oben Mitte
            int t = Mathf.CeilToInt(rm.TimeLeft);
            string clock = $"{t / 60:00}:{t % 60:00}";
            string clockColor = t <= 60 ? "#ff6666" : "#ffffff";
            GUI.Label(new Rect(Screen.width * 0.5f - 100, 8, 200, 26), $"<color={clockColor}>{clock}</color>", m_RoundStyle);

            // Beute-Fortschritt (für beide Teams sichtbar – Wettmachen)
            float frac = rm.TargetCash > 0 ? Mathf.Clamp01((float)rm.ThiefCash / rm.TargetCash) : 0f;
            var bg = new Rect(Screen.width * 0.5f - 130, 36, 260, 8);
            GUI.color = new Color(0, 0, 0, 0.55f);
            GUI.DrawTexture(bg, Texture2D.whiteTexture);
            GUI.color = new Color(0.98f, 0.72f, 0.25f, 0.95f);
            GUI.DrawTexture(new Rect(bg.x, bg.y, bg.width * frac, bg.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width * 0.5f - 130, 46, 260, 18),
                $"Beute-Team: {rm.ThiefCash:N0} / {rm.TargetCash:N0} €", m_RoundStyle);

            if (phase == RoundPhase.Ended) DrawEndScreen(rm);
        }

        void DrawEndScreen(RoundManager rm)
        {
            m_EndStyle ??= new GUIStyle(GUI.skin.label) { richText = true, fontSize = 34, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            GUI.color = new Color(0, 0, 0, 0.55f);
            GUI.DrawTexture(new Rect(0, Screen.height * 0.5f - 90, Screen.width, 150), Texture2D.whiteTexture);
            GUI.color = Color.white;

            string hex = ColorUtility.ToHtmlStringRGB(rm.Winner.Color());
            GUI.Label(new Rect(0, Screen.height * 0.5f - 80, Screen.width, 50),
                $"<color=#{hex}>Team {rm.Winner.DisplayName()} gewinnt!</color>", m_EndStyle);
            GUI.Label(new Rect(0, Screen.height * 0.5f - 24, Screen.width, 30),
                rm.EndReason, m_RoundStyle);
        }

        GUIStyle m_PromptStyle, m_CashStyle, m_TeamStyle;
        Texture2D m_White;

        void DrawInteraction(float cx, float cy)
        {
            var it = PlayerInteractor.Local;
            if (it == null || it.Focus == null || MinigameRunner.IsOpen) return;
            m_PromptStyle ??= new GUIStyle(GUI.skin.label)
            {
                richText = true, fontSize = 17, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold
            };
            m_White ??= Texture2D.whiteTexture;

            var focus = it.Focus;
            var playerNetObj = PlayerController.Local != null ? PlayerController.Local.NetworkObject : null;
            bool allowed = focus.CanInteract(playerNetObj);
            MinigameType mg = focus.MinigameFor(playerNetObj);
            string prompt = allowed ? focus.PromptFor(playerNetObj) : focus.Prompt;
            bool game = mg != MinigameType.None;
            bool hold = !game && focus.HoldTime > 0f;
            string key = game ? "[E] ▶" : hold ? "[E halten]" : "[E]";
            string text;
            if (!allowed)
            {
                string why = string.IsNullOrEmpty(focus.PermissionDeniedPrompt) ? prompt : focus.PermissionDeniedPrompt;
                text = $"<color=#ffffff99>🔒 {why}</color>";
            }
            else
            {
                text = focus.IsAvailable ? $"<color=#ffd75e>{key}</color>  {prompt}" : $"<color=#ffffff99>{prompt}</color>";
            }

            var r = new Rect(cx - 300, cy + 26, 600, 28);
            // Schatten für Lesbarkeit auf hellen Wänden
            var shadow = new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height);
            var c = GUI.color;
            GUI.color = new Color(0, 0, 0, 0.8f);
            GUI.Label(shadow, System.Text.RegularExpressions.Regex.Replace(text, "<.*?>", ""), m_PromptStyle);
            GUI.color = c;
            GUI.Label(r, text, m_PromptStyle);

            if (hold && it.HoldProgress > 0f)
            {
                var bg = new Rect(cx - 90, cy + 58, 180, 7);
                GUI.color = new Color(0, 0, 0, 0.6f);
                GUI.DrawTexture(bg, m_White);
                GUI.color = new Color(1f, 0.84f, 0.37f, 1f);
                GUI.DrawTexture(new Rect(bg.x, bg.y, bg.width * it.HoldProgress, bg.height), m_White);
                GUI.color = c;
            }
        }

        void DrawLoot()
        {
            var local = PlayerController.Local;
            var inv = local != null ? local.GetComponent<PlayerInventory>() : null;
            if (inv == null) return;
            m_CashStyle ??= new GUIStyle(GUI.skin.label) { richText = true, fontSize = 20, fontStyle = FontStyle.Bold };

            // Team-Badge über der Beute-Anzeige
            var team = local.GetComponent<Friendslop.Teams.PlayerTeam>();
            if (team != null)
            {
                m_TeamStyle ??= new GUIStyle(GUI.skin.label) { richText = true, fontSize = 14, fontStyle = FontStyle.Bold };
                string hex = ColorUtility.ToHtmlStringRGB(team.CurrentTeam.Color());
                string hint = team.IsThief ? "Beute einsammeln & abliefern" : "Alarm stoppen & Türen halten";
                GUI.Label(new Rect(16, Screen.height - 66, 460, 22),
                    $"<color=#{hex}>Team {team.CurrentTeam.DisplayName()}</color> <size=11><color=#ffffff88>({hint})</color></size>",
                    m_TeamStyle);
            }

            float y = Screen.height - 44;
            GUI.Label(new Rect(16, y, 400, 30), $"<color=#9be27a>$ {inv.Cash:N0}</color>  <size=13><color=#ffffff88>Beute · {inv.ItemCount} Teile</color></size>", m_CashStyle);
            float age = Time.time - inv.LastDeltaTime;
            if (age < 2f && inv.LastDelta != 0)
            {
                var c = GUI.color;
                GUI.color = new Color(1, 1, 1, 1f - age / 2f);
                GUI.Label(new Rect(16, y - 26 - age * 12f, 300, 30), $"<color=#9be27a>+ ${inv.LastDelta:N0}</color>", m_CashStyle);
                GUI.color = c;
            }
        }
    }
}
