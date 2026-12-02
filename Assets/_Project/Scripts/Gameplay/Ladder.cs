using System.Collections.Generic;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Leiter (Feuerleiter, Dachluke, Gullyschacht). Trigger-Box markiert den Kletterbereich; forward zeigt zur
    /// Leiter hin (vom Spieler aus gesehen). Der <see cref="Friendslop.Player.PlayerController"/> klettert, solange
    /// sich der Spieler darin befindet.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class Ladder : MonoBehaviour
    {
        static readonly List<Ladder> s_All = new List<Ladder>();
        BoxCollider m_Box;

        void OnEnable() { m_Box = GetComponent<BoxCollider>(); m_Box.isTrigger = true; s_All.Add(this); }
        void OnDisable() { s_All.Remove(this); }

        public static Ladder Find(Vector3 point)
        {
            foreach (var l in s_All)
            {
                var local = l.transform.InverseTransformPoint(point) - l.m_Box.center;
                var h = l.m_Box.size * 0.5f;
                if (Mathf.Abs(local.x) <= h.x && Mathf.Abs(local.y) <= h.y && Mathf.Abs(local.z) <= h.z) return l;
            }
            return null;
        }

        void OnDrawGizmos()
        {
            var b = GetComponent<BoxCollider>();
            Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.4f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(b.center, b.size);
        }
    }
}
