using Nop.Services.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Xero.NetStandard.OAuth2.Token;
using Xero.NetStandard.OAuth2.Models;
using System.Collections.Generic;

namespace Nop.Plugin.Misc.RigManagement.Models.Xero
{
    //TODO: Implement for NOP storage

    /// <summary>
    /// Manager for storing and loading token data from the NOP database
    /// </summary>
    public sealed class NOPStorageTokenIO : ITokenIO
    {
        private readonly ISettingService _settingService;

        // Singleton
        //private static NOPStorageTokenIO _instance;
        //private static readonly object Lock = new object();

        /// <summary>
        /// Thread safe instance retrieval
        /// </summary>
        //public static NOPStorageTokenIO Instance(ISettingService settingService)
        //{
        //    lock (Lock) return _instance ??= new NOPStorageTokenIO(settingService);
        //}

        // Prevent object being instantiated outside of class
        public NOPStorageTokenIO(ISettingService settingService)
        {
            _settingService = settingService;
        }

        /// <summary>
        /// Check if a stored token exists if so, return saved token otherwise, instantiate a new token
        /// </summary>
        /// <returns>Returns a Xero OAuth2 Token</returns>
        public async Task<XeroOAuth2Token> GetTokenAsync()
        {
            var xeroSettings = await _settingService.LoadSettingAsync<XeroSettings>();

            if (xeroSettings != null && !string.IsNullOrEmpty(xeroSettings.AccessToken))
            {
                return new XeroOAuth2Token
                {
                    AccessToken = xeroSettings.AccessToken,
                    RefreshToken = xeroSettings.RefreshToken,
                    ExpiresAtUtc = xeroSettings.AccessTokenExpiry,
                    Tenants = new List<Tenant>() { new Tenant { TenantId = Guid.Parse(xeroSettings.TenantId) } }
                };
            }

            return new XeroOAuth2Token();
        }

        /// <summary>
        /// Save token contents to settings
        /// </summary>
        /// <param name="xeroToken">Xero OAuth2 token to save</param>
        public async Task StoreTokenAsync(XeroOAuth2Token xeroToken)
        {
            var xeroSettings = new XeroSettings
            {
                AccessToken = xeroToken.AccessToken,
                RefreshToken = xeroToken.RefreshToken,
                AccessTokenExpiry = xeroToken.ExpiresAtUtc,
                TenantId = xeroToken.Tenants.First().TenantId.ToString()
            };

            await _settingService.SaveSettingAsync(xeroSettings);
        }

        /// <summary>
        /// Destroy stored token data
        /// </summary>
        public async Task DestroyTokenAsync()
        {
            var xeroSettings = new XeroSettings
            {
                AccessToken = null,
                RefreshToken = null,
                AccessTokenExpiry = DateTime.MinValue
            };

            await _settingService.SaveSettingAsync(xeroSettings);
        }

        /// <summary>
        /// Get a valid tenant id associated with stored xero OAuth2 token
        /// </summary>
        /// <returns>Returns a valid tenant id</returns>
        public async Task<string> GetTenantIdAsync()
        {
            var xeroToken = await GetTokenAsync();
            string tenantId = null;

            if (xeroToken.AccessToken != null && xeroToken.Tenants.Any())
            {
                tenantId = xeroToken.Tenants.First().TenantId.ToString();
            }

            return tenantId;
        }

        /// <summary>
        /// Save tenant id to settings
        /// <param name="tenantId">Tenant Id to store</param>
        /// </summary>
        public async Task StoreTenantIdAsync(string tenantId)
        {
            var xeroSettings = await _settingService.LoadSettingAsync<XeroSettings>();
            xeroSettings.TenantId = tenantId;
            await _settingService.SaveSettingAsync(xeroSettings);
        }

        /// <summary>
        /// Check if stored token exists
        /// </summary>
        /// <returns>Returns boolean specify if stored token exists</returns>
        public async Task<bool> TokenExistsAsync()
        {
            var xeroSettings = await _settingService.LoadSettingAsync<XeroSettings>();
            return xeroSettings != null && !string.IsNullOrEmpty(xeroSettings.AccessToken);
        }

        /// <summary>
        /// Delete tenant id from settings
        /// </summary>
        public async Task DestroyTenantIdAsync()
        {
            var xeroSettings = await _settingService.LoadSettingAsync<XeroSettings>();
            xeroSettings.TenantId = null;
            await _settingService.SaveSettingAsync(xeroSettings);
        }
    }

}

