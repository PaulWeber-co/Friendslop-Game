using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Player
{
    /// <summary>
    /// Beute/Geld des Spielers. Nur der Server schreibt (Loot, ATM), alle dürfen lesen (HUD, später Scoreboard).
    /// </summary>
    public class PlayerInventory : NetworkBehaviour
    {
        readonly NetworkVariable<int> m_Cash = new NetworkVariable<int>();
        readonly NetworkVariable<int> m_ItemCount = new NetworkVariable<int>();

        public int Cash => m_Cash.Value;
        public int ItemCount => m_ItemCount.Value;

        /// <summary>Letzte Änderung (für HUD-Animation "+$120").</summary>
        public int LastDelta { get; private set; }
        public float LastDeltaTime { get; private set; } = -10f;

        public override void OnNetworkSpawn()
        {
            m_Cash.OnValueChanged += OnCashChanged;
        }

        public override void OnNetworkDespawn()
        {
            m_Cash.OnValueChanged -= OnCashChanged;
        }

        void OnCashChanged(int previous, int current)
        {
            LastDelta = current - previous;
            LastDeltaTime = Time.time;
        }

        public void AddCashServer(int amount, bool countsAsItem = true)
        {
            if (!IsServer) { Debug.LogWarning("[Inventory] AddCashServer nur auf dem Server aufrufen."); return; }
            m_Cash.Value += amount;
            if (countsAsItem) m_ItemCount.Value += 1;
        }

        /// <summary>Bezahlen (Lotto, Rubbellos). false = nicht genug Geld.</summary>
        public bool SpendCashServer(int amount)
        {
            if (!IsServer || m_Cash.Value < amount) return false;
            m_Cash.Value -= amount;
            return true;
        }
    }
}
