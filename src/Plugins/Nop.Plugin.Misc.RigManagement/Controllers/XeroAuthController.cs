using Nop.Plugin.Misc.RigManagement.Services;
using Nop.Web.Framework.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nop.Services.Messages;
using Xero.NetStandard.OAuth2.Client;
using Xero.NetStandard.OAuth2.Config;
using Xero.NetStandard.OAuth2.Model.PayrollAu;
using Xero.NetStandard.OAuth2.Token;
using Nop.Plugin.Misc.RigManagement.Models.Xero;
using System.Text.Json;
using NUglify.Html;
//using StackExchange.Profiling.Internal;
//using Microsoft.IdentityModel.Tokens;

namespace Nop.Plugin.Misc.RigManagement.Controllers
{
    public abstract class BaseXeroOAuth2Controller : Controller
    {
        protected readonly ITokenIO _tokenIO;
        protected readonly IOptions<XeroConfiguration> _xeroConfig;
        
        protected XeroOAuth2Token XeroToken => GetXeroOAuth2TokenAsync().Result;
        protected string TenantId => _tokenIO.GetTenantIdAsync().Result;

        protected BaseXeroOAuth2Controller(IOptions<XeroConfiguration> xeroConfig, 
            ITokenIO tokenIO)
        {
            _xeroConfig = xeroConfig;
            _tokenIO = tokenIO;
        }

        /// <summary>
        /// Retrieve a valid Xero OAuth2 token
        /// </summary>
        /// <returns>Returns a valid Xero OAuth2 token</returns>
        private async Task<XeroOAuth2Token> GetXeroOAuth2TokenAsync()
        {
            var xeroToken = await _tokenIO.GetTokenAsync();
            var utcTimeNow = DateTime.UtcNow;

            if (utcTimeNow > xeroToken.ExpiresAtUtc)
            {
                var client = new XeroClient(_xeroConfig.Value);
                xeroToken = (XeroOAuth2Token)await client.RefreshAccessTokenAsync(xeroToken);
                await _tokenIO.StoreTokenAsync(xeroToken);
            }

            return xeroToken;
        }
    }

    public class XeroAuthController : BaseXeroOAuth2Controller
    {

        private readonly IRigManagementService _rigManagementService;
        private readonly IXeroRentalSyncService _xeroRentalSyncService;

        //private readonly IXeroAPIService _xeroAPIService;
        //protected readonly ITokenIO _tokenIO;

        private const string StateFilePath = "./state.json";

        private readonly XeroClient _client;

        public XeroAuthController(IOptions<XeroConfiguration> xeroConfig,
            IRigManagementService rigManagementService,
            //IXeroAPIService xeroAPIService,
            ITokenIO tokenIO,
            IXeroRentalSyncService xeroRentalSyncService) : base(xeroConfig, tokenIO)
        {
            _client = new XeroClient(xeroConfig.Value);
            _rigManagementService = rigManagementService;
            _xeroRentalSyncService = xeroRentalSyncService;

            //_xeroAPIService = xeroAPIService;
            //_tokenIO = tokenIO;
        }

        //GET /Authorization
        /// <summary>
        /// Generate random guid for site security
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var clientState = Guid.NewGuid().ToString();
            StoreState(clientState);

            return Redirect(_client.BuildLoginUri(clientState));
        }

        // GET /Authorization/Callback
        /// <summary>
        /// Callback validating returned data to prevent cross site forgey attacks
        /// </summary>
        /// <param name="code">Returned code</param>
        /// <param name="state">Returned state</param>
        /// <returns>Redirect to organisations page</returns>
        public async Task<IActionResult> Callback(string code, string state)
        {
            var clientState = GetCurrentState();
            if (state != clientState)
            {
                return Content("Cross site forgery attack detected!");
            }

            var xeroToken = (XeroOAuth2Token)await _client.RequestAccessTokenAsync(code);

            if (xeroToken.IdToken != null && !JwtUtils.validateIdToken(xeroToken.IdToken, _xeroConfig.Value.ClientId))
            {
                return Content("ID token is not valid");
            }

            if (xeroToken.AccessToken != null && !JwtUtils.validateAccessToken(xeroToken.AccessToken))
            {
                return Content("Access token is not valid");
            }

            await _tokenIO.StoreTokenAsync(xeroToken);
            return RedirectToAction("Index", "Admin");
        }

        ////For testing
        //public async Task<IActionResult> GetTenantId()
        //{
        //    var id = await _tokenIO.GetTenantIdAsync();
        //    return Ok(id);
        //}

        public async Task<IActionResult> Sync()
        {
            var result = await _xeroRentalSyncService.SyncRentalInvoices(DateTime.MinValue);
            return Ok(result);
        }

        /// <summary>
        /// Disconnect org connections to sample app. Destroys token
        /// <para>GET /Authorization/Disconnect</para>
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Disconnect()
        {
            await _client.DeleteConnectionAsync(XeroToken, XeroToken.Tenants[0]);
            await _tokenIO.DestroyTokenAsync();

            return RedirectToAction("Index", "Admin");
        }

        /// <summary>
        /// Revoke Xero OAuth2 token
        ///<para>GET: /Authorization/Revoke</para>
        /// </summary>
        /// <returns>Redirect to home page</returns>
        public async Task<IActionResult> Revoke()
        {
            await _client.RevokeAccessTokenAsync(XeroToken);
            await _tokenIO.DestroyTokenAsync();

            return RedirectToAction("Index", "Admin");
        }

        /// <summary>
        /// Save state value to disk
        /// </summary>
        /// <param name="state">State data to save</param>
        private void StoreState(string state)
        {
            var serializedState = JsonSerializer.Serialize(new State { state = state });
            System.IO.File.WriteAllText(StateFilePath, serializedState);
        }

        /// <summary>
        /// Get current state from disk
        /// </summary>
        /// <returns>Returns state from disk if exists, otherwise returns null</returns>
        private string GetCurrentState()
        {
            if (System.IO.File.Exists(StateFilePath))
            {
                var serializeState = System.IO.File.ReadAllText(StateFilePath);
                return JsonSerializer.Deserialize<State>(serializeState)?.state;
            }

            return null;
        }

    }

    internal class State
    {
        public string state { get; set; }
    }

}
