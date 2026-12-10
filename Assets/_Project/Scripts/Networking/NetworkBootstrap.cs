using System;
using System.Text;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Multiplayer;
using UnityEngine;

namespace Friendslop.Networking
{
    /// <summary>
    /// Einstiegspunkt fürs Netzwerk: einfaches Host/Join-Menü (OnGUI).
    ///
    /// Zwei Wege:
    ///  1. Lokal / LAN: Unity Transport direkt über IP + Port.
    ///  2. Online: Unity Multiplayer Services "Sessions" mit Relay. Der Host bekommt einen
    ///     Join-Code, die anderen geben ihn ein. Das Sessions-SDK startet Host/Client
    ///     des NetworkManagers selbst.
    ///
    /// Sobald der lokale Client verbunden ist, wird <see cref="MatchStarted"/> mit einer
    /// Match-ID gefeuert – darüber treten Voice (Vivox) und Chat demselben Kanal bei.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class NetworkBootstrap : MonoBehaviour
    {
        public const int MaxPlayers = 8; // 4 gegen 4 (Wachen vs. Räuber)

        /// <summary>Wird gefeuert, wenn der lokale Client im Spiel ist. Argument: Match-ID (nur [a-zA-Z0-9_-]).</summary>
        public static event Action<string> MatchStarted;
        /// <summary>Wird gefeuert, wenn die Verbindung beendet wurde.</summary>
        public static event Action MatchEnded;

        public static NetworkBootstrap Instance { get; private set; }
        public static string CurrentMatchId { get; private set; }
        public static string PlayerName { get; private set; } = "Spieler";

        [SerializeField] string defaultAddress = "127.0.0.1";
        [SerializeField] ushort defaultPort = 7777;

        string m_Address;
        string m_Port;
        string m_JoinCode = "";
        string m_PlayerName;
        string m_Status = "";
        bool m_Busy;
        ISession m_Session;
        string m_PendingMatchId;

        NetworkManager Net => NetworkManager.Singleton;

        void Awake()
        {
            Instance = this;
            m_Address = defaultAddress;
            m_Port = defaultPort.ToString();
            m_PlayerName = PlayerPrefs.GetString("friendslop.name", "Spieler" + UnityEngine.Random.Range(100, 999));
        }

        void Start()
        {
            if (Net == null)
            {
                Debug.LogError("[Net] Kein NetworkManager in der Szene. Menü 'Friendslop/Setup Basis-Szene' ausführen.");
                return;
            }
            Net.OnClientConnectedCallback += OnClientConnected;
            Net.OnClientStopped += OnClientStopped;
        }

        void OnDestroy()
        {
            if (Net != null)
            {
                Net.OnClientConnectedCallback -= OnClientConnected;
                Net.OnClientStopped -= OnClientStopped;
            }
            if (Instance == this) Instance = null;
        }

        // ---------------------------------------------------------------- Lokal (IP)

        public void StartLocalHost()
        {
            if (!TryGetPort(out var port)) return;
            var utp = Net.GetComponent<UnityTransport>();
            utp.SetConnectionData(m_Address, port, "0.0.0.0");
            m_PendingMatchId = "lan_" + Sanitize(m_Address) + "_" + port;
            m_Status = Net.StartHost() ? $"Host läuft auf Port {port}" : "Host konnte nicht starten.";
        }

        public void StartLocalClient()
        {
            if (!TryGetPort(out var port)) return;
            var utp = Net.GetComponent<UnityTransport>();
            utp.SetConnectionData(m_Address, port);
            m_PendingMatchId = "lan_" + Sanitize(m_Address) + "_" + port;
            m_Status = Net.StartClient() ? $"Verbinde mit {m_Address}:{port} …" : "Client konnte nicht starten.";
        }

        // ---------------------------------------------------------------- Online (Relay / Sessions)

        public async void StartRelayHost()
        {
            if (m_Busy) return;
            m_Busy = true;
            m_Status = "Erstelle Session …";
            try
            {
                await UgsBootstrap.EnsureSignedInAsync();
                var options = new SessionOptions { MaxPlayers = MaxPlayers, IsPrivate = true }.WithRelayNetwork();
                m_Session = await MultiplayerService.Instance.CreateSessionAsync(options);
                m_PendingMatchId = "s_" + Sanitize(m_Session.Id);
                m_Status = $"Join-Code: {m_Session.Code}";
                // Sobald der Host-Client verbunden ist, feuert OnClientConnected -> MatchStarted.
                if (Net.IsConnectedClient) FireMatchStarted();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                m_Status = "Relay-Host fehlgeschlagen: " + e.Message;
                m_Session = null;
            }
            finally { m_Busy = false; }
        }

        public async void JoinRelay(string code)
        {
            if (m_Busy) return;
            if (string.IsNullOrWhiteSpace(code)) { m_Status = "Bitte Join-Code eingeben."; return; }
            m_Busy = true;
            m_Status = "Trete Session bei …";
            try
            {
                await UgsBootstrap.EnsureSignedInAsync();
                m_Session = await MultiplayerService.Instance.JoinSessionByCodeAsync(code.Trim().ToUpperInvariant());
                m_PendingMatchId = "s_" + Sanitize(m_Session.Id);
                m_Status = $"In Session {m_Session.Code}";
                if (Net.IsConnectedClient) FireMatchStarted();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                m_Status = "Beitritt fehlgeschlagen: " + e.Message;
                m_Session = null;
            }
            finally { m_Busy = false; }
        }

        public async void Leave()
        {
            var session = m_Session;
            m_Session = null;
            if (session != null)
            {
                try { await session.LeaveAsync(); }
                catch (Exception e) { Debug.LogWarning("[Net] LeaveAsync: " + e.Message); }
            }
            if (Net != null && (Net.IsClient || Net.IsServer)) Net.Shutdown();
            EndMatch();
            m_Status = "Getrennt.";
        }

        // ---------------------------------------------------------------- Callbacks

        void OnClientConnected(ulong clientId)
        {
            if (clientId == Net.LocalClientId) FireMatchStarted();
            MaybeSpawnRoundManager();
            MaybeSpawnAiDirector();
        }

        bool m_RoundSpawned;

        /// <summary>Der Server legt die Rundenleitung (Netzwerk-Objekt) an, sobald jemand connected.</summary>
        void MaybeSpawnRoundManager()
        {
            if (m_RoundSpawned || Net == null || !Net.IsServer) return;
            m_RoundSpawned = true;
            var go = new GameObject("RoundManager");
            go.AddComponent<Friendslop.Gameplay.RoundManager>();
            var netObj = go.AddComponent<NetworkObject>();
            netObj.Spawn(true);
        }

        bool m_DirectorSpawned;

        /// <summary>Der Server legt den KI-Wachen-Director an (spawned die Wachen zur Laufzeit).</summary>
        void MaybeSpawnAiDirector()
        {
            if (m_DirectorSpawned || Net == null || !Net.IsServer) return;
            m_DirectorSpawned = true;
            var go = new GameObject("AiGuardDirector");
            go.AddComponent<Friendslop.Gameplay.AiGuardDirector>();
            var netObj = go.AddComponent<NetworkObject>();
            netObj.Spawn(true);
        }

        void OnClientStopped(bool wasHost)
        {
            EndMatch();
            if (m_Session != null) Leave();
        }

        void FireMatchStarted()
        {
            if (CurrentMatchId != null || string.IsNullOrEmpty(m_PendingMatchId)) return;
            CurrentMatchId = m_PendingMatchId;
            Debug.Log($"[Net] Match gestartet: {CurrentMatchId}");
            MatchStarted?.Invoke(CurrentMatchId);
        }

        void EndMatch()
        {
            if (CurrentMatchId == null) return;
            CurrentMatchId = null;
            m_PendingMatchId = null;
            MatchEnded?.Invoke();
        }

        // ---------------------------------------------------------------- UI (Platzhalter, später durch echtes UI ersetzen)

        void OnGUI()
        {
            if (Net == null) return;
            bool inGame = Net.IsClient || Net.IsServer;

            if (!inGame)
            {
                GUILayout.BeginArea(new Rect(20, 20, 320, 420), GUI.skin.box);
                GUILayout.Label("<b>Friendslop – Verbinden</b>", Rich());

                GUILayout.Label("Name");
                m_PlayerName = GUILayout.TextField(m_PlayerName, 24);

                GUILayout.Space(8);
                GUILayout.Label("Lokal / LAN");
                GUILayout.BeginHorizontal();
                m_Address = GUILayout.TextField(m_Address, GUILayout.Width(200));
                m_Port = GUILayout.TextField(m_Port, 5);
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Host (LAN)")) { ApplyName(); StartLocalHost(); }
                if (GUILayout.Button("Join (LAN)")) { ApplyName(); StartLocalClient(); }
                GUILayout.EndHorizontal();

                GUILayout.Space(8);
                GUILayout.Label("Online (Unity Relay)");
                GUI.enabled = !m_Busy;
                if (GUILayout.Button("Host (Relay) – Join-Code erzeugen")) { ApplyName(); StartRelayHost(); }
                GUILayout.BeginHorizontal();
                m_JoinCode = GUILayout.TextField(m_JoinCode, 12, GUILayout.Width(160));
                if (GUILayout.Button("Join (Code)")) { ApplyName(); JoinRelay(m_JoinCode); }
                GUILayout.EndHorizontal();
                GUI.enabled = true;

                GUILayout.Space(8);
                GUILayout.Label(m_Status);
                GUILayout.EndArea();
            }
            else
            {
                GUILayout.BeginArea(new Rect(Screen.width - 260, 10, 250, 90), GUI.skin.box);
                string role = Net.IsHost ? "Host" : Net.IsServer ? "Server" : "Client";
                GUILayout.Label($"{role} · {Net.ConnectedClientsIds.Count}/{MaxPlayers} Spieler");
                if (m_Session != null) GUILayout.Label($"Join-Code: <b>{m_Session.Code}</b>", Rich());
                if (GUILayout.Button("Verlassen")) Leave();
                GUILayout.EndArea();
            }
        }

        void ApplyName()
        {
            PlayerName = string.IsNullOrWhiteSpace(m_PlayerName) ? "Spieler" : m_PlayerName.Trim();
            PlayerPrefs.SetString("friendslop.name", PlayerName);
        }

        bool TryGetPort(out ushort port)
        {
            if (ushort.TryParse(m_Port, out port)) return true;
            m_Status = "Ungültiger Port.";
            return false;
        }

        static GUIStyle s_Rich;
        static GUIStyle Rich()
        {
            if (s_Rich == null) s_Rich = new GUIStyle(GUI.skin.label) { richText = true };
            return s_Rich;
        }

        /// <summary>Nur Zeichen, die in Vivox-Kanalnamen sicher sind.</summary>
        public static string Sanitize(string s)
        {
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
                sb.Append(char.IsLetterOrDigit(c) && c < 128 ? c : '_');
            return sb.ToString();
        }
    }
}
