using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Geldautomat: E halten = Geld abheben (mit Abklingzeit pro Automat). Bildschirm blinkt, Scheine fliegen raus.
    /// Später: Räuber können ihn hacken/aufbrechen (mehr Geld, aber Alarm).
    /// </summary>
    public class AtmMachine : Interactable
    {
        [SerializeField] int minAmount = 20;
        [SerializeField] int maxAmount = 120;
        [SerializeField] float cooldown = 12f;
        [SerializeField] Renderer screen;
        [SerializeField] ParticleSystem cashBurst;

        readonly NetworkVariable<double> m_ReadyAt = new NetworkVariable<double>();
        readonly NetworkVariable<int> m_Uses = new NetworkVariable<int>();

        MaterialPropertyBlock m_Mpb;
        float m_Flash;

        double Now => NetworkManager != null ? NetworkManager.ServerTime.Time : 0d;
        bool Ready => !IsSpawned || Now >= m_ReadyAt.Value;

        public override bool IsAvailable => Ready;
        public override string Prompt => Ready
            ? $"{displayName}: Geld abheben"
            : $"{displayName}: bitte warten … {Mathf.CeilToInt((float)(m_ReadyAt.Value - Now))} s";

        public override void OnNetworkSpawn()
        {
            m_Uses.OnValueChanged += OnUsed;
        }

        public override void OnNetworkDespawn()
        {
            m_Uses.OnValueChanged -= OnUsed;
        }

        void OnUsed(int previous, int current)
        {
            m_Flash = 1f;
            if (cashBurst != null) cashBurst.Play();
        }

        protected override void OnInteractServer(ulong clientId, NetworkObject player)
        {
            if (Now < m_ReadyAt.Value) return;
            m_ReadyAt.Value = Now + cooldown;
            m_Uses.Value++;
            GiveCash(player, Random.Range(minAmount / 10, maxAmount / 10 + 1) * 10);
        }

        void Update()
        {
            if (screen == null) return;
            m_Mpb ??= new MaterialPropertyBlock();
            m_Flash = Mathf.MoveTowards(m_Flash, 0f, Time.deltaTime * 1.5f);
            // Bildschirm "atmet" leicht und blinkt beim Abheben grün
            float pulse = 1f + 0.15f * Mathf.Sin(Time.time * 2.3f);
            var baseCol = new Color(0.6f, 1.5f, 2.4f) * pulse;
            var col = Color.Lerp(baseCol, new Color(0.8f, 3f, 0.8f), m_Flash);
            screen.GetPropertyBlock(m_Mpb);
            m_Mpb.SetColor("_EmissionColor", col);
            screen.SetPropertyBlock(m_Mpb);
        }
    }
}
