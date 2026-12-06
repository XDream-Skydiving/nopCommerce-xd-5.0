using Nop.Core;
using Nop.Core.Caching;
using Nop.Data;
using System.Linq;
using Nop.Plugin.Misc.RigManagement.Domain;
using System.Threading.Tasks;
using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Plugin.Misc.RigManagement.Models;
using System;
using System.Collections.Generic;
using Nop.Plugin.Misc.RigManagement.Enums;
using Nop.Services.Catalog;
using System.ComponentModel;
using System.Reflection;
using Nop.Plugin.Misc.RigManagement.Models.Popups;
using Nop.Services.Attributes;
using Nop.Services.Customers;
using Nop.Services.Logging;
using Nop.Core.Domain.Customers;
using Nop.Web.Areas.Admin.Models.Customers;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Plugin.Misc.RigManagement.Entities.Authentication;
using Nop.Services.Security;
using Nop.Services.Common;
using Nop.Plugin.Misc.RigManagement.Entities.RentalsApi;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.IO;
using Nop.Services.Configuration;
using DocumentFormat.OpenXml.Office2013.PowerPoint.Roaming;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Components;
using DocumentFormat.OpenXml.Spreadsheet;
using Humanizer;
using DocumentFormat.OpenXml.Wordprocessing;
//using static LinqToDB.Reflection.Methods.LinqToDB.Insert;
//using StackExchange.Profiling.Internal;
using Nop.Plugin.Misc.RigManagement.Models.Payments;
using Azure;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Logging;
using System.Text;
using System.Diagnostics;
using DocumentFormat.OpenXml.Presentation;
using Nop.Web.Areas.Admin.Factories;
using Nop.Core.Domain.Messages;
using Nop.Core.Domain.Tax;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Misc.RigManagement.Infrastructure;
using Nop.Web.Framework.Models.Extensions;
using System.Security.Cryptography;
using Newtonsoft.Json;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Crypto;
using System.Transactions;
//using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using NUglify.Helpers;

namespace Nop.Plugin.Misc.RigManagement.Services
{
    public partial class RigManagementService : IRigManagementService
    {
        private const string _rigManagementCacheAllKeyPatternKey = "Nop.RigManagement.";
        private static readonly CacheKey _rigsAllCacheKey = new("Nop.RigManagement.Rigs.All");
        private static readonly CacheKey _rigComponentsAllCacheKey = new("Nop.RigManagement.RigComponents.All");
        private static readonly CacheKey _packVolumeBySerialCacheKey = new("Nop.RigManagement.PackVolume.BySerial.{0}");
        private static readonly CacheKey _rigComponentMovesAllCacheKey = new("Nop.RigManagement.RigComponentMoves.All");
        private static readonly CacheKey _packVolumesAllCacheKey = new("Nop.RigManagement.PackVolumes.All");
        private static readonly CacheKey _packVolumeMappingsAllCacheKey = new("Nop.RigManagement.PackVolumeMappings.All");
        private static readonly CacheKey _rentalTransactionsAllCacheKey = new("Nop.RigManagement.RentalTransactions.All");
        private static readonly CacheKey _rentalPeriodsAllCacheKey = new("Nop.RigManagement.RentalPeriods.All");
        private static readonly CacheKey _rentalItemsAllCacheKey = new("Nop.RigManagement.RentalItems.All");
        private const string _rigManagementExternalAuthenticationProviderApiKey = "d591fda768104c19af1f445c3aa2edf0";

        protected readonly IStaticCacheManager _staticCacheManager;
        protected readonly IRepository<PackVolumeSize> _pvsRepository;
        protected readonly IRepository<RigComponent_ContainerPackVolumeSize_Mapping> _pvsMappingRepository;
        protected readonly IRepository<Rig> _rRepository;
        protected readonly IRepository<RigComponent> _rComponentRepository;
        protected readonly IRepository<RigComponentRigMove> _rComponentRigMoveRepository;
        protected readonly IRepository<RentalTransactions> _rentalTransactionsRepository;

        protected readonly IRepository<RentalItem> _rentalItemRepository;
        protected readonly IRepository<RentalPeriod> _rentalPeriodRepository;

        protected readonly IPriceFormatter _priceFormatter;
        protected readonly ICustomerService _customerService;
        private readonly IEncryptionService _encryptionService;
        private readonly CustomerSettings _customerSettings;
        private readonly RentalSettings _rentalSettings;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IAddressService _addressService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWisePaymentService _wisePaymentService;
        private readonly ILogger _logger;
        private readonly ICustomerModelFactory _customerModelFactory;
        private readonly IAttributeParser<CustomerAttribute, CustomerAttributeValue> _customerAttributeParser;
        private readonly IAttributeService<CustomerAttribute, CustomerAttributeValue> _customerAttributeService;

        private readonly IPermissionService _permissionService;
        private readonly ILocalizationService _localizationService;
        private readonly ICustomerRegistrationService _customerRegistrationService;
        private readonly ICustomerActivityService _customerActivityService;

        private readonly IWorkContext _workContext;

        public RigManagementService(IRepository<PackVolumeSize> pvsRepository,
            IRepository<RigComponent_ContainerPackVolumeSize_Mapping> pvsMappingRepository,
                                    IRepository<Rig> rRepository,
                                    IRepository<RigComponent> rComponentRepository,
                                    IRepository<RigComponentRigMove> rComponentRigMoveRepository,
                                    IPriceFormatter priceFormatter,
                                    ICustomerService customerService,
                                    IStaticCacheManager staticCacheManager,
                                    IEncryptionService encryptionService,
                                    CustomerSettings customerSettings,
                                    RentalSettings rentalSettings,
                                    ISettingService settingService,
                                    IStoreContext storeContext,
                                    IAddressService addressService,
                                    IRepository<RentalTransactions> rentalTransactionsRepository,
                                    IRepository<RentalPeriod> rentalPeriodRepository,
                                    IRepository<RentalItem> rentalItemRepository,
                                    IGenericAttributeService genericAttributeService,
                                    IWisePaymentService wisePaymentService,
                                    ILogger logger,
                                    ICustomerModelFactory customerModelFactory,
                                    IAttributeParser<CustomerAttribute, CustomerAttributeValue> customerAttributeParser,
                                    IAttributeService<CustomerAttribute, CustomerAttributeValue> customerAttributeService,
                                    IPermissionService permissionService,
                                    ILocalizationService localizationService,
                                    ICustomerRegistrationService customerRegistrationService,
                                    ICustomerActivityService customerActivityService,
                                    IWorkContext workContext)
        {
            _pvsRepository = pvsRepository;
            _pvsMappingRepository = pvsMappingRepository;
            _rRepository = rRepository;
            _rComponentRepository = rComponentRepository;
            _rComponentRigMoveRepository = rComponentRigMoveRepository;
            _priceFormatter = priceFormatter;
            _customerService = customerService;
            _staticCacheManager = staticCacheManager;
            _encryptionService = encryptionService;
            _customerSettings = customerSettings;
            _rentalSettings = rentalSettings;
            _settingService = settingService;
            _storeContext = storeContext;
            _addressService = addressService;
            _rentalTransactionsRepository = rentalTransactionsRepository;
            _rentalPeriodRepository = rentalPeriodRepository;
            _rentalItemRepository = rentalItemRepository;
            _genericAttributeService = genericAttributeService;
            _wisePaymentService = wisePaymentService;
            _logger = logger;
            _customerModelFactory = customerModelFactory;
            _customerAttributeParser = customerAttributeParser;
            _customerAttributeService = customerAttributeService;
            _permissionService = permissionService;
            _localizationService = localizationService;
            _customerRegistrationService = customerRegistrationService;
            _customerActivityService = customerActivityService;
            _workContext = workContext;
        }


        public static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[] attributes = fi.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

            if (attributes != null && attributes.Any())
            {
                return attributes.First().Description;
            }

            return value.ToString();
        }



        public virtual async Task<RigManagementIndexModel> GetRigManagementOverviewAsync()
        {
            var getRigs = (await GetAllRigsAsync()).ToList();
            var getRigComponents = (await GetAllRigComponentsAsync()).ToList();

            //var rigs = getRigs.Select(t => new RigOverview { Name = t.Name, RepackDueDate = t.RepackDueDate, RigId = t.Id }).ToList();

            //foreach (var rig in rigs)
            //{
            //    var getCurrentRigComponents = await GetCurrentRigComponentsByRigIdAsync(rig.RigId);

            //    rig.RigComponents = string.Join(", ", getCurrentRigComponents.Select(t => (GetEnumDescription((ComponentType)t.ComponentTypeId)).ToString()).ToList());

            //    if (string.IsNullOrEmpty(rig.RigComponents))
            //    {
            //        rig.RigComponents = "None";
            //    }

            //    if (getCurrentRigComponents.Any(t => t.ComponentTypeId == (int)ComponentType.Container) &&
            //        getCurrentRigComponents.Any(t => t.ComponentTypeId == (int)ComponentType.ReserveCanopy) &&
            //        getCurrentRigComponents.Any(t => t.ComponentTypeId == (int)ComponentType.MainCanopy) &&
            //        getCurrentRigComponents.Any(t => t.ComponentTypeId == (int)ComponentType.AAD))
            //    {
            //        rig.IsCompleteRig = true;
            //    }
            //    else
            //    {
            //        rig.IsCompleteRig = false;
            //    }
            //}

            var customers = await _customerService.GetAllCustomersAsync(customerRoleIds: new[] { (await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName)).Id });
            var rentalRecords = await GetAllRentalTransactionsAsync();
            var rentalCustomerIds = rentalRecords.Select(t => t.CustomerId).Distinct().ToList();
            var rentalCustomers = customers.Where(t => rentalCustomerIds.Contains(t.Id));

