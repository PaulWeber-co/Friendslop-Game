using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// An/Aus-Schalter für Lichtschalter, Fernseher, Radio, Kaffeemaschine, Ventilator …
    /// Schaltet Lichter, GameObjects (Glow, Partikel) und Materialien. Optional schaltet es sich nach
    /// <see cref="autoOffAfter"/> Sekunden selbst wieder aus (Kaffeemaschine).
    /// </summary>
    public class DeviceToggle : Interactable
    {
        [SerializeField] string onVerb = "einschalten";
        [SerializeField] string offVerb = "ausschalten";
        [SerializeField] bool startOn = true;
        [SerializeField] float autoOffAfter;
        [SerializeField] Light[] lights = new Light[0];
        [SerializeField] GameObject[] activeWhenOn = new GameObject[0];
        [SerializeField] Renderer[] emissiveRenderers = new Renderer[0];
        [SerializeField] Material onMaterial;
        [SerializeField] Material offMaterial;

        readonly NetworkVariable<bool> m_On = new NetworkVariable<bool>();
        float m_OffAt;
        float[] m_Intensities;

        bool On => IsSpawned ? m_On.Value : startOn;

        public override string Prompt => On ? $"{displayName} {offVerb}" : $"{displayName} {onVerb}";

        void Awake()
        {
            m_Intensities = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++) m_Intensities[i] = lights[i] != null ? lights[i].intensity : 1f;
            Apply(startOn);
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer) m_On.Value = startOn;
            m_On.OnValueChanged += OnChanged;
            Apply(m_On.Value);
        }

        public override void OnNetworkDespawn()
        {
            m_On.OnValueChanged -= OnChanged;
        }

        void OnChanged(bool previous, bool current) => Apply(current);

        protected override void OnInteractServer(ulong clientId, NetworkObject player)
        {
            m_On.Value = !m_On.Value;
            if (m_On.Value && autoOffAfter > 0f) m_OffAt = Time.time + autoOffAfter;
        }

        void Update()
        {
            if (IsServer && autoOffAfter > 0f && m_On.Value && Time.time >= m_OffAt) m_On.Value = false;
        }

        void Apply(bool on)
        {
            // ganzes GameObject schalten → auch Fülllichter (Kinder) gehen mit aus
            for (int i = 0; i < lights.Length; i++)
                if (lights[i] != null && lights[i].gameObject != gameObject) lights[i].gameObject.SetActive(on);
            foreach (var go in activeWhenOn)
                if (go != null) go.SetActive(on);
            if (onMaterial != null && offMaterial != null)
                foreach (var r in emissiveRenderers)
                    if (r != null) r.sharedMaterial = on ? onMaterial : offMaterial;
        }
    }
}
