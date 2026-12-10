using Friendslop.Chat;
using Friendslop.Gameplay;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Friendslop.Player
{
    /// <summary>
    /// Interaktion per E (Gamepad: X/West). Nur beim Owner aktiv: Raycast aus der Kamera, Prompt fürs HUD,
    /// Haltezeit zählen, dann <see cref="Interactable.RequestInteract"/> (Server entscheidet).
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteractor : NetworkBehaviour
    {
        public static PlayerInteractor Local { get; private set; }

        [SerializeField] float range = 2.6f;
        [SerializeField] LayerMask mask = ~0;

        /// <summary>Worauf der Spieler gerade schaut (oder null).</summary>
        public Interactable Focus { get; private set; }
        /// <summary>0..1 bei Halte-Interaktionen.</summary>
        public float HoldProgress { get; private set; }

        PlayerController m_Player;
        NoiseEmitter m_Noise;
        InputAction m_Use;
        bool m_WaitForRelease;

        void Awake()
        {
            m_Player = GetComponent<PlayerController>();
            m_Noise = GetComponent<NoiseEmitter>();
        }

        public override void OnNetworkSpawn()
        {
            if (!IsOwner) { enabled = false; return; }
            Local = this;
            m_Use = new InputAction("Use", InputActionType.Button, "<Keyboard>/e");
            m_Use.AddBinding("<Gamepad>/buttonWest");
            m_Use.Enable();
            var runner = GetComponent<MinigameRunner>() ?? gameObject.AddComponent<MinigameRunner>();
            runner.Init(transform, m_Noise);
        }

        public override void OnNetworkDespawn()
        {
            if (Local == this) Local = null;
            m_Use?.Disable();
            m_Use?.Dispose();
            m_Use = null;
        }

        void Update()
        {
            if (!IsOwner || m_Use == null) return;
            if (MinigameRunner.IsOpen) { Focus = null; HoldProgress = 0f; m_WaitForRelease = true; return; }

            var previous = Focus;
            Focus = FindFocus();
            if (Focus != previous) { HoldProgress = 0f; m_WaitForRelease = m_Use.IsPressed(); }

            if (ChatManager.IsTyping || Focus == null || !Focus.IsAvailable || !Focus.CanInteract(NetworkObject))
            {
                HoldProgress = 0f;
                return;
            }

            if (m_WaitForRelease)
            {
                if (!m_Use.IsPressed()) m_WaitForRelease = false;
                return;
            }

            // Minispiel statt Gedrückthalten (Wachen mit Schlüssel überspringen es)
            MinigameType mg = Focus.MinigameFor(NetworkObject);
            if (mg != MinigameType.None)
            {
                if (m_Use.WasPressedThisFrame())
                {
                    var game = Minigame.Create(mg, Focus.Difficulty, Focus.name + " " + Focus.DisplayName);
                    MinigameRunner.Local?.Open(Focus, game);
                }
                return;
            }

            float hold = Focus.HoldTime;
            if (hold <= 0f)
            {
                if (m_Use.WasPressedThisFrame()) Complete();
                return;
            }

            if (m_Use.IsPressed())
            {
                HoldProgress += Time.deltaTime / hold;
                if (HoldProgress >= 1f) Complete();
            }
            else HoldProgress = Mathf.MoveTowards(HoldProgress, 0f, Time.deltaTime * 3f);
        }

        void Complete()
        {
            var target = Focus;
            HoldProgress = 0f;
            m_WaitForRelease = true;
            target.RequestInteract();
            if (target.NoiseLoudness > 0f && m_Noise != null)
                m_Noise.Emit(NoiseType.Impact, target.NoiseLoudness);
        }

        Interactable FindFocus()
        {
            var root = m_Player.CameraRoot;
            if (root == null) return null;
            var ray = new Ray(root.position, root.forward);
            // Spherecast verzeiht ungenaues Zielen auf kleine Objekte (Ringe, Geldbündel)
            if (!Physics.SphereCast(ray, 0.08f, out var hit, range, mask, QueryTriggerInteraction.Collide))
                return null;
            if (hit.collider.transform.IsChildOf(transform)) return null;
            var it = hit.collider.GetComponentInParent<Interactable>();
            return it != null && it.IsSpawned && !string.IsNullOrEmpty(it.Prompt) ? it : null;
        }
    }
}
