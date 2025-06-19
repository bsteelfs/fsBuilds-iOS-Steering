using UnityEngine;
using Utils;

namespace Managers
{
    public class ShoppingManager : Singleton<ShoppingManager>
    {
        [SerializeField] private StoreConfig storeConfig;

        public void OpenStore(string productId)
        {
            var accessToken = AuthManager.Instance.AccessToken;

            var fullUrl = $"{storeConfig.storeBaseUrl}?product={productId}&token={accessToken}&returnUrl={storeConfig.returnUrl}";
            Debug.Log($"[ShoppingManager] Opening: {fullUrl}");

            Application.OpenURL(fullUrl);
        }
    }
}
