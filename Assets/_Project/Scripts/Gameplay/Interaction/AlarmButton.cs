using Unity.Netcode;
using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>Alarmknopf (unter dem Schalter) bzw. Alarm-Panel im Wachraum zum Zurücksetzen.</summary>
    public class AlarmButton : Interactable
    {
        [SerializeField] AlarmSystem alarm;
        [SerializeField] bool canReset;

        public override bool IsAvailable => alarm != null && (!alarm.IsActive || canReset);

        public override string Prompt
        {
            get
            {
                if (alarm == null) return "";
                if (alarm.IsActive) return canReset ? $"{displayName}: Alarm ausschalten" : "";
                return $"{displayName}: Alarm auslösen";
            }
        }

        protected override void OnInteractServer(ulong clientId, NetworkObject player)
        {
            alarm.SetActiveServer(!alarm.IsActive);
        }
    }
}
