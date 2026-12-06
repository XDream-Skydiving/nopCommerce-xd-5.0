using Microsoft.AspNetCore.Http;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Messages;
using Nop.Plugin.Misc.RigManagement.Domain;
using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Plugin.Misc.RigManagement.Entities.Authentication;
using Nop.Plugin.Misc.RigManagement.Entities.RentalsApi;
using Nop.Plugin.Misc.RigManagement.Models;
using Nop.Plugin.Misc.RigManagement.Models.Payments;
using Nop.Plugin.Misc.RigManagement.Models.Popups;
using System;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Services
{
    public partial interface IRigManagementService
    {

        Task<int?> SearchComponentBySN(int currentComponentId, string serialNumber);
        Task<RigComponent> DeleteRigComponentAsync(RigComponent component);
        Task<String> GetSaleDescriptionForRigAsync(IPagedList<MinimalRigComponent> components);

        Task<Customer> SetWiseIdFromEmail(int customerId);
        /// <summary>
        /// Get rig management overview statistics.
        /// </summary>
        /// <returns></returns>
        Task<RigManagementIndexModel> GetRigManagementOverviewAsync();

        Task<IPagedList<ViewCustomerOverviewModel>> GetViewCustomersAsync(int pageIndex = 0, int pageSize = int.MaxValue);

        Task<ViewCustomerModel> ViewCustomerAsync(int customerId);

        Task<JumperCheckinRigResponse> AddCustomerRentalTransaction(string email, int rigId);

        /// <summary>
        /// Get all pack size volumes.
        /// </summary>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns></returns>
        Task<IPagedList<PackVolumeSize>> GetAllPackVolumesAsync(int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Add new rig component.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<RigComponent> AddRigComponentAsync(ViewRigComponentModel model);

        Task<RigComponent> CopyRigComponentAsync(ViewRigComponentModel model);

        /// <summary>
        /// Update rig component.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<UpdateItemResponse> EditRigComponentAsync(int rigComponentid, ViewRigComponentModel model);

        /// <summary>
        /// Add new rig.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<Rig> AddRigAsync(AddRigModel model);

        /// <summary>
        /// View Rig.
        /// </summary>
        /// <param name="rigId"></param>
        /// <returns></returns>
        Task<ViewRigModel> ViewRigAsync(int rigId, int availableComponentType);

        /// <summary>
        /// Update Rig.
        /// </summary>
        /// <param name="rigId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<UpdateItemResponse> UpdateRigAsync(int rigId, ViewRigModel model);

        /// <summary>
        /// Search Rig Components by Model Name.
        /// </summary>
        /// <param name="componentName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<IPagedList<MinimalRigComponent>> SearchRigComponentByNameAsync(int componentType, string componentName, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Search Rig by Name.
        /// </summary>
        /// <param name="rigName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<IPagedList<SearchRigMinimal>> SearchRigByNameOrSNAsync(string rigName, int componentTypeid, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Move Rig Component.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<MoveRigComponentResponse> CreateMoveAsync(MoveInspectViewModel model);

        /// <summary>
        /// Pre validate that rig can be moved for frontend UI validation.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PreValidationRigComponentMoveResponse> PreMoveRigComponentValidationAsync(PreValidationRigComponentMoveRequest request);

        /// <summary>
        /// Get Available Rig Components For Rig By Rig Id.
        /// </summary>
        /// <param name="rigId"></param>
        /// <param name="componentType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<IPagedList<MinimalRigComponent>> GetAvailableRigComponentsForRigByRigIdAsync(int rigId, int componentType, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Get View Rigs.
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<IPagedList<ViewRigsItem>> GetViewRigsAsync(ViewRigsModel model, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Get View Rig Components.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<IPagedList<MinimalRigComponent>> GetViewRigComponentsAsync(ViewRigComponentsModel model = null, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Get Rigs.
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<IPagedList<Rig>> GetAllRigsAsync(int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Complete Rig Component Move.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<CompleteRigComponentMoveResponse> UpdateMoveAsync(MoveInspectViewModel model);

        /// <summary>
        /// View Rig Component.
        /// </summary>
        /// <param name="rigComponentId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<ViewRigComponentModel> ViewRigComponentAsync(int rigComponentId, int pageIndex = 0, int pageSize = int.MaxValue);


        /// <summary>
        /// Login via External Authentication Provider.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<LoginResponse> LoginAsync(LoginRequest request);

        /// <summary>
        /// Register via External Authentication Provider.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<RegisterResponse> RegisterAsync(RegisterRequest request);
        /// <summary>
        /// Check out a rig for per jump rental.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<JumperCheckoutRigResponse> JumperCheckoutRig(JumperCheckoutRigRequest request);
        /// <summary>
        /// Check in a rig from per jump rental.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<JumperCheckinRigResponse> JumperCheckinRig(JumperCheckinRigRequest request);

        Task<JumperCheckinRigResponse> JumperCancelRig(JumperCheckinRigRequest request);

        /// <summary>
        /// Check out a rig for a pack job.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PackerCheckoutRigResponse> PackerCheckoutRig(PackerCheckoutRigRequest request);

        /// <summary>
        /// Check in a rig from a pack job.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PackerCheckinRigResponse> PackerCheckinRig(PackerCheckinRigRequest request);
        /// <summary>
        /// List all available rigs for Jumpers.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<JumperRigsResponse> FetchJumperRigs(JumperRigsRequest request);
        /// <summary>
        /// List all available rigs for Packers.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PackerRigsResponse> FetchPackerRigs(PackerRigsRequest request);
        /// <summary>
        /// Get account details.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<MyAccountResponse> FetchMyAccount(MyAccountRequest request);
        /// <summary>
        /// Get Funds Configuration.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<FundsConfigResponse> FetchFundsConfig(FundsConfigRequest request);
        /// <summary>
        /// Process Stripe Payment.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> ProcessStripePayment(ProcessStripePaymentRequest request);

        Task<Customer> SetWiseId(int customerId, Int64 wiseId);

        Task ProcessWisePayout(int customerId, double amount);

        Task CompletePayout(int transactionId);

        /// <summary>
        /// SSO Login/Register.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        Task<RentalTransactions> WiseWebhook(HttpRequest request);
        Task<SsoResponse> Sso(SsoRequest request);

        Task<RigComponentRigMove> GetRigComponentMoveByIdAsync(int moveId);

        Task<RigComponent> GetRigComponentByIdAsync(int rigComponentId);

        Task<MoveInspectViewModel> PrepareRigComponentMove(RigComponent component, MoveInspectViewModel model);

        Task<MoveInspectViewModel> PrepareEditRigComponentMove(RigComponentRigMove move);

        Task<IPagedList<RigComponentRigMove>> GetAllPlannedRigComponentRigMovesAsync(int pageIndex = 0, int pageSize = int.MaxValue);

        Task<Rig> GetRigByIdAsync(int rigId);

        Task<RigComponentRigMove> GetCurrentMoveRecordForComponentAsync(int componentId);

        Task<string> GetStaffMemberNameAsync(int? staffMemberCustomerId);

        Task<IPagedList<RigComponent>> GetAllRigComponentsAsync(int pageIndex = 0, int pageSize = int.MaxValue);

        Task<IPagedList<RigComponentRigMove>> GetAllRigComponentRigMovesAsync(int pageIndex = 0, int pageSize = int.MaxValue);

        Task<IPagedList<RentalTransactions>> GetAllRentalTransactionsAsync(int pageIndex = 0, int pageSize = int.MaxValue);

        Task<PackVolumeSize> GetSmallestPackVolumeForContainerByRigIdAsync(int rigId, int pageIndex = 0, int pageSize = int.MaxValue);

        Task<IPagedList<MinimalRigComponent>> GetCurrentRigComponentsByRigIdAsync(int rigId, int pageIndex = 0, int pageSize = int.MaxValue);

        Task<MoveInspectViewModel> DeleteMoveAsync(MoveInspectViewModel model);

        Task SetMainPackVolumes();

        Task SetContainerPackVolumes();

        Task<RentalItem> GetRentalItemByIdAsync(int rentalItemId);

        Task<RentalItemViewModel> PrepareRentalItem(RentalItem rentalItem, RentalItemViewModel model);

        Task<RentalItemViewModel> CreateRentalItemAsync(RentalItemViewModel model);

        Task<RentalItemViewModel> UpdateRentalItemAsync(RentalItemViewModel model);

        Task<RigComponent> GetRigComponentBySerialNumberAsync(string serialNumber);

        Task<ViewCustomerModel> EditCustomerAsync(ViewCustomerModel viewCustomerModel, IFormCollection form);
        
        Task<IPagedList<RentalItem>> GetAllRentalItemsAsync(int pageIndex = 0, int pageSize = int.MaxValue);
    }
}