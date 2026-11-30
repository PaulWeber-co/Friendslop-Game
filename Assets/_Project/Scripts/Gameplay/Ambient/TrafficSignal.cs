using UnityEngine;

namespace Friendslop.Gameplay
{
    public enum TrafficAxis { X, Z }

    /// <summary>
    /// Ampelphasen der Kreuzung – rein aus <see cref="WorldClock"/> berechnet (deterministisch auf allen Clients).
    /// Zyklus 26 s: X-Straße grün 0–10, gelb 10–12.5 · Z-Straße grün 13–23, gelb 23–25.5 · sonst rot.
    /// </summary>
    public static class TrafficCycle
    {
        public const float Length = 26f;

        public static float GreenStart(TrafficAxis axis) => axis == TrafficAxis.X ? 0f : 13f;

        /// <summary>0 = rot, 1 = gelb, 2 = grün.</summary>
        public static int Phase(TrafficAxis axis)
        {
            float t = (float)(WorldClock.Time % Length) - GreenStart(axis);
            if (t < 0f) t += Length;
            if (t < 10f) return 2;
            if (t < 12.5f) return 1;
            return 0;
        }
    }

    /// <summary>Ampelkopf: schaltet die drei Linsen-Materialien passend zur Phase.</summary>
    public class TrafficSignal : MonoBehaviour
    {
        [SerializeField] TrafficAxis axis;
        [SerializeField] Renderer red, yellow, green;
        [SerializeField] Material redOn, yellowOn, greenOn, off;

        int m_Last = -1;

        void Update()
        {
            int p = TrafficCycle.Phase(axis);
            if (p == m_Last) return;
            m_Last = p;
            if (red) red.sharedMaterial = p == 0 ? redOn : off;
            if (yellow) yellow.sharedMaterial = p == 1 ? yellowOn : off;
            if (green) green.sharedMaterial = p == 2 ? greenOn : off;
        }
    }
}
