using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Unity.Services.Core;
using Unity.Services.Vivox;
using UnityEngine;

namespace Friendslop.Networking
{
    /// <summary>
    /// Singleton-Kapselung rund um das Vivox-SDK (<see cref="IVivoxService"/>).
    ///
    /// Warum diese Schicht? Der VoiceManager soll nicht direkt mit Unity-Services-Initialisierung,
    /// Event-Namen und SDK-Optionen hantieren müssen — er bekommt eine kleine, stabile Oberfläche:
    /// Initialize → Login → JoinPositional/Group → SendText/Set3DPosition → Leave/Logout.
    ///
    /// Netcode-Regel: Vivox läuft pro Peer (jeder Spieler hat seine eigene Vivox-Sitzung).
    /// Diese Klasse hält deshalb keinen Spielzustand — sie leitet nur durch und reicht Events weiter.
    /// </summary>
    public sealed class VivoxService
    {
        static readonly object s_Lock = new object();
        static VivoxService s_Instance;

        /// <summary>LazySingleton — aufrufbar ohne Scene-Kontext.</summary>
        public static VivoxService Instance
        {
            get
            {
                if (s_Instance == null)
                {
                    lock (s_Lock)
                    {
                        if (s_Instance == null) s_Instance = new VivoxService();
                    }
                }
                return s_Instance;
            }
        }

        IVivoxService m_Service;

        // ---------------------------------------------------------------- Events (durchgereicht)

        /// <summary>Textnachricht in einem Vivox-Kanal empfangen.</summary>
        public event Action<VivoxMessage> ChannelMessageReceived;

        /// <summary>Einem Kanal beigetreten (Channel-Name).</summary>
        public event Action<string> ChannelJoined;

        /// <summary>Einen Kanal verlassen (Channel-Name).</summary>
        public event Action<string> ChannelLeft;

        // ---------------------------------------------------------------- Zustand

        /// <summary>Wahr, sobald <see cref="InitializeAsync"/> erfolgreich lief.</summary>
        public bool IsInitialized => m_Service != null;

        /// <summary>WG Vivox-Login erfolgreich.</summary>
        public bool IsLoggedIn => m_Service != null && m_Service.IsLoggedIn;

        /// <summary>WG das Mikrofon des lokalen Nutzers stummgeschaltet ist.</summary>
        public bool IsInputDeviceMuted => m_Service != null && m_Service.IsInputDeviceMuted;

        /// <summary>Aktive Kanäle → Teilnehmerliste. Null, solange nicht initialisiert.</summary>
        public ReadOnlyDictionary<string, ReadOnlyCollection<VivoxParticipant>> ActiveChannels =>
            m_Service != null ? m_Service.ActiveChannels : null;

        // ---------------------------------------------------------------- Lebenszyklus

        /// <summary>
        /// Initialisiert Unity Services und holt die Vivox-Instanz. Verdrahtet die SDK-Events
        /// auf unsere eigenen Events. Mehrfachaufrufe sind gefahrlos (No-Op nach dem ersten).
        /// </summary>
        public async Task InitializeAsync()
        {
            if (m_Service != null) return;

            await UnityServices.InitializeAsync();
            m_Service = UnityServices.Instance.GetVivoxService();
            await m_Service.InitializeAsync();

            // SDK-Events → eigene Events (durchgereicht 1:1).
            m_Service.ChannelMessageReceived += msg => ChannelMessageReceived?.Invoke(msg);
            m_Service.ChannelJoined += channel => ChannelJoined?.Invoke(channel);
            m_Service.ChannelLeft += channel => ChannelLeft?.Invoke(channel);
        }

        /// <summary>Loggt den lokalen Nutzer bei Vivox ein (Name/Frequenz via <see cref="LoginOptions"/>).</summary>
        public Task LoginAsync(LoginOptions options)
        {
            RequireService();
            return m_Service.LoginAsync(options);
        }

        /// <summary>Verlässt alle Kanäle (Positional + Text).</summary>
        public Task LeaveAllChannelsAsync()
        {
            RequireService();
            return m_Service.LeaveAllChannelsAsync();
        }

        /// <summary>Loggt den lokalen Nutzer ab.</summary>
        public Task LogoutAsync()
        {
            RequireService();
            return m_Service.LogoutAsync();
        }

        // ---------------------------------------------------------------- Kanäle

        /// <summary>
        /// Positional-Kanal für räumliches Voice-Chat (Reichweite über
        /// <see cref="Channel3DProperties"/>: hör-/sprechweite, Fade-Modell).
        /// </summary>
        public Task JoinPositionalChannelAsync(string channelName, ChatCapability capability, Channel3DProperties props)
        {
            RequireService();
            return m_Service.JoinPositionalChannelAsync(channelName, capability, props);
        }

        /// <summary>Group-Kanal (Text-Chat, keine Positional-Audio-Eigenschaften).</summary>
        public Task JoinGroupChannelAsync(string channelName, ChatCapability capability)
        {
            RequireService();
            return m_Service.JoinGroupChannelAsync(channelName, capability);
        }

        /// <summary>Textnachricht in einen Kanal senden.</summary>
        public Task SendChannelTextMessageAsync(string channelName, string messageText)
        {
            RequireService();
            return m_Service.SendChannelTextMessageAsync(channelName, messageText);
        }

        // ---------------------------------------------------------------- Audio / Mikro

        /// <summary>
        /// Setzt Sprecher- UND Hörerposition des lokalen Nutzers in einem Positional-Kanal
        /// (Head-Objekt + Blickrichtung für Stereo-Panning). Muss periodisch aufgerufen werden,
        /// solange sich der Spieler bewegt.
        /// </summary>
        public void Set3DPosition(GameObject participantObject, string channelName)
        {
            RequireService();
            m_Service.Set3DPosition(participantObject, channelName);
        }

        /// <summary>Schaltet das lokale Mikrofon stumm (kein Transmittern).</summary>
        public void MuteInputDevice()
        {
            RequireService();
            m_Service.MuteInputDevice();
        }

        /// <summary>Hebt die Stummschaltung des lokalen Mikros auf.</summary>
        public void UnmuteInputDevice()
        {
            RequireService();
            m_Service.UnmuteInputDevice();
        }

        // ---------------------------------------------------------------- Helfer

        /// <summary>
        /// Sucht den lokalen Teilnehmer (IsSelf) in einem Kanal — null, wenn der Kanal
        /// nicht aktiv ist oder der eigene Teilnehmer noch nicht taucht.
        /// Basis für Sprach-Aktivitäts-Meldung ans NoiseSystem (Wachen hören Reden).
        /// </summary>
        public VivoxParticipant GetLocalParticipant(string channelName)
        {
            var channels = ActiveChannels;
            if (channels == null || string.IsNullOrEmpty(channelName)) return null;
            if (!channels.TryGetValue(channelName, out var participants)) return null;

            foreach (var participant in participants)
            {
                if (participant.IsSelf) return participant;
            }
            return null;
        }

        void RequireService()
        {
            if (m_Service == null)
                throw new InvalidOperationException("VivoxService nicht initialisiert — zuerst InitializeAsync() aufrufen.");
        }
    }
}