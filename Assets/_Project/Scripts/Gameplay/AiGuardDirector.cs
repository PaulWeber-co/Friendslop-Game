using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Server-seitiger Spawner der KI-Wachen: erzeugt beim Spawn (Sitzung) <see cref="guardCount"/>
    /// Wachen um ein Zentrum herum, jede mit eigenem Patrouillen-Ring. Keine Scene-Wiring nötig —
    /// wird von <c>NetworkBootstrap</c> wie der RoundManager zur Laufzeit gespawnt.
    /// Werte (Anzahl, Zentrum, Radius) lassen sich am NetworkObject in der Scene justieren.
    /// </summary>
    public class AiGuardDirector : NetworkBehaviour
    {
        [Tooltip("Anzahl der KI-Wachen.")]
        [SerializeField] int guardCount = 2;
        [Tooltip("Patrouillen-Zentrum. Standard: eigene Position (Spawnpoint des Directors).")]
        [SerializeField] Transform patrolCenter;
        [Tooltip("Radius des Wachen-Rings um das Zentrum.")]
        [SerializeField] float patrolRadius = 22f;
        [Tooltip("Radius des individuellen Patrouillen-Rings jeder Wache um ihren Spawnpoint.")]
        [SerializeField] float patrolRingRadius = 8f;
        [Tooltip("Wegpunkte pro Patrouillen-Ring.")]
        [SerializeField] [Range(3, 16)] int waypointsPerRing = 5;

        readonly List<GameObject> m_Guards = new List<GameObject>();

        public override void OnNetworkSpawn()
        {
            if (!IsServer) return;
            var center = patrolCenter != null ? patrolCenter.position : transform.position;

            for (int i = 0; i < guardCount; i++)
            {
                float angle = i * Mathf.PI * 2f / Mathf.Max(1, guardCount);
                var spawn = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * patrolRadius;
                spawn.y = center.y; // Höhe des Zentrums übernehmen (Bank-Ebene)
                m_Guards.Add(AiGuard.Create(spawn, Quaternion.identity, BuildRing(spawn)).gameObject);
            }
        }

        public override void OnNetworkDespawn()
        {
            foreach (var go in m_Guards)
                if (go != null) Object.Destroy(go);
            m_Guards.Clear();
        }

        /// <summary>Waypoints im Kreis um <paramref name="center"/> (Y aus der Bodenhöhe).</summary>
        Vector3[] BuildRing(Vector3 center)
        {
            var ring = new Vector3[waypointsPerRing];
            for (int i = 0; i < waypointsPerRing; i++)
            {
                float a = i * Mathf.PI * 2f / waypointsPerRing;
                ring[i] = center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * patrolRingRadius;
            }
            return ring;
        }
    }
}