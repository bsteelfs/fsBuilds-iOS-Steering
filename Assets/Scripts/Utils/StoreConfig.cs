using UnityEngine;

namespace Utils
{
    [CreateAssetMenu(fileName = "StoreConfig", menuName = "Store/StoreConfig")]
    public class StoreConfig : ScriptableObject
    {
        [Tooltip("Store URL")]
        [SerializeField]
        public string storeBaseUrl = "http://localhost:8080";

        [Tooltip("Deeplink URL for returning to the app after purchase")]
        [SerializeField]
        public string returnUrl = "fastspring://shop-return";
        
        [Tooltip("Backend for preparing the purchase")]
        [SerializeField]
        public string purchaseCreatorEndpoint = "https://c6llkpd9h1.execute-api.us-east-1.amazonaws.com/dev/encode";
    }
}
