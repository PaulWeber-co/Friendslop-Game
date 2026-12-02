using Friendslop.Player;
using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Basis für alles, was man mit E benutzen kann (Türen, ATM, Loot, Kassen, Safes, Lichtschalter …).
    ///
    /// Ablauf (server-autoritativ, siehe CLAUDE.md):
    /// 1. <see cref="PlayerInteractor"/> (nur beim Owner) zielt per Raycast auf ein Interactable, zeigt den Prompt
    ///    und zählt ggf. die Haltezeit hoch.
    /// 2. Danach ruft er <see cref="RequestInteract"/> → RPC an den Server.
    /// 3. Der Server prüft Abstand + Verfügbarkeit und führt <see cref="OnInteractServer"/> aus. Ergebnis liegt in
    ///    NetworkVariables, die alle Clients darstellen.
    /// </summary>
    public abstract class Interactable : NetworkBehaviour
    {
        [SerializeField] protected string displayName = "Objekt";
        [Tooltip("0 = sofort beim Drücken, sonst Sekunden, die E gehalten werden muss.")]
        [SerializeField] protected float holdTime;
        [Tooltip("0..1 – Lärm beim Abschluss (für spätere KI-Wachen).")]
        [SerializeField] protected float noiseLoudness;

        const float k_MaxServerDistance = 4.5f;

        public string DisplayName => displayName;
        public virtual float HoldTime => holdTime;
        public virtual float NoiseLoudness => noiseLoudness;

        /// <summary>Text hinter "[E]", z. B. "Tür öffnen". Leer = nicht anzeigen.</summary>
        public abstract string Prompt { get; }

        /// <summary>Clientseitige Vorschau, ob gerade benutzbar (Server prüft erneut).</summary>
        public virtual bool IsAvailable => true;

        /// <summary>Wird vom lokalen Spieler aufgerufen, nachdem E gedrückt bzw. lange genug gehalten wurde.</summary>
        public void RequestInteract()
        {
            if (IsSpawned) InteractRpc();
        }

        [Rpc(SendTo.Server)]
        void InteractRpc(RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            if (!NetworkManager.ConnectedClients.TryGetValue(sender, out var client)) return;
            var player = client.PlayerObject;
            if (player == null) return;
            // Plausibilitätsprüfung gegen Schummeln/Lag: nur aus der Nähe
            var closest = ClosestPoint(player.transform.position + Vector3.up);
            if (Vector3.Distance(player.transform.position + Vector3.up, closest) > k_MaxServerDistance) return;
            if (!IsAvailable) return;
            OnInteractServer(sender, player);
        }

        protected abstract void OnInteractServer(ulong clientId, NetworkObject player);

        Vector3 ClosestPoint(Vector3 from)
        {
            var best = transform.position;
            float bestD = float.MaxValue;
            foreach (var c in GetComponentsInChildren<Collider>())
            {
                if (!c.enabled) continue;
                var p = c is MeshCollider mc && !mc.convex ? c.bounds.ClosestPoint(from) : c.ClosestPoint(from);
                float d = (p - from).sqrMagnitude;
                if (d < bestD) { bestD = d; best = p; }
            }
            return best;
        }

        protected static void GiveCash(NetworkObject player, int amount)
        {
            if (amount <= 0) return;
            var inv = player.GetComponent<PlayerInventory>();
            if (inv != null) inv.AddCashServer(amount);
        }

        /// <summary>Alle Renderer/Collider unterhalb ein-/ausblenden (z. B. eingesteckte Beute).</summary>
        protected void SetVisible(bool visible)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = visible;
            foreach (var c in GetComponentsInChildren<Collider>(true)) c.enabled = visible;
            foreach (var l in GetComponentsInChildren<Light>(true)) l.enabled = visible;
        }
    }
}
