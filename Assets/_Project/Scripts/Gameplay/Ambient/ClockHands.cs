using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>Uhrzeiger nach <see cref="WorldClock.HourOfDay"/> (drehen um die lokale Z-Achse).</summary>
    public class ClockHands : MonoBehaviour
    {
        [SerializeField] Transform hourHand;
        [SerializeField] Transform minuteHand;

        void Update()
        {
            float h = WorldClock.HourOfDay;
            if (hourHand) hourHand.localRotation = Quaternion.Euler(0f, 0f, -(h % 12f) / 12f * 360f);
            if (minuteHand) minuteHand.localRotation = Quaternion.Euler(0f, 0f, -(h % 1f) * 360f);
        }
    }
}
