using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>Stromkasten: Strom kappen (Sicherungs-Minispiel) bzw. wieder einschalten (E halten).</summary>
    public class FuseBox : Interactable
    {
        [SerializeField] BankPower power;

        bool PowerOn => power == null || power.IsOn;

        public override MinigameType Minigame => PowerOn ? MinigameType.Fuses : MinigameType.None;
        public override float HoldTime => PowerOn ? 0f : 2f;
        public override float NoiseLoudness => 0.2f;

        public override string Prompt => PowerOn
            ? $"{displayName}: Strom der Bank abschalten"
            : $"{displayName}: Sicherungen wieder rein (Notstrom in {power.SecondsLeft} s)";

        protected override void OnInteractServer(ulong clientId, NetworkObject player)
        {
            if (power == null) return;
            if (power.IsOn) power.CutServer();
            else power.RestoreServer();
        }
    }
}
