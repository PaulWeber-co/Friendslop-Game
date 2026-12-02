using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>
    /// Überwachungskamera mit Live-Bild: rendert in eine kleine RenderTexture, die auf den Monitoren im Wachraum
    /// läuft. Spart Leistung, indem nur jeder n-te Frame gerendert wird (versetzt pro Kamera). Schwenkt langsam hin
    /// und her. Ohne Strom (<see cref="BankPower"/>) schwarz.
    /// </summary>
    public class SecurityCameraFeed : MonoBehaviour
    {
        [SerializeField] Camera cam;
        [SerializeField] int frameInterval = 8;
        [SerializeField] int frameOffset;
        [SerializeField] Transform pivot;
        [SerializeField] float panDegrees = 25f;
        [SerializeField] float panSpeed = 0.25f;
        [SerializeField] Renderer led;

        bool m_Powered = true;
        Quaternion m_Base;

        void Awake()
        {
            if (pivot != null) m_Base = pivot.localRotation;
        }

        public void SetPowered(bool on)
        {
            m_Powered = on;
            if (!on && cam != null) cam.enabled = false;
            if (led != null) led.enabled = on;
        }

        void Update()
        {
            if (pivot != null && m_Powered)
                pivot.localRotation = m_Base * Quaternion.Euler(0f, Mathf.Sin(Time.time * panSpeed + frameOffset) * panDegrees, 0f);
            if (cam != null) cam.enabled = m_Powered && (Time.frameCount + frameOffset) % frameInterval == 0;
        }
    }
}
