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
        [SerializeField] private string currencyId = "COINS";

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

        private async Task RefreshCurrencyBalanceAsync()
        {
            try
            {
                var balances = await EconomyService.Instance.PlayerBalances.GetBalancesAsync();

                foreach (var balance in balances.Balances)
                {
                    if (balance.CurrencyId != currencyId) continue;
                    
                    Debug.Log($"[EconomyManager] Currency '{currencyId}' balance: {balance.Balance}");
                    economyUpdateEvent.Raise(balance.Balance);
                    return;
                }

                Debug.LogWarning($"[EconomyManager] Currency '{currencyId}' not found in player balances.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[EconomyManager] Failed to fetch balances: {ex.Message}");
            }
        }

        public void RequestBalanceRefresh()
        {
            _ = RefreshCurrencyBalanceAsync();
        }
    }
}