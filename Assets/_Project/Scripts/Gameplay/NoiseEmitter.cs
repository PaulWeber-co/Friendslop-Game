using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>Art eines Geräuschs, damit KI-Wachen unterschiedlich reagieren können.</summary>
    public enum NoiseType
    {
        Footstep,
        Jump,
        Voice,      // Proximity-Voice: Spieler redet (Vivox Sprach-Erkennung / Pegel)
        Impact,     // Objekt fällt um, Tür knallt …
        Alarm
    }

    /// <summary>Ein einzelnes Geräusch-Ereignis in der Welt.</summary>
    public struct NoiseEvent
    {
        public Vector3 Position;
        /// <summary>0..1 – wird mit <see cref="NoiseEmitter.maxRadius"/> in eine Hörweite umgerechnet.</summary>
        public float Loudness;
        public float Radius;
        public NoiseType Type;
        public ulong SourceClientId;
        public GameObject Source;
    }

    /// <summary>
    /// Alles, was Geräusche hören kann (später: KI-Wachen, Kameras mit Mikro, Hunde …).
    /// </summary>
    public interface INoiseListener
    {
        Vector3 ListenPosition { get; }
        void OnNoiseHeard(in NoiseEvent noise);
    }

    /// <summary>
    /// Zentrale Registrierung für Geräusch-Hörer.
    /// TODO(KI): Server-seitig auswerten (Wachen sind Server-Objekte), Verdeckung durch Wände
    ///           (Raycast/Audio-Occlusion), Gedächtnis/Verdachtslevel in der Wachen-KI.
    /// </summary>
    public static class NoiseSystem
    {
        static readonly List<INoiseListener> s_Listeners = new List<INoiseListener>();

        public static void Register(INoiseListener l) { if (!s_Listeners.Contains(l)) s_Listeners.Add(l); }
        public static void Unregister(INoiseListener l) { s_Listeners.Remove(l); }

        public static void Emit(in NoiseEvent noise)
        {
            float r2 = noise.Radius * noise.Radius;
            for (int i = s_Listeners.Count - 1; i >= 0; i--)
            {
                var l = s_Listeners[i];
                if ((l.ListenPosition - noise.Position).sqrMagnitude <= r2)
                    l.OnNoiseHeard(noise);
            }
        }
    }

    /// <summary>
    /// Hook auf dem Spieler: meldet Geräusche (Schritte, Sprünge, Voice-Aktivität) an das <see cref="NoiseSystem"/>.
    ///
    /// Netcode: Clients schicken ihre Geräusche per ServerRpc an den Host; der Host prüft
    /// (Netcode-Regel: Server ist die Wahrheit) Position gegen Owner + Rate-Limit pro Art
    /// und emittiert über das <see cref="NoiseSystem"/> — dort lauschen u. a. die Wachen-KI.
    /// </summary>
    public class NoiseEmitter : NetworkBehaviour
    {
        [Tooltip("Hörweite in Metern bei Lautstärke 1.")]
        [SerializeField] float maxRadius = 20f;

        /// <summary>Mindestabstand zwischen zwei Emissionen derselben Art (Spread/Flut-Schutz).</summary>
        const float k_EmitCooldown = 0.25f;

        /// <summary>Maximale Abweichung der gemeldeten Position vom Owner (Cheat-Schutz).</summary>
        const float k_MaxPositionDrift = 10f;

        /// <summary>Client-seitiger Throttle für Sprach-Pegel (VoiceManager meldet jeden Frame).</summary>
        const float k_VoiceReportInterval = 0.2f;
        float m_NextVoiceReport;

        readonly Dictionary<NoiseType, float> m_LastEmit = new Dictionary<NoiseType, float>();

        /// <summary>Öffentlicher Einstieg für alle Systeme: lokal emittieren oder an den Server reichen.</summary>
        public void Emit(NoiseType type, float loudness)
        {
            loudness = Mathf.Clamp01(loudness);
            if (loudness <= 0f) return;

            if (IsServer) EmitValidated(transform.position, type, loudness);
            else EmitServerRpc(transform.position, type, loudness);
        }

        /// <summary>
        /// Vom VoiceManager aufrufen, wenn Vivox Sprache beim lokalen Spieler erkennt
        /// (VivoxParticipant.AudioEnergy 0..1). Pegel &lt;= 0.05 gilt als Stille und wird ignoriert.
        /// Der Aufrufer meldet jeden Frame; hier bremst ein Throttle auf max. 5 Hz.
        /// </summary>
        public void ReportVoiceActivity(float audioEnergy01)
        {
            if (audioEnergy01 <= 0.05f) return;
            if (Time.unscaledTime < m_NextVoiceReport) return;
            m_NextVoiceReport = Time.unscaledTime + k_VoiceReportInterval;
            Emit(NoiseType.Voice, audioEnergy01);
        }

        [ServerRpc(RequireOwnership = false)]
        void EmitServerRpc(Vector3 position, NoiseType type, float loudness)
        {
            // Server-Prüfung: Position darf nicht allzu weit vom Owner wegliegen (Spam-Schutz).
            if ((position - transform.position).sqrMagnitude > k_MaxPositionDrift * k_MaxPositionDrift)
                position = transform.position;

            EmitValidated(position, type, loudness);
        }

        void EmitValidated(Vector3 position, NoiseType type, float loudness)
        {
            loudness = Mathf.Clamp01(loudness);
            if (loudness <= 0f) return;

            // Rate-Limit pro Art: Sprach-Polling (10 Hz) und schnelle Schritte fluten nicht die KI.
            if (m_LastEmit.TryGetValue(type, out var last) && Time.time - last < k_EmitCooldown) return;
            m_LastEmit[type] = Time.time;

            var noise = new NoiseEvent
            {
                Position = position,
                Loudness = loudness,
                Radius = loudness * maxRadius,
                Type = type,
                SourceClientId = OwnerClientId,
                Source = gameObject
            };
            NoiseSystem.Emit(noise);
        }
    }
}
