using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>Dreht sich dauerhaft (Deckenventilator, Lüfter auf dem Dach, Windrad …).</summary>
    public class Spinner : MonoBehaviour
    {
        [SerializeField] Vector3 axis = Vector3.up;
        [SerializeField] float degreesPerSecond = 180f;

        void Update() => transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.Self);
    }
}
