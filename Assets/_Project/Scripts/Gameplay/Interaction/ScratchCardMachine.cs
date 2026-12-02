using System.Collections.Generic;
using Friendslop.Player;
using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Rubbellos-Automat. Server entscheidet den Gewinn beim Kauf und schickt die 9 Symbole an den Käufer;
    /// ausgezahlt wird nach ein paar Sekunden (damit das Rubbeln spannend bleibt).
    /// Gewinnchancen: $ (500) 0,5 % · ♦ (100) 2 % · ★ (20) 6 % · ♣ (5) 12 %.
    /// </summary>
    public class ScratchCardMachine : Interactable
    {
        [SerializeField] int price = 1;
        readonly List<(float time, PlayerInventory inv, int amount)> m_Pending = new List<(float, PlayerInventory, int)>();

        public override string Prompt => $"{displayName}: Rubbellos kaufen (${price})";

        protected override void OnInteractServer(ulong clientId, NetworkObject player)
        {
            var inv = player.GetComponent<PlayerInventory>();
            var target = RpcTarget.Single(clientId, RpcTargetUse.Temp);
            if (inv == null || !inv.SpendCashServer(price)) { NoMoneyRpc(target); return; }

            float roll = Random.value;
            int sym = -1, win = 0;
            if (roll < 0.005f) { sym = 4; win = 500; }
            else if (roll < 0.025f) { sym = 3; win = 100; }
            else if (roll < 0.085f) { sym = 1; win = 20; }
            else if (roll < 0.205f) { sym = 2; win = 5; }

            var cells = new int[9];
            var counts = new int[5];
            var order = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
            for (int k = 8; k > 0; k--) { int j = Random.Range(0, k + 1); (order[k], order[j]) = (order[j], order[k]); }
            int idx = 0;
            if (sym >= 0) for (int k = 0; k < 3; k++) { cells[order[idx++]] = sym; counts[sym]++; }
            // Rest so füllen, dass kein weiteres Symbol dreimal vorkommt
            while (idx < 9)
            {
                int s = Random.Range(0, 5);
                if (counts[s] >= 2 && s != sym) continue;
                if (s == sym) continue;
                cells[order[idx++]] = s;
                counts[s]++;
            }
            int packed = 0;
            for (int k = 0; k < 9; k++) packed |= cells[k] << (k * 3);
            if (win > 0) m_Pending.Add((Time.time + 5f, inv, win));
            TicketRpc(packed, win, target);
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void TicketRpc(int packed, int win, RpcParams rpcParams)
        {
            var cells = new int[9];
            for (int k = 0; k < 9; k++) cells[k] = (packed >> (k * 3)) & 7;
            MinigameRunner.Local?.OpenScratch(cells, win);
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void NoMoneyRpc(RpcParams rpcParams)
        {
            Debug.Log("[Rubbellos] Nicht genug Geld – erst zum Geldautomaten!");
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
    }
}
