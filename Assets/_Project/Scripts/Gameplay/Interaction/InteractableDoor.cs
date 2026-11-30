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
        [SerializeField] float lockpickTime = 3f;
        [SerializeField] float speed = 2.5f;

        readonly NetworkVariable<bool> m_Open = new NetworkVariable<bool>();
        readonly NetworkVariable<bool> m_Locked = new NetworkVariable<bool>();

        Quaternion m_ClosedRot;
        float m_T;

        public bool IsLocked => IsSpawned ? m_Locked.Value : startLocked;
        public bool IsOpen => IsSpawned && m_Open.Value;

        public override float HoldTime => IsLocked ? lockpickTime : 0f;
        public override float NoiseLoudness => IsLocked ? 0.45f : 0.1f;

        public override string Prompt => IsLocked
            ? $"{displayName}: abgeschlossen – Schloss knacken"
            : (IsOpen ? $"{displayName} schließen" : $"{displayName} öffnen");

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
            leaf.localRotation = m_ClosedRot * Quaternion.Euler(0f, openAngle * Mathf.SmoothStep(0f, 1f, m_T), 0f);
        }
    }
}
