using System.Collections.Generic;
using Friendslop.Chat;
using Friendslop.Gameplay;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Friendslop.Player
{
    /// <summary>
    /// First-Person-Steuerung, owner-authoritative:
    /// Nur der Besitzer (Owner) liest Input und bewegt seinen CharacterController.
    /// Die Position wird über den NetworkTransform (AuthorityMode = Owner) an alle verteilt.
    ///
    /// Steuerung: WASD bewegen, Maus umsehen, Leertaste springen, Shift sprinten,
    /// Strg/C ducken, Esc Maus freigeben, Linksklick Maus wieder fangen.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(NetworkTransform))]
    public class PlayerController : NetworkBehaviour
    {
        public static PlayerController Local { get; private set; }

        /// <summary>Ein Overlay (Minispiel) hat Maus und Tastatur übernommen → keine Bewegung/Kamera.</summary>
        public static bool UiBlocked { get; set; }

        [Header("Referenzen")]
        [SerializeField] Transform cameraRoot;

        [Header("Bewegung")]
        [SerializeField] float walkSpeed = 4.5f;
        [SerializeField] float sprintSpeed = 7.5f;
        [SerializeField] float crouchSpeed = 2.2f;
        [SerializeField] float jumpHeight = 1.1f;
        [SerializeField] float gravity = -20f;
        [SerializeField] float acceleration = 12f;
        [SerializeField] float climbSpeed = 2.6f;

        [Header("Ducken")]
        [SerializeField] float standHeight = 1.8f;
        [SerializeField] float crouchHeight = 1.1f;
        [SerializeField] float standEyeHeight = 1.6f;
        [SerializeField] float crouchEyeHeight = 0.95f;
        [SerializeField] float crouchLerpSpeed = 10f;

        [Header("Maus")]
        [SerializeField] float mouseSensitivity = 0.12f;
        [SerializeField] float maxPitch = 85f;

        public Transform CameraRoot => cameraRoot;
        public bool IsSprinting { get; private set; }
        public bool IsCrouching { get; private set; }
        public Vector3 Velocity => m_Velocity;
        /// <summary>Geräusch-Hook für andere Systeme (z. B. VoiceManager → Sprach-Pegel).</summary>
        public NoiseEmitter Noise => m_Noise;

        /// <summary>Alle lebenden Spieler-Controller (alle Rechner, Server + Clients).</summary>
        public static readonly List<PlayerController> All = new List<PlayerController>();

        CharacterController m_Controller;
        NetworkTransform m_NetTransform;
        NoiseEmitter m_Noise;
        Vector3 m_Velocity;
        float m_Pitch;

        InputAction m_Move, m_Look, m_Jump, m_Sprint, m_Crouch;

        void Awake()
        {
            m_Controller = GetComponent<CharacterController>();
            m_NetTransform = GetComponent<NetworkTransform>();
            m_Noise = GetComponent<NoiseEmitter>();
            if (cameraRoot == null) cameraRoot = transform.Find("CameraRoot");
            // Team-Komponente sicherstellen, bevor das Object gespawnt wird (Server weist Team zu).
            if (GetComponent<Friendslop.Teams.PlayerTeam>() == null)
                gameObject.AddComponent<Friendslop.Teams.PlayerTeam>();
        }

        public override void OnNetworkSpawn()
        {
            if (!All.Contains(this)) All.Add(this);
            SetCameraActive(IsOwner);
            if (!IsOwner) return;

            Local = this;
            CreateInput();
            HideOwnBody();
            MenuCamera.SetActive(false);
            MoveToSpawnPoint();
            SetCursorLocked(true);
        }

        public override void OnNetworkDespawn()
        {
            All.Remove(this);
            if (!IsOwner) return;
            DisposeInput();
            if (Local == this) Local = null;
            MenuCamera.SetActive(true);
            SetCursorLocked(false);
        }

        void SetCameraActive(bool active)
        {
            if (cameraRoot == null) return;
            var cam = cameraRoot.GetComponentInChildren<Camera>(true);
            var listener = cameraRoot.GetComponentInChildren<AudioListener>(true);
            if (cam) cam.enabled = active;
            if (listener) listener.enabled = active;
        }

        /// <summary>
        /// Eigenen Körper (Kapsel, Visor) nur noch als Schatten rendern – sonst klebt der Visor direkt vor der
        /// eigenen Kamera. Andere Spieler sehen uns weiterhin normal.
        /// </summary>
        void HideOwnBody()
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        }

        void MoveToSpawnPoint()
        {
            var sp = PlayerSpawnPoint.Get((int)OwnerClientId);
            if (sp == null) return;
            m_Controller.enabled = false;
            // Teleport statt Interpolation, damit andere Spieler uns nicht vom Ursprung "rutschen" sehen.
            m_NetTransform.Teleport(sp.position, sp.rotation, transform.localScale);
            m_Controller.enabled = true;
        }

        // ---------------------------------------------------------------- Input

        void CreateInput()
        {
            m_Move = new InputAction("Move", InputActionType.Value);
            m_Move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            m_Move.AddBinding("<Gamepad>/leftStick");

            m_Look = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
            m_Jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
            m_Jump.AddBinding("<Gamepad>/buttonSouth");
            m_Sprint = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
            m_Sprint.AddBinding("<Gamepad>/leftStickPress");
            m_Crouch = new InputAction("Crouch", InputActionType.Button, "<Keyboard>/leftCtrl");
            m_Crouch.AddBinding("<Keyboard>/c");
            m_Crouch.AddBinding("<Gamepad>/buttonEast");

            m_Move.Enable(); m_Look.Enable(); m_Jump.Enable(); m_Sprint.Enable(); m_Crouch.Enable();
        }

        void DisposeInput()
        {
            m_Move?.Dispose(); m_Look?.Dispose(); m_Jump?.Dispose(); m_Sprint?.Dispose(); m_Crouch?.Dispose();
            m_Move = m_Look = m_Jump = m_Sprint = m_Crouch = null;
        }

        // ---------------------------------------------------------------- Update

        void Update()
        {
            if (!IsSpawned || !IsOwner || m_Move == null) return;

            if (!UiBlocked) HandleCursor();
            bool inputBlocked = UiBlocked || ChatManager.IsTyping || Cursor.lockState != CursorLockMode.Locked;

            Vector2 move = inputBlocked ? Vector2.zero : m_Move.ReadValue<Vector2>();
            Vector2 look = inputBlocked ? Vector2.zero : m_Look.ReadValue<Vector2>();
            bool wantsCrouch = !inputBlocked && m_Crouch.IsPressed();
            bool wantsSprint = !inputBlocked && m_Sprint.IsPressed() && !wantsCrouch && move.y > 0.1f;
            bool jumpPressed = !inputBlocked && m_Jump.WasPressedThisFrame();

            // Umsehen
            transform.Rotate(0f, look.x * mouseSensitivity, 0f);
            m_Pitch = Mathf.Clamp(m_Pitch - look.y * mouseSensitivity, -maxPitch, maxPitch);
            if (cameraRoot) cameraRoot.localRotation = Quaternion.Euler(m_Pitch, 0f, 0f);

            // Ducken (Aufstehen nur, wenn über dem Kopf Platz ist)
            if (!wantsCrouch && IsCrouching && !CanStandUp()) wantsCrouch = true;
            IsCrouching = wantsCrouch;
            UpdateCrouchShape();

            // Bewegung
            IsSprinting = wantsSprint;
            float speed = IsCrouching ? crouchSpeed : IsSprinting ? sprintSpeed : walkSpeed;
            Vector3 wishDir = transform.right * move.x + transform.forward * move.y;
            Vector3 targetHorizontal = Vector3.ClampMagnitude(wishDir, 1f) * speed;
            Vector3 horizontal = new Vector3(m_Velocity.x, 0f, m_Velocity.z);
            horizontal = Vector3.MoveTowards(horizontal, targetHorizontal, acceleration * speed * Time.deltaTime);

            bool grounded = m_Controller.isGrounded;
            float vertical = m_Velocity.y;
            if (grounded && vertical < 0f) vertical = -2f; // am Boden kleben
            if (grounded && jumpPressed && !IsCrouching)
            {
                vertical = Mathf.Sqrt(jumpHeight * -2f * gravity);
                m_Noise?.Emit(NoiseType.Jump, 0.6f);
            }
            // Leiter: vorwärts = hoch, rückwärts = runter, keine Schwerkraft; Springen = loslassen
            var ladder = Ladder.Find(transform.position + Vector3.up * 0.9f);
            if (ladder != null && !jumpPressed)
            {
                vertical = move.y * climbSpeed;
                horizontal *= 0.35f;
                if (move.y > 0.1f) horizontal += ladder.transform.forward * 0.6f; // an die Leiter drücken
            }
            else vertical += gravity * Time.deltaTime;

            m_Velocity = new Vector3(horizontal.x, vertical, horizontal.z);
            m_Controller.Move(m_Velocity * Time.deltaTime);

            // TODO(Noise): Schritte als Geräusch melden, abhängig von Tempo/Ducken (siehe NoiseEmitter).
        }

        void UpdateCrouchShape()
        {
            float targetHeight = IsCrouching ? crouchHeight : standHeight;
            float h = Mathf.Lerp(m_Controller.height, targetHeight, crouchLerpSpeed * Time.deltaTime);
            m_Controller.height = h;
            m_Controller.center = new Vector3(0f, h * 0.5f, 0f);

            if (cameraRoot)
            {
                float eye = IsCrouching ? crouchEyeHeight : standEyeHeight;
                var p = cameraRoot.localPosition;
                p.y = Mathf.Lerp(p.y, eye, crouchLerpSpeed * Time.deltaTime);
                cameraRoot.localPosition = p;
            }
        }

        static readonly Collider[] s_OverlapHits = new Collider[8];

        bool CanStandUp()
        {
            float r = m_Controller.radius * 0.9f;
            Vector3 bottom = transform.position + Vector3.up * (r + 0.1f); // etwas über dem Boden
            Vector3 top = transform.position + Vector3.up * (standHeight - r);
            int n = Physics.OverlapCapsuleNonAlloc(bottom, top, r, s_OverlapHits, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = s_OverlapHits[i];
                if (c != m_Controller && !c.transform.IsChildOf(transform)) return false; // eigenen Collider ignorieren
            }
            return true;
        }

        void HandleCursor()
        {
            if (Time.frameCount - MinigameRunner.LastCloseFrame < 2) return;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !ChatManager.IsTyping)
                SetCursorLocked(false);
            else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame
                     && Cursor.lockState != CursorLockMode.Locked && !ChatManager.IsTyping
                     && GUIUtility.hotControl == 0)
                SetCursorLocked(true);
        }

        static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
