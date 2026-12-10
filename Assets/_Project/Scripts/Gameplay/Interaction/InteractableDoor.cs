using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Drehtür mit Scharnier. E = öffnen/schließen. Abgeschlossene Türen lassen sich durch Halten von E
    /// aufknacken (macht Lärm). Zustand liegt auf dem Server (NetworkVariables).
    /// </summary>
    public class InteractableDoor : Interactable
    {
        [SerializeField] Transform leaf;
        [Tooltip("Öffnungswinkel um die Y-Achse des Scharniers (Vorzeichen = Richtung).")]
        [SerializeField] float openAngle = 95f;
        [SerializeField] bool startLocked;
        [Tooltip("Wachen haben den Schlüssel: öffnen sofort ohne Minispiel. Räuber müssen knacken (laut!).")]
        [SerializeField] bool guardKey;
        [SerializeField] float lockpickTime = 3f;
        [SerializeField] float speed = 2.5f;
        [Tooltip("Tür schwingt immer vom Spieler weg (wie in den meisten Spielen). Aus = feste Richtung.")]
        [SerializeField] bool openAwayFromPlayer = true;

        readonly NetworkVariable<bool> m_Open = new NetworkVariable<bool>();
        readonly NetworkVariable<bool> m_Locked = new NetworkVariable<bool>();
        readonly NetworkVariable<sbyte> m_Dir = new NetworkVariable<sbyte>(1);

        Quaternion m_ClosedRot;
        float m_T;

        public bool IsLocked => IsSpawned ? m_Locked.Value : startLocked;
        public bool IsOpen => IsSpawned && m_Open.Value;

        public override float HoldTime => 0f;
        public override MinigameType Minigame => IsLocked ? (minigame == MinigameType.None ? MinigameType.Lockpick : minigame) : MinigameType.None;
        public override float Difficulty => Mathf.Clamp01((lockpickTime - 1.5f) / 9f);
        public override float NoiseLoudness => IsLocked ? 0.45f : 0.1f;

        public override string Prompt => IsLocked
            ? $"{displayName}: abgeschlossen – {(Minigame == MinigameType.Drill ? "aufbohren" : "Schloss knacken")}"
            : (IsOpen ? $"{displayName} schließen" : $"{displayName} öffnen");

        // Wachen mit Schlüssel: kein Minispiel, Tür sofort auf.
        bool GuardHasKey(NetworkObject player) =>
            guardKey && Friendslop.Teams.PlayerTeam.GetTeam(player) == Friendslop.Teams.Team.Guard;

        public override MinigameType MinigameFor(NetworkObject player) =>
            IsLocked && GuardHasKey(player) ? MinigameType.None : Minigame;

        public override string PromptFor(NetworkObject player) =>
            IsLocked && GuardHasKey(player) ? $"{displayName} mit Schlüssel öffnen" : Prompt;

        void Awake()
        {
            if (leaf != null) m_ClosedRot = leaf.localRotation;
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer) m_Locked.Value = startLocked;
        }

        protected override void OnInteractServer(ulong clientId, NetworkObject player)
        {
            if (!m_Open.Value && openAwayFromPlayer)
            {
                // Spieler auf der -Z-Seite → Türblatt nach +Z schwenken (negativer Winkel) und umgekehrt
                float side = transform.InverseTransformPoint(player.transform.position).z;
                m_Dir.Value = (sbyte)(side < 0f ? -1 : 1);
            }
            if (m_Locked.Value)
            {
                m_Locked.Value = false;
                m_Open.Value = true;
                return;
            }
            m_Open.Value = !m_Open.Value;
        }

        void Update()
        {
            if (leaf == null) return;
            float target = IsOpen ? 1f : 0f;
            if (Mathf.Approximately(m_T, target)) return;
            m_T = Mathf.MoveTowards(m_T, target, speed * Time.deltaTime);
            float angle = openAwayFromPlayer ? Mathf.Abs(openAngle) * m_Dir.Value : openAngle;
            leaf.localRotation = m_ClosedRot * Quaternion.Euler(0f, angle * Mathf.SmoothStep(0f, 1f, m_T), 0f);
        }
    }
}
