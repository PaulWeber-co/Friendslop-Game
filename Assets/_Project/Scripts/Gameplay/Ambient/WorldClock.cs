using Unity.Netcode;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Gemeinsame Zeitbasis für rein optische Welt-Animationen (Verkehr, Ampeln, Vögel, Uhren).
    /// Im Netzwerk = Server-Zeit → alle Clients sehen dieselbe Ampelphase und dieselben Autos, ohne dass
    /// irgendetwas davon übers Netz synchronisiert werden muss.
    /// </summary>
    public static class WorldClock
    {
        public static double Time
        {
            get
            {
                var nm = NetworkManager.Singleton;
                return nm != null && nm.IsListening ? nm.ServerTime.Time : UnityEngine.Time.timeAsDouble;
            }
        }

        /// <summary>Uhrzeit im Spiel (Stunden, 0..24). Golden Hour: startet bei 17:40, läuft in Echtzeit.</summary>
        public static float HourOfDay => (float)((17.0 + 40.0 / 60.0 + Time / 3600.0) % 24.0);
    }
}
