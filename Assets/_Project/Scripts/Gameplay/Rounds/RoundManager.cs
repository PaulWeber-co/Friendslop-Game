using Friendslop.Player;
using Friendslop.Teams;
using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    public enum RoundPhase { Waiting, Running, Ended }

    /// <summary>
    /// Rundenleitung (nur Server autoritativ):
    /// - Runde startet, sobald genug Spieler verbunden sind (mindestens <see cref="minPlayersToStart"/>).
    /// - Räuber gewinnen, wenn die Team-Beute <see cref="targetCash"/> erreicht.
    /// - Wachen gewinnen, wenn die Zeit abläuft oder der stille Alarm <see cref="alarmGraceSeconds"/>s
    ///   ununterbrochen aktiv bleibt (Wachen haben keine Zeit, ihn zu stoppen).
    /// Ergebnis liegt in NetworkVariables; das HUD (<c>HudOverlay</c>) zeigt Timer, Beute-Fortschritt
    /// und Endergebnis für alle.
    /// </summary>
    public class RoundManager : NetworkBehaviour
    {
        [Tooltip("Beute-Ziel (€, Summe über das ganze Räuber-Team) für den Sieg der Räuber.")]
        [SerializeField] int targetCash = 10000;
        [SerializeField] float roundSeconds = 600f;
        [Tooltip("Ab dieser Spieleranzahl startet die Runde automatisch.")]
        [SerializeField] int minPlayersToStart = 2;
        [Tooltip("Bleibt der Alarm länger aktiv, gewinnt das Wachsteam (zu wenig Reaktion).")]
        [SerializeField] float alarmGraceSeconds = 45f;

        public static RoundManager Instance { get; private set; }

        readonly NetworkVariable<RoundPhase> m_Phase = new NetworkVariable<RoundPhase>();
        readonly NetworkVariable<int> m_ThiefCash = new NetworkVariable<int>();
        readonly NetworkVariable<float> m_TimeLeft = new NetworkVariable<float>();
        readonly NetworkVariable<Team> m_Winner = new NetworkVariable<Team>(Team.Thief);
        readonly NetworkVariable<string> m_EndReason = new NetworkVariable<string>("");

        public int TargetCash => targetCash;
        public RoundPhase Phase => IsSpawned ? m_Phase.Value : RoundPhase.Waiting;
        public int ThiefCash => IsSpawned ? m_ThiefCash.Value : 0;
        public float TimeLeft => IsSpawned ? m_TimeLeft.Value : 0f;
        public Team Winner => m_Winner.Value;
        public string EndReason => IsSpawned ? m_EndReason.Value : "";

        AlarmSystem m_Alarm;
        float m_AlarmActiveFor;
        float m_PollTimer;
        float m_TimeSinceFlush;

        public override void OnNetworkSpawn()
        {
            Instance = this;
            if (IsServer)
            {
                m_Phase.Value = RoundPhase.Waiting;
                m_ThiefCash.Value = 0;
                m_TimeLeft.Value = roundSeconds;
                m_EndReason.Value = "";
            }
            m_Alarm = FindFirstObjectByType<AlarmSystem>();
        }

        public override void OnNetworkDespawn()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (!IsServer || !IsSpawned) return;
            if (m_Phase.Value == RoundPhase.Ended) return;

            m_PollTimer -= Time.deltaTime;
            if (m_PollTimer <= 0f)
            {
                m_PollTimer = 0.5f;
                Poll();
            }

            if (m_Phase.Value != RoundPhase.Running) return;

            // Uhr runterzählen; NetworkVariable gebündelt alle 0,25s schreiben statt pro Frame
            m_TimeSinceFlush += Time.deltaTime;
            if (m_TimeSinceFlush >= 0.25f)
            {
                m_TimeLeft.Value = Mathf.Max(0f, m_TimeLeft.Value - m_TimeSinceFlush);
                m_TimeSinceFlush = 0f;
            }

            // Alarm-Gnadenfrist der Wachen prüfen
            if (m_Alarm != null && m_Alarm.IsActive)
            {
                m_AlarmActiveFor += Time.deltaTime;
                if (m_AlarmActiveFor >= alarmGraceSeconds)
                {
                    EndRound(Team.Guard, $"Der Alarm blieb {alarmGraceSeconds:0}s ungestört aktiv.");
                    return;
                }
            }
            else m_AlarmActiveFor = 0f;

            if (m_TimeLeft.Value <= 0f)
                EndRound(Team.Guard, "Die Zeit ist abgelaufen – die Beute wurde nicht gesichert.");
        }

        void Poll()
        {
            int players = NetworkManager.Singleton != null ? NetworkManager.Singleton.ConnectedClientsIds.Count : 0;

            if (m_Phase.Value == RoundPhase.Waiting)
            {
                if (players >= minPlayersToStart)
                {
                    m_Phase.Value = RoundPhase.Running;
                    m_TimeLeft.Value = roundSeconds;
                    Debug.Log($"[Round] Runde startet ({players} Spieler, Ziel {targetCash} €, {roundSeconds / 60f:0} min).");
                }
                return;
            }

            // Beute-Summe des Räuber-Teams (serverseitig, Poll reicht für v1)
            int sum = 0;
            foreach (var (_, client) in NetworkManager.Singleton.ConnectedClients)
            {
                var obj = client.PlayerObject;
                if (obj == null) continue;
                var team = PlayerTeam.GetTeam(obj);
                if (team != Team.Thief) continue;
                var inv = obj.GetComponent<PlayerInventory>();
                if (inv != null) sum += inv.Cash;
            }
            m_ThiefCash.Value = sum;

            if (sum >= targetCash)
                EndRound(Team.Thief, $"Beute-Ziel erreicht: {sum} € gesichert.");
        }

        void EndRound(Team winner, string reason)
        {
            m_Winner.Value = winner;
            m_EndReason.Value = reason;
            m_Phase.Value = RoundPhase.Ended;
            Debug.Log($"[Round] Ende: {winner} gewinnen – {reason}");
        }
    }
}