using System;
using System.Collections.Generic;
using Friendslop.Networking;
using Friendslop.Voice;
using UnityEngine;

namespace Friendslop.Chat
{
    public enum ChatSource { Vivox, Netcode, System }

    /// <summary>
    /// Einfacher Textchat (OnGUI-Platzhalter).
    /// Enter = Tippen beginnen / senden, Esc = abbrechen.
    /// Primär über den Vivox-Textkanal des Matches, sonst Fallback über Netcode-RPCs (<see cref="PlayerChat"/>).
    /// </summary>
    public class ChatManager : MonoBehaviour
    {
        public static ChatManager Instance { get; private set; }
        /// <summary>True, solange das Eingabefeld offen ist – Spieler-Input ist dann gesperrt.</summary>
        public static bool IsTyping { get; private set; }

        [SerializeField] int maxMessages = 8;
        [SerializeField] float fadeAfterSeconds = 12f;

        struct Line { public string Text; public float Time; }

        readonly List<Line> m_Lines = new List<Line>();
        string m_Input = "";
        bool m_FocusNextGui;
        VoiceManager m_SubscribedVoice;

        void Awake()
        {
            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            IsTyping = false;
            if (m_SubscribedVoice != null) m_SubscribedVoice.TextMessageReceived -= OnVivoxMessage;
        }

        void Update()
        {
            // VoiceManager kann später als wir initialisiert werden → hier lazy abonnieren.
            if (m_SubscribedVoice == null && VoiceManager.Instance != null)
            {
                m_SubscribedVoice = VoiceManager.Instance;
                m_SubscribedVoice.TextMessageReceived += OnVivoxMessage;
            }
            if (NetworkBootstrap.CurrentMatchId == null && IsTyping) IsTyping = false;
        }

        void OnVivoxMessage(string sender, string text) => AddMessage(sender, text, ChatSource.Vivox);

        public void AddMessage(string sender, string text, ChatSource source)
        {
            string line = source == ChatSource.System ? $"<i>{Escape(text)}</i>" : $"<b>{Escape(sender)}</b>: {Escape(text)}";
            m_Lines.Add(new Line { Text = line, Time = Time.unscaledTime });
            while (m_Lines.Count > maxMessages) m_Lines.RemoveAt(0);
        }

        async void Send(string text)
        {
            text = text.Trim();
            if (text.Length == 0) return;
            if (text.Length > PlayerChat.MaxLength) text = text.Substring(0, PlayerChat.MaxLength);

            var voice = VoiceManager.Instance;
            if (voice != null && voice.TextChannelReady)
            {
                try { await voice.SendTextAsync(text); return; }
                catch (Exception e) { Debug.LogWarning("[Chat] Vivox-Senden fehlgeschlagen, nutze Netcode: " + e.Message); }
            }

            if (PlayerChat.Local != null) PlayerChat.Local.Send(NetworkBootstrap.PlayerName, text);
            else AddMessage(null, "Nicht verbunden – Nachricht nicht gesendet.", ChatSource.System);
        }

        void OnGUI()
        {
            if (NetworkBootstrap.CurrentMatchId == null) return;

            var e = Event.current;
            if (e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
            {
                if (!IsTyping) { IsTyping = true; m_FocusNextGui = true; m_Input = ""; }
                else { var t = m_Input; m_Input = ""; IsTyping = false; GUI.FocusControl(null); Send(t); }
                e.Use();
            }
            else if (IsTyping && e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                IsTyping = false; m_Input = ""; GUI.FocusControl(null); e.Use();
            }

            float w = 420f, lineH = 20f;
            float y = Screen.height - 40f - m_Lines.Count * lineH;
            var style = new GUIStyle(GUI.skin.label) { richText = true };
            for (int i = 0; i < m_Lines.Count; i++)
            {
                float age = Time.unscaledTime - m_Lines[i].Time;
                if (!IsTyping && age > fadeAfterSeconds) continue;
                GUI.Label(new Rect(12, y + i * lineH, w, lineH), m_Lines[i].Text, style);
            }

            if (IsTyping)
            {
                GUI.SetNextControlName("ChatInput");
                m_Input = GUI.TextField(new Rect(12, Screen.height - 34, w, 24), m_Input, PlayerChat.MaxLength);
                if (m_FocusNextGui) { GUI.FocusControl("ChatInput"); m_FocusNextGui = false; }
            }
            else
            {
                GUI.Label(new Rect(12, Screen.height - 30, w, 22), "<color=#ffffff88>Enter = Chat</color>", style);
            }
        }

        static string Escape(string s) => (s ?? "").Replace("<", "‹").Replace(">", "›");
    }
}
