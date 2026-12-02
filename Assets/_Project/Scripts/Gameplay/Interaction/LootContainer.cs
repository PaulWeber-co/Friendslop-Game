using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Etwas, das man öffnen/aufbrechen muss: Kasse, Schublade, Vitrine, Safe, Schließfach, Kühlschrank.
    /// Beim Öffnen bewegt sich ein Teil (Schublade gleitet, Tür schwenkt) und optional gibt es direkt Bargeld.
    /// Größere Beute liegt als eigene <see cref="LootItem"/>s dahinter und wird erst erreichbar, wenn offen.
    /// </summary>
    public class LootContainer : Interactable
    {
        [SerializeField] string verb = "öffnen";
        [SerializeField] Transform movingPart;
        [SerializeField] Vector3 openOffset;      // lokal, für Schubladen/Glasdeckel
        [SerializeField] Vector3 openEuler;       // lokal, für Türen/Deckel
        [SerializeField] int cash;                // Bargeld, das man beim Öffnen sofort bekommt
        [SerializeField] bool canClose;
        [SerializeField] float speed = 2f;

        readonly NetworkVariable<bool> m_Open = new NetworkVariable<bool>();
        readonly NetworkVariable<bool> m_Looted = new NetworkVariable<bool>();

        Vector3 m_ClosedPos;
        Quaternion m_ClosedRot;
        float m_T;

        bool Open => IsSpawned && m_Open.Value;

        public override bool IsAvailable => !Open || canClose;
        public override MinigameType Minigame => Open ? MinigameType.None : minigame;
        public override float HoldTime => Open ? 0f : (minigame != MinigameType.None ? 0f : holdTime);

        public override string Prompt
        {
            get
            {
                if (Open) return canClose ? $"{displayName} schließen" : "";
                string money = cash > 0 && !m_Looted.Value ? $"  <color=#9be27a>${cash}</color>" : "";
                return $"{displayName} {verb}{money}";
            }
        }

        void Awake()
        {
            if (movingPart == null) return;
            m_ClosedPos = movingPart.localPosition;
            m_ClosedRot = movingPart.localRotation;
        }

        protected override void OnInteractServer(ulong clientId, NetworkObject player)
        {
            if (m_Open.Value)
            {
                if (canClose) m_Open.Value = false;
                return;
            }
            m_Open.Value = true;
            if (!m_Looted.Value)
            {
                m_Looted.Value = true;
                GiveCash(player, cash);
            }
        }

        void Update()
        {
            if (movingPart == null) return;
            float target = Open ? 1f : 0f;
            if (Mathf.Approximately(m_T, target)) return;
            m_T = Mathf.MoveTowards(m_T, target, speed * Time.deltaTime);
            float t = Mathf.SmoothStep(0f, 1f, m_T);
            movingPart.localPosition = m_ClosedPos + openOffset * t;
            movingPart.localRotation = m_ClosedRot * Quaternion.Euler(openEuler * t);
        }
    }
}
