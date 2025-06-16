using UnityEngine;
using Utils;

namespace Managers
{
    public class ShoppingManager : Singleton<ShoppingManager>
    {
        [SerializeField] private StoreConfig storeConfig;

        public void OpenStore(string productId)
        {
            var userId = GetUserId();

            var fullUrl = $"{storeConfig.storeBaseUrl}?product={productId}&userId={userId}&returnUrl={storeConfig.returnUrl}";
            Debug.Log($"[ShoppingManager] Opening: {fullUrl}");

            Application.OpenURL(fullUrl);
        }

        private string GetUserId()
        {
            return AuthManager.Instance.PlayerId;
        }
    }
}
