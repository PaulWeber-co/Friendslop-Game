using System.Collections.Generic;
using UnityEngine;

namespace Friendslop.Player
{
    /// <summary>
    /// Markiert einen Spawnpunkt. Spieler N spawnt an Punkt (N % Anzahl), sortiert nach <see cref="index"/>.
    /// </summary>
    public class PlayerSpawnPoint : MonoBehaviour
    {
        [SerializeField] int index;

        static readonly List<PlayerSpawnPoint> s_All = new List<PlayerSpawnPoint>();

        void OnEnable() { s_All.Add(this); s_All.Sort((a, b) => a.index.CompareTo(b.index)); }
        void OnDisable() { s_All.Remove(this); }

        public static Transform Get(int playerIndex)
        {
            if (s_All.Count == 0) return null;
            return s_All[Mathf.Abs(playerIndex) % s_All.Count].transform;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.8f);
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.9f, new Vector3(0.7f, 1.8f, 0.7f));
            Gizmos.DrawRay(transform.position + Vector3.up * 1.6f, transform.forward * 0.8f);
        }
    }
}
