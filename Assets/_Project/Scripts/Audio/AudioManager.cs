using System;
using System.Collections.Generic;
using UnityEngine;

namespace Friendslop.Audio
{
    /// <summary>
    /// Semantische Sound-IDs. Das Mapping auf die konkreten Kenney-Clips
    /// (Assets/ThirdParty/Kenney/Audio) macht der Editor-Bootstrap (AudioClipLibrary),
    /// damit Fachskripte nie Clip-Namen oder -Pfade kennen.
    /// </summary>
    public enum SoundId
    {
        // Bewegung
        Footstep,           // zufällige Beton-Variante
        FootstepWood,       // Holz-Variante (Kisten/Plattformen)
        Jump,               // phaseJump
        Land,               // impactPlank_medium

        // Türen
        DoorOpen,           // open_00x
        DoorClose,          // close_00x

        // Interaktion/UI
        InteractClick,      // click_00x (E-Taste / Halte-Interaktion)
        UiConfirm,          // confirmation_00x (Erfolg)
        UiError,            // error_00x (Fehlschlag)
        UiSelect,           // select_00x
        UiTick,             // tick_00x (Minispiel-Eingabe)

        // Beute
        LootPickup,         // powerUp (Geld eingesackt)
        AtmCash,            // powerUp (ATM-Auszahlungs-Burst)

        // Alarm / Strom
        AlarmTrigger,       // threeTone (Alarm ausgelöst)
        PowerDown,          // glitch (Strom aus)
        PowerUp,            // zap (Strom wieder an)
        SwitchToggle,       // toggle (Geräteschalter)
        GlassCut,           // glass (Glas.minigame)

        // Minigame-Ergebnisse
        MinigameWin,        // confirmation
        MinigameLose,       // error

        //impact generisch (Noise-Impact akustisch begleiten)
        Impact,             // impactGeneric_light
    }

    /// <summary>
    /// Zentrale Audio-Schicht: SoundId → Clip-Lookup, AudioSource-Pool, 2D/3D-Wiedergabe.
    /// Wird von ProjectSetup auf dem GameBootstrap-Objekt registriert; die Clip-Zuordnung
    /// füllt <see cref="Friendslop.Editor.AudioClipLibrary"/> zur Edit-Time.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Tooltip("Zuordnung SoundId → Clip. Wird vom Editor-Bootstrap gefüllt.")]
        [SerializeField] SoundEntry[] entries;

        [Header("2D-Pool (UI)")]
        [SerializeField] int uiPoolSize = 4;
        [Range(0f, 1f)][SerializeField] float uiVolume = 0.7f;

        [Header("3D-Pool (Welt)")]
        [SerializeField] int worldPoolSize = 12;
        [Range(0f, 1f)][SerializeField] float worldVolume = 0.9f;
        [SerializeField] float minDistance = 1.5f;
        [SerializeField] float maxDistance = 30f;

        AudioSource[] m_UiPool;
        AudioSource[] m_WorldPool;
        int m_UpNext, m_WorldNext;
        readonly Dictionary<SoundId, AudioClip> m_Map = new Dictionary<SoundId, AudioClip>();
        static bool s_MissingWarned;

        [Serializable]
        public struct SoundEntry
        {
            public SoundId Id;
            public AudioClip Clip;
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            m_Map.Clear();
            if (entries != null)
                foreach (var e in entries)
                    if (e.Clip != null && !m_Map.ContainsKey(e.Id))
                        m_Map[e.Id] = e.Clip;

            m_UiPool = NewPool(uiPoolSize, spatial: false);
            m_WorldPool = NewPool(worldPoolSize, spatial: true);
        }

        AudioSource[] NewPool(int count, bool spatial)
        {
            var pool = new AudioSource[count];
            for (int i = 0; i < count; i++)
            {
                var src = new GameObject($"AudioSrc_{(spatial ? "3D" : "2D")}_{i}").AddComponent<AudioSource>();
                src.transform.SetParent(transform, false);
                src.playOnAwake = false;
                src.spatialBlend = spatial ? 1f : 0f;
                if (spatial) { src.minDistance = minDistance; src.maxDistance = maxDistance; }
                src.volume = spatial ? worldVolume : uiVolume;
                pool[i] = src;
            }
            return pool;
        }

        /// <summary>2D-Sound (UI, Feedback).</summary>
        public void Play(SoundId id, float volumeScale = 1f, float pitch = 1f)
            => PlayInternal(m_UiPool, ref m_UpNext, id, Vector3.zero, volumeScale, pitch, spatial: false);

        /// <summary>3D-Sound an einer Weltposition (Schritte, Türen, Alarme …).</summary>
        public void PlayAt(SoundId id, Vector3 position, float volumeScale = 1f, float pitch = 1f)
            => PlayInternal(m_WorldPool, ref m_WorldNext, id, position, volumeScale, pitch, spatial: true);

        void PlayInternal(AudioSource[] pool, ref int next, SoundId id, Vector3 pos, float volumeScale, float pitch, bool spatial)
        {
            if (pool == null || pool.Length == 0) return;
            if (!m_Map.TryGetValue(id, out var clip))
            {
                if (!s_MissingWarned)
                {
                    s_MissingWarned = true;
                    Debug.LogWarning("[Audio] Clip-Palette unvollständig – bitte Editory-Menü „Friendslop → Audio-Clips zuordnen“ ausführen. (fehlte: " + id + ")");
                }
                return;
            }

            var src = pool[next];
            next = (next + 1) % pool.Length;
            if (spatial) src.transform.position = pos;
            src.volume = (spatial ? worldVolume : uiVolume) * volumeScale;
            src.pitch = pitch;
            src.PlayOneShot(clip);
        }
    }
}