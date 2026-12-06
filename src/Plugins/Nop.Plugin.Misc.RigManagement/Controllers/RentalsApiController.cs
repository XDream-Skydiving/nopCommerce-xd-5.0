using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Plugin.Misc.RigManagement.Entities.Authentication;
using Nop.Plugin.Misc.RigManagement.Entities.RentalsApi;
using Nop.Plugin.Misc.RigManagement.Services;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Controllers
{
    [AllowAnonymous]
    public class RentalsApiController : BaseAdminController
    {
        private readonly IRigManagementService _rigManagementService;

        public RentalsApiController(IRigManagementService rigManagementService)
        {
            _rigManagementService = rigManagementService;
        }

        [HttpPost]
        [Route("admin/rentals/api/login")]
        public virtual async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var attemptLogin = await _rigManagementService.LoginAsync(request);
            return Ok(attemptLogin);
        }

        [HttpPost]
        [Route("admin/rentals/api/register")]
        public virtual async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var attemptRegistration = await _rigManagementService.RegisterAsync(request);
            return Ok(attemptRegistration);
        }

        [HttpPost]
        [Route("admin/rentals/api/sso")]
        public virtual async Task<IActionResult> Sso([FromBody] SsoRequest request)
        {
            var attemptSso = await _rigManagementService.Sso(request);
            return Ok(attemptSso);
        }

        [HttpPost]
        [Route("admin/rentals/api/my-account")]
        public virtual async Task<IActionResult> MyAccount([FromBody] MyAccountRequest request)
        {
            var attemptFetchMyAccount = await _rigManagementService.FetchMyAccount(request);
            return Ok(attemptFetchMyAccount);
        }

        [HttpPost]
        [Route("admin/rentals/api/process-stripe-payment")]
        public virtual async Task<IActionResult> ProcessStripePayment([FromBody] ProcessStripePaymentRequest request)
        {
            await _rigManagementService.ProcessStripePayment(request);
            return Ok();
        }

        [HttpPost]
        [Route("admin/rentals/api/funds-config")]
        public virtual async Task<IActionResult> FundsConfig([FromBody] FundsConfigRequest request)
        {
            var attemptFetchFundsConfig = await _rigManagementService.FetchFundsConfig(request);
            return Ok(attemptFetchFundsConfig);
        }

        [HttpPost]
        [Route("admin/rentals/api/jumper/rigs")]
        public virtual async Task<IActionResult> JumperRigs([FromBody] JumperRigsRequest request)
        {
            var attemptFetchJumperRigs = await _rigManagementService.FetchJumperRigs(request);
            return Ok(attemptFetchJumperRigs);
        }

        [HttpPost]
        [Route("admin/rentals/api/packer/rigs")]
        public virtual async Task<IActionResult> PackerRigs([FromBody] PackerRigsRequest request)
        {
            var attemptFetchPackerRigs = await _rigManagementService.FetchPackerRigs(request);
            return Ok(attemptFetchPackerRigs);
        }

        [HttpPost]
        [Route("admin/rentals/api/jumper/checkout-rig")]
        public virtual async Task<IActionResult> JumperCheckoutRig([FromBody] JumperCheckoutRigRequest request)
        {
            var attemptCheckoutRig = await _rigManagementService.JumperCheckoutRig(request);
            return Ok(attemptCheckoutRig);
        }

        [HttpPost]
        [Route("admin/rentals/api/jumper/checkin-rig")]
        public virtual async Task<IActionResult> JumperCheckinRig([FromBody] JumperCheckinRigRequest request)
        {
            var attemptCheckinRig = await _rigManagementService.JumperCheckinRig(request);
            return Ok(attemptCheckinRig);
        }

        [HttpPost]
        [Route("admin/rentals/api/jumper/cancel-rig")]
        public virtual async Task<IActionResult> JumperCancelRig([FromBody] JumperCheckinRigRequest request)
        {
            var attemptCancelRig = await _rigManagementService.JumperCancelRig(request);
            return Ok(attemptCancelRig);
        }

        [HttpPost]
        [Route("admin/rentals/api/packer/checkout-rig")]
        public virtual async Task<IActionResult> PackerCheckoutRig([FromBody] PackerCheckoutRigRequest request)
        {
            var attemptCheckoutRig = await _rigManagementService.PackerCheckoutRig(request);
            return Ok(attemptCheckoutRig);
        }

        [HttpPost]
        [Route("admin/rentals/api/packer/checkin-rig")]
        public virtual async Task<IActionResult> PackerCheckinRig([FromBody] PackerCheckinRigRequest request)
        {
            var attemptCheckinRig = await _rigManagementService.PackerCheckinRig(request);
            return Ok(attemptCheckinRig);
        }

    }
}