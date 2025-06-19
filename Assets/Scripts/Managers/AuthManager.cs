using System;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Utils;
using Utils.EventManager;
using AuthenticationException = Unity.Services.Authentication.AuthenticationException;

namespace Managers
{
    public class AuthManager : Singleton<AuthManager>, ISystem
    {
        [Header("UI events")] 
        [SerializeField] private EventKey showLogin;
        [SerializeField] private EventKey showShop;
        [SerializeField] private EventKey showPlayerId;
        [SerializeField] private EventKey showThankYouPopup;
        
        public bool IsSignedIn => AuthenticationService.Instance.IsSignedIn;
        public string PlayerId => AuthenticationService.Instance.PlayerId;
        public string AccessToken => AuthenticationService.Instance.AccessToken;
        
        //For now to keep things easy. We might need to save this somewhere persistent later to avoid 
        //showing thanks after every purchase.
        public bool PurchaseCompleted { get; set; }

        public void Initialize()
        {
            Debug.Log("[AuthManager] AuthManager initialized.");
        }

        public void Shutdown()
        {
            Debug.Log("[AuthManager] Shutting down AuthManager...");
        }
        
        private async void Start()
        {
            try
            {
                await SignInAsync();
            }
            catch (Exception e)
            {
                Debug.LogError($"[AuthManager] Error during sign-in: {e.Message}");
                EventManager.Instance.RaiseEvent(showLogin);
            }
        }
        
        public async Task SignInAsync()
        {
            try
            {
                await InitializeAndSignInAsync();
            }
            catch
            {
                Debug.LogError("[AuthManager] Failed to initialize and sign in.");
                EventManager.Instance.RaiseEvent(showLogin);
            }
        }

        private async Task InitializeAndSignInAsync()
        {
            try
            {
                await UnityServices.InitializeAsync();

                await SignInCachedUserAsync();
            }
            catch (Exception e)
            {
                Debug.LogError($"[AuthManager] Initialization failed: {e}");
            }
        }

        private async Task SignInCachedUserAsync()
        {
            if (!AuthenticationService.Instance.SessionTokenExists)
            {
                Debug.Log("[AuthManager] No cached session token. Skipping sign-in.");
                EventManager.Instance.RaiseEvent(showLogin);
                return;
            }

            await SignInAnonymouslyAsync();
        }

        private void OnLoginSuccess()
        {
            EventManager.Instance.RaiseEvent(showShop);
            EventManager.Instance.RaiseEvent(showPlayerId, AuthenticationService.Instance.PlayerId);
            
            OnShowThanksYouPopup();
            
            EconomyManager.Instance.Fetch();
        }
        
        public void OnShowThanksYouPopup()
        {
            if (!PurchaseCompleted) return;
            
            EventManager.Instance.RaiseEvent(showThankYouPopup);
            PurchaseCompleted = false;
        }

        public async Task SignInAnonymouslyAsync()
        {
            try
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
                Debug.Log("Sign in anonymously succeeded!");
                
                Debug.Log($"PlayerID: {AuthenticationService.Instance.PlayerId}");
                
                OnLoginSuccess();
            }
            catch (AuthenticationException ex)
            {
                // Compare error code to AuthenticationErrorCodes
                // Notify the player with the proper error message
                Debug.LogException(ex);
            }
            catch (RequestFailedException ex)
            {
                // Compare error code to CommonErrorCodes
                // Notify the player with the proper error message
                Debug.LogException(ex);
            }
        }

        public void SignOutAsync(bool clearCache)
        {
            AuthenticationService.Instance.SignOut(clearCache);
            AuthenticationService.Instance.ClearSessionToken();
        }
    }
}