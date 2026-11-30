using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Mockup-Tür: öffnet sich automatisch, sobald ein Spieler (CharacterController) in der Nähe ist.
    /// Rein lokal, aber deterministisch, weil die Spielerpositionen ohnehin synchronisiert werden – alle
    /// Clients sehen die Tür also gleich. Platzhalter: später durch eine server-autoritative Tür
    /// (NetworkVariable "offen/abgeschlossen", Interaktion per RPC) ersetzen.
    /// </summary>
    public class AutoDoor : MonoBehaviour
    {
        public enum Mode { Slide, Swing }

        [SerializeField] Mode mode = Mode.Slide;
        [SerializeField] Transform[] leaves;
        [Tooltip("Slide: lokaler Versatz pro Flügel. Swing: x = Öffnungswinkel in Grad (Vorzeichen = Richtung).")]
        [SerializeField] Vector3[] openOffsets;
        [SerializeField] float triggerRadius = 2.5f;
        [SerializeField] float speed = 3f;

        Vector3[] m_ClosedPos;
        Quaternion[] m_ClosedRot;
        float m_Open;        // 0 = zu, 1 = offen
        float m_NextCheck;
        bool m_WantOpen;

        void Awake()
        {
            m_ClosedPos = new Vector3[leaves.Length];
            m_ClosedRot = new Quaternion[leaves.Length];
            for (int i = 0; i < leaves.Length; i++)
            {
                m_ClosedPos[i] = leaves[i].localPosition;
                m_ClosedRot[i] = leaves[i].localRotation;
            }
        }

        void Update()
        {
            if (Time.time >= m_NextCheck)
            {
                m_NextCheck = Time.time + 0.15f;
                m_WantOpen = false;
                // Direkter Abstandscheck gegen alle Spieler (max. 8) – robuster als OverlapSphere,
                // deren Puffer sonst mit Wänden/Boden volläuft.
                float r2 = triggerRadius * triggerRadius;
                foreach (var cc in FindObjectsByType<CharacterController>(FindObjectsSortMode.None))
                    if ((cc.bounds.center - transform.position).sqrMagnitude < r2) { m_WantOpen = true; break; }
            }

            float target = m_WantOpen ? 1f : 0f;
            if (Mathf.Approximately(m_Open, target)) return;
            m_Open = Mathf.MoveTowards(m_Open, target, speed * Time.deltaTime);
            float t = Mathf.SmoothStep(0f, 1f, m_Open);

            for (int i = 0; i < leaves.Length; i++)
            {
                var off = i < openOffsets.Length ? openOffsets[i] : Vector3.zero;
                if (mode == Mode.Slide)
                    leaves[i].localPosition = m_ClosedPos[i] + off * t;
                else
                    leaves[i].localRotation = m_ClosedRot[i] * Quaternion.Euler(0f, off.x * t, 0f);
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, triggerRadius);
        }
    }
}
