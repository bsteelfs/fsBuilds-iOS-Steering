using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Economy;
using UnityEngine;
using Utils;
using Utils.EventManager;

namespace Managers
{
    public class EconomyManager : Singleton<EconomyManager>, ISystem
    {
        [SerializeField] private EventKey economyUpdateEvent;
        [SerializeField] private EventKey playerBalanceDeltaEvent;
        [SerializeField] private string currencyId = "COINS";
        
        private int lastKnownBalance = 0;

        public void Initialize()
        {
            Debug.Log("[EconomyManager] Initializing EconomyManager...");
        }

        public void Shutdown()
        {
            Debug.Log("[EconomyManager] Shutting down EconomyManager...");
        }
        
        public async void Fetch()
        {
            try
            {
                if (!AuthenticationService.Instance.IsSignedIn)
                {
                    Debug.LogWarning("[EconomyManager] Player not signed in. Cannot fetch balance.");
                    return;
                }
                
                await InitializeEconomyAsync();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[EconomyManager] Initialization failed: {ex.Message}");
            }
        }

        private async Task InitializeEconomyAsync()
        {
            try
            {
                if (!UnityServices.State.Equals(ServicesInitializationState.Initialized))
                {
                    await UnityServices.InitializeAsync();
                }

                if (!AuthManager.Instance.IsSignedIn)
                {
                    Debug.LogWarning("[EconomyManager] Player not signed in. Cannot fetch balance.");
                    return;
                }

                await RefreshCurrencyBalanceAsync();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[EconomyManager] Error initializing Economy: {ex.Message}");
            }
        }

        private async Task RefreshCurrencyBalanceAsync(bool forceRefresh = false)
        {
            try
            {
                var balances = await EconomyService.Instance.PlayerBalances.GetBalancesAsync();

                foreach (var balance in balances.Balances)
                {
                    if (balance.CurrencyId != currencyId) continue;

                    var current = balance.Balance;
                    Debug.Log($"[EconomyManager] Current '{currencyId}' balance: {current}");

                    // Compare and raise delta if applicable
                    if (lastKnownBalance >= 0)
                    {
                        var delta = current - lastKnownBalance;
                        if (delta > 0 && forceRefresh)
                        {
                            Debug.Log($"[EconomyManager] Balance increased by {delta}. Raising delta event.");
                            playerBalanceDeltaEvent.Raise(delta);
                        }
                        else if (delta == 0 && !forceRefresh)
                        {
                            Debug.Log("[EconomyManager] Balance unchanged. Skipping delta.");
                        }
                    }

                    lastKnownBalance = (int)current;
                    economyUpdateEvent.Raise(lastKnownBalance);
                    return;
                }

                Debug.LogWarning($"[EconomyManager] Currency '{currencyId}' not found in balances.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[EconomyManager] Failed to fetch balances: {ex.Message}");
            }
        }

        public async Task PollUntilBalanceChangesAsync(int timeoutMs = 8000)
        {
            var startingBalance = lastKnownBalance;

            var start = DateTime.UtcNow;
            
            while ((DateTime.UtcNow - start).TotalMilliseconds < timeoutMs)
            {
                await Task.Delay(500);
                await RefreshCurrencyBalanceAsync(true);

                if (lastKnownBalance > startingBalance)
                    return;
            }

            Debug.LogWarning("[EconomyManager] Timeout: No balance change detected.");
        }
    }
}