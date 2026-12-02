using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>Vogelschwarm, der über dem Viertel kreist (deterministisch über die WorldClock).</summary>
    public class BirdFlock : MonoBehaviour
    {
        [SerializeField] Transform[] birds = new Transform[0];
        [SerializeField] float radius = 22f;
        [SerializeField] float angularSpeed = 0.18f;

        void Update()
        {
            float t = (float)WorldClock.Time;
            for (int i = 0; i < birds.Length; i++)
            {
                var b = birds[i];
                if (b == null) continue;
                float ph = i * 1.7f;
                float r = radius + Mathf.Sin(t * 0.3f + ph) * 4f + i * 0.8f;
                float a = t * angularSpeed + ph * 0.35f;
                var p = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(t * 0.7f + ph) * 1.5f + i * 0.3f, Mathf.Sin(a) * r);
                var tangent = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
                b.localPosition = p;
                b.localRotation = Quaternion.LookRotation(tangent) * Quaternion.Euler(0f, 0f, -18f);
                float flap = Mathf.Sin(t * 11f + ph) * 45f;
                if (b.childCount >= 2)
                {
                    b.GetChild(0).localRotation = Quaternion.Euler(0f, 0f, flap);
                    b.GetChild(1).localRotation = Quaternion.Euler(0f, 0f, -flap);
                }
            }
        }
    }
}
