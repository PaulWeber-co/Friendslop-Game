using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Bankalarm. Wird über <see cref="AlarmButton"/> ausgelöst (Wachen/Kassierer: stiller Alarm unter dem Tresen)
    /// oder später automatisch (Tresor aufgebrochen, Kamera sieht Räuber). Aktiv: rote Rundumleuchten drehen sich
    /// und blinken, ein Lärm-Ereignis vom Typ Alarm geht ans <see cref="NoiseSystem"/>.
    /// </summary>
    public class AlarmSystem : NetworkBehaviour
    {
        [SerializeField] Transform[] beacons = new Transform[0];      // drehen sich
        [SerializeField] Light[] beaconLights = new Light[0];
        [SerializeField] Renderer[] beaconRenderers = new Renderer[0];
        [SerializeField] Material onMaterial;
        [SerializeField] Material offMaterial;
        [SerializeField] BankPower power;

        readonly NetworkVariable<bool> m_Active = new NetworkVariable<bool>();

        public bool IsActive => IsSpawned && m_Active.Value;

        void Awake() => Apply(false);

        public override void OnNetworkSpawn()
        {
            m_Active.OnValueChanged += (_, now) => Apply(now);
            Apply(m_Active.Value);
        }

        public void SetActiveServer(bool active)
        {
            if (!IsServer || m_Active.Value == active) return;
            if (active && power != null && !power.IsOn) return; // ohne Strom kein Alarm
            m_Active.Value = active;
            if (active)
                NoiseSystem.Emit(new NoiseEvent
                {
                    Position = transform.position, Loudness = 1f, Radius = 80f, Type = NoiseType.Alarm, Source = gameObject
                });
        }

        void Apply(bool on)
        {
            foreach (var l in beaconLights) if (l != null) l.enabled = on;
            if (onMaterial != null && offMaterial != null)
                foreach (var r in beaconRenderers) if (r != null) r.sharedMaterial = on ? onMaterial : offMaterial;
        }

        void Update()
        {
            if (!IsActive) return;
            foreach (var b in beacons) if (b != null) b.Rotate(0f, 360f * Time.deltaTime, 0f, Space.Self);
        }
    }
}
