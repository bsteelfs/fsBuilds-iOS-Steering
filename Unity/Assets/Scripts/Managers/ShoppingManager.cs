using System;
using System.Text;
using System.Threading.Tasks;
using Providers;
using UnityEngine;
using UnityEngine.Networking;
using Utils;

namespace Managers
{
    public class ShoppingManager : Singleton<ShoppingManager>
    {
        [SerializeField] private StoreConfig storeConfig;
        [SerializeField] private ShopConfig shopProviderMode;

        public async void OpenStore(string productId)
        {
            try
            {
                var encodedPayloadResponse = await PrepareEncodedPayload(productId);
                if (encodedPayloadResponse is not { success: true })
                {
                    Debug.LogError("[ShoppingManager] Failed to prepare encoded payload. Aborting.");
                    return;
                }
                if (!encodedPayloadResponse.success)
                {
                    Debug.LogError($"[ShoppingManager] Payload preparation failed: {encodedPayloadResponse.secureKey}");
                    return;
                }
                
                var encodedPayload = UnityWebRequest.EscapeURL(encodedPayloadResponse.securePayload);
                var encodedKey = UnityWebRequest.EscapeURL(encodedPayloadResponse.secureKey);

                var fullUrl = $"{storeConfig.storeBaseUrl}?" +
                              $"product={productId}&" +
                              $"securePayload={encodedPayload}&" +
                              $"secureKey={encodedKey}&" +
                              $"returnUrl={storeConfig.returnUrl}";
                
                Debug.Log($"[ShoppingManager] Opening: {fullUrl}");
                
                OpenShopProvider(fullUrl);
                
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ShoppingManager] Failed to open store: {ex.Message}");
            }
        }

        private void OpenShopProvider(string fullUrl)
        {
            IShopProvider shopProvider;
#if UNITY_EDITOR   
            shopProvider = new WebController();
#elif IOS_SIMULATOR
            shopProvider = new SafariWebViewController();
#elif IOS_DEVICE
            shopProvider = new SafariWebViewController();
#elif ANDROID_CHROMETABS
            shopProvider = new ChromeCustomTabProvider();
#elif ANDROID_WEBVIEW
            shopProvider = new WebViewProvider();
#elif ANDROID_EXTERNALCHROME
            shopProvider = new WebController();
#else
            shopProvider = new WebController();
#endif
            shopProvider.OpenStore(fullUrl);
        }

        private async Task<EncodedPayloadResponse> PrepareEncodedPayload(string productId)
        {
            var unityAccessToken = AuthManager.Instance.AccessToken;
            if (string.IsNullOrEmpty(unityAccessToken))
            {
                Debug.LogError("[ShoppingManager] Unity access token is missing.");
                return null;
            }

            var jsonBody = JsonUtility.ToJson(new ProductRequest { product = productId });

            using var request = new UnityWebRequest(storeConfig.purchaseCreatorEndpoint, "POST");
            var bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", unityAccessToken);

            var operation = request.SendWebRequest();
            while (!operation.isDone)
                await Task.Yield();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[ShoppingManager] Encode request failed: {request.error}");
                return null;
            }

            var responseJson = request.downloadHandler.text;
            
            Debug.Log($"[ShoppingManager] Encode response: {responseJson}");
            
            return JsonUtility.FromJson<EncodedPayloadResponse>(responseJson);
        }
        
        [Serializable]
        private class ProductRequest
        {
            public string product;
        }

        [Serializable]
        private class EncodedPayloadResponse
        {
            public bool success;
            public string securePayload;
            public string secureKey;
        }
    }
}
