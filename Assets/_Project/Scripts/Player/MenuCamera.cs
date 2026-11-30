using UnityEngine;

namespace Friendslop.Player
{
    /// <summary>
    /// Kamera fürs Menü / solange kein lokaler Spieler existiert.
    /// Der lokale Spieler schaltet sie beim Spawnen ab und beim Despawnen wieder an.
    /// </summary>
    public class MenuCamera : MonoBehaviour
    {
        static MenuCamera s_Instance;

        void Awake() { s_Instance = this; }
        void OnDestroy() { if (s_Instance == this) s_Instance = null; }

        public static void SetActive(bool active)
        {
            if (s_Instance != null) s_Instance.gameObject.SetActive(active);
        }
    }
}
