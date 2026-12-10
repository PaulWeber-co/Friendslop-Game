using System;
using System.Threading.Tasks;
using Friendslop.Gameplay;
using Friendslop.Networking;
using Friendslop.Player;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.InputSystem;
// Eigene Klasse darf nicht mit Unity.Services.Vivox.VivoxService kollidieren
using VivoxService = Friendslop.Networking.VivoxService;

namespace Friendslop.Voice
{
    /// <summary>
    /// Proximity-Voice + Text-Kanal über Vivox.
    ///
    /// Ablauf: Match startet (NetworkBootstrap.MatchStarted) → UGS init + anonymer Login →
    /// Vivox-Login → Beitritt in
    ///   • "{match}_pos": Positional-Kanal (3D-Audio, nur Sprache) – je weiter weg, desto leiser.
    ///   • "{match}_txt": Gruppen-Kanal (nur Text) für den Chat.
    /// Danach wird jede(n) Frame(s) die Position des lokalen Spielers an Vivox gemeldet.
    ///
    /// Tasten: V = Push-to-Talk (wenn aktiviert), M = Mikro stumm, P = Push-to-Talk an/aus.
    /// Voraussetzung: Projekt im Unity Cloud Dashboard verknüpft und Vivox aktiviert (siehe README).
    /// </summary>
    public class VoiceManager : MonoBehaviour
    {
        public static VoiceManager Instance { get; private set; }

        [Header("Proximity (Channel3DProperties)")]
        [Tooltip("Ab dieser Distanz (m) hört man niemanden mehr.")]
        [SerializeField] int audibleDistance = 32;
        [Tooltip("Bis zu dieser Distanz (m) volle Lautstärke.")]
        [SerializeField] int conversationalDistance = 2;
        [Tooltip("Wie stark die Lautstärke mit der Distanz abfällt (1 = realistisch).")]
        [SerializeField] float audioFadeIntensity = 1.0f;
        [SerializeField] AudioFadeModel audioFadeModel = AudioFadeModel.InverseByDistance;

        [Header("Positions-Updates")]
        [Tooltip("Sekunden zwischen Positions-Updates (0 = jeden Frame). Vivox empfiehlt nicht schneller als nötig.")]
        [SerializeField] float positionUpdateInterval = 0f;

        [Header("Mikro")]
        [SerializeField] bool pushToTalk = false;

        public enum VoiceState { Offline, Connecting, Connected, Error }

        public VoiceState State { get; private set; } = VoiceState.Offline;
        public string LastError { get; private set; }
        public bool PushToTalk => pushToTalk;
        public bool IsMuted { get; private set; }
        public bool IsTransmitting => State == VoiceState.Connected && !IsMuted && (!pushToTalk || m_PttHeld);
        public string PositionalChannel { get; private set; }
        public string TextChannel { get; private set; }
        public bool TextChannelReady { get; private set; }

        /// <summary>Wird für jede Vivox-Textnachricht im Match-Textkanal gefeuert (Absender, Text).</summary>
        public event Action<string, string> TextMessageReceived;

        bool m_VivoxInitialized;
        bool m_PttHeld;
        bool m_PositionalJoined;
        float m_NextPositionUpdate;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void OnEnable()
        {
            NetworkBootstrap.MatchStarted += OnMatchStarted;
            NetworkBootstrap.MatchEnded += OnMatchEnded;
        }

        void OnDisable()
        {
            NetworkBootstrap.MatchStarted -= OnMatchStarted;
            NetworkBootstrap.MatchEnded -= OnMatchEnded;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (m_VivoxInitialized)
            {
                VivoxService.Instance.ChannelMessageReceived -= OnChannelMessage;
                VivoxService.Instance.ChannelJoined -= OnChannelJoined;
                VivoxService.Instance.ChannelLeft -= OnChannelLeft;
            }
        }

        // ---------------------------------------------------------------- Match-Lebenszyklus

        async void OnMatchStarted(string matchId)
        {
            try { await JoinMatchAsync(matchId); }
            catch (Exception e)
            {
                Debug.LogException(e);
                LastError = e.Message;
                State = VoiceState.Error;
            }
        }

        async void OnMatchEnded()
        {
            try { await LeaveMatchAsync(); }
            catch (Exception e) { Debug.LogWarning("[Voice] Verlassen: " + e.Message); }
        }

