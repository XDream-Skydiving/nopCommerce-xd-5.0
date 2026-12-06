using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Plugin.Misc.RigManagement.Domain;
using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Plugin.Misc.RigManagement.Entities.RentalsApi;
using Nop.Plugin.Misc.RigManagement.Enums;
using Nop.Plugin.Misc.RigManagement.Models;
using Nop.Plugin.Misc.RigManagement.Models.Popups;
using Nop.Plugin.Misc.RigManagement.Services;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Areas.Admin.Models.Catalog;
using Nop.Web.Areas.Admin.Models.Orders;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Infrastructure;
using Nop.Web.Framework.Mvc.Filters;
using NUglify.Html;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Controllers
{
    [AutoValidateAntiforgeryToken]
    [AuthorizeAdmin]
    public class RigManagementController : BaseAdminController
    {
        public HttpClient httpClient = new HttpClient();
        private readonly IRigManagementService _rigManagementService;
        private static readonly string viewDirectory = "~/Plugins/Misc.RigManagement/Views/";


        public RigManagementController(IRigManagementService rigManagementService)
        {
            _rigManagementService = rigManagementService;
        }

        [Route("admin/rig-management")]
        public virtual async Task<IActionResult> Index()
        {
            var getOverview = await _rigManagementService.GetRigManagementOverviewAsync();

            var viewModel = new RigManagementIndexModel
            {
                //TotalCompleteRigs = getOverview.TotalCompleteRigs,
                TotalRigComponents = getOverview.TotalRigComponents,
                TotalRigs = getOverview.TotalRigs,
                Rigs = getOverview.Rigs
            };

            return View($"{viewDirectory}Index.cshtml", viewModel);
        }

        #region "Customers"


        [Route("Admin/RigManagement/Customers/")]
        public virtual async Task<IActionResult> ListCustomers()
        {
            var viewCustomers = await _rigManagementService.GetViewCustomersAsync();
            return View($"{viewDirectory}Customers/List.cshtml", viewCustomers);
        }

        [CheckPermission(StandardPermission.Customers.CUSTOMERS_VIEW)]
        [Route("Admin/RigManagement/Customers/Edit/{id}/")]
        public virtual async Task<IActionResult> EditCustomer(int id)
        {
            var viewCustomerModel = await _rigManagementService.ViewCustomerAsync(id);

            return View($"{viewDirectory}Customers/Edit.cshtml", viewCustomerModel);
        }

        [HttpPost]
        [FormValueRequired("save-continue")]
        [CheckPermission(StandardPermission.Customers.CUSTOMERS_CREATE_EDIT_DELETE)]
        [Route("Admin/RigManagement/Customers/Edit/{customerId}/")]
        public virtual async Task<IActionResult> EditCustomer(ViewCustomerModel viewCustomerModel, IFormCollection form)
        {
            var resultModel = await _rigManagementService.EditCustomerAsync(viewCustomerModel, form);

            return RedirectToAction("EditCustomer", "RigManagement", new { @id = resultModel.CustomerId });
            //return View($"{viewDirectory}Customers/Edit.cshtml", viewCustomerModel);
        }

        [HttpPost]
        [FormValueRequired("btnFindWiseId")]
        [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
        [Route("Admin/RigManagement/Customers/Edit/{id}/")]
        public virtual async Task<IActionResult> FindWiseId(int id)
        {
            //var customer = await _customerService.GetCustomerByEmailAsync(email);

            var customer = await _rigManagementService.SetWiseIdFromEmail(id);

            //return View($"{viewDirectory}Customers/Edit.cshtml", viewCustomerModel);
            return RedirectToAction("EditCustomer", "RigManagement", new { @id = customer.Id });
        }

        [HttpPost]
        [FormValueRequired("btnSetWiseId")]
        [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
        [Route("Admin/RigManagement/Customers/Edit/{id}/")]
        public virtual async Task<IActionResult> SetWiseId(int id, int wiseId)
        {
            var customer = await _rigManagementService.SetWiseId(id, wiseId);

            //return View($"{viewDirectory}Customers/Edit.cshtml", viewCustomerModel);
            return RedirectToAction("EditCustomer", "RigManagement", new { @id = customer.Id });
        }

        [HttpPost]
        [FormValueRequired("btnSendPayout")]
        [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
        [Route("Admin/RigManagement/Customers/Edit/{id}/")]
        public virtual async Task<IActionResult> SendPayout(int id, double packjobBalance)
        {
            await _rigManagementService.ProcessWisePayout(id, packjobBalance);

            //var viewCustomerModel = await _rigManagementService.ViewCustomerAsync(email);
            //viewCustomerModel.Email = $"ID: {result.balanceTransactionId} / status: {result.status} / errorCode: {result.errorCode}";

            //return View($"{viewDirectory}Customers/Edit.cshtml", viewCustomerModel);
            return RedirectToAction("EditCustomer", "RigManagement", new { @id = id });
        }

        [HttpPost]
        [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
        [Route("Admin/RigManagement/Customers/ConfirmPayout/")]
        public virtual async Task<IActionResult> ConfirmPayout(int customerId, int btnConfirmPayout, int txid)
        {
            await _rigManagementService.CompletePayout(txid);

            return RedirectToAction("EditCustomer", "RigManagement", new { @id = customerId });
        }

        [HttpPost]
        [CheckPermission(StandardPermission.Configuration.MANAGE_PAYMENT_METHODS)]
        [Route("Admin/RigManagement/Customers/AddCustomerRentalTransaction/")]
        public virtual async Task<IActionResult> AddCustomerRentalTransaction(string email, int rigId) // IFormCollection form)
        {
            var response = await _rigManagementService.AddCustomerRentalTransaction(email, rigId);

            return RedirectToAction("EditCustomer", "RigManagement", new { @email = email });
            //return RedirectToAction("EditCustomer", "RigManagement", new { @id = id });
        }

        //[Route("WiseWebhook")]
        //public virtual async Task<IActionResult> WiseWebhookGet()
        //{
        //    //Just for setting up the webhook
        //    return Json(new { success = true });
        //}

        //[IgnoreAntiforgeryToken]
        //[HttpPost]
        //[Route("WiseWebhook")]
        //public virtual async Task<IActionResult> WiseWebhookPost()
        //{
        //    var i = await _rigManagementService.WiseWebhook(Request);

        //    //TODO: vary response based on success
        //    return Json(new { success = true });
        //}

        #endregion

        #region "Rigs"

        [Route("Admin/RigManagement/Rig/List")]
        public virtual async Task<IActionResult> ListRigs()
        {
            var viewModel = new ViewRigsModel
            {
                Sold = "No",
                OwnerType = (int)OwnerType.XDream,
            };

            viewModel.Rigs = await _rigManagementService.GetViewRigsAsync(viewModel);

            return View($"{viewDirectory}Rigs/List.cshtml", viewModel);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Rig/List")]        
        public virtual async Task<IActionResult> ListRigs(ViewRigsModel viewModel)
        {
            viewModel.Rigs = await _rigManagementService.GetViewRigsAsync(viewModel);

            return View($"{viewDirectory}Rigs/List.cshtml", viewModel);
        }

        [Route("Admin/RigManagement/Rig/Edit/{rigId}/{availableComponentType?}")]
        public virtual async Task<IActionResult> EditRig(int rigId, int availableComponentType)
        {
            var viewRigViewModel = await _rigManagementService.ViewRigAsync(rigId, availableComponentType);
            return View($"{viewDirectory}Rigs/Edit.cshtml", viewRigViewModel);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Rig/Edit/{rigId}")]
        [Route("Admin/RigManagement/Rig/Edit/{rigId}/{availableComponentType?}")]
        public virtual async Task<IActionResult> EditRig(int rigId, ViewRigModel model)
        {
            var updateRigViewModel = await _rigManagementService.UpdateRigAsync(rigId, model);

            ViewBag.Notification = updateRigViewModel.Notification;
            ViewBag.NotificationLevel = updateRigViewModel.NotificationLevel;

            return RedirectToAction("EditRig", "RigManagement", new { @rigId = rigId });
            //return View($"{viewDirectory}Rigs/Edit.cshtml", model);
        }

        [Route("Admin/RigManagement/Rig/Add/")]
        public virtual IActionResult AddRig()
        {
            return View($"{viewDirectory}Rigs/Create.cshtml", new ViewRigModel());
        }

        [HttpPost]
        [Route("Admin/RigManagement/Rig/Add/")]
        public virtual async Task<IActionResult> AddRig(AddRigModel model)
        {
            var newRig = await _rigManagementService.AddRigAsync(model);

            //ViewBag.Notification = addNewRigResponse.Notification;
            //ViewBag.NotificationLevel = addNewRigResponse.NotificationLevel;

            return RedirectToAction("EditRig", "RigManagement", new { @rigId = newRig.Id });
            //return View($"{viewDirectory}Rigs/Create.cshtml");
        }

        #endregion

        #region "Rig Components"

        [Route("Admin/RigManagement/Component/List")]
        public virtual async Task<IActionResult> ListRigComponents()
        {
            var viewModel = new ViewRigComponentsModel
            {
                Sold = "No",
                OwnerType = (int)OwnerType.XDream,
                Deleted = "No"
            };

            viewModel.RigComponents = await _rigManagementService.GetViewRigComponentsAsync(viewModel);

            return View($"{viewDirectory}RigComponents/List.cshtml", viewModel);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Component/List")]
        public virtual async Task<IActionResult> ListRigComponents(ViewRigComponentsModel model)
        {
            var viewRigComponents = await _rigManagementService.GetViewRigComponentsAsync(model);
            model.RigComponents = viewRigComponents;

            if (!string.IsNullOrEmpty(model.GoDirectlyToSN) && model.RigComponents.Count == 1)
            {
                return RedirectToAction("EditRigComponent", "RigManagement", new { rigComponentId = model.RigComponents[0].ComponentId });
            }

            return View($"{viewDirectory}RigComponents/List.cshtml", model);
        }

        [Route("Admin/RigManagement/Component/Edit/{rigComponentId}")]
        public virtual async Task<IActionResult> EditRigComponent(int rigComponentId)
        {
            var viewRigComponentModel = await _rigManagementService.ViewRigComponentAsync(rigComponentId);
            return View($"{viewDirectory}RigComponents/Edit.cshtml", viewRigComponentModel);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Component/Edit/{rigComponentId}")]
        public virtual async Task<IActionResult> EditRigComponent(int rigComponentId, ViewRigComponentModel model)
        {
            var addNewRigComponentResponse = await _rigManagementService.EditRigComponentAsync(rigComponentId, model);

            ViewBag.Notification = addNewRigComponentResponse.Notification;
            ViewBag.NotificationLevel = addNewRigComponentResponse.NotificationLevel;

            return RedirectToAction("EditRigComponent", "RigManagement", new { @rigComponentId = rigComponentId });

        }

        [HttpPost]
        [FormValueRequired("CopyComponent")]
        [Route("Admin/RigManagement/Component/Edit/{rigComponentId}")]
        public virtual async Task<IActionResult> CopyComponent(ViewRigComponentModel model)
        {
            try
            {
                //var original = await _rigManagementService.GetRigComponentByIdAsync(model.Id);

                //var newComponent = await _copyProductService.CopyProductAsync(originalProduct, copyModel.Name, copyModel.Published, copyModel.CopyImages);

                //_notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Copied"));

                var addCopyRigComponent = await _rigManagementService.CopyRigComponentAsync(model);

                return RedirectToAction("EditRigComponent", "RigManagement", new { @rigComponentId = addCopyRigComponent.Id });
            }
            catch (Exception exc)
            {
                //_notificationService.ErrorNotification(exc.Message);
                return RedirectToAction("EditRigComponent", "RigManagement", new { @rigComponentId = model.Id });
            }
        }

        [Route("Admin/RigManagement/Component/Create")]
        public virtual async Task<IActionResult> AddRigComponent()
        {
            var model = new ViewRigComponentModel();
            model.AvailablePackVolumes = await _rigManagementService.GetAllPackVolumesAsync();
            model.SelectedContainerPackVolumeIds = new List<int>();

            return View($"{viewDirectory}RigComponents/Create.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Component/Create")]
        public virtual async Task<IActionResult> AddRigComponent(ViewRigComponentModel model)
        {
            var addNewRigComponentResponse = await _rigManagementService.AddRigComponentAsync(model);

            //ViewBag.Notification = addNewRigComponentResponse.Notification;
            //ViewBag.NotificationLevel = addNewRigComponentResponse.NotificationLevel;

            if (addNewRigComponentResponse != null)
            {
                return RedirectToAction("EditRigComponent", "RigManagement", new { @rigComponentId = addNewRigComponentResponse.Id });
            }

            return View($"{viewDirectory}RigComponents/Create.cshtml");
        }

        [HttpPost]
        [CheckPermission(StandardPermission.Catalog.PRODUCTS_CREATE_EDIT_DELETE)]
        [Route("Admin/RigManagement/DeleteRigComponent/{rigComponentid}")]
        public virtual async Task<IActionResult> DeleteRigComponent(int rigComponentid)
        {
            var component = await _rigManagementService.GetRigComponentByIdAsync(rigComponentid);
            if (component == null)
                return RedirectToAction("ListRigComponents", "RigManagement");

            await _rigManagementService.DeleteRigComponentAsync(component);

            //_notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Catalog.Products.Deleted"));

            return RedirectToAction("ListRigComponents", "RigManagement");
        }

        #endregion

        #region "Ajax"

        [Route("admin/rig-management/search-rig-by-name/{rigName}")]
        public virtual async Task<IActionResult> SearchRigByName(string rigName, int componentTypeId)
        {
            var getRigs = await _rigManagementService.SearchRigByNameOrSNAsync(rigName, componentTypeId);
            return Ok(getRigs);
        }

        [Route("admin/rig-management/search-component-sn/{currentComponentId}/{serialNumber}")]
        public virtual async Task<IActionResult> SearchComponentBySN(int currentComponentId, string serialNumber)
        {
            var getRigs = await _rigManagementService.SearchComponentBySN(currentComponentId, serialNumber);
            return Ok(getRigs);
        }

        #endregion

        #region "Popups"

        [Route("Admin/RigManagement/Component/Move")]
        public virtual async Task<IActionResult> ComponentMoveCreatePopup(int RigComponentId, [FromQuery] MoveInspectViewModel model)
        {
            var component = await _rigManagementService.GetRigComponentByIdAsync(RigComponentId)
                ?? throw new ArgumentException("No component found with the specified id");

            model = await _rigManagementService.PrepareRigComponentMove(component, model);

            if (!component.RecievedDate.HasValue)
            {
                model.Notification = "Component has no received date. Please add purchase information for the component. ";
                model.NotificationLevel = "warning";
            }

            if (model.ComponentTypeId == (int)ComponentType.AAD)
                model.Notification += "Moving an AAD will also create new move records for mains (in both from and to rig) to preserve counts.";

            return View($"{viewDirectory}Moves/ComponentMoveCreatePopup.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Component/Move")]
        public virtual async Task<IActionResult> ComponentMoveCreatePopup(MoveInspectViewModel model, IFormCollection form)
        {
            var moveRigComponentResponse = await _rigManagementService.CreateMoveAsync(model);
            ViewBag.RefreshPage = true;

            return View($"{viewDirectory}Moves/ComponentMoveCreatePopup.cshtml", model);
        }

        //edit an existing (i.e. planned) record
        [Route("Admin/RigManagement/Component/Move/{Id}")]
        public virtual async Task<IActionResult> ComponentMoveEditPopup(int Id)
        {
            RigComponentRigMove record = await _rigManagementService.GetRigComponentMoveByIdAsync(Id)
            ?? throw new ArgumentException("No move record found with the specified id");

            var model = await _rigManagementService.PrepareEditRigComponentMove(record);

            if (model.ComponentTypeId == (int)ComponentType.AAD)
                model.Notification = "Moving an AAD will also create new move records for mains (in both from and to rig) to preserve counts.";

            return View($"{viewDirectory}Moves/ComponentMoveEditPopup.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Component/Move/{Id}")]
        public virtual async Task<IActionResult> ComponentMoveEditPopup(MoveInspectViewModel model)
        {
            var completeRigComponentMoveResponse = await _rigManagementService.UpdateMoveAsync(model);

            ViewBag.RefreshPage = true;

            return View($"{viewDirectory}Moves/ComponentMoveEditPopup.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/Component/Move/{Id}")]
        [FormValueRequired("DeleteMove")]
        public virtual async Task<IActionResult> DeleteMove(MoveInspectViewModel model)
        {
            var completeRigComponentDeleteResponse = await _rigManagementService.DeleteMoveAsync(model);

            ViewBag.RefreshPage = true;
            return View($"{viewDirectory}Moves/ComponentMoveEditPopup.cshtml", completeRigComponentDeleteResponse);

            //return RedirectToAction("EditRigComponent", "RigManagement", new { @rigComponentId = completeRigComponentDeleteResponse.RigComponentId });

        }

        [HttpPost]
        [Route("Admin/RigManagement/Component/List")]
        [FormValueRequired("SetMainPackVolumes")]
        public virtual async Task<IActionResult> SetMainPackVolumes()
        {
            await _rigManagementService.SetMainPackVolumes();

            return RedirectToAction("ListRigComponents", "RigManagement");
        }

        [HttpPost]
        [Route("Admin/RigManagement/Component/List")]
        [FormValueRequired("SetContainerPackVolumes")]
        public virtual async Task<IActionResult> SetContainerPackVolumes()
        {
            await _rigManagementService.SetContainerPackVolumes();

            return RedirectToAction("ListRigComponents", "RigManagement");
        }

        #endregion

        #region "Rental Items"

        [Route("Admin/RigManagement/RentalItem/Create")]
        public virtual async Task<IActionResult> RentalItemCreatePopup([FromQuery] RentalItemViewModel model)
        {
            //var rentalItem = await _rigManagementService.GetRentalItemByIdAsync(model.Id)
            //?? throw new ArgumentException("No rental item record found with the specified id");

            //model = await _rigManagementService.PrepareRentalItem(null, model);

            model.StartDate = DateTime.Now;

            return View($"{viewDirectory}Shared/RentalItemCreatePopup.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/RentalItem/Create")]
        public virtual async Task<IActionResult> RentalItemCreatePopupPost(RentalItemViewModel model)
        {
            var createRentalItemResponse = await _rigManagementService.CreateRentalItemAsync(model);
            
            ViewBag.RefreshPage = createRentalItemResponse.Success; //Only refresh if no errors to show

            return View($"{viewDirectory}Shared/RentalItemCreatePopup.cshtml", createRentalItemResponse);
        }

        [Route("Admin/RigManagement/RentalItem/Edit/{Id}")]
        public virtual async Task<IActionResult> RentalItemEditPopup(int Id)
        {
            var rentalItem = await _rigManagementService.GetRentalItemByIdAsync(Id)
                ?? throw new ArgumentException("No rental item found with the specified id");

            var model = await _rigManagementService.PrepareRentalItem(rentalItem, new RentalItemViewModel());

            return View($"{viewDirectory}Shared/RentalItemEditPopup.cshtml", model);
        }

        [HttpPost]
        [Route("Admin/RigManagement/RentalItem/Edit/{Id}")]
        public virtual async Task<IActionResult> RentalItemEditPopup(RentalItemViewModel model)
        {
            var updateRentalItemResponse = await _rigManagementService.UpdateRentalItemAsync(model);

            ViewBag.RefreshPage = updateRentalItemResponse.Success; //Only refresh if no errors to show
            model.Notification = updateRentalItemResponse.Notification;
            model.NotificationLevel = updateRentalItemResponse.NotificationLevel;

            return View($"{viewDirectory}Shared/RentalItemEditPopup.cshtml", model);
        }

        #endregion

        

    }
}