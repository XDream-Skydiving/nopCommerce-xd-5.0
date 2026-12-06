using System.Threading.Tasks;
using Xero.NetStandard.OAuth2.Token;

namespace Nop.Plugin.Misc.RigManagement.Models.Xero
{
    /// <summary>
    /// Interface for managing the storage and retrieval of a Xero OAuth2 token
    /// </summary>
    public interface ITokenIO
    {
        /// <summary>
        /// Get stored token
        /// </summary>
        /// <returns>Returns a Xero OAuth2 token</returns>
        Task<XeroOAuth2Token> GetTokenAsync();

        /// <summary>
        /// Store an existing Xero OAuth2 token
        /// <param name="xeroToken">Xero OAuth2 token to store</param>
        /// </summary>
        Task StoreTokenAsync(XeroOAuth2Token xeroToken);

        /// <summary>
        /// Delete the stored Xero OAuth2 token if exists
        /// </summary>
        Task DestroyTokenAsync();

        /// <summary>
        /// Does a stored token exist
        /// </summary>
        /// <returns>Boolean specifying whether a token has been stored</returns>
        Task<bool> TokenExistsAsync();

        /// <summary>
        /// Get tenant id stored in token
        /// </summary>
        /// <returns>Returns a tenant id inside token</returns>
        Task<string> GetTenantIdAsync();

        /// <summary>
        /// Store tenant id
        /// <param name="tenantId">Tenant Id to store</param>
        /// </summary>
        Task StoreTenantIdAsync(string tenantId);

        /// <summary>
        /// Delete the stored Tenant Id if exists
        /// </summary>
        Task DestroyTenantIdAsync();
    }
}