        public async Task JoinMatchAsync(string matchId)
        {
            State = VoiceState.Connecting;
            LastError = null;

            await UgsBootstrap.EnsureSignedInAsync();

            if (!m_VivoxInitialized)
            {
                await VivoxService.Instance.InitializeAsync();
                // Events VOR Login/Join abonnieren: Join*ChannelAsync ist schon fertig, wenn die Anfrage
                // raus ist – wirklich drin sind wir erst bei ChannelJoined.
                VivoxService.Instance.ChannelMessageReceived += OnChannelMessage;
                VivoxService.Instance.ChannelJoined += OnChannelJoined;
                VivoxService.Instance.ChannelLeft += OnChannelLeft;
                m_VivoxInitialized = true;
            }

            if (!VivoxService.Instance.IsLoggedIn)
            {
                await VivoxService.Instance.LoginAsync(new LoginOptions
                {
                    DisplayName = NetworkBootstrap.PlayerName,
                    ParticipantUpdateFrequency = ParticipantPropertyUpdateFrequency.TenPerSecond
                });
            }

            PositionalChannel = matchId + "_pos";
            TextChannel = matchId + "_txt";

            var props = new Channel3DProperties(audibleDistance, conversationalDistance, audioFadeIntensity, audioFadeModel);
            await VivoxService.Instance.JoinPositionalChannelAsync(PositionalChannel, ChatCapability.AudioOnly, props);
            await VivoxService.Instance.JoinGroupChannelAsync(TextChannel, ChatCapability.TextOnly);
            // Connected/TextChannelReady werden in OnChannelJoined gesetzt.
        }

        void OnChannelJoined(string channel)
        {
            if (channel == PositionalChannel)
            {
                m_PositionalJoined = true;
                ApplyMicState();
                State = VoiceState.Connected;
                Debug.Log($"[Voice] Positional-Kanal beigetreten: {channel}");
            }
            else if (channel == TextChannel)
            {
                TextChannelReady = true;
                Debug.Log($"[Voice] Text-Kanal beigetreten: {channel}");
            }
        }

        void OnChannelLeft(string channel)
        {
            if (channel == PositionalChannel) m_PositionalJoined = false;
            else if (channel == TextChannel) TextChannelReady = false;
        }

        public async Task LeaveMatchAsync()
        {
            m_PositionalJoined = false;
            TextChannelReady = false;
            State = VoiceState.Offline;
            if (!m_VivoxInitialized || !VivoxService.Instance.IsLoggedIn) return;
            await VivoxService.Instance.LeaveAllChannelsAsync();
            await VivoxService.Instance.LogoutAsync();
        }

        // ---------------------------------------------------------------- Text

        public async Task SendTextAsync(string message)
        {
            if (!TextChannelReady) throw new InvalidOperationException("Vivox-Textkanal nicht verbunden.");
            await VivoxService.Instance.SendChannelTextMessageAsync(TextChannel, message);
        }

        void OnChannelMessage(VivoxMessage msg)
        {
            if (msg.ChannelName != TextChannel) return;
            TextMessageReceived?.Invoke(msg.SenderDisplayName, msg.MessageText);
        }

        // ---------------------------------------------------------------- Mikro / Position

        public void SetMuted(bool muted) { IsMuted = muted; ApplyMicState(); }
        public void SetPushToTalk(bool enabled) { pushToTalk = enabled; ApplyMicState(); }

        void ApplyMicState()
        {
            if (!m_VivoxInitialized || !VivoxService.Instance.IsLoggedIn) return;
            bool transmit = !IsMuted && (!pushToTalk || m_PttHeld);
            if (transmit && VivoxService.Instance.IsInputDeviceMuted) VivoxService.Instance.UnmuteInputDevice();
            else if (!transmit && !VivoxService.Instance.IsInputDeviceMuted) VivoxService.Instance.MuteInputDevice();
        }

        void Update()
        {
            HandleKeys();

            if (!m_PositionalJoined) return;
            var local = PlayerController.Local;
            if (local == null) return;

            if (Time.unscaledTime < m_NextPositionUpdate) return;
            m_NextPositionUpdate = Time.unscaledTime + positionUpdateInterval;

            // Kamera als Sprecher- und Hörerposition (Kopf + Blickrichtung für Stereo-Panning).
            var head = local.CameraRoot != null ? local.CameraRoot.gameObject : local.gameObject;
            VivoxService.Instance.Set3DPosition(head, PositionalChannel);

            ReportVoiceNoise(local);
        }

        /// <summary>
        /// Sprach-Aktivität → NoiseSystem: Wachen hören, wenn der lokale Spieler redet.
        /// AudioEnergy steigt nur beim Transmittern (Mikro stumm = Pegel 0 = kein Noise).
        /// Der NoiseEmitter rate-limitiert selbst; hier wird nur der Pegel (0..1) durchgereicht.
        /// </summary>
        void ReportVoiceNoise(PlayerController local)
        {
            if (local.Noise == null) return;

            var self = VivoxService.Instance.GetLocalParticipant(PositionalChannel);
            float energy = self != null ? Mathf.Clamp01((float)self.AudioEnergy) : 0f;
            local.Noise.ReportVoiceActivity(energy);
        }

        void HandleKeys()
        {
            var kb = Keyboard.current;
            if (kb == null || Chat.ChatManager.IsTyping) { SetPtt(false); return; }

            SetPtt(kb.vKey.isPressed);
            if (kb.mKey.wasPressedThisFrame) SetMuted(!IsMuted);
            if (kb.pKey.wasPressedThisFrame) SetPushToTalk(!pushToTalk);
        }

        void SetPtt(bool held)
        {
            if (held == m_PttHeld) return;
            m_PttHeld = held;
            if (pushToTalk) ApplyMicState();
        }
    }
}
