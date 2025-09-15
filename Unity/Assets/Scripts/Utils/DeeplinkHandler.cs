using System;
using Managers;
using UnityEngine;

namespace Utils
{
    public class DeepLinkHandler : MonoBehaviour
    {
        private bool isHandlingDeeplink = false;
        
        private void Awake()
        {
            Application.deepLinkActivated += OnDeepLinkActivated;
            if (!string.IsNullOrEmpty(Application.absoluteURL))
            {
                OnDeepLinkActivated(Application.absoluteURL);
            }
        }

        /// <summary>
        /// This will also be called from the StoreController when the user returns from the store. Needs to be public
        /// </summary>
        /// <param name="url"></param>
        public void OnDeepLinkActivated(string url)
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