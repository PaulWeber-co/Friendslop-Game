using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Stromversorgung der Bank. Räuber können am Stromkasten (Gasse oder Keller) den Strom kappen:
    /// Licht aus, Überwachungskameras schwarz, Alarm stumm – rote Notbeleuchtung an. Nach
    /// <see cref="outageSeconds"/> springt der Notstrom an; Wachen können die Sicherungen auch früher wieder reindrehen.
    /// </summary>
    public class BankPower : NetworkBehaviour
    {
        [SerializeField] Light[] lights = new Light[0];
        [SerializeField] Renderer[] glows = new Renderer[0];
        [SerializeField] Material glowOn;
        [SerializeField] Material glowOff;
        [SerializeField] Light[] emergencyLights = new Light[0];
        [SerializeField] SecurityCameraFeed[] cameras = new SecurityCameraFeed[0];
        [SerializeField] Renderer[] monitors = new Renderer[0];
        [SerializeField] Material monitorOff;
        [SerializeField] AlarmSystem alarm;
        [SerializeField] float outageSeconds = 90f;

        readonly NetworkVariable<bool> m_Off = new NetworkVariable<bool>();
        readonly NetworkVariable<double> m_RestoreAt = new NetworkVariable<double>();
        Material[] m_MonitorMats;

        public bool IsOn => !IsSpawned || !m_Off.Value;
        public int SecondsLeft => IsOn ? 0 : Mathf.Max(0, Mathf.CeilToInt((float)(m_RestoreAt.Value - NetworkManager.ServerTime.Time)));

        void Awake()
        {
            m_MonitorMats = new Material[monitors.Length];
            for (int k = 0; k < monitors.Length; k++) if (monitors[k]) m_MonitorMats[k] = monitors[k].sharedMaterial;
            Apply(true);
        }

        public override void OnNetworkSpawn()
        {
            m_Off.OnValueChanged += (_, off) => Apply(!off);
            Apply(!m_Off.Value);
        }

        public void CutServer()
        {
            if (!IsServer || m_Off.Value) return;
            m_RestoreAt.Value = NetworkManager.ServerTime.Time + outageSeconds;
            m_Off.Value = true;
            if (alarm != null) alarm.SetActiveServer(false);
        }

        public void RestoreServer()
        {
            if (!IsServer) return;
            m_Off.Value = false;
        }

        void Update()
        {
            if (IsServer && IsSpawned && m_Off.Value && NetworkManager.ServerTime.Time >= m_RestoreAt.Value) RestoreServer();
        }

        void Apply(bool on)
        {
            foreach (var l in lights) if (l != null) l.enabled = on;
            if (glowOn != null && glowOff != null)
                foreach (var r in glows) if (r != null) r.sharedMaterial = on ? glowOn : glowOff;
            foreach (var l in emergencyLights) if (l != null) l.enabled = !on;
            foreach (var c in cameras) if (c != null) c.SetPowered(on);
            for (int k = 0; k < monitors.Length; k++)
                if (monitors[k] != null) monitors[k].sharedMaterial = on ? m_MonitorMats[k] : monitorOff;
        }
    }
}
