using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using Friendslop.Player;
using Friendslop.Teams;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// KI-Wache: rein server-seitig gesteuertes NPC-Objekt (kein Spieler). Lauscht über das
    /// <see cref="NoiseSystem"/>, patrouilliert Waypoints, untersucht Geräusche und verfolgt
    /// Räuber, die sie sieht. Erwischt eine Wache einen Räuber, löst sie den Bankalarm aus
    /// (=> <see cref="RoundManager"/>: Alarm &gt; 45 s am Stück = Wachen gewinnen) und
    /// teleportiert den Räuber an dessen Spawnpoint.
    ///
    /// Das Objekt wird zur Laufzeit vom <see cref="AiGuardDirector"/> erzeugt
    /// (NetworkObject + NetworkTransform + CharacterController + Kapsel-Visual), damit kein
    /// Scene-Prefab und kein Editor-Eingriff nötig ist.
    /// </summary>
    public class AiGuard : NetworkBehaviour, INoiseListener
    {
        // ---------------------------------------------------------------- Konfiguration
        [Header("Bewegung")]
        [SerializeField] float walkSpeed = 3.2f;
        [Tooltip("Wenn die Wache sich länger nicht bewegt, gilt sie als festgefahren.")]
        [SerializeField] float stuckTime = 2f;

        [Header("Sinn")]
        [SerializeField] float viewDistance = 18f;
        [SerializeField] [Range(30f, 360f)] float viewAngle = 110f;
        [SerializeField] float sightCheckInterval = 0.25f;

        [Header("Jagen & Fangen")]
        [SerializeField] float catchDistance = 1.8f;
        [Tooltip("Cooldown, bis eine Wache denselben/schnellsten wieder fangen kann.")]
        [SerializeField] float catchCooldown = 12f;
        [Tooltip("Sekunden, die ein Räuber nach dem letzten Sichtkontakt noch nachgelaufen wird.")]
        [SerializeField] float loseSightTime = 6f;
        [Tooltip("Dauer des Umschauens, wenn eine Geräuschquelle erreicht ist.")]
        [SerializeField] float lookAroundTime = 3f;

        enum State { Patrol, Investigate, Chase }

        // ---------------------------------------------------------------- Zustand (nur Server)
        State m_State = State.Patrol;
        readonly List<Vector3> m_Patrol = new List<Vector3>();
        int m_WaypointIndex;
        Vector3 m_InvestigateTarget;
        float m_LookAroundUntil;
        PlayerController m_ChaseTarget;
        Vector3 m_LastKnownThiefPos;
        float m_LastSeenThiefTime = -999f;
        float m_NextCatch;
        float m_NextSightCheck;
        Vector3 m_StuckCheckPos;
        float m_StuckSince = -1f;

        CharacterController m_Controller;
        Vector3 Eye => transform.position + Vector3.up * 1.6f;

        // ---------------------------------------------------------------- Factory (Director)

        /// <summary>Erzeugt eine Wache inkl. Komponenten/Visual und spawnt sie (nur Server).</summary>
        public static AiGuard Create(Vector3 position, Quaternion rotation, Vector3[] waypoints)
        {
            var go = new GameObject("AiGuard");
            go.transform.SetPositionAndRotation(position, rotation);

            var cc = go.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = Vector3.up * 0.9f;

            var nt = go.AddComponent<NetworkTransform>();
            nt.Interpolate = true; // Clients glätten die Server-Position

            // Visual: blaue Kapsel, ohne Collider (CharacterController handhabt die Kollision).
            var vis = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            vis.transform.SetParent(go.transform, false);
            Object.Destroy(vis.GetComponent<Collider>());
            vis.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f); //Primitive ist 2 m hoch
            vis.transform.localPosition = Vector3.up * 0.9f;
            var rend = vis.GetComponent<Renderer>();
            rend.sharedMaterial = new Material(rend.sharedMaterial) { color = new Color(0.15f, 0.3f, 0.75f) };

            var guard = go.AddComponent<AiGuard>();
            guard.SetupWaypoints(waypoints);

            var netObj = go.AddComponent<NetworkObject>();
            netObj.Spawn(true);
            return guard;
        }

        /// <summary>Wird vom Director direkt nach Create gesetzt (vor dem Spawn).</summary>
        public void SetupWaypoints(Vector3[] waypoints)
        {
            m_Patrol.Clear();
            if (waypoints != null) m_Patrol.AddRange(waypoints);
        }

        // ---------------------------------------------------------------- Netz/Leben

        public override void OnNetworkSpawn()
        {
            m_Controller = GetComponent<CharacterController>();
            if (IsServer) NoiseSystem.Register(this);
        }

        public override void OnNetworkDespawn()
        {
            NoiseSystem.Unregister(this);
        }

        // ---------------------------------------------------------------- INoiseListener

        public Vector3 ListenPosition => transform.position;

        public void OnNoiseHeard(in NoiseEvent noise)
        {
            if (!IsServer || m_State == State.Chase) return; // Bei Verfolgung bleibt die Wache dran
            m_State = State.Investigate;
            m_InvestigateTarget = noise.Position;
            m_LookAroundUntil = 0f;
        }

        // ---------------------------------------------------------------- Update (nur Server)

        void Update()
        {
            if (!IsServer || !IsSpawned || m_Controller == null) return;

            if (Time.time >= m_NextSightCheck)
            {
                m_NextSightCheck = Time.time + sightCheckInterval;
                UpdateSight();
            }

            switch (m_State)
            {
                case State.Patrol: TickPatrol(); break;
                case State.Investigate: TickInvestigate(); break;
                case State.Chase: TickChase(); break;
            }

            TickStuck();
        }

        void UpdateSight()
        {
            var thief = FindVisibleThief();
            if (thief != null)
            {
                m_ChaseTarget = thief;
                m_LastKnownThiefPos = thief.transform.position;
                m_LastSeenThiefTime = Time.time;
                if (m_State != State.Chase) m_State = State.Chase;
            }
            else if (m_State == State.Chase && Time.time - m_LastSeenThiefTime > loseSightTime)
            {
                // Sicht verloren: letzte bekannte Position untersuchen.
                m_State = State.Investigate;
                m_InvestigateTarget = m_LastKnownThiefPos;
                m_LookAroundUntil = 0f;
                m_ChaseTarget = null;
            }
        }

        PlayerController FindVisibleThief()
        {
            PlayerController best = null;
            float bestDist = viewDistance;
            foreach (var pc in PlayerController.All)
            {
                if (pc == null || !pc.IsSpawned) continue;
                var team = pc.GetComponent<PlayerTeam>();
                if (team == null || !team.IsThief) continue;

                Vector3 targetPoint = pc.transform.position + Vector3.up;
                Vector3 to = targetPoint - Eye;
                float dist = to.magnitude;
                if (dist > viewDistance || dist < 0.01f) continue;
                if (Vector3.Angle(transform.forward, to) > viewAngle * 0.5f) continue;

                // Sichtray: nur echte Deckung (Wand/Tür) blockt; Treffer am Ziel selbst nicht.
                if (Physics.Linecast(Eye, targetPoint, out var hit, ~0, QueryTriggerInteraction.Ignore)
                    && hit.distance < dist - 0.6f) continue;

                if (dist < bestDist) { best = pc; bestDist = dist; }
            }
            return best;
        }

        void TickPatrol()
        {
            if (m_Patrol.Count == 0) return;
            var target = m_Patrol[m_WaypointIndex];
            if (MoveTowards(target, walkSpeed) < 0.6f)
                m_WaypointIndex = (m_WaypointIndex + 1) % m_Patrol.Count;
        }

        void TickInvestigate()
        {
            if (MoveTowards(m_InvestigateTarget, walkSpeed * 1.15f) < 1.2f)
            {
                // Angekommen: einmal umschauen, dann zurück auf Patrol.
                if (m_LookAroundUntil == 0f) m_LookAroundUntil = Time.time + lookAroundTime;
                transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.Self);
                if (Time.time >= m_LookAroundUntil) m_State = State.Patrol;
            }
        }

        void TickChase()
        {
            if (m_ChaseTarget == null || !m_ChaseTarget.IsSpawned)
            {
                m_State = State.Investigate;
                m_InvestigateTarget = m_LastKnownThiefPos;
                return;
            }

            var target = m_ChaseTarget.transform.position;
            if (MoveTowards(target, walkSpeed * 1.5f) < catchDistance)
                Catch(m_ChaseTarget);
        }

        /// <summary>Alarm auslösen + Räuber an seinen Spawnpoint teleportieren.</summary>
        void Catch(PlayerController thief)
        {
            if (Time.time < m_NextCatch) return;
            m_NextCatch = Time.time + catchCooldown;

            FindFirstObjectByType<AlarmSystem>()?.SetActiveServer(true);

            var sp = PlayerSpawnPoint.Get((int)thief.OwnerClientId);
            if (sp != null)
                thief.GetComponent<NetworkTransform>()?.Teleport(sp.position, sp.rotation, thief.transform.localScale);

            // Jagd beenden, weiter patrouillieren.
            m_ChaseTarget = null;
            m_State = State.Patrol;
        }

        // ---------------------------------------------------------------- Bewegung

        /// <summary>Bewegt die Wache zu <paramref name="target"/> (XZ) und liefert die Restdistanz.</summary>
        float MoveTowards(Vector3 target, float speed)
        {
            Vector3 to = target - transform.position;
            to.y = 0f;
            float dist = to.magnitude;
            if (dist < 0.05f) return dist;
            to /= dist;

            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), 10f * Time.deltaTime);

            var motion = to * (speed * Time.deltaTime);
            motion.y = -2f * Time.deltaTime; // am Boden halten; CharacterController löst Kollisionen
            m_Controller.Move(motion);
            return Mathf.Max(0f, dist - speed * Time.deltaTime);
        }

        /// <summary>Festfahren-Erkennung: patrouillierend/untersuchend → nächsten Wegpunkt bzw. aufgeben.</summary>
        void TickStuck()
        {
            if (m_State == State.Chase) { m_StuckSince = -1f; return; }
            if (m_StuckSince < 0f)
            {
                m_StuckCheckPos = transform.position;
                m_StuckSince = Time.time;
                return;
            }
            if ((transform.position - m_StuckCheckPos).sqrMagnitude > 0.01f)
            {
                m_StuckCheckPos = transform.position;
                m_StuckSince = Time.time;
                return;
            }
            if (Time.time - m_StuckSince > stuckTime)
            {
                m_StuckSince = -1f;
                if (m_State == State.Patrol && m_Patrol.Count > 0)
                    m_WaypointIndex = (m_WaypointIndex + 1) % m_Patrol.Count;
                else if (m_State == State.Investigate)
                    m_State = State.Patrol;
            }
        }
    }
}