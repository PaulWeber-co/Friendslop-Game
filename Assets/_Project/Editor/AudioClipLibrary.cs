using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Friendslop.Audio;

namespace Friendslop.Editor
{
    /// <summary>
    /// Ordnet den semantischen SoundIds konkrete Kenney-CC0-Clips zu
    /// (Assets/ThirdParty/Kenney/Audio) und schreibt die Zuordnung in die
    /// <see cref="AudioManager"/>-Komponente auf dem GameBootstrap.
    /// Wird von ProjectSetup automatisch aufgerufen; zusätzlich als Menüpunkt
    /// „Friendslop → Audio-Clips zuordnen“ für manuelles Nachziehen verfügbar.
    /// </summary>
    public static class AudioClipLibrary
    {
        const string Impact = "Assets/ThirdParty/Kenney/Audio/impact-sounds/Audio/";
        const string Interface = "Assets/ThirdParty/Kenney/Audio/interface-sounds/Audio/";
        const string Digital = "Assets/ThirdParty/Kenney/Audio/digital-audio/Audio/";

        /// <summary>SoundId → Pfad. Nur verifizierte, existierende Dateien.</summary>
        static readonly Dictionary<SoundId, string> Map = new Dictionary<SoundId, string>
        {
            // Bewegung
            { SoundId.Footstep,      Impact + "footstep_concrete_000.ogg" },
            { SoundId.FootstepWood,  Impact + "footstep_wood_000.ogg" },
            { SoundId.Jump,          Digital + "phaseJump1.ogg" },
            { SoundId.Land,          Impact + "impactPlank_medium_000.ogg" },

            // Türen
            { SoundId.DoorOpen,      Interface + "open_001.ogg" },
            { SoundId.DoorClose,     Interface + "close_001.ogg" },

            // Interaktion/UI
            { SoundId.InteractClick, Interface + "click_001.ogg" },
            { SoundId.UiConfirm,     Interface + "confirmation_001.ogg" },
            { SoundId.UiError,       Interface + "error_001.ogg" },
            { SoundId.UiSelect,      Interface + "select_001.ogg" },
            { SoundId.UiTick,        Interface + "tick_001.ogg" },

            // Beute
            { SoundId.LootPickup,    Digital + "powerUp1.ogg" },
            { SoundId.AtmCash,       Digital + "powerUp4.ogg" },

            // Alarm / Strom
            { SoundId.AlarmTrigger,  Digital + "threeTone1.ogg" },
            { SoundId.PowerDown,     Interface + "glitch_001.ogg" },
            { SoundId.PowerUp,       Digital + "zap1.ogg" },
            { SoundId.SwitchToggle,  Interface + "toggle_001.ogg" },
            { SoundId.GlassCut,      Interface + "glass_001.ogg" },

            // Minigame-Ergebnisse
            { SoundId.MinigameWin,   Interface + "confirmation_003.ogg" },
            { SoundId.MinigameLose,  Interface + "error_005.ogg" },

            // Impact generisch
            { SoundId.Impact,        Impact + "impactGeneric_light_000.ogg" },
        };

        /// <summary>Füllt (oder ergänzt) die Clip-Zuordnung einer AudioManager-Komponente.</summary>
        public static void Assign(AudioManager audio)
        {
            if (audio == null) return;
            var so = new SerializedObject(audio);
            var arr = so.FindProperty("entries");
            if (arr == null) { Debug.LogError("[AudioClipLibrary] Feld 'entries' nicht gefunden."); return; }

            // Vorhandene Einträge lesen, um sie zu ersetzen statt zu duplizieren
            var existing = new Dictionary<SoundId, AudioClip>();
            for (int i = 0; i < arr.arraySize; i++)
            {
                var e = arr.GetArrayElementAtIndex(i);
                var id = (SoundId)e.FindPropertyRelative("Id").enumValueIndex;
                var clip = e.FindPropertyRelative("Clip").objectReferenceValue as AudioClip;
                if (clip != null) existing[id] = clip;
            }

            arr.arraySize = Map.Count;
            int idx = 0;
            foreach (var kv in Map)
            {
                var e = arr.GetArrayElementAtIndex(idx);
                e.FindPropertyRelative("Id").enumValueIndex = (int)kv.Key;
                e.FindPropertyRelative("Clip").objectReferenceValue =
                    existing.TryGetValue(kv.Key, out var old) ? old
                    : AssetDatabase.LoadAssetAtPath<AudioClip>(kv.Value);
                idx++;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(audio);
        }

        [MenuItem("Friendslop/Audio-Clips zuordnen")]
        static void AssignMenu()
        {
            var boot = GameObject.Find("GameBootstrap");
            if (boot == null)
            {
                Debug.LogError("[AudioClipLibrary] GameBootstrap nicht in der offenen Szene gefunden. " +
                             "Bitte zuerst 'Friendslop → Project Setup' ausführen.");
                return;
            }
            var audio = boot.GetComponent<AudioManager>();
            if (audio == null) audio = boot.AddComponent<AudioManager>();
            Assign(audio);
            Debug.Log("[AudioClipLibrary] Audio-Zuordnung geschrieben (" + Map.Count + " Sounds).");
        }
    }
}