            return new RigManagementIndexModel
            {
                TotalRigs = getRigs.Where(t => t.OwnerType == (int)OwnerType.XDream && !t.SoldDate.HasValue).Count(),
                //TotalCompleteRigs = rigs.Count(t => t.IsCompleteRig),
                TotalRigComponents = getRigComponents.Where(t => t.Deleted == false
                && t.OwnerType == (int)OwnerType.XDream
                && t.SoldDate == null).Count(),
                //Rigs = rigs,
                TotalCustomers = rentalCustomers.Count()
            };
        }

        #region "Search"

        public virtual async Task<IPagedList<MinimalRigComponent>> SearchRigComponentByNameAsync(int componentType, string componentName, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var getRigComponents = await GetAllRigComponentsAsync();

            var result = getRigComponents.Where(t => t.ModelName.ToLower().StartsWith(componentName.ToLower()) && t.ComponentTypeId == componentType)
                                         .Select(t => new MinimalRigComponent { ComponentId = t.Id, ComponentTypeId = t.ComponentTypeId, ModelName = t.ModelName, ModelSizeType = t.ModelSizeType, SerialNumber = t.SerialNumber })
                                         .ToList();

            var records = new PagedList<MinimalRigComponent>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<int?> SearchComponentBySN(int currentComponentId, string serialNumber)
        {
            var getAllRigComponents = await GetAllRigComponentsAsync();

            var result = getAllRigComponents.FirstOrDefault(t => t.Id != currentComponentId
                                                            //&& t.SerialNumber.HasValue()
                                                            && t.SerialNumber.Trim().ToLower() == serialNumber.Trim().ToLower());

            if (result == null)
                return null;

            return result.Id;
        }

        public virtual async Task<IPagedList<SearchRigMinimal>> SearchRigByNameOrSNAsync(string rigName, int componentTypeId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var getRigs = await GetAllRigsAsync();
            var getAllRigComponents = await GetAllRigComponentsAsync();
            var getAllRigComponentRigMoves = await GetAllRigComponentRigMovesAsync();

            var result = getRigs.Where(t => t.Name.ToLower().Contains(rigName.ToLower()))
                                .Select(t => new SearchRigMinimal { Name = t.Name, RigId = t.Id })
                                .ToList();

            //&& t.SerialNumber.HasValue()
            var containerIds = getAllRigComponents.Where(t => t.ComponentTypeId == (int)ComponentType.Container && t.SerialNumber.ToLower().Contains(rigName.ToLower())).Select(t => t.Id);
            var containerRigIds = getAllRigComponentRigMoves.Where(t => t.IsCurrent && containerIds.Contains(t.RigComponentId)).Select(t => t.RigToId);
            var containerRigs = getRigs.Where(t => containerRigIds.Contains(t.Id));

            result.AddRange(containerRigs.Select(t => new SearchRigMinimal { Name = t.Name, RigId = t.Id }).ToList());

            if (result.Any())
            {
                foreach (var rig in result)
                {
                    var getRigComponents = await GetCurrentRigComponentsByRigIdAsync(rig.RigId);
                    rig.ContainerSN = getRigComponents.FirstOrDefault(t => t.ComponentTypeId == (int)ComponentType.Container)?.SerialNumber ?? "N/A";

                    var getMoveRecordOfTypeComponentId = getRigComponents.FirstOrDefault(t => t.ComponentTypeId == componentTypeId)?.ComponentId ?? null;

                    if (getMoveRecordOfTypeComponentId != null)
                    {
                        //There's already a component of this type in the rig
                        rig.HasMain = true;

                        var getCurrentMoveRecordOfType = getAllRigComponentRigMoves.SingleOrDefault(t => t.RigComponentId == getMoveRecordOfTypeComponentId && t.IsCurrent);

                        //If there's currently a main in it, the last AAD count for the rig is the main being moved in.
                        //This is unlikely to be the right figure for the move in though (unless unjumped). Consider where it goes in the UI
                        rig.LatestRigFromAADJumpCount = getCurrentMoveRecordOfType.RigToAADJumpCount;
                    }
                    else
                    {
                        //There's no component of this type in the rig
                        rig.HasMain = false;

                        var allComponentsOfType = getAllRigComponents.Where(t => t.ComponentTypeId == componentTypeId).Select(t => t.Id).ToList();

                        var lastMoveInRecordOfType = getAllRigComponentRigMoves.Where(t => t.RigToId == rig.RigId && t.IsComplete && allComponentsOfType.Contains(t.RigComponentId)).OrderBy(t => t.MoveDate).LastOrDefault();

                        if (lastMoveInRecordOfType != null && componentTypeId != (int)ComponentType.AAD)
                        {
                            //Find the move Out record associated with the last move in record
                            var moveOutRecord = getAllRigComponentRigMoves.Where(t => t.PreviousRigComponentRigMoveId == lastMoveInRecordOfType.Id).SingleOrDefault();
                            if (moveOutRecord != null)
                            {
                                //This is the AAD count on the rig last time a main was moved out. Should be correct (when hasmain = false)
                                rig.LatestRigFromAADJumpCount = moveOutRecord.RigFromAADJumpCount;
                            }
                        }
                    }
                }

            }

            var records = new PagedList<SearchRigMinimal>(result, pageIndex, pageSize);

            return records;
        }

        #endregion

        #region "Customers"

        public virtual async Task<IPagedList<ViewCustomerOverviewModel>> GetViewCustomersAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var customers = await _customerService.GetAllCustomersAsync(customerRoleIds: new[] { (await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName)).Id });

            var rentalRecords = await GetAllRentalTransactionsAsync();

            var rentalCustomerIds = rentalRecords.Select(t => t.CustomerId).Distinct().ToList();
            var shortTermRentalCustomers = customers.Where(t => rentalCustomerIds.Contains(t.Id));

            var rentalPeriods = (await GetAllRentalPeriodsAsync()).ToList();
            var rentalPeriodCustomers = rentalPeriods.Select(t => t.CustomerId).Distinct().ToList();
            var longTermRentalCustomers = customers.Where(t => rentalPeriodCustomers.Contains(t.Id));

            var rentalItems = (await GetAllRentalItemsAsync()).ToList();
            var rentalItemCustomers = rentalItems.Select(t => t.CustomerId).Distinct().ToList();
            var rentalItemCustomersList = customers.Where(t => rentalItemCustomers.Contains(t.Id));

            var allRentalCustomers = shortTermRentalCustomers.Union(longTermRentalCustomers).Union(rentalItemCustomersList).Distinct().ToList();

            var viewCustomers = allRentalCustomers.Select(t => new ViewCustomerOverviewModel
            {
                CustomerId = t.Id,
                Name = _customerService.GetCustomerFullNameAsync(t).Result,

            }).ToList();

            foreach (var customer in viewCustomers)
            {
                var customerRentalTransactions = rentalRecords.Where(t => t.Id == customer.CustomerId).ToList();
                var customerRentalPeriods = rentalPeriods.Where(t => t.CustomerId == customer.CustomerId).ToList();
                var customerRentalItems = rentalItems.Where(t => t.CustomerId == customer.CustomerId && t.EndDate == null).ToList();

                customer.CurrentRentalItems = new List<ViewCustomerRentalItem>();
                foreach (var item in customerRentalItems)
                {
                    customer.CurrentRentalItems.Add(new ViewCustomerRentalItem
                    {
                        RigId = item.RigId,
                        ComponentId = item.ComponentId,
                        StartDate = item.StartDate,
                        EndDate = item.EndDate,
                        RigName = item.RigId.HasValue ? (await GetRigByIdAsync(item.RigId.Value)).Name : "",
                        ComponentName = item.ComponentId.HasValue ? (await GetRigComponentByIdAsync(item.ComponentId.Value)).SerialNumber : ""

                    });
                }

                customer.TicketBalance = await GetRentalTicketBalanceForCustomer(customer.CustomerId);
                customer.PackJobBalance = await GetPackJobBalanceForPacker(customer.CustomerId);
                customer.HasCurrentLongTermRental = customerRentalItems.Any() || customerRentalPeriods.Any(crp => crp.EndDate > DateTime.Now);
                customer.FirstRental = customerRentalTransactions.OrderBy(t => t.TransactionStartDate).FirstOrDefault()?.TransactionStartDate;

            }

            var records = new PagedList<ViewCustomerOverviewModel>(viewCustomers, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<ViewCustomerModel> ViewCustomerAsync(int customerId)
        {

            var customer = await _customerService.GetCustomerByIdAsync(customerId);

            //prepare model (includes customer attributes)
            var customerModel = await _customerModelFactory.PrepareCustomerModelAsync(null, customer);

            var rentalRecords = await GetAllRentalTransactionsAsync();
            var customerRentalTransactions = rentalRecords.Where(t => t.CustomerId == customer.Id).ToList();

            var customerRentalPeriods = await GetAllRentalPeriodsForCustomerAsync(customer.Id);
            var customerRentalItems = await GetAllRentalItemsForCustomerAsync(customer.Id);

            var rigs = (await GetAllRigsAsync()).ToList();

            var componentIds = customerRentalItems.Select(t => t.ComponentId).Distinct().ToList();
            var components = (await GetAllRigComponentsAsync()).Where(t => componentIds.Contains(t.Id)).ToList();

            var customerRentalItemsModel = customerRentalItems.Select(t => new ViewCustomerRentalItem
            {
                Id = t.Id,
                CustomerId = t.CustomerId,
                RigId = t.RigId,
                RigName = t.RigId.HasValue ? rigs.SingleOrDefault(r => r.Id == t.RigId).Name : "", //TODO: Check null, data integrity should prevent null reference issue?
                ComponentId = t.ComponentId,
                ComponentName = t.ComponentId.HasValue ? components.SingleOrDefault(c => c.Id == t.ComponentId).SerialNumber : "",
                StartDate = t.StartDate,
                EndDate = t.EndDate
            }).ToList();

            //TODO: Add link to main customer admin page OR other useful customer info? Deposit? Contact info?

            return new ViewCustomerModel
            {
                RentalTransactions = customerRentalTransactions.OrderByDescending(t => t.TransactionStartDate).ToList(),
                PackJobCount = customerRentalTransactions.Where(t => t.TransactionType == (int)TransactionType.PackJob).Count(),
                RentalCount = customerRentalTransactions.Where(t => t.TransactionType == (int)TransactionType.Rental).Count(),
                Email = customer.Email,
                FullName = _customerService.GetCustomerFullNameAsync(customer).Result,
                TicketBalance = await GetRentalTicketBalanceForCustomer(customer.Id),
                PackJobBalance = await GetPackJobBalanceForPacker(customer.Id),
                WiseId = await _genericAttributeService.GetAttributeAsync<int>(customer, RentalSettingNames.WiseId),
                ActiveWaiting = await _genericAttributeService.GetAttributeAsync<bool>(customer, RentalSettingNames.ActiveWaiting),
                DDMandate = await _genericAttributeService.GetAttributeAsync<string>(customer, RentalSettingNames.DDMandate),
                FreshdeskTicket = await _genericAttributeService.GetAttributeAsync<string>(customer, RentalSettingNames.FreshdeskTicket),
                XeroSyncEmailAddress = await _genericAttributeService.GetAttributeAsync<string>(customer, RentalSettingNames.XeroSyncEmailAddress),
                WaitingListAddedDate = await _genericAttributeService.GetAttributeAsync<DateTime?>(customer, RentalSettingNames.WaitingListAddedDate),
                DepositHeld = await _genericAttributeService.GetAttributeAsync<decimal?>(customer, RentalSettingNames.DepositHeld),
                Rigs = rigs,
                RentalPeriods = customerRentalPeriods,
                RentalItems = customerRentalItemsModel,
                CustomerId = customer.Id,
                PhoneEnabled = _customerSettings.PhoneEnabled,
                Phone = customer.Phone,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                AdminComment = customer.AdminComment,
                CustomerAttributes = customerModel.CustomerAttributes
            };
        }

        public virtual async Task<ViewCustomerModel> EditCustomerAsync(ViewCustomerModel viewCustomerModel, IFormCollection form)
        {
            //try to get a customer with the specified id
            var customer = await _customerService.GetCustomerByIdAsync(viewCustomerModel.CustomerId);
            if (customer == null || customer.Deleted)
                return new ViewCustomerModel { Success = false, Notification = "Customer not found" };

            //custom customer attributes
            var customerAttributesXml = await ParseCustomCustomerAttributesAsync(form);

            //var customerAttributeWarnings = await _customerAttributeParser.GetAttributeWarningsAsync(customerAttributesXml);
            //if (customerAttributeWarnings.Any())
            //    return new ViewCustomerModel { Success = false, Notification = string.Join(", ", customerAttributeWarnings) };

            customer.AdminComment = viewCustomerModel.AdminComment;

            if (!string.IsNullOrWhiteSpace(viewCustomerModel.Email))
                await _customerRegistrationService.SetEmailAsync(customer, viewCustomerModel.Email, false);
            else
                customer.Email = viewCustomerModel.Email;

            customer.FirstName = viewCustomerModel.FirstName;
            customer.LastName = viewCustomerModel.LastName;
            customer.Phone = viewCustomerModel.Phone;

            //form fields
            //if (_customerSettings.FirstNameEnabled)
            //    await _genericAttributeService.SaveAttributeAsync(customer, NopCustomerDefaults.FirstNameAttribute, viewCustomerModel.FirstName);
            //if (_customerSettings.LastNameEnabled)
            //    await _genericAttributeService.SaveAttributeAsync(customer, NopCustomerDefaults.LastNameAttribute, viewCustomerModel.LastName);
            //if (_customerSettings.PhoneEnabled)
            //    await _genericAttributeService.SaveAttributeAsync(customer, NopCustomerDefaults.PhoneAttribute, viewCustomerModel.Phone);

            await _genericAttributeService.SaveAttributeAsync(customer, RentalSettingNames.ActiveWaiting, viewCustomerModel.ActiveWaiting);
            await _genericAttributeService.SaveAttributeAsync(customer, RentalSettingNames.DDMandate, viewCustomerModel.DDMandate);
            await _genericAttributeService.SaveAttributeAsync(customer, RentalSettingNames.FreshdeskTicket, viewCustomerModel.FreshdeskTicket);
            await _genericAttributeService.SaveAttributeAsync(customer, RentalSettingNames.XeroSyncEmailAddress, viewCustomerModel.XeroSyncEmailAddress);
            await _genericAttributeService.SaveAttributeAsync(customer, RentalSettingNames.WaitingListAddedDate, viewCustomerModel.WaitingListAddedDate);
            await _genericAttributeService.SaveAttributeAsync(customer, RentalSettingNames.DepositHeld, viewCustomerModel.DepositHeld);

            //custom customer attributes
            customer.CustomCustomerAttributesXML = customerAttributesXml;

            var currentCustomerRoleIds = await _customerService.GetCustomerRoleIdsAsync(customer, true);

            await _customerService.UpdateCustomerAsync(customer);

            //activity log
            await _customerActivityService.InsertActivityAsync("EditCustomer",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.EditCustomer"), customer.Id), customer);

            viewCustomerModel.Success = true;

            //Return the customer attributes back to the form
            var customerModel = await _customerModelFactory.PrepareCustomerModelAsync(null, customer);
            viewCustomerModel.CustomerAttributes = customerModel.CustomerAttributes;

            return viewCustomerModel;
        }

        #region "Save Customer Utilities"

        protected virtual async Task<string> ParseCustomCustomerAttributesAsync(IFormCollection form)
        {
            if (form == null)
                throw new ArgumentNullException(nameof(form));

            var attributesXml = string.Empty;
            var customerAttributes = await _customerAttributeService.GetAllAttributesAsync();
            foreach (var attribute in customerAttributes)
            {
                var controlId = $"{NopCustomerServicesDefaults.CustomerAttributePrefix}{attribute.Id}";
                StringValues ctrlAttributes;

                switch (attribute.AttributeControlType)
                {
                    case AttributeControlType.DropdownList:
                    case AttributeControlType.RadioList:
                        ctrlAttributes = form[controlId];
                        if (!StringValues.IsNullOrEmpty(ctrlAttributes))
                        {
                            var selectedAttributeId = int.Parse(ctrlAttributes);
                            if (selectedAttributeId > 0)
                                attributesXml = _customerAttributeParser.AddAttribute(attributesXml,
                                    attribute, selectedAttributeId.ToString());
                        }

                        break;
                    case AttributeControlType.Checkboxes:
                        var cblAttributes = form[controlId];
                        if (!StringValues.IsNullOrEmpty(cblAttributes))
                        {
                            foreach (var item in cblAttributes.ToString()
                                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                            {
                                var selectedAttributeId = int.Parse(item);
                                if (selectedAttributeId > 0)
                                    attributesXml = _customerAttributeParser.AddAttribute(attributesXml,
                                        attribute, selectedAttributeId.ToString());
                            }
                        }

                        break;
                    case AttributeControlType.ReadonlyCheckboxes:
                        //load read-only (already server-side selected) values
                        var attributeValues = await _customerAttributeService.GetAttributeValuesAsync(attribute.Id);
                        foreach (var selectedAttributeId in attributeValues
                            .Where(v => v.IsPreSelected)
                            .Select(v => v.Id)
                            .ToList())
                        {
                            attributesXml = _customerAttributeParser.AddAttribute(attributesXml,
                                attribute, selectedAttributeId.ToString());
                        }

                        break;
                    case AttributeControlType.TextBox:
                    case AttributeControlType.MultilineTextbox:
                        ctrlAttributes = form[controlId];
                        if (!StringValues.IsNullOrEmpty(ctrlAttributes))
                        {
                            var enteredText = ctrlAttributes.ToString().Trim();
                            attributesXml = _customerAttributeParser.AddAttribute(attributesXml,
                                attribute, enteredText);
                        }

                        break;
                    case AttributeControlType.Datepicker:
                    case AttributeControlType.ColorSquares:
                    case AttributeControlType.ImageSquares:
                    case AttributeControlType.TextSquares:
                    case AttributeControlType.FileUpload:
                    //not supported customer attributes
                    default:
                        break;
                }
            }

            return attributesXml;
        }

        #endregion

        public virtual async Task<JumperCheckinRigResponse> AddCustomerRentalTransaction(string email, int rigId)
        {
            var checkOut = new JumperCheckoutRigRequest
            {
                ApiKey = _rigManagementExternalAuthenticationProviderApiKey,
                EmailAddress = email,
                RigId = rigId
            };
            var attemptCheckoutRig = await JumperCheckoutRig(checkOut);

            if (attemptCheckoutRig.Success)
            {
                var checkIn = new JumperCheckinRigRequest
                {
                    ApiKey = _rigManagementExternalAuthenticationProviderApiKey,
                    EmailAddress = email,
                    RigId = rigId
                };
                var attemptCheckinRig = await JumperCheckinRig(checkIn);
                return attemptCheckinRig;
            }
            else
            {
                return new JumperCheckinRigResponse { Success = false, Notification = "check out failed" };
            }
        }

        #endregion

        #region "Rental Items"

        public virtual async Task<RentalItem> GetRentalItemByIdAsync(int rentalItemId)
        {
            return await _rentalItemRepository.GetByIdAsync(rentalItemId);
        }

        public virtual async Task<RentalItemViewModel> PrepareRentalItem(RentalItem rentalItem, RentalItemViewModel model)
        {
            model.StartDate = rentalItem.StartDate;
            model.EndDate = rentalItem.EndDate;
            model.CustomerId = rentalItem.CustomerId;
            model.RigId = rentalItem.RigId;
            model.ComponentId = rentalItem.ComponentId;

            var customer = await _customerService.GetCustomerByIdAsync(rentalItem.CustomerId);
            model.CustomerName = await _customerService.GetCustomerFullNameAsync(customer);
            model.CustomerEmail = customer.Email;

            if (rentalItem.RigId.HasValue)
            {
                var rig = await _rRepository.GetByIdAsync(rentalItem.RigId.Value);
                model.RigName = rig.Name;
            }

            if (rentalItem.ComponentId.HasValue)
            {
                var component = await _rComponentRepository.GetByIdAsync(rentalItem.ComponentId.Value);
                model.ComponentSN = component.SerialNumber;
            }

            //TODO: Look up last rental for item, set min start date


            return model;
        }

        public virtual async Task<RentalItemViewModel> CreateRentalItemAsync(RentalItemViewModel model)
        {
            var rentalItem = new RentalItem();
            //rentalItem.CustomerId = model.CustomerId;
            //rentalItem.RigId = model.RigId;
            //rentalItem.ComponentId = model.ComponentId;
            rentalItem.StartDate = model.StartDate;
            rentalItem.EndDate = model.EndDate;

            var customer = await _customerService.GetCustomerByEmailAsync(model.CustomerEmail);
            if (customer == null)
                return new RentalItemViewModel { Success = false, Notification = "Customer not found", NotificationLevel = "warning" };

            rentalItem.CustomerId = customer.Id;

            var rig = model.RigName.IsNullOrWhiteSpace() ? null : await GetRigByNameAsync(model.RigName);
            var component = model.ComponentSN.IsNullOrWhiteSpace() ? null : await GetRigComponentBySerialNumberAsync(model.ComponentSN);

            if (rig == null && component == null)
                return new RentalItemViewModel { Success = false, Notification = "Rig or Component not found", NotificationLevel = "warning" };

            if (rig != null)
                rentalItem.RigId = rig.Id;

            if (component != null)
                rentalItem.ComponentId = component.Id;

            var response = new RentalItemViewModel();
            if (rentalItem.StartDate > rentalItem.EndDate)
            {
                response.Success = false;
                response.Notification = "Start date must be before end date";
                response.NotificationLevel = "warning";
                return response;
            }
            var existingRentalItems = await GetAllRentalItemsAsync();
            var existingRentalItem = existingRentalItems.FirstOrDefault(t => t.RigId == rentalItem.RigId
                                                                            && t.ComponentId == rentalItem.ComponentId
                                                                            && t.EndDate == null);
            if (existingRentalItem != null)
            {
                response.Success = false;
                response.Notification = "Item already on rental. Set a return date for the current rental first.";
                response.NotificationLevel = "warning";
                return response;
            }

            var lastRental = existingRentalItems.Where(t => t.RigId == rentalItem.RigId
                                                            && t.ComponentId == rentalItem.ComponentId)
                .OrderByDescending(t => t.EndDate)
                .FirstOrDefault();
            if (lastRental != null && lastRental.EndDate.HasValue && lastRental.EndDate.Value > rentalItem.StartDate)
            {
                response.Success = false;
                response.Notification = "Start date must be after the end date of the last rental";
                response.NotificationLevel = "warning";
                return response;
            }

            await _rentalItemRepository.InsertAsync(rentalItem);
            response.Success = true;
            response.Notification = "Rental item created successfully";
            response.NotificationLevel = "success";
            return response;
        }

        public virtual async Task<RentalItemViewModel> UpdateRentalItemAsync(RentalItemViewModel model)
        {
            var rentalItem = await GetRentalItemByIdAsync(model.Id);
            //rentalItem.CustomerId = model.CustomerId;
            //rentalItem.RigId = model.RigId;
            //rentalItem.ComponentId = model.ComponentId;
            rentalItem.StartDate = model.StartDate;
            rentalItem.EndDate = model.EndDate;

            var response = new RentalItemViewModel();


            var customer = await _customerService.GetCustomerByEmailAsync(model.CustomerEmail);
            if (customer == null)
                return new RentalItemViewModel { Success = false, Notification = "Customer not found", NotificationLevel = "warning" };

            rentalItem.CustomerId = customer.Id;

            var rig = model.RigName.IsNullOrWhiteSpace() ? null : await GetRigByNameAsync(model.RigName);
            var component = model.ComponentSN.IsNullOrWhiteSpace() ? null : await GetRigComponentBySerialNumberAsync(model.ComponentSN);

            if (rig == null && component == null)
                return new RentalItemViewModel { Success = false, Notification = "Rig or Component not found", NotificationLevel = "warning" };

            if (rig != null)
                rentalItem.RigId = rig.Id;

            if (component != null)
                rentalItem.ComponentId = component.Id;


            if (rentalItem.StartDate > rentalItem.EndDate)
            {
                response.Success = false;
                response.Notification = "Start date must be before end date";
                response.NotificationLevel = "warning";
                return response;
            }
            var existingRentalItems = await GetAllRentalItemsAsync();
            var existingRentalItem = existingRentalItems.FirstOrDefault(t => t.RigId == rentalItem.RigId
                                                                            && t.ComponentId == rentalItem.ComponentId
                                                                            && t.EndDate == null
                                                                            && t.Id != rentalItem.Id); //Not this one
            if (existingRentalItem != null && existingRentalItem.Id != rentalItem.Id)
            {
                response.Success = false;
                response.Notification = "Item already on rental. Set a return date for the current rental first.";
                response.NotificationLevel = "warning";
                return response;
            }
            var lastRental = existingRentalItems.Where(t => t.RigId == rentalItem.RigId
                                                            && t.ComponentId == rentalItem.ComponentId
                                                            && t.Id != rentalItem.Id)
                .OrderByDescending(t => t.EndDate)
                .FirstOrDefault();
            if (lastRental != null && lastRental.EndDate.HasValue && lastRental.EndDate.Value > rentalItem.StartDate)
            {
                response.Success = false;
                response.Notification = "Start date must be after the end date of the last rental";
                response.NotificationLevel = "warning";
                return response;
            }
            await _rentalItemRepository.UpdateAsync(rentalItem);
            response.Success = true;
            response.Notification = "Rental item updated successfully";
            response.NotificationLevel = "success";
            return response;
        }

        #endregion

        #region "Rigs"

        public virtual async Task<Rig> GetRigByIdAsync(int rigId)
        {
            return await _rRepository.GetByIdAsync(rigId);
        }

        public virtual async Task<Rig> GetRigByNameAsync(string rigName)
        {
            return (await GetAllRigsAsync()).Where(t => t.Name.ToLower().Trim() == rigName.ToLower().Trim()).FirstOrDefault();
        }

        public virtual async Task<IPagedList<ViewRigsItem>> GetViewRigsAsync(ViewRigsModel model, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var logString = new StringBuilder();
            var timer = new Stopwatch();
            timer.Start();

            var rigs = (await GetAllRigsAsync()).ToList();

            var getAllComponents = (await GetAllRigComponentsAsync()).ToList();
            var getAllMoveRecords = (await GetAllRigComponentRigMovesAsync()).ToList();

            logString.AppendLine("Load from db #1: " + timer.ElapsedMilliseconds); //0s

            var rentalItemsForRigs = (await GetAllRentalItemsAsync()).Where(t => t.RigId.HasValue && (!t.EndDate.HasValue || t.EndDate.Value > DateTime.Now)).ToList();
            var customerIds = rentalItemsForRigs.Select(t => t.CustomerId).Distinct().ToList();

            logString.AppendLine("Load from db #2: " + timer.ElapsedMilliseconds); //0s

            //var customers = (await _customerService.GetAllCustomersAsync()).Where(c => customerIds.Contains(c.Id)).ToList(); //TODO: This call is VERY slow

            var customerIdsArray = customerIds.ToArray();
            var customers = customerIdsArray.Length == 0
                ? new List<Customer>()
                : (await _customerService.GetCustomersByIdsAsync(customerIdsArray)).ToList();

            logString.AppendLine("Load from db #2.5: " + timer.ElapsedMilliseconds); // 223s
            var rentalPeriodsForRigs = (await GetAllRentalPeriodsAsync()).Where(t => t.EndDate > DateTime.Now && customerIds.Contains(t.CustomerId)).ToList();

            logString.AppendLine("Load from db #3: " + timer.ElapsedMilliseconds); //336s

            var getAllPackVolumes = (await GetAllPackVolumesAsync()).ToList();
            var getAllPackVolumeMappings = (await GetAllPackVolumeMappingsAsync()).ToList();

            logString.AppendLine("Load from db: " + timer.ElapsedMilliseconds); //226s

            var viewRigs = rigs.Select(t => new ViewRigsItem
            {
                Id = t.Id,
                Name = t.Name,
                RepackDueDate = t.RepackDueDate,
                Notes = t.Notes,
                WebListed = t.WebSaleList,
                WebListedProductId = t.WebListedProductId,
                ShouldWebListedProductBeAvailable = t.AvailableToRentalCustomerForPurchase,
                RentListed = t.RentListed,
                ShortRentListed = t.ShortRentListed,
                AvailableToRentalCustomerForPurchase = t.AvailableToRentalCustomerForPurchase,
                WebListedPriceOverride = t.WebListedPriceOverride,
                OwnerType = t.OwnerType,
                SoldDate = t.SoldDate
            }).ToList();

            if (model != null)
            {
                if (model.OwnerType.HasValue && model.OwnerType > -1)
                {
                    viewRigs = viewRigs.Where(t => t.OwnerType == model.OwnerType).ToList();
                }

                if (!string.IsNullOrEmpty(model.Sold))
                {
                    var isSold = model.Sold == "Yes";
                    if (isSold)
                    {
                        viewRigs = viewRigs.Where(t => t.SoldDate.HasValue).ToList();
                    }
                    else
                    {
                        viewRigs = viewRigs.Where(t => !t.SoldDate.HasValue).ToList();
                    }
                }
            }

            logString.AppendLine("Before rig loop: " + timer.ElapsedMilliseconds);

            if (viewRigs.Any())
            {
                foreach (var rig in viewRigs)
                {
                    //TODO: take DB calls out of loop
                    //rig.UpcomingRigComponents = await GetUpcomingRigComponentsByRigIdAsync(rig.Id);
                    //rig.CurrentRigComponents = await GetCurrentRigComponentsByRigIdAsync(rig.Id);

                    rig.UpcomingRigComponents = await GetUpcomingRigComponentsByRigIdAsync(rig.Id, rigs, getAllComponents, getAllMoveRecords, rentalItemsForRigs, customers);
                    rig.CurrentRigComponents = await GetCurrentRigComponentsByRigIdAsync(rig.Id, rigs, getAllComponents, getAllMoveRecords);


                    var container = rig.CurrentRigComponents.FirstOrDefault(c => (ComponentType)c.ComponentTypeId == ComponentType.Container);
                    if (container != null)
                    {
                        rig.HarnessSize = container.HarnessSize;
                        rig.HarnessMLW = container.HarnessMLW;
                        rig.ContainerSize = container.ModelSizeType;
                        rig.ContainerSerialNumber = container.SerialNumber;

                        var packVolumeMapings = getAllPackVolumeMappings.Where(t => t.RigComponentId == container.ComponentId).ToList();
                        var packVolumes = getAllPackVolumes.Where(t => packVolumeMapings.Select(p => p.PackVolumeSizeId).Contains(t.Id)).ToList();

                        rig.PackVolumeSizeIndex = packVolumes.Any() ? packVolumes.Min(t => t.DisplayIndex) : 0;
                        rig.PackVolumeRange = packVolumes.Any() ? packVolumes.Min(t => t.Name) + " - " + packVolumes.Max(t => t.Name) : "N/A";
                    }

                    var mainCanopy = rig.CurrentRigComponents.FirstOrDefault(c => (ComponentType)c.ComponentTypeId == ComponentType.MainCanopy);
                    if (mainCanopy != null)
                    {
                        rig.MainCanopyModel = mainCanopy.ModelName;
                        rig.MainCanopySize = mainCanopy.ModelSizeType;
                    }

                    var upcomingMainCanopy = rig.UpcomingRigComponents.FirstOrDefault(c => (ComponentType)c.ComponentTypeId == ComponentType.MainCanopy);
                    if (upcomingMainCanopy != null)
                    {
                        rig.PlannedMainCanopyModel = upcomingMainCanopy.ModelName;
                        rig.PlannedMainCanopySize = upcomingMainCanopy.ModelSizeType;
                    }
                    if (rig.OwnerType == (int)OwnerType.XDream)
                    {
                        var currentRental = rentalItemsForRigs.OrderBy(ri => ri.StartDate).FirstOrDefault(t => t.RigId.HasValue && t.RigId.Value == rig.Id);
                        if (currentRental != null)
                        {
                            var customer = customers.SingleOrDefault(c => c.Id == currentRental.CustomerId);

                            rig.CurrentRentalCustomerId = customer.Id;
                            //TODO: Do we need to reqrite this to take the DB call out of the loop, or does the caching handle it?
                            rig.CurrentRentalCustomerName = await _customerService.GetCustomerFullNameAsync(customer);
                            rig.CurrentRentalEndDate = currentRental.EndDate;

                            var rentalPeriod = rentalPeriodsForRigs.FirstOrDefault(t => t.CustomerId == currentRental.CustomerId);
                            if (rentalPeriod != null)
                            {
                                rig.CurrentRentalEndDate = rentalPeriod.EndDate;
                                rig.CurrentRentalIsEnding = !rentalPeriod.XeroRepeatingInvoiceId.HasValue; //!rentalPeriod.NextRenewalType.HasValue;
                            }

                        }
                    }

                }

            }

            logString.AppendLine("After rig loop: " + timer.ElapsedMilliseconds);

            await _logger.InformationAsync($"GetViewRigsAsync: {logString}");

            var records = new PagedList<ViewRigsItem>(viewRigs, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<Rig>> GetAllRigsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rRepository.GetAllAsync(query =>
            {
                    return from t in query
                           orderby t.RepackDueDate
                           select t;
                }, cache => cache.PrepareKeyForDefaultCache(_rigsAllCacheKey));

            var records = new PagedList<Rig>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<MinimalRigComponent>> GetAvailableRigComponentsForRigByRigIdAsync(int rigId, int componentType, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var getAllXDRigComponents = (await GetAllRigComponentsAsync()).Where(rc => rc.OwnerType == (int)OwnerType.XDream).ToList();
            var getCurrentRigComponents = await GetCurrentRigComponentsByRigIdAsync(rigId);
            var getPackSizeVolumes = (await GetAllPackVolumesAsync()).ToList();
            var getPackVolumeMappings = (await GetAllPackVolumeMappingsAsync()).ToList();
            var getAllRigComponentRigMoves = (await GetAllRigComponentRigMovesAsync()).ToList();
            var getAllRigs = (await GetAllRigsAsync()).ToList();

            var getAllRentalItems = (await GetAllRentalItemsAsync()).ToList();
            var getAllRentalCustomers = (await _customerService.GetAllCustomersAsync()).Where(c => getAllRentalItems.Select(ri => ri.CustomerId).Contains(c.Id)).ToList();

            var result = new List<MinimalRigComponent>();

            var getAllCurrentRigComponentMoves = getAllRigComponentRigMoves.Where(t => t.IsCurrent && t.IsComplete && t.RigToId != rigId).ToList();

            //Start with moves and work backwards to the component (so we know the location)
            foreach (var currentRigComponentMove in getAllCurrentRigComponentMoves)
            {
                var getRigComponent = getAllXDRigComponents.SingleOrDefault(t => t.Id == currentRigComponentMove.RigComponentId);

                //Not an XD component if not in the list
                if (getRigComponent == null)
                    continue;

                var getUpcomingRigMoveEvents = getAllRigComponentRigMoves.Where(t => !t.IsComplete && !t.IsCancelled && t.RigComponentId == currentRigComponentMove.RigComponentId);
                //var getUpcomingRigMoveEventItems = getUpcomingRigMoveEvents.Select(t => new RigComponentRigMoveItem {
                //    Id = t.Id,
                //    RigComponentId = t.RigComponentId,
                //    RigFromFriendlyName = "",
                //    RigToFriendlyName = getAllRigs.Where(s=> s.Id == t.RigToId).FirstOrDefault()?.Name,
                //    MoveDate = t.MoveDate,
                //    Reason = t.Reason,
                //    LocationText = t.LocationText,
                //    InspectionNotes = t.InspectionNotes
                //}).ToList();


                var getCurrentRigName = "No Rig";
                var getCurrentRigCustomerName = string.Empty;
                if (currentRigComponentMove.RigToId.HasValue)
                {
                    var currentRig = await GetRigByIdAsync(currentRigComponentMove.RigToId.Value);
                    getCurrentRigName = currentRig.Name;
                    var getCurrentRentalItem = getAllRentalItems.FirstOrDefault(ri => ri.RigId.HasValue && ri.RigId.Value == currentRigComponentMove.RigToId.Value && !ri.EndDate.HasValue); //(await GetAllRentalItemsByRigIdAsync(rigId)).Where(ri => !ri.EndDate.HasValue).FirstOrDefault();
                    if (getCurrentRentalItem != null)
                    {
                        var currentRigCustomer = getAllRentalCustomers.FirstOrDefault(c => c.Id == getCurrentRentalItem.CustomerId); //await _customerService.GetCustomerByIdAsync(getCurrentRentalItem.CustomerId);
                        getCurrentRigCustomerName = await _customerService.GetCustomerFullNameAsync(currentRigCustomer);
                    }
                }

                if (getRigComponent.RecievedDate.HasValue
                    && !getRigComponent.SoldDate.HasValue
                    && getRigComponent.ComponentTypeId == componentType)
                {
                    result.Add(new MinimalRigComponent
                    {
                        //ComponentMoveId = currentRigComponentMove.Id,
                        ComponentId = currentRigComponentMove.RigComponentId,
                        ComponentTypeId = getRigComponent.ComponentTypeId,
                        ModelName = getRigComponent.ModelName,
                        ModelSizeType = getRigComponent.ModelSizeType,
                        SerialNumber = getRigComponent.SerialNumber,
                        DOM = getRigComponent.DOM,
                        NextMaintenanceDate = getRigComponent.NextMaintenanceDate,
                        NextMaintenanceNotes = getRigComponent.NextMaintenanceNotes,
                        //UpcomingEvents = getUpcomingRigMoveEventItems,
                        CurrentRigId = currentRigComponentMove.RigToId,
                        //RigToId = currentRigComponentMove.RigToId,
                        RigLocation = getCurrentRigName,
                        RigLocationCustomer = getCurrentRigCustomerName,
                        Location = currentRigComponentMove.LocationText,
                        HarnessSize = getRigComponent.HarnessSize,
                        HarnessMLW = getRigComponent.HarnessMLW,
                        Colours = getRigComponent.Colours,
                        Accessories = getRigComponent.Accessories,
                        RecievedDate = getRigComponent.RecievedDate,
                        ExpectedDate = getRigComponent.ExpectedDate,
                        RequiredDate = getRigComponent.RequiredDate,
                        SoldDate = getRigComponent.SoldDate,
                        Serviceable = currentRigComponentMove.IsServiceable,
                        JumpTotal = currentRigComponentMove.JumpTotal,
                        StockValue = getRigComponent.StockValue,
                        ListPrice = getRigComponent.ListPrice,
                        MainCanopyPackVolumeId = getRigComponent.MainCanopyPackVolumeId
                    });
                }

            }

            //var container = getCurrentContainerForRig(rigId);
            var containerPackVolumes = (await GetPackVolumesForContainerByRigIdAsync(rigId)).Select(t => t.Id).ToList();

            foreach (var availableComponent in result)
            {
                //Duplicated above
                //if (availableComponent.CurrentRigId != null && availableComponent.CurrentRigId.HasValue)
                //{
                //    var currentRig = await GetRigByIdAsync(availableComponent.CurrentRigId.Value);
                //    availableComponent.RigLocation = currentRig.Name;
                //}

                var moveItems = new List<RigComponentRigMoveItem>();
                var getUpcomingRigMoveEvents = getAllRigComponentRigMoves.Where(t => !t.IsComplete && !t.IsCancelled && t.RigComponentId == availableComponent.ComponentId).ToList();

                foreach (var upcomingRigMoveEvent in getUpcomingRigMoveEvents)
                {
                    if (upcomingRigMoveEvent.PreviousRigComponentRigMoveId != null && upcomingRigMoveEvent.PreviousRigComponentRigMoveId.HasValue)
                    {
                        var getPreviousRigMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.Id == upcomingRigMoveEvent.PreviousRigComponentRigMoveId);

                        if (getPreviousRigMoveRecord != null)
                        {
                            upcomingRigMoveEvent.PreviousRigComponentRigMove = getPreviousRigMoveRecord;
                        }
                    }
                    //moveItems.Add(new RigComponentRigMoveItem {
                    //    Id = upcomingRigMoveEvent.Id,
                    //    RigComponentId = upcomingRigMoveEvent.RigComponentId,
                    //    RigFromFriendlyName = getAllRigs.Where(s => s.Id == upcomingRigMoveEvent.PreviousRigComponentRigMove?.RigToId).FirstOrDefault()?.Name,
                    //    RigToFriendlyName = getAllRigs.Where(s => s.Id == upcomingRigMoveEvent.RigToId).FirstOrDefault()?.Name,
                    //    MoveDate = upcomingRigMoveEvent.MoveDate,
                    //    LocationText = upcomingRigMoveEvent.LocationText
                    //});
                }

                moveItems = getUpcomingRigMoveEvents.Select(t => new RigComponentRigMoveItem
                {
                    Id = t.Id,
                    RigComponentId = t.RigComponentId,
                    RigFromFriendlyName = "",
                    RigToFriendlyName = getAllRigs.Where(s => s.Id == t.RigToId).FirstOrDefault()?.Name,
                    MoveDate = t.MoveDate,
                    Reason = t.Reason,
                    LocationText = t.LocationText,
                    InspectionNotes = t.InspectionNotes
                }).ToList();

                //availableComponent.UpcomingEvents = getUpcomingRigMoveEvents;
                availableComponent.UpcomingEvents = moveItems;

                //If it's not a main, don't check compatibility
                availableComponent.IsCompatible = availableComponent.ComponentTypeId != (int)ComponentType.MainCanopy ||
                    (availableComponent.MainCanopyPackVolumeId.HasValue &&
                    containerPackVolumes.Contains(availableComponent.MainCanopyPackVolumeId.Value));

            }

            //result = result.Where(t => !t.IsCompatible.HasValue || t.IsCompatible.Value).ToList(); //Only compatible or unknown compatibility
            result = result.Where(t => t.IsCompatible.HasValue && t.IsCompatible.Value).ToList(); //Only compatible

            result = result.Where(a => !getCurrentRigComponents.Any(t => t.ComponentId == a.ComponentId)).ToList(); //Ignore current components

            var records = new PagedList<MinimalRigComponent>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<MinimalRigComponent>> GetUpcomingRigComponentsByRigIdAsync(int rigId, List<Rig> rigList,
                                                                                                                    List<RigComponent> componentList,
                                                                                                                    List<RigComponentRigMove> moveList,
                                                                                                                    List<RentalItem> rentalItemList,
                                                                                                                    List<Customer> customerList,
            int pageIndex = 0, int pageSize = int.MaxValue)
        {

            var result = new List<MinimalRigComponent>();

            var getPlannedMovesForRig = moveList.Where(t => !t.IsCurrent && !t.IsComplete && !t.IsCancelled && t.RigToId == rigId).ToList();

            foreach (var plannedMove in getPlannedMovesForRig)
            {
                var getRigComponent = componentList.SingleOrDefault(t => t.Id == plannedMove.RigComponentId);
                var getCurrentMoveForComponent = moveList.SingleOrDefault(t => t.RigComponentId == plannedMove.RigComponentId && t.IsCurrent && t.IsComplete);

                var getUpcomingRigMoveEvents = moveList.Where(t => !t.IsComplete && !t.IsCancelled && t.RigComponentId == plannedMove.RigComponentId && t.Id != plannedMove.Id).ToList();
                var getUpcomingRigMoveEventItems = getUpcomingRigMoveEvents.Select(t => new RigComponentRigMoveItem
                {
                    Id = t.Id,
                    RigComponentId = t.RigComponentId,
                    RigFromFriendlyName = "",
                    RigToFriendlyName = rigList.Where(s => s.Id == t.RigToId).FirstOrDefault()?.Name,
                    MoveDate = t.MoveDate,
                    Reason = t.Reason
                }).ToList();

                var getCurrentRigName = "No Rig";
                var getCurrentRigCustomerName = "No Customer";

                //if (plannedMove.RigToId.HasValue)
                if (getCurrentMoveForComponent.RigToId.HasValue)
                {
                    //var currentRig = await GetRigByIdAsync(plannedMove.RigToId.Value);
                    var currentRig = rigList.Find(r => r.Id == getCurrentMoveForComponent.RigToId.Value);
                    getCurrentRigName = currentRig.Name;
                    var getCurrentRentalItem = rentalItemList.FirstOrDefault(ri => ri.RigId.HasValue && ri.RigId.Value == rigId && !ri.EndDate.HasValue); //(await GetAllRentalItemsByRigIdAsync(rigId)).Where(ri => !ri.EndDate.HasValue).FirstOrDefault();
                    if (getCurrentRentalItem != null)
                    {
                        var currentRigCustomer = customerList.FirstOrDefault(c => c.Id == getCurrentRentalItem.CustomerId); //await _customerService.GetCustomerByIdAsync(getCurrentRentalItem.CustomerId);
                        getCurrentRigCustomerName = await _customerService.GetCustomerFullNameAsync(currentRigCustomer);
                    }
                }

                result.Add(new MinimalRigComponent
                {
                    ComponentId = plannedMove.RigComponentId,
                    ComponentTypeId = getRigComponent.ComponentTypeId,
                    ModelName = getRigComponent.ModelName,
                    ModelSizeType = getRigComponent.ModelSizeType,
                    SerialNumber = getRigComponent.SerialNumber,
                    DOM = getRigComponent.DOM,
                    NextMaintenanceDate = getRigComponent.NextMaintenanceDate,
                    NextMaintenanceNotes = getRigComponent.NextMaintenanceNotes,
                    //UpcomingEvents = getUpcomingRigMoveEventItems,
                    CurrentRigId = getCurrentMoveForComponent.RigToId,
                    //RigToId = currentRigComponentMove.RigToId,
                    RigLocation = getCurrentRigName,
                    RigLocationCustomer = getCurrentRigCustomerName,
                    Location = getCurrentMoveForComponent.LocationText,
                    HarnessSize = getRigComponent.HarnessSize,
                    HarnessMLW = getRigComponent.HarnessMLW,
                    Colours = getRigComponent.Colours,
                    Accessories = getRigComponent.Accessories,
                    RecievedDate = getRigComponent.RecievedDate,
                    ExpectedDate = getRigComponent.ExpectedDate,
                    RequiredDate = getRigComponent.RequiredDate,
                    SoldDate = getRigComponent.SoldDate,
                    Serviceable = getCurrentMoveForComponent.IsServiceable,
                    JumpTotal = getCurrentMoveForComponent.JumpTotal,
                    StockValue = getRigComponent.StockValue,
                    ListPrice = getRigComponent.ListPrice,
                    MainCanopyPackVolumeId = getRigComponent.MainCanopyPackVolumeId
                });
            }

            var records = new PagedList<MinimalRigComponent>(result, pageIndex, pageSize);
            return records;
        }

        public virtual async Task<IPagedList<MinimalRigComponent>> GetUpcomingRigComponentsByRigIdAsync(int rigId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var getAllRigComponentRigMoves = (await GetAllRigComponentRigMovesAsync()).ToList();
            var getAllRigComponents = (await GetAllRigComponentsAsync()).ToList();
            var getAllRigs = (await GetAllRigsAsync()).ToList();

            var getAllRentalItems = (await GetAllRentalItemsAsync()).ToList();
            var getAllRentalCustomers = (await _customerService.GetAllCustomersAsync()).Where(c => getAllRentalItems.Select(ri => ri.CustomerId).Contains(c.Id)).ToList();

            var result = await GetUpcomingRigComponentsByRigIdAsync(rigId, getAllRigs, getAllRigComponents, getAllRigComponentRigMoves, getAllRentalItems, getAllRentalCustomers, pageIndex, pageSize);

            var records = new PagedList<MinimalRigComponent>(result, pageIndex, pageSize);
            return records;
        }

        public virtual async Task<IPagedList<MinimalRigComponent>> GetCurrentRigComponentsByRigIdAsync(int rigId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var getAllRigComponentRigMoves = (await GetAllRigComponentRigMovesAsync()).ToList();
            var getAllRigComponents = (await GetAllRigComponentsAsync()).ToList();
            var getAllRigs = (await GetAllRigsAsync()).ToList();

            var result = await GetCurrentRigComponentsByRigIdAsync(rigId, getAllRigs, getAllRigComponents, getAllRigComponentRigMoves, pageIndex, pageSize);

            var records = new PagedList<MinimalRigComponent>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<MinimalRigComponent>> GetCurrentRigComponentsByRigIdAsync(int rigId,
                                                                                                        List<Rig> rigs,
                                                                                                        List<RigComponent> rigComponents,
                                                                                                        List<RigComponentRigMove> rigComponentRigMoves,
                                                                                                        int pageIndex = 0, int pageSize = int.MaxValue)
        {

            var result = new List<MinimalRigComponent>();

            var getCurrentRigComponentMoves = rigComponentRigMoves.Where(t => t.IsCurrent && t.RigToId == rigId).ToList();

            foreach (var currentRigComponentMove in getCurrentRigComponentMoves)
            {
                var getRigComponent = rigComponents.SingleOrDefault(t => t.Id == currentRigComponentMove.RigComponentId);

                var getUpcomingRigMoveEvents = rigComponentRigMoves.Where(t => !t.IsComplete && !t.IsCancelled && t.RigComponentId == currentRigComponentMove.RigComponentId).ToList();
                var getUpcomingRigMoveEventItems = getUpcomingRigMoveEvents.Select(t => new RigComponentRigMoveItem
                {
                    Id = t.Id,
                    RigComponentId = t.RigComponentId,
                    RigFromFriendlyName = "",
                    RigToId = t.RigToId,
                    RigToFriendlyName = rigs.Where(s => s.Id == t.RigToId).FirstOrDefault()?.Name,
                    MoveDate = t.MoveDate,
                    Reason = t.Reason
                }).ToList();

                if (getRigComponent == null)
                {
                    continue;
                }

                result.Add(new MinimalRigComponent
                {
                    ComponentId = currentRigComponentMove.RigComponentId,
                    ComponentTypeId = getRigComponent.ComponentTypeId,
                    ComponentTypeName = GetEnumDescription((ComponentType)getRigComponent.ComponentTypeId),
                    CurrentRigId = currentRigComponentMove.RigToId,
                    Location = currentRigComponentMove.LocationText,
                    ModelName = getRigComponent.ModelName,
                    ModelSizeType = getRigComponent.ModelSizeType,
                    SerialNumber = getRigComponent.SerialNumber,
                    NextMaintenanceNotes = getRigComponent.NextMaintenanceNotes,
                    DOM = getRigComponent.DOM,
                    NextMaintenanceDate = getRigComponent.NextMaintenanceDate,
                    UpcomingEvents = getUpcomingRigMoveEventItems,
                    HarnessSize = getRigComponent.HarnessSize,
                    HarnessMLW = getRigComponent.HarnessMLW,
                    Colours = getRigComponent.Colours,
                    Accessories = getRigComponent.Accessories,
                    RecievedDate = getRigComponent.RecievedDate,
                    ExpectedDate = getRigComponent.ExpectedDate,
                    RequiredDate = getRigComponent.RequiredDate,
                    SoldDate = getRigComponent.SoldDate,
                    Serviceable = currentRigComponentMove.IsServiceable,
                    JumpTotal = currentRigComponentMove.JumpTotal,
                    StockValue = getRigComponent.StockValue,
                    ListPrice = getRigComponent.ListPrice,
                    LineType = getRigComponent.LineType,
                });

            }

            var records = new PagedList<MinimalRigComponent>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<MinimalRigComponentHistory>> GetRigComponentHistoryByRigIdAsync(int rigId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var getAllRigComponentRigMoves = await GetAllRigComponentRigMovesAsync();
            var getAllRigComponents = await GetAllRigComponentsAsync();
            var getallRigs = await GetAllRigsAsync();

            var result = new List<MinimalRigComponentHistory>();

            var movesIntoRig = getAllRigComponentRigMoves.Where(t => t.RigToId == rigId && t.IsComplete && !t.IsCancelled && t.MoveDate.HasValue).ToList();

            foreach (var moveRecord in movesIntoRig)
            {

                var getRigComponent = getAllRigComponents.SingleOrDefault(t => t.Id == moveRecord.RigComponentId);

                var previousMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.Id == moveRecord.PreviousRigComponentRigMoveId);
                var nextMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.PreviousRigComponentRigMoveId == moveRecord.Id);

                var hasMoved = (previousMoveRecord == null || previousMoveRecord.RigToId != moveRecord.RigToId);

                if (hasMoved)
                {

                    var mrch = new MinimalRigComponentHistory
                    {
                        ComponentMoveId = moveRecord.Id,
                        ComponentId = moveRecord.RigComponentId,
                        ComponentTypeId = getRigComponent.ComponentTypeId,
                        ModelName = getRigComponent.ModelName,
                        ModelSizeType = getRigComponent.ModelSizeType,
                        SerialNumber = getRigComponent.SerialNumber,
                        DateIn = moveRecord.MoveDate,
                        DOM = getRigComponent.DOM,
                        Colours = getRigComponent.Colours,
                    };

                    if (previousMoveRecord != null)
                    {
                        if (previousMoveRecord.RigToId.HasValue)
                        {
                            var previousRig = getallRigs.SingleOrDefault(t => t.Id == previousMoveRecord.RigToId.Value);

                            mrch.FromRigId = previousMoveRecord.RigToId;
                            mrch.FromRigName = previousRig?.Name;
                        }
                        else
                        {
                            mrch.FromRigName = previousMoveRecord.LocationText;
                        }
                    }

                    if (nextMoveRecord != null)
                    {
                        var traceRecord = nextMoveRecord;
                        while (traceRecord != null && traceRecord.RigToId == moveRecord.RigToId)
                        {
                            traceRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.PreviousRigComponentRigMoveId == traceRecord.Id);
                        }

                        if (traceRecord != null)
                        {
                            mrch.DateOut = traceRecord.MoveDate;
                            if (traceRecord.RigToId.HasValue)
                            {
                                var nextRig = getallRigs.SingleOrDefault(t => t.Id == traceRecord.RigToId.Value);

                                mrch.ToRigId = traceRecord.RigToId;
                                mrch.ToRigName = nextRig.Name;
                            }
                            else
                            {
                                mrch.ToRigName = traceRecord.LocationText;
                            }
                        }

                        //mrch.DateOut = nextMoveRecord.MoveDate.Value;
                        //if (nextMoveRecord.RigToId.HasValue)
                        //{
                        //    var nextRig = getallRigs.SingleOrDefault(t => t.Id == nextMoveRecord.RigToId.Value);

                        //    mrch.ToRigId = nextMoveRecord.RigToId;
                        //    mrch.ToRigName = nextRig.Name;
                        //}
                        //else
                        //{
                        //    mrch.ToRigName = nextMoveRecord.LocationText;
                        //}

                    }

                    result.Add(mrch);
                }
                //}

            }

            var records = new PagedList<MinimalRigComponentHistory>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<MoveInspectViewModel> DeleteMoveAsync(MoveInspectViewModel model)
        {
            var getRigComponentMoveRecord = await _rComponentRigMoveRepository.GetByIdAsync(model.Id, cache => default);

            if (getRigComponentMoveRecord == null)
                throw new NopException("Unable to locate move record, please reload and try again.");

            if (getRigComponentMoveRecord.IsComplete || getRigComponentMoveRecord.IsCurrent)
                throw new NopException("Unable to delete a completed move.");

            //if (getRigComponentMoveRecord.IsCurrent)
            //{
            //    var rigComponentMoveRecords = (await GetAllRigComponentRigMovesAsync())
            //        .Where(t => t.RigComponentId == getRigComponentMoveRecord.RigComponentId && t.Id != getRigComponentMoveRecord.Id)
            //        .OrderByDescending(t => t.MoveDate)
            //        .FirstOrDefault();

            //    if (rigComponentMoveRecords != null)
            //    {

            //        rigComponentMoveRecords.IsCurrent = true;
            //        rigComponentMoveRecords.InspectionNotes += $" (System set Current on {DateTime.UtcNow:dd/mm/yy HH:mm})";

            //        await _rComponentRigMoveRepository.UpdateAsync(rigComponentMoveRecords);

            //    }
            //}
            //getRigComponentMoveRecord.IsCurrent = false;

            getRigComponentMoveRecord.IsCancelled = true;
            getRigComponentMoveRecord.InspectionNotes += $" (Cancelled on {DateTime.UtcNow:dd/mm/yy HH:mm})";

            await _rComponentRigMoveRepository.UpdateAsync(getRigComponentMoveRecord);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            model.Notification = "Planned move has been cancelled";
            model.NotificationLevel = "warning";

            return model;
        }

        public virtual async Task<String> GetSaleDescriptionForRigAsync(IPagedList<MinimalRigComponent> components)
        {
            //Stopwatch stopwatch = new Stopwatch();
            //stopwatch.Start();

            var orderedComponents = components.OrderBy(t => t.ComponentTypeId);

            var result = new StringBuilder();

            var title = String.Join(", ", orderedComponents.Select(t => $"{t.ModelName} {t.ModelSizeType}"));
            result.Append($"<h2>{title}</h2>");

            var listPrice = orderedComponents.Sum(t => t.ListPrice);
            result.Append($"<b>{listPrice}</b> ({(double)listPrice / 1.2} ex VAT) <br />");

            foreach (var component in orderedComponents)
            {
                switch (component.ComponentTypeId)
                {
                    case (int)ComponentType.Container:
                        result.Append($"<h3>{component.ModelName} Container</h3>");
                        result.Append("<ul>");
                        result.Append($"<li><b>Colours: </b>{component.Colours}</li>");
                        result.Append($"<li><b>DOM: </b>{component.DOM?.ToString("MMMM yyyy")}</li>");
                        result.Append($"<li><b>Harness: </b>{component.HarnessSize}</li>"); //TODO: Show height
                        result.Append($"<li><b>Container Size: </b>{component.ModelSizeType}</li>"); //TODO: Show example canopies
                        result.Append("</ul>");
                        break;
                    case (int)ComponentType.ReserveCanopy:
                        result.Append($"<h3>{component.ModelName} {component.ModelSizeType} Reserve</h3>");
                        result.Append("<ul>");
                        result.Append($"<li><b>Colours: </b>{component.Colours}</li>");
                        result.Append($"<li><b>DOM: </b>{component.DOM?.ToString("MMMM yyyy")}</li>");
                        //result.Append($"<li><b>Packs: </b>{component.HarnessSize}</li>"); //TODO: 
                        result.Append("</ul>");
                        break;
                    case (int)ComponentType.AAD:
                        result.Append($"<h3>{component.ModelName} {component.ModelSizeType} AAD</h3>");
                        result.Append("<ul>");
                        result.Append($"<li><b>DOM: </b>{component.DOM?.ToString("MMMM yyyy")}</li>");
                        result.Append($"<li><b>Next Service: </b>{component.NextMaintenanceDate?.ToString("MM/yyyy")}</li>");
                        result.Append("</ul>");
                        break;
                    case (int)ComponentType.MainCanopy:

                        var lastMove = await GetCurrentMoveRecordForComponentAsync(component.ComponentId);
                        var getLastRelineRecord = (await GetAllRigComponentRigMovesAsync()).Where(t => t.RigComponentId == component.ComponentId && t.IsComplete && !t.IsCancelled && t.IsReline && t.PreviousRigComponentRigMoveId.HasValue).OrderByDescending(t => t.MoveDate).FirstOrDefault();

                        result.Append($"<h3>{component.ModelName} {component.ModelSizeType} Main</h3>");
                        result.Append("<ul>");
                        result.Append($"<li><b>Colours: </b>{component.Colours}</li>");
                        result.Append($"<li><b>DOM: </b>{component.DOM?.ToString("MMMM yyyy")}</li>");
                        result.Append($"<li><b>Jumps: </b>{lastMove.JumpTotal} (As of {lastMove.MoveDate?.ToString("MMM yyyy")})</li>");
                        if (getLastRelineRecord != null) //TODO: Line trim TEST
                        {
                            result.Append($"<li><b>Lines: </b>{(lastMove.JumpTotal - getLastRelineRecord.JumpTotal)} (relined at {getLastRelineRecord.JumpTotal} jumps {getLastRelineRecord.MoveDate?.ToString("MMMM yyyy")}) </li>");
                        }
                        else
                        {
                            result.Append($"<li><b>Lines: </b> Original </li>");
                        }
                        if (!string.IsNullOrWhiteSpace(component.LineType)
                            && (component.LineType.ToLower().Contains("microline") || component.LineType.ToLower().Contains("spectra"))
                            && lastMove.LineTrim.HasValue)
                        {
                            result.Append($"<li><b>Line Trim: </b>{lastMove.LineTrim.Value}\"</li>");
                        }
                        result.Append("</ul>");
                        break;

                }
            }

            //Debug.WriteLine( result.ToString() );
            //Debug.WriteLine(stopwatch.Elapsed.ToString());
            //Console.Write(stopwatch.Elapsed.ToString());
            return result.ToString();
        }

        public virtual async Task<ViewRigModel> ViewRigAsync(int rigId, int availableComponentType = 0)
        {
            var logString = new StringBuilder();
            var timer = new Stopwatch();
            timer.Start();

            var getRig = await GetRigByIdAsync(rigId);
            logString.AppendLine($"Load rig: {timer.ElapsedMilliseconds}");

            var getCurrentRigComponents = await GetCurrentRigComponentsByRigIdAsync(rigId);
            logString.AppendLine($"Load current: {timer.ElapsedMilliseconds}");

            var getUpcomingRigComponents = await GetUpcomingRigComponentsByRigIdAsync(rigId); //TODO: Slow

            logString.AppendLine($"Load upcoming: {timer.ElapsedMilliseconds}"); //3s - 6s //TODO: 45 - 227 seconds @ Aug 2026!!

            var saleDesc = await GetSaleDescriptionForRigAsync(getCurrentRigComponents);

            if (availableComponentType == 0)
            {
                if (!getCurrentRigComponents.Union(getUpcomingRigComponents).Any(t => t.ComponentTypeId == (int)ComponentType.Container))
                {
                    availableComponentType = (int)ComponentType.Container;
                }
                else if (!getCurrentRigComponents.Union(getUpcomingRigComponents).Any(t => t.ComponentTypeId == (int)ComponentType.ReserveCanopy))
                {
                    availableComponentType = (int)ComponentType.ReserveCanopy;
                }
                else if (!getCurrentRigComponents.Union(getUpcomingRigComponents).Any(t => t.ComponentTypeId == (int)ComponentType.AAD))
                {
                    availableComponentType = (int)ComponentType.AAD;
                }
                else
                {
                    availableComponentType = (int)ComponentType.MainCanopy;
                }
            }

            var getAvailableRigComponents = await GetAvailableRigComponentsForRigByRigIdAsync(rigId, availableComponentType);
            var getRigComponentHistory = await GetRigComponentHistoryByRigIdAsync(rigId);

            logString.AppendLine($"Load available and history: {timer.ElapsedMilliseconds}"); //+8.5s

            var getRentalItems = (await GetAllRentalItemsByRigIdAsync(rigId)).OrderByDescending(ri => ri.StartDate).ToList();
            var getRentalItemCustomers = new List<ViewCustomerRentalItem>();

            var customerIds = getRentalItems.Select(t => t.CustomerId).Distinct().ToList();
            var getRentalCustomerPeriods = (await GetAllRentalPeriodsAsync()).Where(t => t.EndDate > DateTime.Now && customerIds.Contains(t.CustomerId)).ToList();

            logString.AppendLine($"Load rental items and customers: {timer.ElapsedMilliseconds}");

            foreach (var item in getRentalItems)
            {
                var customer = await _customerService.GetCustomerByIdAsync(item.CustomerId);

                var rentalItem = new ViewCustomerRentalItem
                {
                    Id = item.Id,
                    CustomerId = item.CustomerId,
                    CustomerName = await _customerService.GetCustomerFullNameAsync(customer),
                    //CustomerEmail = customer.Email,
                    StartDate = item.StartDate,
                    EndDate = item.EndDate,
                };

                var rentalPeriod = getRentalCustomerPeriods.FirstOrDefault(t => t.CustomerId == item.CustomerId);
                if (rentalPeriod != null)
                {
                    rentalItem.CustomerNextRenewalDate = rentalPeriod.EndDate;
                }

                getRentalItemCustomers.Add(rentalItem);
            }

            logString.AppendLine($"End rental item loop: {timer.ElapsedMilliseconds}");

            var rentalTransactions = await GetAllRentalTransactionsByRigId(getRig.Id);
            //var rentalTransactionModels = rentalTransactions.Select(rt => new ViewRentalTransactionModel
            //{
            //    CustomerId = rt.CustomerId,
            //    //CustomerName = await _customerService.GetCustomerFullNameAsync(await _customerService.GetCustomerByIdAsync(rt.CustomerId)),
            //    TransactionState = rt.TransactionState,
            //    TransactionType = rt.TransactionType,
            //    TransactionStartDate = rt.TransactionStartDate,
            //    TransactionEndDate = rt.TransactionEndDate
            //});
            //foreach (var transaction in rentalTransactionModels)
            //{
            //    var customer = await _customerService.GetCustomerByIdAsync(transaction.CustomerId);
            //    //var customer = await _customerService.GetCustomerByEmailAsync(transaction.EmailAddress);
            //    var name = await _customerService.GetCustomerFullNameAsync(customer);
            //    transaction.CustomerName = name;
            //}

            var rentalTransactionModels = new List<ViewRentalTransactionModel>();
            foreach (var transaction in rentalTransactions)
            {
                var customer = await _customerService.GetCustomerByIdAsync(transaction.CustomerId);
                //var customer2 = await _customerService.GetCustomerByEmailAsync(transaction.EmailAddress);
                var name = await _customerService.GetCustomerFullNameAsync(customer);

                var newModel = new ViewRentalTransactionModel
                {
                    CustomerId = transaction.CustomerId,
                    CustomerName = name,
                    TransactionState = transaction.TransactionState,
                    TransactionType = transaction.TransactionType,
                    TransactionStartDate = transaction.TransactionStartDate,
                    TransactionEndDate = transaction.TransactionEndDate
                };
                rentalTransactionModels.Add(newModel);
            }

            logString.AppendLine($"End rental transactions loop: {timer.ElapsedMilliseconds}");

            var currentMain = getCurrentRigComponents.Where(t => t.ComponentTypeId == (int)ComponentType.MainCanopy).FirstOrDefault();
            RigComponentRigMove lastInspection = null;
            int rentalsSiceLast = 0;
            if (currentMain != null)
            {
                lastInspection = await GetCurrentMoveRecordForComponentAsync(currentMain.ComponentId);
                if (lastInspection.MoveDate.HasValue)
                {
                    rentalsSiceLast = rentalTransactions.Where(t => t.TransactionStartDate > lastInspection.MoveDate.Value
                    && t.TransactionType == (int)TransactionType.Rental
                    && t.TransactionEndDate.HasValue
                    && t.TransactionState == (int)TransactionState.Complete).Count();
                }
            }

            logString.AppendLine($"Complete: {timer.ElapsedMilliseconds}");
            await _logger.InformationAsync($"ViewRigAsync: {logString.ToString()}");

            return new ViewRigModel
            {
                RigId = rigId,
                RigName = getRig.Name,
                RepackDueDate = getRig.RepackDueDate,
                WebListedProductId = getRig.WebListedProductId,
                WebListedPriceOverride = getRig.WebListedPriceOverride,
                AvailableToRentalCustomerForPurchase = getRig.AvailableToRentalCustomerForPurchase,
                Notes = getRig.Notes,
                RentListed = getRig.RentListed,
                ShortRentListed = getRig.ShortRentListed,
                WebSaleList = getRig.WebSaleList,
                RigComponents = getCurrentRigComponents,
                AvailableRigComponents = getAvailableRigComponents,
                ComponentHistory = getRigComponentHistory,
                RentalCustomers = getRentalItemCustomers.OrderByDescending(t => t.StartDate).ToList(),
                SelectedAvailableRigComponentType = availableComponentType,
                UpcomingRigComponents = getUpcomingRigComponents,
                RentalTransactions = rentalTransactionModels.ToList(),
                LastInspection = lastInspection,
                RentalsSinceLastInspection = rentalsSiceLast,
                SaleDescription = saleDesc,
                RentalStateId = getRig.RentalState,
                OwnerType = getRig.OwnerType,
                SoldDate = getRig.SoldDate
            };
        }

        public virtual async Task<UpdateItemResponse> UpdateRigAsync(int rigId, ViewRigModel model)
        {

            var getRig = await GetRigByIdAsync(rigId);

            if (getRig == null)
            {
                return new UpdateItemResponse { Success = false, Notification = "Unable to locate rig.", NotificationLevel = "warning" };
            }

            //Changed this to updating the repack date when a reserve inspection is added

            //if (getRig.RepackDueDate != model.RepackDueDate)
            //{
            //    var components = await GetCurrentRigComponentsByRigIdAsync(rigId);
            //    var reserve = components.Where(t => t.ComponentTypeId == (int)ComponentType.ReserveCanopy).FirstOrDefault();
            //    if (reserve == null)
            //    {
            //        var reserveMoveRecord = await GetCurrentMoveRecordForComponentAsync(reserve.ComponentId);
            //        if (reserveMoveRecord != null)
            //        {
            //            //Add an inspection to the reserve
            //            var repackInspection = new RigComponentRigMove
            //            {
            //                RigComponentId = reserve.ComponentId,
            //                MoveDate = DateTime.Now,
            //                IsComplete = true,
            //                Reason = "Reserve repack",
            //                IsServiceable = true,
            //                InspectionNotes = $"Reserve repack (changed from {getRig.RepackDueDate?.ToShortDateString()} to {model.RepackDueDate?.ToShortDateString()})",
            //                IsReline = false,
            //                JumpsSinceLastMove = 0,
            //                JumpTotal = 0,
            //                IsCurrent = true,
            //                LocationText = reserveMoveRecord.LocationText,
            //                IsCancelled = false,
            //                PreviousRigComponentRigMoveId = reserveMoveRecord.Id
            //            };

            //            await _rComponentRigMoveRepository.InsertAsync(repackInspection, false);
            //        }
            //    }

            //}

            getRig.Id = rigId;
            getRig.Name = model.RigName;
            getRig.RentalState = model.RentalStateId;
            getRig.RepackDueDate = model.RepackDueDate;
            getRig.WebListedProductId = model.WebListedProductId;
            getRig.WebListedPriceOverride = model.WebListedPriceOverride;
            getRig.AvailableToRentalCustomerForPurchase = model.AvailableToRentalCustomerForPurchase;
            getRig.Notes = model.Notes ?? string.Empty;
            getRig.RentListed = model.RentListed;
            getRig.ShortRentListed = model.ShortRentListed;
            getRig.WebSaleList = model.WebSaleList;
            getRig.Deleted = false;

            var ownerTypeChanged = (model.OwnerType != getRig.OwnerType);
            getRig.OwnerType = model.OwnerType;

            //Setting sold date
            if (!getRig.SoldDate.HasValue && model.SoldDate.HasValue && !ownerTypeChanged)
                getRig.OwnerType = (int)OwnerType.Customer;

            //TODO: Update sold date of components?
            getRig.SoldDate = model.SoldDate;

            await _rRepository.UpdateAsync(getRig, false);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new UpdateItemResponse { Success = true, Notification = "Successfully updated rig.", NotificationLevel = "success" };
        }

        public virtual async Task<Rig> AddRigAsync(AddRigModel model)
        {
            var newRig = new Rig
            {
                Name = model.RigName,
                RepackDueDate = model.RepackDueDate,
                RentListed = model.RentListed,
                WebListedProductId = model.WebListedProductId,
                WebSaleList = model.WebSaleList,
                WebListedPriceOverride = model.WebListedPriceOverride,
                AvailableToRentalCustomerForPurchase = model.AvailableToRentalCustomerForPurchase,
                Notes = model.Notes ?? string.Empty,
                OwnerType = model.OwnerType,
                Deleted = false,
                ShortRentListed = false
            };
            await _rRepository.InsertAsync(newRig, false);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return newRig;
        }

        #endregion

        #region "Rig Components"


        public virtual async Task<RigComponent> GetRigComponentByIdAsync(int rigComponentId)
        {
            return await _rComponentRepository.GetByIdAsync(rigComponentId);
        }

        public virtual async Task<RigComponent> GetRigComponentBySerialNumberAsync(string serialNumber)
        {
            return (await _rComponentRepository.GetAllAsync(r => r)).Where(rc => rc.SerialNumber == serialNumber).FirstOrDefault();
        }

        public virtual async Task<ViewRigComponentModel> ViewRigComponentAsync(int rigComponentId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var logString = new StringBuilder();
            var timer = new Stopwatch();
            timer.Start();

            var getRigComponent = await GetRigComponentByIdAsync(rigComponentId);
            var getMoveRecords = await GetAllRigComponentRigMovesAsync();

            var relineJumpCount = 0;
            var getLastRelineRecord = getMoveRecords.Where(t => t.RigComponentId == rigComponentId && t.IsComplete && !t.IsCancelled && t.IsReline).OrderByDescending(t => t.MoveDate).FirstOrDefault();
            if (getLastRelineRecord != null)
                relineJumpCount = (getLastRelineRecord.JumpTotal);

            var getRentalItems = (await GetAllRentalItemsByComponentIdAsync(rigComponentId)).ToList();
            var getRentalItemCustomers = new List<RentalItemViewModel>();

            logString.AppendLine($"Load from db: {timer.ElapsedMilliseconds}");

            foreach (var item in getRentalItems)
            {
                var customer = await _customerService.GetCustomerByIdAsync(item.CustomerId);

                var rentalItem = new RentalItemViewModel
                {
                    CustomerId = item.CustomerId,
                    CustomerName = await _customerService.GetCustomerFullNameAsync(customer),
                    CustomerEmail = customer.Email,
                    StartDate = item.StartDate,
                    EndDate = item.EndDate,
                    Id = item.Id,
                    ComponentId = item.ComponentId,
                    ComponentSN = (await GetRigComponentByIdAsync(item.ComponentId.Value))?.SerialNumber //Null check should not be required since the list is filtered to those with component id
                };
                getRentalItemCustomers.Add(rentalItem);
            }

            logString.AppendLine($"Complete retnal items loop: {timer.ElapsedMilliseconds}");

            var rigComponent = new ViewRigComponentModel
            {
                Id = getRigComponent.Id,
                ComponentTypeId = getRigComponent.ComponentTypeId,
                DOM = getRigComponent.DOM,
                ExpectedDate = getRigComponent.ExpectedDate,
                HarnessSize = getRigComponent.HarnessSize,
                ListPrice = getRigComponent.ListPrice,
                ModelName = getRigComponent.ModelName,
                ModelSizeType = getRigComponent.ModelSizeType,
                LineType = getRigComponent.LineType,
                NextMaintenanceDate = getRigComponent.NextMaintenanceDate,
                OwnerType = getRigComponent.OwnerType,
                RecievedDate = getRigComponent.RecievedDate,
                SerialNumber = getRigComponent.SerialNumber,
                StockValue = getRigComponent.StockValue,
                WebRentList = getRigComponent.WebRentList,
                WebSaleList = getRigComponent.WebSaleList,
                RigComponentMoveRecords = getMoveRecords.Where(t => t.RigComponentId == rigComponentId)
                .Select(rcmr => new RigComponentRigMoveItem
                {
                    Id = rcmr.Id,
                    RigToId = rcmr.RigToId,
                    MoveDate = rcmr.MoveDate,
                    IsComplete = rcmr.IsComplete,
                    IsCurrent = rcmr.IsCurrent,
                    IsServiceable = rcmr.IsServiceable,
                    Reason = rcmr.Reason,
                    InspectionNotes = rcmr.InspectionNotes,
                    IsReline = rcmr.IsReline,
                    LineTrim = rcmr.LineTrim,
                    RigFromAADJumpCount = rcmr.RigFromAADJumpCount,
                    RigToAADJumpCount = rcmr.RigToAADJumpCount,
                    JumpsSinceLastMove = rcmr.JumpsSinceLastMove,
                    JumpTotal = rcmr.JumpTotal,
                    JumpsSinceReline = rcmr.JumpTotal - relineJumpCount,
                    StaffMember = rcmr.StaffMember,
                    LocationText = rcmr.LocationText,
                    IsCancelled = rcmr.IsCancelled,
                    PreviousRigComponentRigMoveId = rcmr.PreviousRigComponentRigMoveId,
                    Accessories = rcmr.Accessories
                }).OrderBy(t => t.IsCancelled).ThenBy(t => t.IsComplete).ThenByDescending(t => t.MoveDate).ToList(),
                //Accessories = getRigComponent.Accessories, //now set per move record
                Colours = getRigComponent.Colours,
                CustomerInsuranceValue = getRigComponent.CustomerInsuranceValue,
                HarnessMLW = getRigComponent.HarnessMLW,
                MinSalePrice = getRigComponent.MinSalePrice,
                NextMaintenanceNotes = getRigComponent.NextMaintenanceNotes,
                PurchaseDate = getRigComponent.PurchaseDate,
                RequiredDate = getRigComponent.RequiredDate,
                PurchasedFrom = getRigComponent.PurchasedFrom,
                PurchasePrice = getRigComponent.PurchasePrice,
                SoldDate = getRigComponent.SoldDate,
                SoldLink = getRigComponent.SoldLink,
                SoldTo = getRigComponent.SoldTo,
                SoldPrice = getRigComponent.SoldPrice,
                VATFreeValue = getRigComponent.VATFreeValue,
                XeroBillLink = getRigComponent.XeroBillLink,
                WebListedProductId = getRigComponent.WebListedProductId,
                MainCanopyPackVolumeId = getRigComponent.MainCanopyPackVolumeId,
                AdminComment = getRigComponent.AdminComment,
                SupplierOrderNo = getRigComponent.SupplierOrderNo,
                SupplierOrderStatus = getRigComponent.SupplierOrderStatus,
                Deleted = getRigComponent.Deleted,
                RentalCustomers = getRentalItemCustomers
            };

            logString.AppendLine($"Map to vrcm: {timer.ElapsedMilliseconds}");

            if (rigComponent.RigComponentMoveRecords.Any())
            {
                foreach (var moveRecord in rigComponent.RigComponentMoveRecords)
                {
                    if (moveRecord.RigToId != null && moveRecord.RigToId.HasValue)
                    {
                        var getRigToName = await GetRigByIdAsync(moveRecord.RigToId.Value);
                        moveRecord.RigToFriendlyName = getRigToName.Name;
                    }

                    if (moveRecord.PreviousRigComponentRigMove != null && moveRecord.PreviousRigComponentRigMoveId.HasValue)
                    {
                        var getPreviousMoveRecord = getMoveRecords.SingleOrDefault(t => t.Id == moveRecord.PreviousRigComponentRigMoveId);

                        if (getPreviousMoveRecord != null)
                        {
                            moveRecord.PreviousRigComponentRigMove = getPreviousMoveRecord;
                            if (getPreviousMoveRecord.RigToId != null && getPreviousMoveRecord.RigToId.HasValue)
                            {
                                moveRecord.RigFromFriendlyName = (await GetRigByIdAsync(getPreviousMoveRecord.RigToId.Value)).Name;
                            }
                        }
                    }

                    moveRecord.StaffMemberName = await GetStaffMemberNameAsync(moveRecord.StaffMember);

                    if (moveRecord.PreviousRigComponentRigMoveId != null && moveRecord.PreviousRigComponentRigMoveId.HasValue)
                    {
                        moveRecord.PreviousRigComponentRigMove = await GetRigComponentMoveByIdAsync(moveRecord.PreviousRigComponentRigMoveId.Value);
                    }

                }
            }

            logString.AppendLine($"Move record loop: {timer.ElapsedMilliseconds}");

            var getLatestMoveRecord = getMoveRecords.Where(t => t.RigComponentId == rigComponentId).OrderByDescending(t => t.Id).FirstOrDefault();

            if (getLatestMoveRecord != null)
            {
                rigComponent.Serviceable = getLatestMoveRecord.IsServiceable;
                rigComponent.Accessories = getLatestMoveRecord.Accessories;
            }
            else
            {
                rigComponent.Serviceable = true;
                rigComponent.Accessories = "Move record not found";
            }

            //Mains have 1. Containers have multiple. This populates the dropdown
            //if(rigComponent.ComponentTypeId == (int)ComponentType.MainCanopy)
            rigComponent.AvailablePackVolumes = await GetAllPackVolumesAsync();

            rigComponent.SelectedContainerPackVolumeIds = (await GetAllPackVolumeMappingsAsync())
                                                            .Where(t => t.RigComponentId == rigComponent.Id)
                                                            .Select(t => t.PackVolumeSizeId).ToList();

            logString.AppendLine($"Finish: {timer.ElapsedMilliseconds}");
            await _logger.InformationAsync($"ViewRigComponentAsync: {logString.ToString()}");

            return rigComponent;
        }

        public virtual async Task<string> GetStaffMemberNameAsync(int? staffMemberCustomerId)
        {
            var result = String.Empty;
            if (staffMemberCustomerId.HasValue && staffMemberCustomerId > 0)
            {
                var customer = await _customerService.GetCustomerByIdAsync(staffMemberCustomerId.Value);
                if (customer != null)
                {
                    result = await _customerService.GetCustomerFullNameAsync(customer);
                }
            }
            return result;
        }

        public virtual async Task<IPagedList<MinimalRigComponent>> GetViewRigComponentsAsync(ViewRigComponentsModel model = null, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var logString = new StringBuilder();
            var timer = new Stopwatch();
            timer.Start();

            var getRigComponents = (await GetAllRigComponentsAsync()).ToList();
            var getRigs = (await GetAllRigsAsync()).ToList();
            var getMoveRecords = (await GetAllRigComponentRigMovesAsync()).ToList(); //TODO: Tolist?

            logString.AppendLine($"Load from db #1: " + timer.ElapsedMilliseconds); //0s

            var rentalItemsForRigs = (await GetAllRentalItemsAsync()).Where(t => t.RigId.HasValue && (!t.EndDate.HasValue || t.EndDate.Value > DateTime.Now)).ToList();
            var customerIds = rentalItemsForRigs.Select(t => t.CustomerId).Distinct().ToList();

            logString.AppendLine($"Load from db #2: " + timer.ElapsedMilliseconds); //0s

            //var customers = (await _customerService.GetAllCustomersAsync()).Where(c => customerIds.Contains(c.Id)).ToList(); //TODO: This call is VERY slow

            var customerIdsArray = customerIds.ToArray();
            var customers = customerIdsArray.Length == 0
                ? new List<Customer>()
                : (await _customerService.GetCustomersByIdsAsync(customerIdsArray)).ToList();

            logString.AppendLine($"Load from db #2.5: " + timer.ElapsedMilliseconds); // 223s
            var rentalPeriodsForRigs = (await GetAllRentalPeriodsAsync()).Where(t => t.EndDate > DateTime.Now && customerIds.Contains(t.CustomerId)).ToList();

            logString.AppendLine($"Load from db #3: " + timer.ElapsedMilliseconds); //336s

            var getAllPackVolumes = (await GetAllPackVolumesAsync()).ToList();
            var getAllPackVolumeMappings = (await GetAllPackVolumeMappingsAsync()).ToList();

            logString.AppendLine($"Load from db: " + timer.ElapsedMilliseconds); //226s

            var rigComponents = getRigComponents.Select(t => new MinimalRigComponent
            {
                ComponentId = t.Id,
                ComponentTypeId = t.ComponentTypeId,
                DOM = t.DOM,
                Colours = t.Colours,
                ExpectedDate = t.ExpectedDate,
                HarnessSize = t.HarnessSize,
                HarnessMLW = t.HarnessMLW,
                ListPrice = t.ListPrice,
                ModelName = t.ModelName,
                ModelSizeType = t.ModelSizeType,
                MainCanopyPackVolumeId = t.MainCanopyPackVolumeId,
                Accessories = t.Accessories,
                NextMaintenanceDate = t.NextMaintenanceDate,
                NextMaintenanceNotes = t.NextMaintenanceNotes,
                OwnerType = t.OwnerType,
                RecievedDate = t.RecievedDate,
                RequiredDate = t.RequiredDate,
                SoldDate = t.SoldDate,
                SerialNumber = t.SerialNumber,
                StockValue = t.StockValue,
                WebRentList = t.WebRentList,
                WebSaleList = t.WebSaleList,
                PurchasedFrom = t.PurchasedFrom,
                Serviceable = getMoveRecords.FirstOrDefault(m => m.IsCurrent && m.IsComplete && m.RigComponentId == t.Id)?.IsServiceable ?? false, //all should have a move record, but don't fail to load the page if there's a data issue
                SupplerOrderStatus = t.SupplierOrderStatus,
                Deleted = t.Deleted,
                RigLocation = string.Empty,
                RigLocationCustomer = string.Empty,
            }).ToList();

            logString.AppendLine($"Map to MRC: {timer.ElapsedMilliseconds}");

            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.GoDirectlyToSN))
                {
                    var getComponentViaSN = rigComponents.SingleOrDefault(t => t.SerialNumber == model.GoDirectlyToSN);

                    if (getComponentViaSN != null)
                    {
                        var singleComponentList = new List<MinimalRigComponent>
                        {
                            getComponentViaSN
                        };
                        rigComponents = singleComponentList;
                    }
                }
                else
                {

                    if (!string.IsNullOrEmpty(model.Size))
                    {
                        int canopySize;
                        if (int.TryParse(model.Size, out canopySize))
                        {
                            var list = Enumerable.Range(canopySize - 5, 10).Select(t => t.ToString()).ToList();
                            rigComponents = rigComponents
                                .Where(t => list.Contains(t.ModelSizeType)).ToList();
                        }
                        else
                        {
                            rigComponents = rigComponents
                            .Where(t => t.ModelSizeType.ToLower().Contains(model.Size.ToLower())).ToList();
                        }
                    }

                    if (!string.IsNullOrEmpty(model.ModelName))
                    {
                        rigComponents = rigComponents
                        .Where(t => t.ModelName.ToLower().Contains(model.ModelName.ToLower())).ToList();
                    }

                    //TODO: This now needs to search the move records
                    if (!string.IsNullOrEmpty(model.Accessories))
                    {
                        rigComponents = rigComponents
                        .Where(t =>  t.Accessories.ToLower().Contains(model.Accessories.ToLower())).ToList();
                    }

                    //t.Accessories.HasValue() &&

                    if (!string.IsNullOrEmpty(model.WebSaleListed))
                    {
                        var isWebSaleListed = model.WebSaleListed == "Yes";
                        rigComponents = rigComponents
                        .Where(t => t.WebSaleList == isWebSaleListed).ToList();
                    }

                    if (!string.IsNullOrEmpty(model.WebRentListed))
                    {
                        var isWebRentListed = model.WebRentListed == "Yes";
                        rigComponents = rigComponents
                        .Where(t => t.WebRentList == isWebRentListed).ToList();
                    }

                    if (!string.IsNullOrEmpty(model.Serviceable))
                    {
                        if (model.Serviceable == "Serviceable")
                        {
                            rigComponents = rigComponents.Where(t => t.Serviceable).ToList();
                        }
                        else if (model.Serviceable == "UnServiceable")
                        {
                            rigComponents = rigComponents.Where(t => !t.Serviceable).ToList();
                        }

                    }

                    if (!string.IsNullOrEmpty(model.SupplierOrderStatus))
                    {
                        var getSupploerOrderStatus = int.Parse(model.SupplierOrderStatus);
                        rigComponents = rigComponents.Where(t => t.SupplerOrderStatus == getSupploerOrderStatus).ToList();
                    }

                    if (!string.IsNullOrEmpty(model.Supplier))
                    {
                        rigComponents = rigComponents
                        .Where(t =>  t.PurchasedFrom.ToLower().Contains(model.Supplier.ToLower())).ToList();
                    }
                    //t.PurchasedFrom.HasValue() &&

                    if (!string.IsNullOrEmpty(model.Recieved))
                    {
                        var isRecieved = model.Recieved == "Yes";
                        if (isRecieved)
                        {
                            rigComponents = rigComponents.Where(t => t.RecievedDate.HasValue).ToList();
                        }
                        else
                        {
                            rigComponents = rigComponents.Where(t => !t.RecievedDate.HasValue).ToList();
                        }
                    }


                    if (model.OwnerType.HasValue && model.OwnerType > -1)
                    {
                        rigComponents = rigComponents.Where(t => t.OwnerType == model.OwnerType).ToList();
                    }

                    if (!string.IsNullOrEmpty(model.Sold))
                    {
                        var isSold = model.Sold == "Yes";
                        if (isSold)
                        {
                            rigComponents = rigComponents.Where(t => t.SoldDate.HasValue).ToList();
                        }
                        else
                        {
                            rigComponents = rigComponents.Where(t => !t.SoldDate.HasValue).ToList();
                        }
                    }

                    if (!string.IsNullOrEmpty(model.Deleted))
                    {
                        var isDeleted = model.Deleted == "Yes";
                        rigComponents = rigComponents.Where(t => t.Deleted == isDeleted).ToList();
                    }

                    if (model.ComponentType.HasValue)
                    {
                        if (model.ComponentType.Value == 10) //All canopies
                        {
                            rigComponents = rigComponents
                            .Where(t => t.ComponentTypeId == (int)ComponentType.MainCanopy || t.ComponentTypeId == (int)ComponentType.ReserveCanopy).ToList();
                        }
                        else
                        {
                            rigComponents = rigComponents
                            .Where(t => t.ComponentTypeId == model.ComponentType).ToList();
                        }
                    }

                    if (!string.IsNullOrEmpty(model.NextMaintenance))
                    {
                        int.TryParse(model.NextMaintenance, out int months);
                        rigComponents = rigComponents.Where(t => t.NextMaintenanceDate.HasValue && t.NextMaintenanceDate.Value < DateTime.Now.AddMonths(months)).ToList();

                    }

                }

            }

            logString.AppendLine($"Complete search filtering: {timer.ElapsedMilliseconds}"); //~0

            foreach (var rigComponent in rigComponents)
            {
                var getLatestMoveRecord = getMoveRecords.Where(t => t.RigComponentId == rigComponent.ComponentId && t.IsCurrent)
                    .OrderByDescending(t => t.MoveDate).FirstOrDefault();

                if (getLatestMoveRecord != null)
                {
                    rigComponent.Serviceable = getLatestMoveRecord.IsServiceable;
                    rigComponent.LastMoveDate = getLatestMoveRecord.MoveDate;
                    rigComponent.MoveCount = getMoveRecords.Where(t => t.RigComponentId == rigComponent.ComponentId).Count();

                    var getCurrentComponentRentalItem = rentalItemsForRigs.Where((t => t.ComponentId == rigComponent.ComponentId && !t.EndDate.HasValue)).FirstOrDefault(); //Rental for the component itself
                    if (getCurrentComponentRentalItem != null)
                    {
                        var getCustomer = customers.Where(c => c.Id == getCurrentComponentRentalItem.CustomerId).FirstOrDefault();
                        rigComponent.RigLocationCustomer = await _customerService.GetCustomerFullNameAsync(getCustomer);
                    }

                    rigComponent.RigLocationSize = 999;
                    if (getLatestMoveRecord.RigToId.HasValue)
                    {
                        //var getRigTo = await GetRigByIdAsync(getLatestMoveRecord.RigToId.Value);
                        var getRigTo = getRigs.Where(r => r.Id == getLatestMoveRecord.RigToId).FirstOrDefault();
                        rigComponent.CurrentRigId = getLatestMoveRecord.RigToId.Value;
                        rigComponent.RigLocation = getRigTo.Name;

                        var getCurrentRigRentalItem = rentalItemsForRigs.Where(t => t.RigId == getRigTo.Id && !t.EndDate.HasValue).FirstOrDefault(); //Rental for the rig it's currently in. Overrides the component rental
                        if (getCurrentRigRentalItem != null)
                        {
                            var getCustomer = customers.Where(c => c.Id == getCurrentRigRentalItem.CustomerId).FirstOrDefault();
                            rigComponent.RigLocationCustomer = await _customerService.GetCustomerFullNameAsync(getCustomer);
                        }

                        var rigToContainer = await getCurrentContainerForRig(getLatestMoveRecord.RigToId.Value);
                        if (rigToContainer != null)
                        {
                            var packVolumeMappings = getAllPackVolumeMappings.Where(pvm => pvm.RigComponentId == rigToContainer.Id).Select(pvm => pvm.PackVolumeSizeId).ToList();
                            var packVolumes = getAllPackVolumes.Where(pv => packVolumeMappings.Contains(pv.Id)).OrderBy(pv => pv.DisplayIndex).ToList();
                            if (packVolumes.Any())
                                rigComponent.RigLocationSize = packVolumes.First().DisplayIndex;
                        }
                    }
                    rigComponent.Location = getLatestMoveRecord.LocationText;
                }
                else
                {
                    rigComponent.Serviceable = true;
                    rigComponent.MoveCount = 0;
                    rigComponent.RigLocation = string.Empty;
                    rigComponent.Location = "Unknown (no move records)";
                }

                var plannedEvents = getMoveRecords.Where(t => t.RigComponentId == rigComponent.ComponentId && !t.IsComplete && !t.IsCancelled).ToList();
                var plannedEventItems = plannedEvents.Select(t => new RigComponentRigMoveItem
                {
                    Id = t.Id,
                    RigComponentId = t.RigComponentId,
                    RigFromFriendlyName = "",
                    RigToId = t.RigToId,
                    RigToFriendlyName = t.RigToId.HasValue ? getRigs.Where(r => r.Id == t.RigToId).FirstOrDefault()?.Name : "",
                    LocationText = t.LocationText,
                    MoveDate = t.MoveDate,
                    Reason = t.Reason
                }).ToList();
                rigComponent.UpcomingEvents = plannedEventItems;

                rigComponent.ListPrice = rigComponent.ListPrice;
            }

            logString.AppendLine($"Complete component loop: {timer.ElapsedMilliseconds}"); //5s
            await _logger.InformationAsync($"GetViewRigComponentsAsync: {logString.ToString()}");

            if (!string.IsNullOrEmpty(model.CurrentRig))
            {
                rigComponents = rigComponents
                .Where(t => t.RigLocation.ToLower().Contains(model.CurrentRig.ToLower())).ToList();
            }

            var records = new PagedList<MinimalRigComponent>(rigComponents, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RigComponent>> GetAllRigComponentsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rComponentRepository.GetAllAsync(query =>
            {
                return from t in query
                       orderby t
                       select t;
            }, cache => cache.PrepareKeyForDefaultCache(_rigComponentsAllCacheKey));

            var records = new PagedList<RigComponent>(result, pageIndex, pageSize);

            return records;
        }


        public virtual async Task<RigComponent> CopyRigComponentAsync(ViewRigComponentModel model)
        {
            var newComponent = await AddRigComponentAsync(model);
            newComponent.SerialNumber = newComponent.SerialNumber + " COPY";

            await _rComponentRepository.UpdateAsync(newComponent);

            //Copy pack volume records
            var newMappings = model.SelectedContainerPackVolumeIds.Select(t => new RigComponent_ContainerPackVolumeSize_Mapping
            {
                PackVolumeSizeId = t,
                RigComponentId = newComponent.Id
            }).ToList();

            await _pvsMappingRepository.InsertAsync(newMappings);

            return newComponent;
        }

        public virtual async Task<RigComponent> DeleteRigComponentAsync(RigComponent component)
        {
            component.Deleted = true;
            await _rComponentRepository.UpdateAsync(component);

            return component;
        }

        public virtual async Task<PackVolumeSize> GetMainPackVolumeBySNAsync(string serialNumber)
        {
            if (serialNumber == null || serialNumber.IsNullOrWhiteSpace())
                return null;

            var subStr = serialNumber.Split(' ').FirstOrDefault();

            if (subStr.Length > 8)
                subStr = subStr[..8];

            if (subStr != null)
            {
                //This returns null when it should find something. Caching issue??
                var result = await _pvsRepository.GetAllAsync(query =>
                {
                        return from t in query
                               orderby t
                               where t.DefaultCanopies.ToLower().Contains(subStr.ToLower())
                               select t;
                    }, cache => cache.PrepareKeyForDefaultCache(_packVolumeBySerialCacheKey, subStr));

                return result.FirstOrDefault();
            }

            return null;
        }

        public virtual async Task<List<PackVolumeSize>> GetContainerPackVolumesByModelNoAsync(string modelNumber)
        {
            if (modelNumber == null || modelNumber.IsNullOrWhiteSpace())
                return null;

            modelNumber = modelNumber.Trim().ToLower();

            var volumes = await GetAllPackVolumesAsync();
            var matches = volumes.Where(t => t.DefaultContainers.ToLower().Contains(modelNumber));

            return matches.ToList();
        }

        public virtual async Task<RigComponent> AddRigComponentAsync(ViewRigComponentModel model)
        {
            var newRigComponent = new RigComponent
            {
                OwnerType = model.OwnerType,
                ComponentTypeId = model.ComponentTypeId,
                ModelName = model.ModelName,
                ModelSizeType = model.ModelSizeType,
                LineType = model.LineType,
                SerialNumber = model.SerialNumber,
                DOM = model.DOM,
                CustomerInsuranceValue = model.CustomerInsuranceValue,
                Colours = model.Colours,
                Accessories = model.Accessories ?? string.Empty,
                StockValue = model.StockValue,
                VATFreeValue = model.VATFreeValue,
                ListPrice = model.ListPrice,
                MinSalePrice = model.MinSalePrice,
                CalculatedPrice = 0,
                CalculatedPriceDate = null,
                WebSaleList = model.WebSaleList,
                WebListedProductId = model.WebListedProductId,
                WebRentList = model.WebRentList,
                NextMaintenanceDate = model.NextMaintenanceDate,
                NextMaintenanceNotes = model.NextMaintenanceNotes,
                HarnessMLW = model.HarnessMLW,
                HarnessSize = model.HarnessSize,
                PurchaseDate = model.PurchaseDate,
                RequiredDate = model.RequiredDate,
                PurchasedFrom = model.PurchasedFrom,
                PurchasePrice = model.PurchasePrice,
                XeroBillLink = model.XeroBillLink,
                ExpectedDate = model.ExpectedDate,
                RecievedDate = model.RecievedDate,
                SoldDate = model.SoldDate,
                SoldPrice = model.SoldPrice,
                SoldTo = model.SoldTo,
                SoldLink = model.SoldLink,
                MainCanopyPackVolumeId = (await GetMainPackVolumeBySNAsync(model.SerialNumber))?.Id,
                Deleted = false,
                SupplierOrderNo = model.SupplierOrderNo,
                SupplierOrderStatus = model.SupplierOrderStatus,
                AdminComment = model.AdminComment
            };

            await _rComponentRepository.InsertAsync(newRigComponent, false);

            //Insert an initial move record so that there's always a previous record to refer to in move logic
            var initialMove = new RigComponentRigMove
            {
                RigComponentId = newRigComponent.Id,
                MoveDate = newRigComponent.PurchaseDate ?? DateTime.Now,
                IsComplete = true,
                Reason = "Initial Entry",
                IsServiceable = false,
                InspectionNotes = "Requires inspection before being placed into service",
                IsReline = (model.ComponentTypeId == (int)ComponentType.MainCanopy),
                JumpsSinceLastMove = 0,
                JumpTotal = 0, //edit after insertion if purchasing used kit
                IsCurrent = true,
                LocationText = model.ExpectedDate.HasValue && model.ExpectedDate.Value > DateTime.Now ? model.PurchasedFrom : "TBC",
                IsCancelled = false,
                Accessories = string.Empty
            };
            await _rComponentRigMoveRepository.InsertAsync(initialMove, false);

            //Insert pack volume mappings for container
            if(newRigComponent.ComponentTypeId == (int)ComponentType.Container)
            {
                var newMappings = new List<RigComponent_ContainerPackVolumeSize_Mapping>();
                var pvs = await GetContainerPackVolumesByModelNoAsync(newRigComponent.ModelSizeType);
                foreach (var volume in pvs)
                {
                    newMappings.Add(
                        new RigComponent_ContainerPackVolumeSize_Mapping
                        {
                            PackVolumeSizeId = volume.Id,
                            RigComponentId = newRigComponent.Id
                        });
                }

                await _pvsMappingRepository.InsertAsync(newMappings);
            }

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            //var getAllRigComponents = await GetAllRigComponentsAsync();
            //var getLatestRigComponent = getAllRigComponents.OrderByDescending(t => t.Id).FirstOrDefault();

            return newRigComponent;
            //return new AddRigComponentResponse { Success = true, Notification = "Successfully added new rig component.", NotificationLevel = "success", RigComponentId = getLatestRigComponent.Id };
        }

        public virtual async Task<UpdateItemResponse> EditRigComponentAsync(int rigComponentId, ViewRigComponentModel model)
        {
            var getRigComponent = await GetRigComponentByIdAsync(rigComponentId);

            if (getRigComponent == null)
            {
                return new UpdateItemResponse { Success = false, Notification = "Unable to locate rig component.", NotificationLevel = "warning" };
            }

            if (getRigComponent.ComponentTypeId == (int)ComponentType.Container)
            {

                var allPackVolumeMappings = await GetAllPackVolumeMappingsAsync();
                var allPackVolumes = await GetAllPackVolumesAsync();
                var preselectedPackVolumes = allPackVolumeMappings.Where(t => t.RigComponentId == getRigComponent.Id)
                                                                .Select(t => t.PackVolumeSizeId).ToList();

                var checkboxes = model.SelectedContainerPackVolumeIds;
                if (checkboxes == null)
                    checkboxes = new List<int>();
                foreach (var volume in allPackVolumes)
                {
                    //Deselected - delete record
                    if (preselectedPackVolumes.Contains(volume.Id) && !checkboxes.Contains(volume.Id))
                    {
                        var volumeMappingRecord = allPackVolumeMappings.Where(t => t.RigComponentId == rigComponentId && t.PackVolumeSizeId == volume.Id).FirstOrDefault();
                        if (volumeMappingRecord == null)
                            throw new NopException($"Unable to delete pack volume mapping record not found for componentId {rigComponentId} and packVolume {volume.Id}");
                        await _pvsMappingRepository.DeleteAsync(volumeMappingRecord);
                    }

                    //Selected - create record
                    if (!preselectedPackVolumes.Contains(volume.Id) && checkboxes.Contains(volume.Id))
                    {
                        var newVolumeMappingRecord = new RigComponent_ContainerPackVolumeSize_Mapping
                        {
                            PackVolumeSizeId = volume.Id,
                            RigComponentId = rigComponentId
                        };
                        await _pvsMappingRepository.InsertAsync(newVolumeMappingRecord);
                    }
                }
            }

            getRigComponent.MainCanopyPackVolumeId = model.MainCanopyPackVolumeId; //Needs to happen before setting component type, since the data depends on the original ui presented

            getRigComponent.ComponentTypeId = model.ComponentTypeId;
            getRigComponent.ModelName = model.ModelName ?? "";
            getRigComponent.ModelSizeType = model.ModelSizeType ?? "";
            getRigComponent.LineType = model.LineType ?? "";
            getRigComponent.SerialNumber = model.SerialNumber ?? "";

            getRigComponent.CustomerInsuranceValue = model.CustomerInsuranceValue;
            getRigComponent.Colours = model.Colours ?? "";
            getRigComponent.Accessories = model.Accessories ?? "";
            getRigComponent.StockValue = model.StockValue;
            getRigComponent.VATFreeValue = model.VATFreeValue;
            getRigComponent.ListPrice = model.ListPrice;
            getRigComponent.MinSalePrice = model.MinSalePrice;
            getRigComponent.WebSaleList = model.WebSaleList;
            getRigComponent.WebListedProductId = model.WebListedProductId;
            getRigComponent.WebRentList = model.WebRentList;
            getRigComponent.NextMaintenanceDate = model.NextMaintenanceDate; //may be overridden below
            getRigComponent.NextMaintenanceNotes = model.NextMaintenanceNotes ?? "";
            getRigComponent.HarnessMLW = model.HarnessMLW;
            getRigComponent.HarnessSize = model.HarnessSize ?? "";
            getRigComponent.PurchaseDate = model.PurchaseDate;
            getRigComponent.RequiredDate = model.RequiredDate;
            getRigComponent.PurchasedFrom = model.PurchasedFrom ?? "";
            getRigComponent.PurchasePrice = model.PurchasePrice;
            getRigComponent.XeroBillLink = model.XeroBillLink ?? "";

            getRigComponent.SoldTo = model.SoldTo ?? "";
            getRigComponent.SoldPrice = model.SoldPrice;
            getRigComponent.SoldLink = model.SoldLink ?? "";
            getRigComponent.SupplierOrderNo = model.SupplierOrderNo ?? "";
            getRigComponent.AdminComment = model.AdminComment ?? "";

            var supplierOrderStatusChanged = (getRigComponent.SupplierOrderStatus != model.SupplierOrderStatus);
            var ownerTypeChanged = (getRigComponent.OwnerType != model.OwnerType);

            //Set from form. Might get overrridden by below functions
            getRigComponent.SupplierOrderStatus = model.SupplierOrderStatus;
            getRigComponent.OwnerType = model.OwnerType;

            //Setting expected date
            if (!getRigComponent.ExpectedDate.HasValue && model.ExpectedDate.HasValue && !supplierOrderStatusChanged)
                getRigComponent.SupplierOrderStatus = (int)SupplierOrderStatus.InProduction;

            getRigComponent.ExpectedDate = model.ExpectedDate;

            //Setting received date //Also check that the supplier order status hasn't been manually changed. Don't want to override a chosen action
            if (!getRigComponent.RecievedDate.HasValue && model.RecievedDate.HasValue && !supplierOrderStatusChanged)
            {
                getRigComponent.SupplierOrderStatus = (int)SupplierOrderStatus.Complete;
                //Add a move record "to" XDream, as long as there's only 1 complete record
                var moves = (await GetAllRigComponentRigMovesAsync()).Where(t => t.RigComponentId == model.Id && t.IsComplete).ToList();
                if (moves.Count() == 1)
                {
                    //var currentMove = await GetCurrentMoveRecordForComponentAsync(model.Id);
                    var currentMove = moves.First();

                    var newRigComponentMove = new RigComponentRigMove
                    {
                        RigToId = null,
                        RigComponentId = model.Id,
                        MoveDate = DateTime.Now,
                        IsComplete = true,
                        IsCurrent = true,
                        IsServiceable = currentMove.IsServiceable,
                        InspectionNotes = currentMove.InspectionNotes,
                        IsReline = false,
                        Reason = "Received date set (automatic record)",
                        StaffMember = currentMove.StaffMember,
                        RigFromAADJumpCount = currentMove.RigToAADJumpCount, //Not in use
                        RigToAADJumpCount = null,
                        LocationText = "XDream Received",
                        PreviousRigComponentRigMoveId = currentMove.Id,
                        Accessories = currentMove.Accessories
                    };

                    await _rComponentRigMoveRepository.InsertAsync(newRigComponentMove);

                    currentMove.IsCurrent = false;
                    await _rComponentRigMoveRepository.UpdateAsync(currentMove);
                }
            }

            //Setting sold date
            if (!getRigComponent.SoldDate.HasValue && model.SoldDate.HasValue && !ownerTypeChanged)
                getRigComponent.OwnerType = (int)OwnerType.Customer;

            //Setting DOM - calculate AAD dates
            //Don't override if a date has been set manually
            if (!getRigComponent.DOM.HasValue && model.DOM.HasValue && !model.NextMaintenanceDate.HasValue)
            {
                if (getRigComponent.ComponentTypeId == (int)ComponentType.AAD)
                {
                    if (model.ModelName.ToLower().Contains("cypres"))
                    {
                        if (model.DOM.Value < new DateTime(2017, 01, 01))
                        {
                            getRigComponent.NextMaintenanceDate = model.DOM.Value.AddYears(4);
                        }
                        else
                        {
                            getRigComponent.NextMaintenanceDate = model.DOM.Value.AddYears(5);
                        }
                    }
                    else if (model.ModelName.ToLower().Contains("vigil"))
                    {
                        if (model.DOM.Value < new DateTime(2018, 10, 01))
                        {
                            getRigComponent.NextMaintenanceDate = model.DOM.Value.AddYears(10);
                        }
                        else
                        {
                            getRigComponent.NextMaintenanceDate = model.DOM.Value.AddYears(12);
                        }
                    }
                }
            }

            //Do these after the supplier order status, so the above knows whether it has changed
            getRigComponent.RecievedDate = model.RecievedDate;
            getRigComponent.SoldDate = model.SoldDate;
            getRigComponent.DOM = model.DOM;

            await _rComponentRepository.UpdateAsync(getRigComponent);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new UpdateItemResponse { Success = true, Notification = "Successfully updated rig component.", NotificationLevel = "success" };
        }

        #endregion

        #region "Move Records"

        public virtual async Task<RigComponentRigMove> GetRigComponentMoveByIdAsync(int moveId)
        {
            return await _rComponentRigMoveRepository.GetByIdAsync(moveId);
        }

        public virtual async Task<RigComponentRigMove> GetCurrentMoveRecordForComponentAsync(int componentId)
        {
            var getAllRigComponentRigMoves = await GetAllRigComponentRigMovesAsync();

            return getAllRigComponentRigMoves.SingleOrDefault(t => t.RigComponentId == componentId && t.IsCurrent);

        }

        public virtual async Task<IPagedList<RigComponentRigMove>> GetAllRigComponentRigMovesAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rComponentRigMoveRepository.GetAllAsync(query =>
            {
                return from t in query
                       orderby t
                       select t;
            }, cache => cache.PrepareKeyForDefaultCache(_rigComponentMovesAllCacheKey));

            var records = new PagedList<RigComponentRigMove>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RigComponentRigMove>> GetAllPlannedRigComponentRigMovesAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {

            var query = _rComponentRigMoveRepository.Table;

            //Only where the move isn't completed
            query = query.Where(move => !move.IsComplete);

            //Ignore cancelled records
            query = query.Where(move => !move.IsCancelled);

            return await query.ToPagedListAsync(pageIndex, pageSize);

        }

        private async Task<RigComponentRigMove> getCurrentMainMoveForRig(int rigId)
        {
            var result = await _rComponentRigMoveRepository.GetAllAsync(query =>
            {
                return from move in query
                       join component in _rComponentRepository.Table on move.RigComponentId equals component.Id
                                   where move.IsCurrent && move.IsComplete && move.RigToId.HasValue && move.RigToId == rigId && component.ComponentTypeId == (int)ComponentType.MainCanopy
                                   select move;
                       });

                       return result.FirstOrDefault();
        }

        private async Task<RigComponent> getCurrentContainerForRig(int rigId)
        {
            var result = await _rComponentRepository.GetAllAsync(query =>
            {
                return from component in query
                       join move in _rComponentRigMoveRepository.Table on component.Id equals move.RigComponentId
                                   where move.IsCurrent && move.IsComplete && move.RigToId.HasValue && move.RigToId == rigId && component.ComponentTypeId == (int)ComponentType.Container
                                   select component;
                       });

                       return result.FirstOrDefault();
        }

        //Moving an AAD out would mess up the numbers for mains. Need to move the main "out" with the current count and "in" with a null count
        private async Task<RigComponentRigMove> MoveMainCanopyForAADChange(RigComponentRigMove currentMainMoveRecord, int AADJumpCount, RigComponent aad, DateTime moveDate, bool isDestination)
        {
            if (currentMainMoveRecord == null)
                throw new NopException("currentMainMove cannot be null");

            if (isDestination && currentMainMoveRecord.RigToAADJumpCount != null)
                throw new NopException("desitnation currentMainMoveRecord.RigToAADJumpCount shouldn't have a value, there's no AAD in the rig we're moving the AAD into");

            //create a move record from this rig, to this rig, using current aad count for out and null for in
            var newMainFromRigMoveRecord = new RigComponentRigMove
            {
                RigComponentId = currentMainMoveRecord.RigComponentId,
                RigFromAADJumpCount = (isDestination ? null : AADJumpCount), //For a move out, use the provided figure.
                RigToId = currentMainMoveRecord.RigToId,
                RigToAADJumpCount = (isDestination ? AADJumpCount : null), //For a move out, there's now no AAD. For a move in, use the provided figure
                MoveDate = moveDate,
                IsComplete = true,
                StaffMember = null,
                Reason = $"AAD #{aad.SerialNumber} {(isDestination ? "Inserted Into" : "Removed From")} Rig",
                IsServiceable = currentMainMoveRecord.IsServiceable, //don't change servicability
                InspectionNotes = currentMainMoveRecord.InspectionNotes, //keep previous notes
                IsReline = false,
                IsCurrent = true,
                LocationText = currentMainMoveRecord.LocationText,
                IsCancelled = false,
                LineTrim = currentMainMoveRecord.LineTrim,
                Accessories = currentMainMoveRecord.Accessories
            };

            newMainFromRigMoveRecord.PreviousRigComponentRigMoveId = currentMainMoveRecord.Id;

            //Jump increments
            if (isDestination)
            {
                //Hasn't been jumped without an AAD, just copy last total
                newMainFromRigMoveRecord.JumpTotal = currentMainMoveRecord.JumpTotal;
            }
            else
            {
                //moving the AAD out, so add any jumps necessary onto the main
                newMainFromRigMoveRecord.JumpsSinceLastMove = (AADJumpCount - currentMainMoveRecord.RigToAADJumpCount);
                if (!newMainFromRigMoveRecord.JumpsSinceLastMove.HasValue)
                    newMainFromRigMoveRecord.JumpsSinceLastMove = 0;
                newMainFromRigMoveRecord.JumpTotal = currentMainMoveRecord.JumpTotal + newMainFromRigMoveRecord.JumpsSinceLastMove.Value;
            }

            //Setting the previous record to false must happen at the same time as the new record is inserted
            using (TransactionScope tran = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                //Insert
                await _rComponentRigMoveRepository.InsertAsync(newMainFromRigMoveRecord);

                //Set previous record to not current
                currentMainMoveRecord.IsCurrent = false;
                await _rComponentRigMoveRepository.UpdateAsync(currentMainMoveRecord);

                tran.Complete();
            }

            return newMainFromRigMoveRecord;
        }

        public virtual async Task<MoveRigComponentResponse> CreateMoveAsync(MoveInspectViewModel model)
        {
            if (model.RigComponentId == 0)
                throw new NopException("Rig Component is required");

            var component = await GetRigComponentByIdAsync(model.RigComponentId);

            var getAllRigComponentRigMoves = await GetAllRigComponentRigMovesAsync();
            var getAllRigComponents = await GetAllRigComponentsAsync();

            // If rig we're moving in to already has container, and that container is not the container we're currently moving, throw error message.
            // this allows for a container to still be "moved" (more likely inspected) within the context of the same rig.
            if (model.RigToId.HasValue &&
                component.ComponentTypeId == (int)ComponentType.Container &&
                model.RigFromId != model.RigToId)
            {
                var toRigCurrentComponentMoves = getAllRigComponentRigMoves.Where(t => t.IsCurrent && t.RigToId.HasValue && t.RigToId.Value == model.RigToId.Value);
                var toRigCurrentComponents = getAllRigComponents.Where(t => toRigCurrentComponentMoves.Select(m => m.RigComponentId).Contains(t.Id));
                var toRigContainer = toRigCurrentComponents.SingleOrDefault(t => t.ComponentTypeId == (int)ComponentType.Container);

                if (toRigContainer != null && toRigContainer.Id != component.Id)
                    throw new NopException("A rig cannot have multiple containers");
            }

            //Get the latest completed record. This may or may not be the same record we're editing
            var currentMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.RigComponentId == model.RigComponentId && t.IsCurrent);

            var newRigComponentMove = new RigComponentRigMove
            {
                RigToId = model.RigToId,
                RigComponentId = model.RigComponentId,
                MoveDate = model.MoveDate,
                IsComplete = model.MoveType == "now",
                IsCurrent = model.MoveType == "now",
                IsServiceable = model.MoveType == "now" ? model.IsServiceable : true,
                InspectionNotes = model.MoveType == "now" ? model.InspectionNotes : "",
                IsReline = model.IsReline,
                Reason = model.Reason,
                StaffMember = model.StaffMember,
                RigFromAADJumpCount = model.RigFromAADJumpCount,
                RigToAADJumpCount = model.RigToAADJumpCount,
                LocationText = model.LocationText,
                Accessories = model.Accessories ?? String.Empty,
            };

            if (newRigComponentMove.IsComplete)
            {
                if (model.MoveDate > DateTime.Now)
                    throw new NopException("Completed moves can't be created for the future");

                if (model.MoveDate == DateTime.Today)
                    newRigComponentMove.MoveDate = DateTime.Now; //If it's today, set the time too

                //Add the reference to the record which was the current record
                newRigComponentMove.PreviousRigComponentRigMoveId = currentMoveRecord.Id;

                newRigComponentMove.RigToAADJumpCount = model.RigToAADJumpCount;
                if (model.RigToAADJumpCount == null && component.ComponentTypeId == (int)ComponentType.AAD)
                    newRigComponentMove.RigToAADJumpCount = model.RigFromAADJumpCount;

                newRigComponentMove.RigFromAADJumpCount = model.RigFromAADJumpCount;

                //TODO: Use DI(??), create component type with main/reserve/aad/container types that implement an interface with a method to handle the move

                switch (component.ComponentTypeId)
                {
                    case (int)ComponentType.ReserveCanopy:

                        //For Reserves we need to update the repack date on the rig
                        //TODO: This section worked on edit (below), but not on create.
                        //model.Reason.HasValue() &&
                        if ( model.Reason.ToLower().Contains("repack")
                            && model.RigToId.HasValue)
                        {
                            var rigTo = await GetRigByIdAsync(model.RigToId.Value);
                            if (rigTo != null)
                            {
                                rigTo.RepackDueDate = (model.MoveDate ?? DateTime.Today).AddMonths(6).AddDays(-1);
                                await _rRepository.UpdateAsync(rigTo);
                            }
                        }

                        newRigComponentMove.JumpsSinceLastMove = 1;
                        newRigComponentMove.JumpTotal = currentMoveRecord.JumpTotal + 1;

                        break;

                    case (int)ComponentType.AAD:

                        var startingRigMainCurrentMove = model.RigFromId.HasValue ? await getCurrentMainMoveForRig(model.RigFromId.Value) : null;

                        //var endingRigMainCurrentMove = getAllRigComponentRigMoves.Where(t => t.IsComplete && t.IsCurrent && t.RigToId.HasValue && t.RigToId.Value == model.RigToId).FirstOrDefault();
                        var endingRigMainCurrentMove = model.RigToId.HasValue ? await getCurrentMainMoveForRig(model.RigToId.Value) : null;

                        if ((startingRigMainCurrentMove != null || endingRigMainCurrentMove != null) &&
                            !model.RigFromAADJumpCount.HasValue)
                            throw new NopException("AAD count required to move AAD out, main is present");

                        if (startingRigMainCurrentMove != null)
                            await MoveMainCanopyForAADChange(startingRigMainCurrentMove, model.RigFromAADJumpCount.Value, component, newRigComponentMove.MoveDate.Value, false);

                        if (endingRigMainCurrentMove != null)
                            await MoveMainCanopyForAADChange(endingRigMainCurrentMove, model.RigFromAADJumpCount.Value, component, newRigComponentMove.MoveDate.Value, true);

                        break;

                    case (int)ComponentType.MainCanopy:

                        var previousAADCount = currentMoveRecord.RigToAADJumpCount; //value entered previously. could get this from model??
                        var newAADCount = newRigComponentMove.RigFromAADJumpCount; //new value entered on the form (assigned above)

                        var increment = newAADCount - previousAADCount;
                        if (increment == null && model.JumpIncrement.HasValue)
                            increment = model.JumpIncrement;
                        if (increment == null)
                            increment = 0;

                        // Jump Total error on /Admin/RigManagement/Component/Edit/1936
                        newRigComponentMove.JumpsSinceLastMove = increment; //Check if this was set correctly from calcs or overridden
                        newRigComponentMove.JumpTotal = currentMoveRecord.JumpTotal + increment.Value; //Set to 0 incorrectly.

                        break;
                }

                if (currentMoveRecord != null)
                {
                    //Check the date isn't before the previous record
                    if (currentMoveRecord.MoveDate.HasValue && newRigComponentMove.MoveDate.HasValue
                        && currentMoveRecord.MoveDate.Value > newRigComponentMove.MoveDate.Value)
                        currentMoveRecord.MoveDate = DateTime.Now;

                    currentMoveRecord.IsCurrent = false;
                    await _rComponentRigMoveRepository.UpdateAsync(currentMoveRecord);
                }
            }

            await _rComponentRigMoveRepository.InsertAsync(newRigComponentMove);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new MoveRigComponentResponse { Success = true, Notification = "Successfully moved rig component.", NotificationLevel = "success" };
        }

        public virtual async Task<CompleteRigComponentMoveResponse> UpdateMoveAsync(MoveInspectViewModel model)
        {
            //Use cases:
            // 1) Planned -> Planned //updates values from form (inc date). 
            // 2) Planned -> Complete //updates values from form. sets completion date to now. Does count maths
            // 3) Complete -> Complete //Updates values from form. Does count maths
            // 4) Complete -> Planned //removed this possibility via UI. Checked below and exception thrown if req

            var getAllRigComponentRigMoves = await GetAllRigComponentRigMovesAsync();

            var getAllRigComponents = await GetAllRigComponentsAsync();

            var component = await GetRigComponentByIdAsync(model.RigComponentId);

            if (model.RigToId.HasValue &&
                component.ComponentTypeId == (int)ComponentType.Container &&
                model.RigFromId != model.RigToId)
            {
                var toRigCurrentComponentMoves = getAllRigComponentRigMoves.Where(t => t.IsCurrent && t.RigToId.HasValue && t.RigToId.Value == model.RigToId.Value);
                var toRigCurrentComponents = getAllRigComponents.Where(t => toRigCurrentComponentMoves.Select(m => m.RigComponentId).Contains(t.Id));
                var toRigContainer = toRigCurrentComponents.SingleOrDefault(t => t.ComponentTypeId == (int)ComponentType.Container);

                if (toRigContainer != null && toRigContainer.Id != component.Id)
                    throw new NopException("A rig cannot have multiple containers");
            }

            //Get the latest completed record. This may or may not be the same record we're editing
            var currentMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.RigComponentId == model.RigComponentId && t.IsCurrent);
            //Get the record we're actually editing
            var editingMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.Id == model.Id);
            //Get the previous linked record. Could be null if this is the only record
            var previousMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.Id == editingMoveRecord?.PreviousRigComponentRigMoveId);

            if (currentMoveRecord == null)
                throw new NopException($"No current move record found for this component {editingMoveRecord.Id}");

            //First entry inserted during creation
            //Previous record should always exist for completed records
            //if (previousMoveRecord == null && editingMoveRecord.IsComplete)
            //    throw new NopException($"No previous move record found for this component {editingMoveRecord.Id}");

            //Blocked by UI
            if (model.MoveType == "future" && editingMoveRecord.IsComplete)
                throw new NotImplementedException("Use case for turning a completed record to a planned record not handled");

            //If using today's date, also put in the current time. This ensures multiple entries from the same day stay in sequence
            if (model.MoveDate.HasValue && DateOnly.FromDateTime(model.MoveDate.Value) == DateOnly.FromDateTime(DateTime.Today))
                model.MoveDate = DateTime.Now;

            //TODO: Should we just show time on the UI??
            //If not changing the date, keep the time component
            if (model.MoveDate.HasValue && editingMoveRecord.MoveDate.HasValue
                && DateOnly.FromDateTime(model.MoveDate.Value) == DateOnly.FromDateTime(editingMoveRecord.MoveDate.Value))
                model.MoveDate = editingMoveRecord.MoveDate;

            //Also prevented in UI
            if (previousMoveRecord != null &&
                previousMoveRecord.MoveDate.HasValue &&
                model.MoveDate < previousMoveRecord.MoveDate)
                throw new NopException("Can't make the latest entry date earlier than the previous one");

            //update these properties from the form regardless of current move or move type
            editingMoveRecord.MoveDate = model.MoveDate;
            editingMoveRecord.RigToId = model.RigToId;
            editingMoveRecord.LocationText = model.LocationText;
            editingMoveRecord.IsServiceable = model.IsServiceable;
            editingMoveRecord.InspectionNotes = model.InspectionNotes;
            editingMoveRecord.IsReline = model.IsReline;
            editingMoveRecord.Reason = model.Reason;
            editingMoveRecord.StaffMember = model.StaffMember;
            editingMoveRecord.LineTrim = model.LineTrim;
            editingMoveRecord.Accessories = model.Accessories ?? String.Empty;

            //can't check == "now", since it might be disabled and won't submit a value
            if (model.MoveType != "future")
            {

                switch (component.ComponentTypeId)
                {
                    case (int)ComponentType.ReserveCanopy:

                        //For Reserves we need to update the repack date on the rig
                        //model.Reason.HasValue() &&
                        if ( model.Reason.ToLower().Contains("repack")
                            && model.RigToId.HasValue)
                        {
                            var rigTo = await GetRigByIdAsync(model.RigToId.Value);
                            if (rigTo != null)
                            {
                                rigTo.RepackDueDate = (model.MoveDate ?? DateTime.Today).AddMonths(6).AddDays(-1);
                                await _rRepository.UpdateAsync(rigTo);
                            }
                        }

                        editingMoveRecord.JumpsSinceLastMove = 1;
                        editingMoveRecord.JumpTotal = currentMoveRecord.JumpTotal + 1;

                        break;

                    case (int)ComponentType.AAD:

                        var startingRigMainCurrentMove = model.RigFromId.HasValue ? await getCurrentMainMoveForRig(model.RigFromId.Value) : null;

                        //var endingRigMainCurrentMove = getAllRigComponentRigMoves.Where(t => t.IsComplete && t.IsCurrent && t.RigToId.HasValue && t.RigToId.Value == model.RigToId).FirstOrDefault();
                        var endingRigMainCurrentMove = model.RigToId.HasValue ? await getCurrentMainMoveForRig(model.RigToId.Value) : null;

                        if (model.RigToAADJumpCount == null)
                            editingMoveRecord.RigToAADJumpCount = model.RigFromAADJumpCount;

                        if ((startingRigMainCurrentMove != null || endingRigMainCurrentMove != null) &&
                            !model.RigFromAADJumpCount.HasValue)
                            throw new NopException("AAD count required to move AAD out, main is present");

                        if (startingRigMainCurrentMove != null)
                            await MoveMainCanopyForAADChange(startingRigMainCurrentMove, model.RigFromAADJumpCount.Value, component, editingMoveRecord.MoveDate.Value, false);

                        if (endingRigMainCurrentMove != null)
                            await MoveMainCanopyForAADChange(endingRigMainCurrentMove, model.RigFromAADJumpCount.Value, component, editingMoveRecord.MoveDate.Value, true);
                        break;

                    case (int)ComponentType.MainCanopy:

                        //Since the move is complete (already complete or we are completing it), do the maths                
                        //current move record is "from". editing move record is "to"
                        editingMoveRecord.RigToAADJumpCount = model.RigToAADJumpCount;
                        editingMoveRecord.RigFromAADJumpCount = model.RigFromAADJumpCount;

                        var previousAADCount = previousMoveRecord?.RigToAADJumpCount; //value entered previously. could get this from model??
                        var newAADCount = editingMoveRecord.RigFromAADJumpCount; //new value entered on the form (assigned above)
                        var increment = newAADCount - previousAADCount;
                        if (increment == null && model.JumpIncrement.HasValue)
                            increment = model.JumpIncrement;
                        if (increment == null)
                            increment = 0;

                        //From previous record if set, otherwise from current record
                        var currentTotal = (previousMoveRecord == null ? currentMoveRecord == null ? 0 : currentMoveRecord.JumpTotal : previousMoveRecord.JumpTotal);

                        editingMoveRecord.JumpsSinceLastMove = increment;
                        editingMoveRecord.JumpTotal = currentTotal + increment.Value;
                        //editingMoveRecord.JumpTotal = ((previousMoveRecord == null ? 0 : previousMoveRecord.JumpTotal) + increment.Value); //Error- previous is only set when complete, so this breaks completing planned records

                        break;
                }

                //planned -> complete
                if (!editingMoveRecord.IsComplete)
                {
                    //Making it complete, so set the date if required
                    if (!model.MoveDate.HasValue)
                        editingMoveRecord.MoveDate = DateTime.UtcNow;

                    //the previous record isn't linked yet, so link it
                    //if (previousMoveRecord == null) //this should always be null, previous record shouldn't be set for a planned record
                    previousMoveRecord = currentMoveRecord;
                }

                editingMoveRecord.IsComplete = true;
                editingMoveRecord.IsCurrent = true;

                if (previousMoveRecord != null)
                    editingMoveRecord.PreviousRigComponentRigMoveId = previousMoveRecord.Id; //link to previous record
                                                                                             //only 1 move record can be current, since we're making this one current, we need to make the previous one not current                
                if (currentMoveRecord != null && editingMoveRecord.Id != currentMoveRecord.Id)
                {
                    currentMoveRecord.IsCurrent = false;
                    await _rComponentRigMoveRepository.UpdateAsync(currentMoveRecord);
                }

            }

            await _rComponentRigMoveRepository.UpdateAsync(editingMoveRecord, false);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new CompleteRigComponentMoveResponse { Success = true, Notification = "Successfully completed rig component move.", NotificationLevel = "success" };

        }

        public virtual async Task<MoveInspectViewModel> PrepareRigComponentMove(RigComponent component, MoveInspectViewModel model)
        {
            //get Admins
            var adminRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.AdministratorsRoleName);
            int[] roleIds = { adminRole.Id };
            var getAdminUsers = await _customerService.GetAllCustomersAsync(customerRoleIds: roleIds);
            List<CustomerModel> adminUserModel = await getAdminUsers.SelectAwait(async admin =>
            {
                //fill in model values from the entity
                CustomerModel customerModel = admin.ToModel<CustomerModel>();
                customerModel.FullName = await _customerService.GetCustomerFullNameAsync(admin);
                return customerModel;
            }).ToListAsync();

            var getAllMoves = await GetAllRigComponentRigMovesAsync();
            var getAllComponents = await GetAllRigComponentsAsync();

            var adminUsers = new PagedList<CustomerModel>(adminUserModel, 0, int.MaxValue);

            model.RigComponentId = component.Id;
            model.AdminUsers = adminUsers.ToList();
            model.IsReline = false;
            model.ShowLineTrim =  (component.LineType.ToLower().Contains("microline") || component.LineType.ToLower().Contains("spectra"));
            //component.LineType.HasValue() &&

            model.ComponentTypeId = component.ComponentTypeId;

            model.MoveDate = DateTime.Now;

            //check previous moves
            var getAllRigComponentRigMoves = await GetAllRigComponentRigMovesAsync();
            RigComponentRigMove currentMoveRecordForComponent = getAllRigComponentRigMoves.FirstOrDefault(t => t.RigComponentId == component.Id
                                                                                                            && t.IsCurrent && t.IsComplete);
            if (currentMoveRecordForComponent != null)
            {
                model.IsServiceable = currentMoveRecordForComponent.IsServiceable;
                model.LatestRigFromAADJumpCount = currentMoveRecordForComponent.RigToAADJumpCount;
                model.RigComponentName = $"{component.ModelName} {component.ModelSizeType} (#{component.SerialNumber})";
                model.RigComponentColours = component.Colours;
                model.ShowAADJumpCounter = (component.ComponentTypeId == (int)ComponentType.MainCanopy || component.ComponentTypeId == (int)ComponentType.AAD);
                model.FromText = currentMoveRecordForComponent.LocationText;
                model.LastInspectionNotes = currentMoveRecordForComponent.InspectionNotes;
                model.LastLineTrim = currentMoveRecordForComponent.LineTrim;
                model.MoveDateMin = currentMoveRecordForComponent.MoveDate;

                //Get AAD count from last move out record
                if (model.RigToId.HasValue)
                {
                    var mainIds = getAllComponents.Where(t => t.ComponentTypeId == (int)ComponentType.MainCanopy).Select(t => t.Id).ToList();
                    var movesIn = getAllMoves.Where(t => t.IsComplete && !t.IsCancelled && t.RigToId == model.RigToId && mainIds.Contains(t.RigComponentId));
                    var lastMoveIn = movesIn.OrderByDescending(t => t.MoveDate).FirstOrDefault();
                    if (lastMoveIn != null)
                    {
                        var lastMoveOut = getAllMoves.SingleOrDefault(t => t.PreviousRigComponentRigMoveId == lastMoveIn.Id);
                        if (lastMoveOut != null)
                        {
                            model.RigToAADJumpCount = lastMoveOut.RigFromAADJumpCount;
                        }
                    }
                }

                if (currentMoveRecordForComponent.RigToId.HasValue)
                {
                    model.RigFromId = currentMoveRecordForComponent.RigToId;
                    var componentCurrentRig = await GetRigByIdAsync(currentMoveRecordForComponent.RigToId.Value);
                    if (componentCurrentRig != null)
                    {
                        model.RigFromName = componentCurrentRig.Name;



                        if (component.ComponentTypeId == (int)ComponentType.ReserveCanopy)
                        {
                            model.RigToId = componentCurrentRig.Id;
                            model.RigToName = componentCurrentRig.Name;
                            model.Reason = "Reserve Repack";
                        }
                    }
                    else
                    {
                        model.RigFromName = currentMoveRecordForComponent.LocationText;
                    }

                }

                model.Accessories = string.IsNullOrWhiteSpace(currentMoveRecordForComponent.Accessories)
                                    ? component.Accessories
                                    : currentMoveRecordForComponent.Accessories;
            }

            return model;
        }

        public virtual async Task<MoveInspectViewModel> PrepareEditRigComponentMove(RigComponentRigMove move)
        {
            var component = await GetRigComponentByIdAsync(move.RigComponentId)
                ?? throw new ArgumentException("No component found ");

            var getAllMoves = await GetAllRigComponentRigMovesAsync();
            var getAllComponents = await GetAllRigComponentsAsync();

            //get Admins
            var adminRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.AdministratorsRoleName);
            int[] roleIds = { adminRole.Id };
            var getAdminUsers = await _customerService.GetAllCustomersAsync(customerRoleIds: roleIds);
            List<CustomerModel> adminUserModel = await getAdminUsers.SelectAwait(async admin =>
            {
                //fill in model values from the entity
                CustomerModel customerModel = admin.ToModel<CustomerModel>();
                customerModel.FullName = await _customerService.GetCustomerFullNameAsync(admin);
                return customerModel;
            }).ToListAsync();

            if (move.PreviousRigComponentRigMoveId.HasValue)
                move.PreviousRigComponentRigMove = await GetRigComponentMoveByIdAsync(move.PreviousRigComponentRigMoveId.Value);


            var adminUsers = new PagedList<CustomerModel>(adminUserModel, 0, int.MaxValue);

            var model = new MoveInspectViewModel
            {
                Id = move.Id,
                RigComponentId = move.RigComponentId,
                MoveDate = move.IsComplete ? move.MoveDate : DateTime.Now, //If planned replace the date with todays date (the planned date is unlikely the date it's actually done)
                IsServiceable = move.IsServiceable,
                IsComplete = move.IsComplete,
                InspectionNotes = move.InspectionNotes,
                IsReline = move.IsReline,
                Reason = move.Reason,
                StaffMember = move.StaffMember,
                //RigFromId = move.RigFromId,
                RigToId = move.RigToId,
                RigFromAADJumpCount = move.RigFromAADJumpCount,
                RigToAADJumpCount = move.RigToAADJumpCount,
                LocationText = move.LocationText,
                RigComponentName = $"{component.ModelName} {component.ModelSizeType} (#{component.SerialNumber})",
                RigComponentColours = component.Colours,
                ShowAADJumpCounter = (component.ComponentTypeId == (int)ComponentType.MainCanopy || component.ComponentTypeId == (int)ComponentType.AAD),
                JumpIncrement = move.JumpsSinceLastMove,
                LineTrim = move.LineTrim,
                ShowLineTrim = (component.LineType.ToLower().Contains("microline") || component.LineType.ToLower().Contains("spectra")),
                Accessories = move.Accessories
            };

            //component.LineType.HasValue() &&

            model.RigComponentId = move.RigComponentId;
            model.AdminUsers = adminUsers.ToList();

            model.ComponentTypeId = component.ComponentTypeId;

            //RigToName
            if (move.RigToId.HasValue)
            {
                var rig = await GetRigByIdAsync(move.RigToId.Value);
                if (rig != null)
                {
                    model.RigToName = rig.Name;
                    //Get AAD count from last move out record
                    var mainIds = getAllComponents.Where(t => t.ComponentTypeId == (int)ComponentType.MainCanopy).Select(t => t.Id).ToList();
                    var movesIn = getAllMoves.Where(t => t.IsComplete && !t.IsCancelled && t.RigToId == move.RigToId && mainIds.Contains(t.RigComponentId));
                    var lastMoveIn = movesIn.OrderByDescending(t => t.MoveDate).FirstOrDefault();
                    if (lastMoveIn != null)
                    {
                        var lastMoveOut = getAllMoves.SingleOrDefault(t => t.PreviousRigComponentRigMoveId == lastMoveIn.Id);
                        if (lastMoveOut != null)
                        {
                            model.RigToAADJumpCount = lastMoveOut.RigFromAADJumpCount;
                        }
                    }
                }
            }

            if (move.IsComplete)
            {
                //we're editing a "finalised" record, so load all the data from the record
                if (move.PreviousRigComponentRigMove != null)
                {
                    model.LatestRigFromAADJumpCount = move.PreviousRigComponentRigMove.RigToAADJumpCount;
                    model.FromText = move.PreviousRigComponentRigMove.LocationText;
                    if (move.PreviousRigComponentRigMove.RigToId.HasValue)
                    {
                        var rig = await GetRigByIdAsync(move.PreviousRigComponentRigMove.RigToId.Value);
                        if (rig != null)
                        {
                            model.RigFromName = rig.Name;
                        }
                        else
                        {
                            model.RigFromName = move.PreviousRigComponentRigMove.LocationText;
                        }
                    }
                }

            }
            else
            {
                //this is a planned record, so work out the "from" info as if it was a new record

                //check previous moves //TODO: Refactor with new referencing to old record
                var getAllRigComponentRigMoves = await GetAllRigComponentRigMovesAsync();
                RigComponentRigMove currentMoveRecord;

                if (getAllRigComponentRigMoves.Any(t => t.RigComponentId == component.Id && t.IsCurrent))
                {
                    currentMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.RigComponentId == component.Id
                                                                                                                && t.IsCurrent
                                                                                                                && t.IsComplete); //updated from torig == null
                    if (currentMoveRecord != null)
                    {
                        model.LatestRigFromAADJumpCount = currentMoveRecord.RigToAADJumpCount;
                        model.FromText = currentMoveRecord.LocationText;
                        model.LastInspectionNotes = currentMoveRecord.InspectionNotes;
                        model.LastLineTrim = currentMoveRecord.LineTrim;
                        model.MoveDateMin = currentMoveRecord.MoveDate;

                        if (currentMoveRecord.RigToId.HasValue)
                        {
                            model.RigFromId = currentMoveRecord.RigToId;
                            var rig = await GetRigByIdAsync(currentMoveRecord.RigToId.Value);
                            if (rig != null)
                            {
                                model.RigFromName = rig.Name;
                            }
                            else
                            {
                                model.RigFromName = currentMoveRecord.LocationText;
                            }
                        }
                    }

                }
            }

            return model;
        }

        public virtual async Task<PreValidationRigComponentMoveResponse> PreMoveRigComponentValidationAsync(PreValidationRigComponentMoveRequest request)
        {
            var adminRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.AdministratorsRoleName);
            int[] roleIds = { adminRole.Id };

            var getAdminUsers = await _customerService.GetAllCustomersAsync(customerRoleIds: roleIds);

            List<CustomerModel> adminUserModel = await getAdminUsers.SelectAwait(async admin =>
            {
                //fill in model values from the entity
                CustomerModel customerModel = admin.ToModel<CustomerModel>();
                customerModel.FullName = await _customerService.GetCustomerFullNameAsync(admin);
                return customerModel;
            }).ToListAsync();

            var adminUsers = new PagedList<CustomerModel>(adminUserModel, 0, int.MaxValue);

            var getAllRigComponentRigMoves = await GetAllRigComponentRigMovesAsync();

            if (getAllRigComponentRigMoves.Any(t => t.RigComponentId == request.RigComponentId && t.IsCurrent))
            {
                var getCurrentRigComponentRigMoveRecord = getAllRigComponentRigMoves.SingleOrDefault(t => t.RigComponentId == request.RigComponentId && t.IsCurrent && t.RigToId != null);

                if (getCurrentRigComponentRigMoveRecord == null)
                {
                    return new PreValidationRigComponentMoveResponse { Passed = true, AdminUsers = adminUsers.ToList() };
                }

                return new PreValidationRigComponentMoveResponse
                {
                    Passed = false,
                    LatestRigFromAADJumpCount = getCurrentRigComponentRigMoveRecord.RigToAADJumpCount,
                    AdminUsers = adminUsers.ToList()
                };
            }

            return new PreValidationRigComponentMoveResponse { Passed = true, AdminUsers = adminUsers.ToList() };
        }


        #endregion

        #region "Pack Volume"

        public virtual async Task<IPagedList<PackVolumeSize>> GetAllPackVolumesAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _pvsRepository.GetAllAsync(query =>
            {
                    return from t in query
                           orderby t.DisplayIndex
                           select t;
                }, cache => cache.PrepareKeyForDefaultCache(_packVolumesAllCacheKey));

            var records = new PagedList<PackVolumeSize>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RigComponent_ContainerPackVolumeSize_Mapping>> GetAllPackVolumeMappingsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _pvsMappingRepository.GetAllAsync(query =>
            {
                return from t in query
                       select t;
            }, cache => cache.PrepareKeyForDefaultCache(_packVolumeMappingsAllCacheKey));

            var records = new PagedList<RigComponent_ContainerPackVolumeSize_Mapping>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<PackVolumeSize>> GetPackVolumesForContainerByRigIdAsync(int rigId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var container = await getCurrentContainerForRig(rigId);
            if (container == null)
                return new PagedList<PackVolumeSize>(new List<PackVolumeSize>(), pageIndex, pageSize);

            return await GetPackVolumesForContainerByComponentIdAsync(container.Id);
        }

        public virtual async Task<IPagedList<PackVolumeSize>> GetPackVolumesForContainerByComponentIdAsync(int componentId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var container = await GetRigComponentByIdAsync(componentId);

            if (container == null)
                throw new NopException($"GetPackVolumesForContainerByComponentIdAsync: componentId not found: {componentId}");

            if (container.ComponentTypeId != (int)ComponentType.Container)
                throw new NopException($"GetPackVolumesForContainerByComponentIdAsync: component is not a container: {componentId} (type: {container.ComponentTypeId})");

            var getAllPackVolumes = await GetAllPackVolumesAsync();
            var getAllPackVolumeMappings = await GetAllPackVolumeMappingsAsync();

            var mappingsForComponent = getAllPackVolumeMappings.Where(t => t.RigComponentId == componentId).ToList();
            var packVolumesForComponent = getAllPackVolumes.Where(t => mappingsForComponent.Select(q => q.PackVolumeSizeId).Contains(t.Id)).ToList();

            var records = new PagedList<PackVolumeSize>(packVolumesForComponent, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<PackVolumeSize> GetSmallestPackVolumeForContainerByRigIdAsync(int rigId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var container = await getCurrentContainerForRig(rigId);

            if(container is null)
                return new PackVolumeSize { Name = "Not Found", DisplayIndex = 9999};

            var packVolumes = await GetPackVolumesForContainerByComponentIdAsync(container.Id);

            var smallest = packVolumes.OrderBy(t => t.DisplayIndex).FirstOrDefault();

            return smallest;
        }

        public virtual async Task SetMainPackVolumes()
        {
            var getComponents = await GetAllRigComponentsAsync();
            var mains = getComponents.Where(t => t.ComponentTypeId == (int)ComponentType.MainCanopy).ToList();

            var packVolumes = await GetAllPackVolumesAsync();

            foreach (var component in mains)
            {
                //var pv = await GetMainPackVolumeBySNAsync(component.SerialNumber); //Not working??
                var subStr = component.SerialNumber.Split(' ').FirstOrDefault();
                if (subStr.Length > 8)
                    subStr = subStr[..6];
                if (!subStr.IsNullOrWhiteSpace())
                {
                    var pv = packVolumes.Where(t => t.DefaultCanopies.ToLower().Contains(subStr, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
                    if (pv != null)
                        component.MainCanopyPackVolumeId = pv.Id;
                }
            }
            await _rComponentRepository.UpdateAsync(mains.Where(t => t.MainCanopyPackVolumeId.HasValue).ToList());
        }

        //For use after initial import
        public virtual async Task SetContainerPackVolumes()
        {
            var getComponents = await GetAllRigComponentsAsync();
            var getPVMappings = await GetAllPackVolumeMappingsAsync();
            var containers = getComponents.Where(t => t.ComponentTypeId == (int)ComponentType.Container).ToList();

            var newMappings = new List<RigComponent_ContainerPackVolumeSize_Mapping>();

            foreach (var component in containers)
            {
                var pvs = await GetContainerPackVolumesByModelNoAsync(component.ModelSizeType);
                foreach (var volume in pvs)
                {
                    //Check it doesn't exist
                    var existing = getPVMappings.Where(t => t.RigComponentId == component.Id && t.PackVolumeSizeId == volume.Id).Any();
                    if (!existing)
                    {
                        newMappings.Add(
                            new RigComponent_ContainerPackVolumeSize_Mapping
                            {
                                PackVolumeSizeId = volume.Id,
                                RigComponentId = component.Id
                            });
                    }
                }
            }

            await _pvsMappingRepository.InsertAsync(newMappings);

        }

        #endregion


        #region "External Authentication Provider"

        /// <summary>
        /// Check whether the entered password matches with a saved one
        /// </summary>
        /// <param name="customerPassword">Customer password</param>
        /// <param name="enteredPassword">The entered password</param>
        /// <returns>True if passwords match; otherwise false</returns>
        protected bool PasswordsMatch(CustomerPassword customerPassword, string enteredPassword)
        {
            if (customerPassword == null || string.IsNullOrEmpty(enteredPassword))
                return false;

            var savedPassword = string.Empty;
            switch (customerPassword.PasswordFormat)
            {
                case PasswordFormat.Clear:
                    savedPassword = enteredPassword;
                    break;
                case PasswordFormat.Encrypted:
                    savedPassword = _encryptionService.EncryptText(enteredPassword);
                    break;
                case PasswordFormat.Hashed:
                    savedPassword = _encryptionService.CreatePasswordHash(enteredPassword, customerPassword.PasswordSalt, _customerSettings.HashedPasswordFormat);
                    break;
            }

            if (customerPassword.Password == null)
                return false;

            return customerPassword.Password.Equals(savedPassword);
        }

        public virtual async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var invalidLoginMessage = "Incorrect email address or password. Please check your details and try again.";

            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new LoginResponse { Success = false, Notification = invalidLoginMessage, NotificationLevel = "warning" };
            }

            var getAccount = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            if (getAccount == null || !getAccount.Active || getAccount.Deleted)
            {
                return new LoginResponse { Success = false, Notification = invalidLoginMessage, NotificationLevel = "warning" };
            }

            var accountPassword = await _customerService.GetCurrentPasswordAsync(getAccount.Id);

            if (!PasswordsMatch(accountPassword, request.Password))
            {
                return new LoginResponse { Success = false, Notification = invalidLoginMessage, NotificationLevel = "warning" };
            }

            var getIsPacker = await _customerService.IsInCustomerRoleAsync(getAccount, "packer");

            return new LoginResponse { Success = true, IsPacker = getIsPacker };
        }

        public virtual async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new RegisterResponse { Success = false, Notification = "An account already exists with that Email Address.", NotificationLevel = "warning" };
            }

            var accountExists = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            if (accountExists != null)
            {
                return new RegisterResponse { Success = false, Notification = "An account already exists with that Email Address.", NotificationLevel = "warning" };
            }

            var currentStore = await _storeContext.GetCurrentStoreAsync();
            var customerGuid = Guid.NewGuid();

            var newCustomer = new Customer
            {
                Email = request.EmailAddress,
                Active = true,
                CustomerGuid = customerGuid,
                CreatedOnUtc = DateTime.UtcNow,
                LastActivityDateUtc = DateTime.UtcNow,
                RegisteredInStoreId = currentStore.Id,
                AdminComment = "Registered via Rig Rentals"
            };

            await _customerService.InsertCustomerAsync(newCustomer);

            var customerPassword = new CustomerPassword
            {
                CustomerId = newCustomer.Id,
                PasswordFormat = PasswordFormat.Hashed,
                CreatedOnUtc = DateTime.UtcNow
            };
            var saltKey = _encryptionService.CreateSaltKey(NopCustomerServicesDefaults.PasswordSaltKeySize);
            customerPassword.PasswordSalt = saltKey;
            customerPassword.Password = _encryptionService.CreatePasswordHash(request.Password, saltKey, _customerSettings.HashedPasswordFormat);

            await _customerService.InsertCustomerPasswordAsync(customerPassword);

            newCustomer.FirstName = request.FirstName;
            newCustomer.LastName = request.LastName;
            //if (_customerSettings.FirstNameEnabled)
            //    await _genericAttributeService.SaveAttributeAsync(newCustomer, NopCustomerDefaults.FirstNameAttribute, request.FirstName);
            //if (_customerSettings.LastNameEnabled)
            //    await _genericAttributeService.SaveAttributeAsync(newCustomer, NopCustomerDefaults.LastNameAttribute, request.LastName);

            var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName);
            await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerId = newCustomer.Id, CustomerRoleId = registeredRole.Id });

            if (await _customerService.IsGuestAsync(newCustomer))
            {
                var guestRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.GuestsRoleName);
                await _customerService.RemoveCustomerRoleMappingAsync(newCustomer, guestRole);
            }

            return new RegisterResponse { Success = true };
        }

        public virtual async Task<int> GetRentalTicketBalanceForCustomer(int customerId)
        {
            int result = 0;
            var transactions = await _rentalTransactionsRepository.GetAllAsync(query =>
            {
                return from t in query
                       where t.CustomerId == customerId
                       && (t.TransactionType == (int)TransactionType.Rental || t.TransactionType == (int)TransactionType.Payment)
                       orderby t.TransactionStartDate descending
                       select t;
            });

            var lastTransaction = transactions.FirstOrDefault();
            if (lastTransaction != null)
                result = lastTransaction.TicketBalance;

            return result;
        }

        public virtual async Task<decimal> GetPackJobBalanceForPacker(int customerId)
        {
            decimal result = 0;
            var transactions = await _rentalTransactionsRepository.GetAllAsync(query =>
            {
                return from t in query
                       where t.CustomerId == customerId
                       && (t.TransactionType == (int)TransactionType.PackJob || t.TransactionType == (int)TransactionType.Payout)
                       orderby t.TransactionStartDate descending
                       select t;
            });

            var lastTransaction = transactions.FirstOrDefault();
            if (lastTransaction != null)
                result = lastTransaction.PackjobBalance;

            return result;
        }

        public virtual async Task<IPagedList<RentalTransactions>> GetAllRentalTransactionsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rentalTransactionsRepository.GetAllAsync(query =>
            {
                return from t in query
                       select t;
            }, cache => cache.PrepareKeyForDefaultCache(_rentalTransactionsAllCacheKey));

            var records = new PagedList<RentalTransactions>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RentalTransactions>> GetAllRentalTransactionsByRigId(int rigId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rentalTransactionsRepository.GetAllAsync(query =>
            {
                return from t in query
                       where t.RigId.HasValue && t.RigId == rigId
                       orderby t.TransactionStartDate descending
                       select t;

            });


            var records = new PagedList<RentalTransactions>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RentalPeriod>> GetAllRentalPeriodsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rentalPeriodRepository.GetAllAsync(query =>
            {
                return from t in query
                       select t;
            }, cache => cache.PrepareKeyForDefaultCache(_rentalPeriodsAllCacheKey));

            var records = new PagedList<RentalPeriod>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RentalPeriod>> GetAllRentalPeriodsForCustomerAsync(int customerId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rentalPeriodRepository.GetAllAsync(query =>
            {
                return from t in query
                       where t.CustomerId == customerId
                       select t;
            });

            var records = new PagedList<RentalPeriod>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RentalItem>> GetAllRentalItemsAsync(int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rentalItemRepository.GetAllAsync(query =>
            {
                return from t in query
                       select t;
            }, cache => cache.PrepareKeyForDefaultCache(_rentalItemsAllCacheKey));

            var records = new PagedList<RentalItem>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RentalItem>> GetAllRentalItemsForCustomerAsync(int customerId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rentalItemRepository.GetAllAsync(query =>
            {
                return from t in query
                       where t.CustomerId == customerId
                       select t;
            });

            var records = new PagedList<RentalItem>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RentalItem>> GetAllRentalItemsByRigIdAsync(int rigId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rentalItemRepository.GetAllAsync(query =>
            {
                return from t in query
                       where t.RigId.HasValue && t.RigId.Value == rigId
                       select t;
            });

            var records = new PagedList<RentalItem>(result, pageIndex, pageSize);

            return records;
        }

        public virtual async Task<IPagedList<RentalItem>> GetAllRentalItemsByComponentIdAsync(int componentId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var result = await _rentalItemRepository.GetAllAsync(query =>
            {
                return from t in query
                       where t.ComponentId.HasValue && t.ComponentId.Value == componentId
                       select t;
            });

            var records = new PagedList<RentalItem>(result, pageIndex, pageSize);

            return records;
        }


        public virtual async Task<MyAccountResponse> FetchMyAccount(MyAccountRequest request)
        {
            var customer = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);
            if (customer == null)
                return new MyAccountResponse { Success = false };

            var myAccount = new MyAccountResponse
            {
                Success = true,
                RentalTransactions = (await GetAllRentalTransactionsAsync()).Where(t => t.CustomerId == customer.Id).ToList(),
                RigRentalTickets = await GetRentalTicketBalanceForCustomer(customer.Id),
                PackjobBalance = await GetPackJobBalanceForPacker(customer.Id)
            };

            myAccount.TotalRigRentals = myAccount.RentalTransactions.Count(t => t.TransactionType == (int)TransactionType.Rental);
            myAccount.TotalCompletedPackjobs = myAccount.RentalTransactions.Count(t => t.TransactionType == (int)TransactionType.PackJob);

            return myAccount;
        }

        public virtual async Task<FundsConfigResponse> FetchFundsConfig(FundsConfigRequest request)
        {
            //There's technically a better way to do this: https://docs.nopcommerce.com/en/developer/tutorials/settings.html
            var setting = await _settingService.GetSettingByKeyAsync<string>("rentalsettings.blockconfigkey");

            var fundsConfigLine = setting; //"1:10+12;10:9+12;50:8+12;100:7+12";
            var newFundsConfig = new FundsConfigResponse
            {
                Success = true,
                FundsConfigItems = new List<FundsConfigItem>()
            };

            if (fundsConfigLine != null)
            {

                foreach (var fundsItem in fundsConfigLine.Split(';'))
                {
                    var fundItem = fundsItem.Split(':');
                    var fees = fundItem[1].Split('+');

                    var newConfigItem = new FundsConfigItem
                    {
                        TicketCount = int.Parse(fundItem[0]),
                        VendorFee = decimal.Parse(fees[0]),
                        ApplicationFee = decimal.Parse(fees[1])
                    };

                    newConfigItem.TotalAmount = newConfigItem.VendorFee + newConfigItem.ApplicationFee;

                    newFundsConfig.FundsConfigItems.Add(newConfigItem);
                }
            }
            else
            {

                newFundsConfig.FundsConfigItems.Add(new FundsConfigItem
                {
                    TicketCount = 1,
                    VendorFee = 12,
                    ApplicationFee = 10
                });
            }

            return newFundsConfig;
        }

        public virtual async Task<JumperCheckoutRigResponse> JumperCheckoutRig(JumperCheckoutRigRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new JumperCheckoutRigResponse { Success = false, Notification = "Bad Request.", NotificationLevel = "warning" };
            }

            var getCustomer = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);
            if (getCustomer == null)
            {
                return new JumperCheckoutRigResponse { Success = false, Notification = "Unable to locate account details, please try again.", NotificationLevel = "warning" };
            }

            var rentalTransactions = await GetAllRentalTransactionsAsync();

            //Check they have tickets
            if (await GetRentalTicketBalanceForCustomer(getCustomer.Id) < 1)
                return new JumperCheckoutRigResponse { Success = false, Notification = "You're out of Rig Rental Tickets! Add Funds to continue Jumping :)", NotificationLevel = "warning" };

            //Check the jumper isn't already renting another rig
            var hasInProgressTransaction = rentalTransactions.Any(t => t.Id == getCustomer.Id && t.TransactionState == (int)TransactionState.InProgress);
            if (hasInProgressTransaction)
            {
                return new JumperCheckoutRigResponse { Success = false, Notification = "You've already got a rig rental in progress!", NotificationLevel = "warning" };
            }

            var getRig = await GetRigByIdAsync(request.RigId);

            //Check someone else hasn't checked the rig out
            var rigIsBooked = rentalTransactions.Any(t => t.RigId.HasValue && t.RigId == getRig.Id && t.TransactionState == (int)TransactionState.InProgress);
            if (rigIsBooked || getRig.RentalState == (int)RentalState.UnavailableInAir)
            {
                return new JumperCheckoutRigResponse { Success = false, Notification = "Someone else has already booked this rig out. Please refresh the page.", NotificationLevel = "warning" };
            }

            getRig.RentalState = (int)RentalState.UnavailableInAir;

            await _rRepository.UpdateAsync(getRig, false);

            var newRentalTransaction = new RentalTransactions
            {
                //EmailAddress = request.EmailAddress,
                CustomerId = getCustomer.Id,
                RigId = getRig.Id,
                RigName = getRig.Name,
                TransactionStartDate = DateTime.UtcNow,
                TicketChange = -1,
                TransactionState = (int)TransactionState.InProgress,
                TransactionType = (int)TransactionType.Rental,
                TicketBalance = (await GetRentalTicketBalanceForCustomer(getCustomer.Id) - 1)
            };

            await _rentalTransactionsRepository.InsertAsync(newRentalTransaction);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new JumperCheckoutRigResponse { Success = true };
        }

        public virtual async Task<JumperCheckinRigResponse> JumperCheckinRig(JumperCheckinRigRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new JumperCheckinRigResponse { Success = false, Notification = "Bad Request.", NotificationLevel = "warning" };
            }

            var getRig = await GetRigByIdAsync(request.RigId);

            getRig.RentalState = (int)RentalState.UnavailableAwaitingPacking;

            await _rRepository.UpdateAsync(getRig, false);

            //&& t.EmailAddress == request.EmailAddress - currently not necessary, as only 1 jumper can have a rig checked out at once anyway
            var getInProgressTransaction = (await GetAllRentalTransactionsAsync()).SingleOrDefault(t => t.RigId.HasValue && t.RigId == getRig.Id && t.TransactionState == (int)TransactionState.InProgress && t.TransactionType == (int)TransactionType.Rental);

            getInProgressTransaction.TransactionEndDate = DateTime.UtcNow;
            getInProgressTransaction.TransactionState = (int)TransactionState.Complete;

            await _rentalTransactionsRepository.UpdateAsync(getInProgressTransaction);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new JumperCheckinRigResponse { Success = true };
        }

        public virtual async Task<JumperCheckinRigResponse> JumperCancelRig(JumperCheckinRigRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new JumperCheckinRigResponse { Success = false, Notification = "Bad Request.", NotificationLevel = "warning" };
            }

            var getCustomer = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            if (getCustomer == null)
            {
                return new JumperCheckinRigResponse { Success = false, Notification = "Unable to locate account details, please try again.", NotificationLevel = "warning" };
            }

            var getRig = await GetRigByIdAsync(request.RigId);

            getRig.RentalState = (int)RentalState.AvailablePacked;

            await _rRepository.UpdateAsync(getRig, false);

            var getInProgressTransaction = (await GetAllRentalTransactionsAsync()).SingleOrDefault(t => t.RigId.HasValue && t.RigId == getRig.Id && t.CustomerId == getCustomer.Id && t.TransactionState == (int)TransactionState.InProgress && t.TransactionType == (int)TransactionType.Rental);

            getInProgressTransaction.TransactionEndDate = DateTime.UtcNow;
            getInProgressTransaction.TransactionState = (int)TransactionState.Cancelled;
            getInProgressTransaction.TicketChange = 0;
            getInProgressTransaction.TicketBalance = getInProgressTransaction.TicketBalance + 1;

            await _rentalTransactionsRepository.UpdateAsync(getInProgressTransaction);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new JumperCheckinRigResponse { Success = true };
        }

        public virtual async Task<PackerCheckoutRigResponse> PackerCheckoutRig(PackerCheckoutRigRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new PackerCheckoutRigResponse { Success = false, Notification = "Bad Request.", NotificationLevel = "warning" };
            }

            var getRig = await GetRigByIdAsync(request.RigId);
            var getCustomer = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            if (getRig.RentalState == (int)RentalState.AvailablePacked ||
                getRig.RentalState == (int)RentalState.UnavailableOutOfService ||
                getRig.RentalState == (int)RentalState.UnavailablePacking)
                return new PackerCheckoutRigResponse { Success = false, Notification = "Unable to pack a rig that's already packed, being packed, or not in service.", NotificationLevel = "warning" };

            var getInProgressPackjobs = (await GetAllRentalTransactionsAsync()).Where(t => t.TransactionType == (int)TransactionType.PackJob && t.CustomerId == getCustomer.Id && t.TransactionState == (int)TransactionState.InProgress).ToList();
            if (getInProgressPackjobs.Any())
                return new PackerCheckoutRigResponse { Success = false, Notification = "You already have a pack job in progress. Please complete this before starting a new one.", NotificationLevel = "warning" };

            var notify = String.Empty;
            if (getRig.RentalState == (int)RentalState.UnavailableInAir)
            {
                var getInProgressTransactions = (await GetAllRentalTransactionsAsync()).Where(t => t.RigId.HasValue && t.RigId == getRig.Id && t.TransactionState == (int)TransactionState.InProgress && t.TransactionType == (int)TransactionType.Rental).OrderBy(t => t.TransactionStartDate);

                if (getInProgressTransactions.Count() > 1)
                    return new PackerCheckoutRigResponse { Success = false, Notification = "Multiple active rental transactions exist for this rig", NotificationLevel = "warning" };

                var getInProgressTransaction = getInProgressTransactions.SingleOrDefault();

                if (getInProgressTransaction == null)
                    return new PackerCheckoutRigResponse { Success = false, Notification = "No active rental transactions exist for this rig", NotificationLevel = "warning" };

                notify = "Rig has been checked back in for the jumper.";

                getInProgressTransaction.TransactionEndDate = DateTime.UtcNow;
                getInProgressTransaction.TransactionState = (int)TransactionState.Complete;

                await _rentalTransactionsRepository.UpdateAsync(getInProgressTransaction);
            }

            var oneStepPacking = await _settingService.GetSettingByKeyAsync<bool>("rentalsettings.onesteppacking");

            getRig.RentalState = oneStepPacking ? (int)RentalState.AvailablePacked : (int)RentalState.UnavailablePacking;

            await _rRepository.UpdateAsync(getRig, false);

            var packerFee = await _settingService.GetSettingByKeyAsync<decimal>("rentalsettings.packerfee");

            var newRentalTransaction = new RentalTransactions
            {
                //EmailAddress = request.EmailAddress,
                CustomerId = getCustomer.Id,
                RigId = getRig.Id,
                RigName = getRig.Name,
                TransactionStartDate = DateTime.UtcNow,
                TicketChange = 0, //Tickets are for jumping
                Amount = packerFee,
                TransactionState = oneStepPacking ? (int)TransactionState.Complete : (int)TransactionState.InProgress,
                TransactionType = (int)TransactionType.PackJob,
                PackjobBalance = await GetPackJobBalanceForPacker(getCustomer.Id) + packerFee

            };

            await _rentalTransactionsRepository.InsertAsync(newRentalTransaction);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new PackerCheckoutRigResponse { Success = true, Notification = notify, NotificationLevel = "success" };
        }

        public virtual async Task<PackerCheckinRigResponse> PackerCheckinRig(PackerCheckinRigRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new PackerCheckinRigResponse { Success = false, Notification = "Bad Request.", NotificationLevel = "warning" };
            }

            var customer = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            var getInProgressTransaction = (await GetAllRentalTransactionsAsync()).SingleOrDefault(t => t.CustomerId == customer.Id && t.TransactionState == (int)TransactionState.InProgress && t.TransactionType == (int)TransactionType.PackJob);

            getInProgressTransaction.TransactionEndDate = DateTime.UtcNow;
            getInProgressTransaction.TransactionState = (int)TransactionState.Complete;

            await _rentalTransactionsRepository.UpdateAsync(getInProgressTransaction);

            var getRig = await GetRigByIdAsync(request.RigId);

            getRig.RentalState = (int)RentalState.AvailablePacked;

            await _rRepository.UpdateAsync(getRig, false);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return new PackerCheckinRigResponse { Success = true };
        }

        public virtual async Task<JumperRigsResponse> FetchJumperRigs(JumperRigsRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new JumperRigsResponse { Success = false };
            }

            var customer = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            var getTicketBalance = await GetRentalTicketBalanceForCustomer(customer.Id);

            try
            {
                var getRigs = await GetAllRigsAsync();
                var plannedMoves = await GetAllPlannedRigComponentRigMovesAsync();
                var getComponents = await GetAllRigComponentsAsync();

                var jumperRigs = new List<IndividualRigRental>();

                foreach (var rig in getRigs.Where(t => t.ShortRentListed)) //&& t.RepackDueDate.HasValue && t.RepackDueDate > DateTime.UtcNow)
                {
                    var getCurrentRigComponents = await GetCurrentRigComponentsByRigIdAsync(rig.Id);

                    var getMain = getCurrentRigComponents.FirstOrDefault(t => t.ComponentTypeId == (int)ComponentType.MainCanopy);
                    RigComponent plannedMain = null;
                    var getContainer = getCurrentRigComponents.SingleOrDefault(t => t.ComponentTypeId == (int)ComponentType.Container);
                    var getMainSize = 0;
                    var plannedMainSize = 0;
                    if (getMain != null)
                    {
                        int.TryParse(getMain.ModelSizeType, out getMainSize);
                    }
                    else
                    {
                        var plannedMoveComponentIdsForRig = plannedMoves.Where(t => t.RigToId == rig.Id).Select(t => t.RigComponentId);
                        plannedMain = getComponents.Where(t => t.ComponentTypeId == (int)ComponentType.MainCanopy && plannedMoveComponentIdsForRig.Contains(t.Id)).FirstOrDefault();

                        if (plannedMain != null)
                        {
                            int.TryParse(plannedMain.ModelSizeType, out plannedMainSize);
                        }

                    }

                    var hasInProgressRentalTransaction = (await GetAllRentalTransactionsAsync()).Any(t => t.RigId.HasValue && t.RigId == rig.Id && t.CustomerId == customer.Id && t.TransactionState == (int)TransactionState.InProgress && t.TransactionType == (int)TransactionType.Rental);

                    var isServiceable = rig.RepackDueDate.HasValue &&
                                        getMain != null &&
                                        rig.RepackDueDate.Value.AtMidnight() >= DateTime.UtcNow.AtMidnight() &&
                                        getCurrentRigComponents.Where(t => !t.Serviceable).Count() == 0;

                    string renterInitials = "XX";
                    var renterTransaction = (await GetAllRentalTransactionsAsync()).FirstOrDefault(t => t.RigId.HasValue && t.RigId == rig.Id && t.TransactionState == (int)TransactionState.InProgress && t.TransactionType == (int)TransactionType.Rental);
                    if (renterTransaction != null)
                    {
                        //var rentCustomer = await _customerService.GetCustomerByEmailAsync(renterTransaction.EmailAddress);
                        var fn = await _customerService.GetCustomerFullNameAsync(customer);
                        if (!String.IsNullOrEmpty(fn))
                        {
                            var initials = fn.Split(" ").Where(t => t.Length > 0).Select(fn => fn[..1]);
                            renterInitials = String.Concat(initials);
                        }
                    }

                    jumperRigs.Add(new IndividualRigRental
                    {
                        RigId = rig.Id,
                        RigName = rig.Name,
                        RigMainCanopy = getMain != null ? getMain?.ModelName : plannedMain?.ModelName,
                        RigMainCanopySize = getMainSize > 0 ? getMainSize : plannedMainSize,
                        RigMainCanopyColours = getMain != null ? getMain?.Colours : plannedMain?.Colours,
                        RentalState = isServiceable ? (rig.RentalState.HasValue ? (int)rig.RentalState.Value : 0) : (int)RentalState.UnavailableOutOfService,
                        RigDetails = getContainer?.HarnessMLW,
                        RigImageUrl = "https://xdsports.uk/images/thumbs/000/0002862_rig-rental_400.png",
                        IsRenting = hasInProgressRentalTransaction,
                        RenterInitials = renterInitials
                    });

                }

                return new JumperRigsResponse { Success = true, Rigs = jumperRigs, RigRentalTickets = getTicketBalance };
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error creating jumper rigs response. {ex.Message}", ex);

                return new JumperRigsResponse { Success = false };
            }

        }

        public virtual async Task<PackerRigsResponse> FetchPackerRigs(PackerRigsRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new PackerRigsResponse { Success = false };
            }

            IEnumerable<Rig> getRigs = await GetAllRigsAsync();

            var jumperRigs = new List<IndividualRigRental>();
            var customer = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            if (!request.ShowAll)
                getRigs = getRigs.Where(t => t.ShortRentListed);

            //if (request.ShowAll)
            //    getRigs = getRigs.Where(t => t.ShortRentListed || 
            //                            (t.RentalState == (int)RentalState.UnavailableAwaitingPacking || t.RentalState == (int)RentalState.UnavailablePacking));

            foreach (var rig in getRigs)
            {
                var getCurrentRigComponents = await GetCurrentRigComponentsByRigIdAsync(rig.Id);

                var getMain = getCurrentRigComponents.SingleOrDefault(t => t.ComponentTypeId == (int)ComponentType.MainCanopy);
                var getContainer = getCurrentRigComponents.SingleOrDefault(t => t.ComponentTypeId == (int)ComponentType.Container);
                var getMainSize = 0;
                if (getMain != null)
                    int.TryParse(getMain.ModelSizeType, out getMainSize);

                var hasInProgressRentalTransaction = (await GetAllRentalTransactionsAsync()).Any(t => t.RigId.HasValue && t.RigId == rig.Id && t.CustomerId == customer.Id && t.TransactionState == (int)TransactionState.InProgress && t.TransactionType == (int)TransactionType.PackJob);

                var isServiceable = rig.RepackDueDate.HasValue &&
                                    rig.RepackDueDate.Value.AtMidnight() >= DateTime.UtcNow.AtMidnight() &&
                                    getCurrentRigComponents.Where(t => !t.Serviceable).Count() == 0;

                jumperRigs.Add(new IndividualRigRental
                {
                    RigId = rig.Id,
                    RigName = rig.Name,
                    RigMainCanopy = getMain?.ModelName,
                    RigMainCanopySize = getMainSize,
                    RigMainCanopyColours = getMain?.Colours,
                    RentalState = isServiceable ? (rig.RentalState.HasValue ? (int)rig.RentalState.Value : 0) : (int)RentalState.UnavailableOutOfService,
                    RigDetails = getContainer?.HarnessMLW,
                    RigImageUrl = "https://xdsports.uk/images/thumbs/000/0002862_rig-rental_400.png",
                    IsRenting = hasInProgressRentalTransaction
                });

            }

            var getPackjobBalance = await GetPackJobBalanceForPacker(customer.Id);

            return new PackerRigsResponse { Success = true, Rigs = jumperRigs, RigPackJobsTicketBalance = getPackjobBalance };
        }

        public virtual async Task<Customer> SetWiseIdFromEmail(int customerId)
        {
            var getCustomer = await _customerService.GetCustomerByIdAsync(customerId);

            var wiseRecipient = await _wisePaymentService.FindWiseRecipient(getCustomer.Email);
            if (wiseRecipient != null)
            {
                await _genericAttributeService.SaveAttributeAsync<Int64>(getCustomer, "wiseid", wiseRecipient.id);
            }
            return getCustomer;
        }

        public virtual async Task<Customer> SetWiseId(int customerId, Int64 wiseId)
        {
            var getCustomer = await _customerService.GetCustomerByIdAsync(customerId); ;

            await _genericAttributeService.SaveAttributeAsync<Int64>(getCustomer, "wiseid", wiseId);
            return getCustomer;
        }

        public virtual async Task ProcessWisePayout(int customerId, double amount)
        {
            var getCustomer = await _customerService.GetCustomerByIdAsync(customerId);

            if (getCustomer == null)
                return;

            var packerCurrentBalance = await GetPackJobBalanceForPacker(getCustomer.Id);

            Int64 recipientId = await _genericAttributeService.GetAttributeAsync<Int64>(getCustomer, "wiseid"); //var recipientId = 480391157;

            if (recipientId == 0)
            {
                await _logger.ErrorAsync($"Wise recipient Id not found.");
                return;
            }
            //TODO: Check recipient is valid?

            var quote = await _wisePaymentService.GetQuote(amount);

            if (quote == null)
            {
                await _logger.ErrorAsync($"Quote returned null.");
                return;
            }

            if ((decimal)amount > packerCurrentBalance)
            {
                await _logger.ErrorAsync($"Amount greater than packer's balance");
                return;
            }

            var transfer = await _wisePaymentService.CreateTransfer(quote, recipientId);
            if (transfer == null)
            {
                await _logger.ErrorAsync($"Transfer returned null.");
                return;
            }

            //Insert a pending transaction
            var newRentalTransaction = new RentalTransactions
            {
                //EmailAddress = email,
                CustomerId = getCustomer.Id,
                RigId = null,
                TxId = transfer.id.ToString(),
                TransactionStartDate = DateTime.UtcNow,
                TransactionEndDate = null, // DateTime.UtcNow,
                TicketChange = 0, //minus pack job balance?
                Amount = (decimal)(amount * -1),
                TransactionState = (int)TransactionState.InProgress,
                TransactionType = (int)TransactionType.Payout,
                PackjobBalance = packerCurrentBalance + (decimal)(amount * -1)
            };

            await _rentalTransactionsRepository.InsertAsync(newRentalTransaction);

            //No longer supported. Move to webhook
            //var fund = await _wisePaymentService.FundTransfer(transfer);
            //if (fund != null)
            //{

            //    await _logger.InsertLogAsync(Core.Domain.Logging.LogLevel.Information, $"Fund returned object successfully.", fund.ToJson());

            //    //Insert a completed transaction
            //    var newRentalTransaction = new RentalTransactions
            //    {
            //        //EmailAddress = email,
            //        CustomerId = getCustomer.Id,
            //        RigId = null,
            //        TxId = transfer.id.ToString(),
            //        TransactionStartDate = DateTime.UtcNow,
            //        TransactionEndDate = DateTime.UtcNow,
            //        TicketChange = 0, //minus pack job balance?
            //        Amount = (decimal)(amount * -1),
            //        TransactionState = (int)TransactionState.Complete,
            //        TransactionType = (int)TransactionType.Payout,
            //        PackjobBalance = await packerCurrentBalance + (decimal)(amount * -1)
            //    };

            //    await _rentalTransactionsRepository.InsertAsync(newRentalTransaction);

            //}

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return;
        }

        public virtual async Task CompletePayout(int transactionId)
        {
            var transaction = await _rentalTransactionsRepository.GetByIdAsync(transactionId);

            if(transaction == null)
            {
                await _logger.ErrorAsync($"Transaction not found.");
                return;
            }

            if (transaction.TransactionState != (int)TransactionState.InProgress)
            {
                await _logger.ErrorAsync($"Transaction not in progress.");
                return;
            }

            transaction.TransactionEndDate = DateTime.UtcNow;
            transaction.TransactionState = (int)TransactionState.Complete;

            await _rentalTransactionsRepository.UpdateAsync(transaction);
        }

        public virtual async Task<RentalTransactions> WiseWebhook(HttpRequest request)
        {
            //Authenticate the request, check signature
            //const string wisePublicKeyFilePath = "App_Data/WisePublic.txt";
            const string wisePublicKeyFilePath = "App_Data/WisePublicSandbox.txt";

            if (!System.IO.File.Exists(wisePublicKeyFilePath))
                return null;

            var isVerified = false;

            //Signatures are generated using an RSA key and SHA256 digest of the message body. They are transmitted using the X-Signature-SHA256 request header and are Base64 encoded.
            var signatureHeader = request.Headers["X-Signature-SHA256"].ToString();
            var deliveryHeader = request.Headers["X-Delivery-Id"].ToString();
            var testHeader = request.Headers["X-Test-Notification"].ToString();
            
            //await _logger.InsertLogAsync(Core.Domain.Logging.LogLevel.Information, 
                //$"Wise Webhook received. Delivery: {deliveryHeader}, Test: {testHeader}", signatureHeader);

            byte[] signatureBytes = Convert.FromBase64String(signatureHeader);

            //var webhookBody = await new StreamReader(request.Body).ReadToEndAsync();

            var requestBody = string.Empty;
            string encodedPublicKey = System.IO.File.ReadAllText(wisePublicKeyFilePath);

            using (var stream = new MemoryStream())
            {
                await request.Body.CopyToAsync(stream);

                //byte[] publicKeyBytes = Convert.FromBase64String(encodedPublicKey);

                using (var rsa = RSA.Create())
                {
                    //rsa.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);
                    rsa.ImportFromPem(encodedPublicKey.ToCharArray());

                    // Verify the signature
                    using (var sha256 = SHA256.Create())
                    {
                        byte[] hashedData = sha256.ComputeHash(stream.ToArray());
                        isVerified = rsa.VerifyHash(hashedData, signatureBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                        await _logger.InsertLogAsync(LogLevel.Debug, $"Verificatation result: {isVerified.ToString()}. Hash: {hashedData.ToString()}. Signature: {signatureBytes.ToString()}");
                    }
                }
                requestBody = Encoding.UTF8.GetString(stream.ToArray());

                await _logger.InsertLogAsync(Core.Domain.Logging.LogLevel.Information,
                    $"Wise Webhook received. Delivery: {deliveryHeader}, Test: {testHeader}, Signature: {signatureHeader}", requestBody);

            }

            if(request.Host.Host == "localhost")
                isVerified = true;

            if (isVerified)
            {
                //var requestBody = await new StreamReader(request.Body).ReadToEndAsync();

                //var wiseEvent = JsonConvert.DeserializeObject<WiseEvent>(requestBody);

                var wiseEvent = System.Text.Json.JsonSerializer.Deserialize<WiseEvent>(requestBody);

                if (wiseEvent == null)
                {
                    await _logger.ErrorAsync($"Wise event deserialisation failed.");
                    return null;
                }

                if (wiseEvent.EventType == "transfers#state-change")
                {
                    if(wiseEvent.Data.CurrentState == "outgoing_payment_sent")
                    {
                        //Find pending transaction and mark it as complete
                        var transaction = (await _rentalTransactionsRepository.GetAllAsync(query =>
                                            {
                                                return from t in query
                                                       where t.TxId == wiseEvent.Data.Resource.Id.ToString()
                                                       select t;
                                            })).FirstOrDefault();

                        if (transaction != null)
                        {
                            transaction.TransactionState = (int)TransactionState.Complete;
                            transaction.TransactionEndDate = DateTime.UtcNow;
                            await _rentalTransactionsRepository.UpdateAsync(transaction);

                            return transaction;
                        }
                    }
                }
                                
            }

            return null;

        }

        public virtual async Task<bool> ProcessStripePayment(ProcessStripePaymentRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return false;
            }

            var getCustomer = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            if (getCustomer == null)
            {
                return false;
            }

            var newRentalTransaction = new RentalTransactions
            {
                //EmailAddress = request.EmailAddress,
                CustomerId = getCustomer.Id,
                RigId = null,
                RigName = string.Empty,
                TxId = request.TxId,
                TransactionStartDate = DateTime.UtcNow,
                TransactionEndDate = DateTime.UtcNow,
                TicketChange = +request.TicketCount,
                TicketBalance = await GetRentalTicketBalanceForCustomer(getCustomer.Id) + request.TicketCount,
                Amount = request.TotalAmount,
                TransactionState = (int)TransactionState.Complete,
                TransactionType = (int)TransactionType.Payment,
                AdministrationFee = request.ApplicationFee

            };

            await _rentalTransactionsRepository.InsertAsync(newRentalTransaction);

            //if (getCustomer.RigRentalTicketBalance == null)
            //{
            //    getCustomer.RigRentalTicketBalance = request.TicketCount;
            //}
            //else
            //{
            //    getCustomer.RigRentalTicketBalance += request.TicketCount;
            //}

            //await _customerService.UpdateCustomerAsync(getCustomer);

            await _staticCacheManager.RemoveByPrefixAsync(_rigManagementCacheAllKeyPatternKey);

            return true;
        }

        public virtual async Task<SsoResponse> Sso(SsoRequest request)
        {
            if (request.ApiKey != _rigManagementExternalAuthenticationProviderApiKey)
            {
                return new SsoResponse { Success = false };
            }

            var accountExists = await _customerService.GetCustomerByEmailAsync(request.EmailAddress);

            if (accountExists != null)
            {
                var getIsPacker = await _customerService.IsInCustomerRoleAsync(accountExists, "packer");
                return new SsoResponse { Success = true, IsPacker = getIsPacker };
            }

            var currentStore = await _storeContext.GetCurrentStoreAsync();
            var customerGuid = Guid.NewGuid();

            var newCustomer = new Customer
            {
                Email = request.EmailAddress,
                Active = true,
                CustomerGuid = customerGuid,
                CreatedOnUtc = DateTime.UtcNow,
                LastActivityDateUtc = DateTime.UtcNow,
                RegisteredInStoreId = currentStore.Id,
                AdminComment = "Registered via Rig Rentals"
            };

            await _customerService.InsertCustomerAsync(newCustomer);

            var customerPassword = new CustomerPassword
            {
                CustomerId = newCustomer.Id,
                PasswordFormat = PasswordFormat.Hashed,
                CreatedOnUtc = DateTime.UtcNow
            };
            var saltKey = _encryptionService.CreateSaltKey(NopCustomerServicesDefaults.PasswordSaltKeySize);
            customerPassword.PasswordSalt = saltKey;
            customerPassword.Password = _encryptionService.CreatePasswordHash("xdrentalshekkkastrongp$ssw0rd!69!", saltKey, _customerSettings.HashedPasswordFormat);

            await _customerService.InsertCustomerPasswordAsync(customerPassword);

            newCustomer.FirstName = request.FirstName;
            newCustomer.LastName = request.LastName;

            //if (_customerSettings.FirstNameEnabled)
            //    await _genericAttributeService.SaveAttributeAsync(newCustomer, NopCustomerDefaults.FirstNameAttribute, request.FirstName);
            //if (_customerSettings.LastNameEnabled)
            //    await _genericAttributeService.SaveAttributeAsync(newCustomer, NopCustomerDefaults.LastNameAttribute, request.LastName);

            //var customerAddress = new Core.Domain.Common.Address
            //{
            //    FirstName = request.FirstName,
            //    LastName = request.LastName,
            //    CreatedOnUtc = DateTime.UtcNow,
            //    Email = request.EmailAddress
            //};

            //await _addressService.InsertAddressAsync(customerAddress);

            //await _customerService.InsertCustomerAddressAsync(newCustomer, customerAddress);

            var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName);
            await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerId = newCustomer.Id, CustomerRoleId = registeredRole.Id });

            if (await _customerService.IsGuestAsync(newCustomer))
            {
                var guestRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.GuestsRoleName);
                await _customerService.RemoveCustomerRoleMappingAsync(newCustomer, guestRole);
            }

            return new SsoResponse { Success = true, IsPacker = false };
        }

        #endregion

    }
}
