using System;
using System.Threading.Tasks;
using Managers;
using UnityEngine;

namespace Utils
{
    public class DeepLinkHandler : MonoBehaviour
    {
        private bool isHandlingDeeplink = false;
        
        private void Awake()
        {
// #if UNITY_ANDROID || UNITY_IOS
        Application.deepLinkActivated += OnDeepLinkActivated;
        // In case the app was launched via deeplink
        if (!string.IsNullOrEmpty(Application.absoluteURL))
        {
            OnDeepLinkActivated(Application.absoluteURL);
        }
// #else
//             // Desktop platforms (Windows/macOS)
//             if (string.IsNullOrEmpty(Application.absoluteURL)) return;
//             
//             Debug.Log("[DeepLinkHandler] Detected absoluteURL: " + Application.absoluteURL);
//             CheckDeeplink(Application.absoluteURL);
// #endif
        }

        private void OnDeepLinkActivated(string url)
        {
            Debug.Log("[DeepLinkHandler] DeepLink activated: " + url);
            CheckDeeplink(url);
        }

        private void Update()
        {
#if UNITY_EDITOR
            //Check if D key is pressed then trigger deep link for testing
            if (Input.GetKeyUp(KeyCode.D))
            {
                Debug.Log("[DeepLinkHandler] Testing deep link with 'fastspring://shop-return' URL");
                CheckDeeplink("fastspring://shop-return?amount=100");
            }
#endif
        }

        private async void CheckDeeplink(string url)
        {
            if (isHandlingDeeplink)
            {
                Debug.LogWarning("[DeepLinkHandler] Already handling a deeplink, skipping.");
                return;
            }

            isHandlingDeeplink = true;

            try
            {
                if (!url.StartsWith("fastspring://shop-return"))
                {
                    isHandlingDeeplink = false;
                    return;
                }

                Debug.Log("[DeepLinkHandler] Handling FastSpring return URL");

                if (!AuthManager.Instance.IsSignedIn)
                {
                    Debug.Log("[DeepLinkHandler] Player not signed in, showing login UI");
                    await AuthManager.Instance.SignInAsync();
                }

                var uri = new Uri(url);
                var queryParams = System.Web.HttpUtility.ParseQueryString(uri.Query);
                var amountStr = queryParams["amount"];

                if (int.TryParse(amountStr, out var amount))
                {
                    Debug.Log($"[DeepLinkHandler] Received purchased amount: {amount}");
                    EconomyManager.Instance.ShowThanksYouPopup(amount);

                    // Espera el polling en el hilo principal
                    await EconomyManager.Instance.PollUntilBalanceChangesAsync(timeoutMs: 60000);
                }
                else
                {
                    Debug.LogWarning("[DeepLinkHandler] Invalid or missing 'amount' parameter.");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[DeepLinkHandler] Error handling deeplink: {e.Message}");
            }
            finally
            {
                isHandlingDeeplink = false;
            }
        }
    }
}