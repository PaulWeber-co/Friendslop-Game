using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Beute zum Einstecken (Geldbündel, Schmuck, Laptop, Uhr …). Server zählt den Wert beim Spieler an und
    /// blendet das Objekt für alle aus (kein Despawn nötig → funktioniert auch für Szenenobjekte).
    /// </summary>
    public class LootItem : Interactable
    {
        [SerializeField] int value = 50;

        readonly NetworkVariable<bool> m_Taken = new NetworkVariable<bool>();

        public int Value => value;
        public override bool IsAvailable => !m_Taken.Value;
        public override string Prompt => m_Taken.Value ? "" : $"{displayName} einstecken  <color=#9be27a>${value}</color>";

        public override void OnNetworkSpawn()
        {
            m_Taken.OnValueChanged += OnTakenChanged;
            SetVisible(!m_Taken.Value);
        }

        public override void OnNetworkDespawn()
        {
            m_Taken.OnValueChanged -= OnTakenChanged;
        }

        void OnTakenChanged(bool previous, bool current) => SetVisible(!current);

        protected override void OnInteractServer(ulong clientId, NetworkObject player)
        {
            if (m_Taken.Value) return;
            m_Taken.Value = true;
            GiveCash(player, value);
        }
    }
}
