using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Teams
{
    /// <summary>
    /// Team-Zugehörigkeit eines Spielers. Der Server weist beim Spawn ein Team zu (ausbalanciert,
    /// 4 gegen 4) und schreibt es in eine NetworkVariable, die alle lesen dürfen (HUD,
    /// Interaktions-Rechte, künftige KI-Wachen). Interactables fragen über <see cref="GetTeam"/> ab.
    /// </summary>
    public class PlayerTeam : NetworkBehaviour
    {
        static readonly List<PlayerTeam> s_All = new List<PlayerTeam>();

        [Tooltip("Aus = Team unten manuell setzen (Test/Szenario).")]
        [SerializeField] bool autoAssign = true;
        [SerializeField] Team manualTeam = Team.Thief;

        readonly NetworkVariable<Team> m_Team = new NetworkVariable<Team>(Team.Thief);

        public Team CurrentTeam => IsSpawned ? m_Team.Value : manualTeam;
        public bool IsThief => CurrentTeam == Team.Thief;
        public bool IsGuard => CurrentTeam == Team.Guard;

        /// <summary>Team eines Spielers; fehlende Komponente = Räuber (neutraler Default).</summary>
        public static Team GetTeam(NetworkObject obj)
        {
            var team = obj != null ? obj.GetComponent<PlayerTeam>() : null;
            return team != null ? team.CurrentTeam : Team.Thief;
        }

        public static PlayerTeam Get(NetworkObject obj) => obj != null ? obj.GetComponent<PlayerTeam>() : null;

        public override void OnNetworkSpawn()
        {
            s_All.Add(this);
            if (IsServer) m_Team.Value = autoAssign ? PickBalancedTeam(this) : manualTeam;
        }

        public override void OnNetworkDespawn() => s_All.Remove(this);

        /// <summary>Wer weniger Teamkameraden hat, wird genommen; Gleichstand geht an Räuber.</summary>
        static Team PickBalancedTeam(PlayerTeam self)
        {
            int thieves = 0, guards = 0;
            foreach (var t in s_All)
            {
                if (t == self || !t.IsSpawned) continue;
                if (t.m_Team.Value == Team.Thief) thieves++;
                else guards++;
            }
            return thieves <= guards ? Team.Thief : Team.Guard;
        }
    }
}