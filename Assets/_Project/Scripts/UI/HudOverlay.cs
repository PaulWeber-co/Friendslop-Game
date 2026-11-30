using Friendslop.Player;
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
                "<color=#ffffff88>WASD · Maus · Leertaste · Shift sprinten · Strg/C ducken · Esc Maus frei</color>", m_Style);
        }
    }
}
