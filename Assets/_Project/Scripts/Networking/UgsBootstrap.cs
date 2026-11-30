using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;

namespace Friendslop.Networking
{
    /// <summary>
    /// Initialisiert die Unity Gaming Services (UGS) genau einmal und meldet den Spieler anonym an.
    /// Wird von Relay/Sessions und von Vivox gebraucht.
    ///
    /// Wichtig für lokale Tests mit mehreren Instanzen (Multiplayer Play Mode / zwei Builds):
    /// Jede Instanz braucht ein eigenes Auth-Profil, sonst bekommen alle dieselbe Player-ID
    /// und Vivox/Sessions werfen sich gegenseitig raus.
    /// </summary>
    public static class UgsBootstrap
    {
        static Task s_InitTask;

        public static bool IsSignedIn =>
            UnityServices.State == ServicesInitializationState.Initialized &&
            AuthenticationService.Instance.IsSignedIn;

        public static Task EnsureSignedInAsync()
        {
            // Mehrfachaufrufe teilen sich denselben Task; bei Fehler darf neu versucht werden.
            if (s_InitTask == null || s_InitTask.IsFaulted || s_InitTask.IsCanceled)
                s_InitTask = InitAndSignInAsync();
            return s_InitTask;
        }

        static async Task InitAndSignInAsync()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                var options = new InitializationOptions();
                options.SetProfile(GetProfileName());
                await UnityServices.InitializeAsync(options);
            }

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

            Debug.Log($"[UGS] Angemeldet als {AuthenticationService.Instance.PlayerId}");
        }

        /// <summary>
        /// Profilname: per Kommandozeile "-profile name" überschreibbar.
        /// Im Editor wird er aus dem Projektpfad abgeleitet – MPPM-Clones liegen in eigenen
        /// Ordnern (Library/VP/...) und bekommen so automatisch eigene Profile.
        /// </summary>
        static string GetProfileName()
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == "-profile")
                    return Sanitize(args[i + 1]);

#if UNITY_EDITOR
            return "ed" + StableHash(Application.dataPath);
#else
            return "default";
#endif
        }

        static string StableHash(string s)
        {
            unchecked
            {
                uint h = 2166136261;
                foreach (char c in s) h = (h ^ c) * 16777619;
                return h.ToString("x8");
            }
        }

        static string Sanitize(string s)
        {
            var sb = new System.Text.StringBuilder();
            foreach (char c in s)
                if (char.IsLetterOrDigit(c) || c == '-' || c == '_') sb.Append(c);
            var r = sb.ToString();
            if (r.Length == 0) r = "default";
            return r.Length > 30 ? r.Substring(0, 30) : r;
        }
    }
}
