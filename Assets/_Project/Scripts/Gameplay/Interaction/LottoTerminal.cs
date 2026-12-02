using System.Collections.Generic;
using Friendslop.Player;
using TMPro;
using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Lotto 6 aus 49 – mit echter Wahrscheinlichkeit (6 Richtige: 1 : 13.983.816). Der Tipp geht an den Server,
    /// der zieht, kassiert, zahlt (verzögert, passend zur Ziehungs-Animation) und schickt das Ergebnis nur an den
    /// Spieler zurück. Der Jackpot wächst mit jedem Schein und wird auf dem Terminal angezeigt.
    /// </summary>
    public class LottoTerminal : Interactable
    {
        [SerializeField] int ticketPrice = 2;
        [SerializeField] TextMeshPro jackpotText;

        const int k_StartJackpot = 1_000_000;
        readonly NetworkVariable<int> m_Jackpot = new NetworkVariable<int>(k_StartJackpot);
        readonly List<(float time, PlayerInventory inv, int amount)> m_Pending = new List<(float, PlayerInventory, int)>();

        public override MinigameType Minigame => MinigameType.Lotto;
        public override string Prompt => $"{displayName}: 6 aus 49 spielen (${ticketPrice}) · Jackpot ${m_Jackpot.Value:N0}";

        public override void OnNetworkSpawn()
        {
            m_Jackpot.OnValueChanged += (_, v) => UpdateText(v);
            UpdateText(m_Jackpot.Value);
        }

        void UpdateText(int v)
        {
            if (jackpotText != null) jackpotText.text = $"JACKPOT\n${v:N0}";
        }

        protected override void OnInteractServer(ulong clientId, NetworkObject player) { }

        public override void SubmitMinigame(object payload)
        {
            if (payload is ulong mask && IsSpawned) PlayRpc(mask);
        }

        [Rpc(SendTo.Server)]
        void PlayRpc(ulong mask, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            var target = RpcTarget.Single(sender, RpcTargetUse.Temp);
            if (!NetworkManager.ConnectedClients.TryGetValue(sender, out var client) || client.PlayerObject == null) return;
            var inv = client.PlayerObject.GetComponent<PlayerInventory>();
            if (CountBits(mask) != 6 || (mask & 1UL) != 0 || mask >> 50 != 0) return;
            if (inv == null || !inv.SpendCashServer(ticketPrice)) { ResultRpc(0, 0, 0, false, target); return; }

            ulong drawn = 0;
            while (CountBits(drawn) < 6) drawn |= 1UL << Random.Range(1, 50);
            int matches = CountBits(mask & drawn);
            int win = matches switch { 3 => 10, 4 => 100, 5 => 5000, 6 => m_Jackpot.Value, _ => 0 };
            m_Jackpot.Value = matches == 6 ? k_StartJackpot : m_Jackpot.Value + ticketPrice * 7;
            if (win > 0) m_Pending.Add((Time.time + 4.8f, inv, win));
            ResultRpc(drawn, matches, win, true, target);
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void ResultRpc(ulong drawn, int matches, int win, bool ok, RpcParams rpcParams)
        {
            MinigameRunner.Local?.DeliverLotto(drawn, matches, win, ok);
        }

        void Update()
        {
            if (!IsServer || m_Pending.Count == 0) return;
            for (int k = m_Pending.Count - 1; k >= 0; k--)
            {
                if (Time.time < m_Pending[k].time) continue;
                if (m_Pending[k].inv != null) m_Pending[k].inv.AddCashServer(m_Pending[k].amount, false);
                m_Pending.RemoveAt(k);
            }
        }

        static int CountBits(ulong v)
        {
            int c = 0;
            while (v != 0) { v &= v - 1; c++; }
            return c;
        }
    }
}
