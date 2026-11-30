using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Chat
{
    /// <summary>
    /// Fallback-Textchat über Netcode-RPCs, falls Vivox (noch) nicht verbunden ist.
    /// Sitzt auf dem Player-Prefab. Der Server prüft/kürzt und verteilt an alle.
    /// </summary>
    public class PlayerChat : NetworkBehaviour
    {
        public const int MaxLength = 200;

        public static PlayerChat Local { get; private set; }

        public override void OnNetworkSpawn() { if (IsOwner) Local = this; }
        public override void OnNetworkDespawn() { if (Local == this) Local = null; }

        public void Send(string senderName, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            SubmitChatServerRpc(Clamp(senderName, 24), Clamp(text, MaxLength));
        }

        [Rpc(SendTo.Server)]
        void SubmitChatServerRpc(string senderName, string text)
        {
            // Server: hier könnte später Spam-/Wortfilter rein.
            BroadcastChatRpc(Clamp(senderName, 24), Clamp(text, MaxLength));
        }

        [Rpc(SendTo.ClientsAndHost)]
        void BroadcastChatRpc(string senderName, string text)
        {
            ChatManager.Instance?.AddMessage(senderName, text, ChatSource.Netcode);
        }

        static string Clamp(string s, int max)
        {
            s = s ?? "";
            return s.Length > max ? s.Substring(0, max) : s;
        }
    }
}
