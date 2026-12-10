using UnityEngine;

namespace Friendslop.Teams
{
    /// <summary>Die beiden Seiten: Räuber (Diebe) vs. Wachen.</summary>
    public enum Team
    {
        Thief,
        Guard
    }

    public static class TeamExtensions
    {
        public static string DisplayName(this Team team) => team == Team.Thief ? "Räuber" : "Wache";

        /// <summary>HUD-/Nametag-Farbe: Räuber gelb, Wachen blau.</summary>
        public static Color Color(this Team team) =>
            team == Team.Thief ? new Color(0.98f, 0.72f, 0.25f) : new Color(0.35f, 0.55f, 0.95f);
    }
}