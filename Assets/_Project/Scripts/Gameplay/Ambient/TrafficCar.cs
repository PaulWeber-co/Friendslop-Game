using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Fahrendes Deko-Auto. Position ist eine reine Funktion der <see cref="WorldClock"/>: Das Auto überquert die
    /// Kreuzung immer während der Grünphase seiner Straße (Zeitpunkt <see cref="crossOffset"/> nach Grünbeginn),
    /// fährt aus dem Nebel herein und wieder hinaus. Keine Netzwerk-Synchronisation nötig.
    /// </summary>
    public class TrafficCar : MonoBehaviour
    {
        [SerializeField] TrafficAxis axis;
        [SerializeField] Vector3 laneCenter;              // Punkt auf der Fahrspur auf Höhe der Kreuzungsmitte
        [SerializeField] Vector3 direction = Vector3.forward;
        [SerializeField] float speed = 9f;
        [SerializeField] float crossOffset = 4f;          // Sekunden nach Grünbeginn
        [SerializeField] float halfLength = 95f;          // ab hier unsichtbar (im Nebel)
        [SerializeField] Transform[] wheels = new Transform[0];
        [SerializeField] float wheelRadius = 0.35f;
        [SerializeField] GameObject visual;

        void Update() => Apply(WorldClock.Time);

        /// <summary>Position für Zeitpunkt t setzen (auch vom Editor-Builder genutzt, damit die Szene aufgeräumt aussieht).</summary>
        public void Apply(double t)
        {
            double baseT = TrafficCycle.GreenStart(axis) + crossOffset;
            double k = System.Math.Round((t - baseT) / TrafficCycle.Length);
            float s = (float)((t - (k * TrafficCycle.Length + baseT)) * speed);

            bool visible = Mathf.Abs(s) < halfLength;
            if (visual != null && visual.activeSelf != visible) visual.SetActive(visible);
            if (!visible) return;

            transform.SetPositionAndRotation(laneCenter + direction * s, Quaternion.LookRotation(direction));
            float spin = s / wheelRadius * Mathf.Rad2Deg;
            foreach (var w in wheels)
                if (w != null) w.localRotation = Quaternion.Euler(spin, 0f, 0f);
        }
    }
}
