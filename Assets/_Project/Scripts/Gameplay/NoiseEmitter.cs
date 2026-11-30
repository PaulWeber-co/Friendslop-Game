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
    /// Aktuell nur Stub – lokal ausgelöst, noch nicht übers Netzwerk an den Server geschickt.
    /// </summary>
    public class NoiseEmitter : NetworkBehaviour
    {
        [Tooltip("Hörweite in Metern bei Lautstärke 1.")]
        [SerializeField] float maxRadius = 20f;

        public void Emit(NoiseType type, float loudness)
        {
            var noise = new NoiseEvent
            {
                Position = transform.position,
                Loudness = Mathf.Clamp01(loudness),
                Radius = Mathf.Clamp01(loudness) * maxRadius,
                Type = type,
                SourceClientId = OwnerClientId,
                Source = gameObject
            };
            // TODO(Netcode): Wachen-KI läuft auf dem Server. Owner sollte hier ein Rpc(SendTo.Server)
            //                schicken (mit Rate-Limit), der Server ruft dann NoiseSystem.Emit auf.
            NoiseSystem.Emit(noise);
        }

        /// <summary>
        /// TODO(Voice): Vom VoiceManager aufrufen, wenn Vivox Sprache beim lokalen Spieler erkennt
        /// (VivoxParticipant.SpeechDetected / AudioEnergy) – so hören Wachen, wenn ihr redet.
        /// </summary>
        public void ReportVoiceActivity(float audioEnergy01)
        {
            if (audioEnergy01 <= 0.05f) return;
            Emit(NoiseType.Voice, audioEnergy01);
        }
    }
}
