using System;
using Managers;
using UnityEngine;

namespace Utils
{
    public class DeepLinkHandler : MonoBehaviour
    {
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

        // private void Update()
        // {
        //     //Check if D key is pressed then trigger deep link for testing
        //     if (Input.GetKeyUp(KeyCode.D))
        //     {
        //         Debug.Log("[DeepLinkHandler] Testing deep link with 'fastspring://shop-return' URL");
        //         CheckDeeplink("fastspring://shop-return");
        //     }
        // }

        private async void CheckDeeplink(string url)
        {
            try
            {
                if (!url.StartsWith("fastspring://shop-return")) return;
            
                Debug.Log("[DeepLinkHandler] Handling FastSpring return URL");
                
                AuthManager.Instance.PurchaseCompleted = true;
                
                if (!AuthManager.Instance.IsSignedIn)
                {
                    Debug.Log("[DeepLinkHandler] Player not signed in, showing login UI");
                    await AuthManager.Instance.SignInAsync();
                }
                else
                {
                    Debug.Log("[DeepLinkHandler] Player signed in, showing thank you popup");
                    AuthManager.Instance.OnShowThanksYouPopup();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[DeepLinkHandler] Error handling deeplink: {e.Message}");
            }
        }
    }
}