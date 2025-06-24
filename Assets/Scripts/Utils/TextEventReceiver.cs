using TMPro;
using UnityEngine;
using Utils.EventManager;

namespace Utils
{
    public class TextEventReceiver : MonoBehaviour
    {
        [SerializeField] private EventKey eventKey;
        [SerializeField] private TextMeshProUGUI targetText;

        private void Awake()
        {
            if (!Singleton<Managers.EventManager>.IsAlive)
                return;
            
            eventKey?.AddListener(OnEventReceived);
        }

        private void OnDestroy()
        {
            if (Singleton<Managers.EventManager>.IsAlive)
            {
                eventKey?.RemoveListener(OnEventReceived);
            }
        }

        private void OnEventReceived(object payload)
        {
            var text = payload?.ToString() ?? string.Empty;
            targetText.text = text;
        }

        public void RegisterListeners()
        {
            if (eventKey == null || targetText == null)
            {
                Debug.LogError("[TextEventReceiver] EventKey or TargetText is not assigned.");
                return;
            }

            eventKey.AddListener(OnEventReceived);
            Debug.Log($"[TextEventReceiver] Registered listener for event '{eventKey.name}'");
        }

        public void UnregisterListeners()
        {
            if (eventKey == null)
            {
                Debug.LogError("[TextEventReceiver] EventKey is not assigned.");
                return;
            }

            eventKey.RemoveListener(OnEventReceived);
            Debug.Log($"[TextEventReceiver] Unregistered listener for event '{eventKey.name}'");
        }
    }
}
