using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>Leichtes Schwingen (Fahnen, Schilder, Pflanzen im Wind).</summary>
    public class Sway : MonoBehaviour
    {
        [SerializeField] Vector3 axis = Vector3.forward;
        [SerializeField] float amplitude = 4f;
        [SerializeField] float frequency = 0.6f;

        Quaternion m_Base;
        float m_Phase;

        void Awake()
        {
            m_Base = transform.localRotation;
            m_Phase = transform.position.x * 0.37f + transform.position.z * 0.21f;
        }

        void Update()
        {
            float a = amplitude * (Mathf.Sin(Time.time * frequency * 6.283f + m_Phase) * 0.7f
                                   + Mathf.Sin(Time.time * frequency * 2.1f * 6.283f + m_Phase) * 0.3f);
            transform.localRotation = m_Base * Quaternion.AngleAxis(a, axis);
        }
    }
}
