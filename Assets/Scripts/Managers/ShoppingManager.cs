using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Utils;

namespace Managers
{
    public class ShoppingManager : Singleton<ShoppingManager>
    {
        [SerializeField] private StoreConfig storeConfig;

        public async void OpenStore(string productId)
        {
            try
            {
                var encodedPayload = await PrepareEncodedPayload(productId);
                if (string.IsNullOrEmpty(encodedPayload))
                {
                    Debug.LogError("[ShoppingManager] Encoded payload is empty. Aborting.");
                    return;
                }

                var fullUrl = $"{storeConfig.storeBaseUrl}?product={productId}&encodedPayload={encodedPayload}&returnUrl={storeConfig.returnUrl}";
                Debug.Log($"[ShoppingManager] Opening: {fullUrl}");

                Application.OpenURL(fullUrl);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ShoppingManager] Failed to open store: {ex.Message}");
            }
        }
        
        private async Task<string> PrepareEncodedPayload(string productId)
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
            var payloadResponse = JsonUtility.FromJson<EncodedPayloadResponse>(responseJson);
            return payloadResponse?.encodedPayload;
        }
        
        [Serializable]
        private class ProductRequest
        {
            public string product;
        }

        [Serializable]
        private class EncodedPayloadResponse
        {
            public string encodedPayload;
        }
    }
}
