using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Shipping;
using Nop.Services;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Web.Areas.Admin.Models.Reports;
using Nop.Web.Framework.Models.Extensions;
using Nop.Plugin.Misc.RigManagement.Models.Reports;

using Nop.Web.Areas.Admin.Factories;
using Nop.Plugin.Misc.RigManagement.Services;
//using StackExchange.Profiling.Internal;
using Nop.Plugin.Misc.RigManagement.Domain;
using System.Globalization;
using Nop.Web.Framework.Models;
using Nop.Plugin.Misc.RigManagement.Enums;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Nop.Core.Domain.Customers;
using Nop.Services.Common;
using Nop.Plugin.Misc.RigManagement.Infrastructure;
using DocumentFormat.OpenXml.Office2013.PowerPoint.Roaming;
using Nop.Core.Caching;
using Nop.Services.Configuration;
using Nop.Web.Areas.Admin.Models.Customers;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Runtime.CompilerServices;

namespace Nop.Plugin.Misc.RigManagement.Factories
{
    /// <summary>
    /// Represents the report model factory implementation
    /// </summary>
    public partial class RigManagementReportModelFactory : IRigManagementReportModelFactory
    {
        #region Fields

        private readonly IBaseAdminModelFactory _baseAdminModelFactory;
        private readonly ICountryService _countryService;
        private readonly ICustomerReportService _customerReportService;
        private readonly ICustomerService _customerService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly ILocalizationService _localizationService;
        private readonly IManufacturerService _manufacturerService;
        private readonly IOrderReportService _orderReportService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IProductAttributeFormatter _productAttributeFormatter;
        //private readonly IProductService _productService;
        private readonly IRigManagementService _rigManagementService;
        private readonly IWorkContext _workContext;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ISettingService _settingService;
        private readonly IOrderService _orderService;
        private readonly ICustomerModelFactory _customerModelFactory;


        #endregion

        #region Ctor

        public RigManagementReportModelFactory(IBaseAdminModelFactory baseAdminModelFactory,
            ICountryService countryService,
            ICustomerReportService customerReportService,
            ICustomerService customerService,
            IDateTimeHelper dateTimeHelper,
            ILocalizationService localizationService,
            IManufacturerService manufacturerService,
            IOrderReportService orderReportService,
            IPriceFormatter priceFormatter,
            IProductAttributeFormatter productAttributeFormatter,
            //IProductService productService,
            IRigManagementService rigManagementService,
            IWorkContext workContext,
            IGenericAttributeService genericAttributeService,
            ISettingService settingService,
            IOrderService orderService,
            ICustomerModelFactory customerModelFactory)
        {
            _baseAdminModelFactory = baseAdminModelFactory;
            _countryService = countryService;
            _customerReportService = customerReportService;
            _customerService = customerService;
            _dateTimeHelper = dateTimeHelper;
            _localizationService = localizationService;
            _manufacturerService = manufacturerService;
            _orderReportService = orderReportService;
            _priceFormatter = priceFormatter;
            _productAttributeFormatter = productAttributeFormatter;
            //_productService = productService;
            _rigManagementService = rigManagementService;
            _workContext = workContext;
            _genericAttributeService = genericAttributeService;
            _settingService = settingService;
            _orderService = orderService;
            _customerModelFactory = customerModelFactory;
        }

        #endregion

        #region Utilities



        #endregion

        #region Methods

        #region PlannedMoves

        /// <summary>
        /// Prepare planned moves product search model
        /// </summary>
        /// <param name="searchModel">planned moves product search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the planned moves product search model
        /// </returns>
        public virtual async Task<PlannedMovesSearchModel> PreparePlannedMovesSearchModelAsync(PlannedMovesSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare "published" filter (0 - all; 1 - published only; 2 - unpublished only)
            searchModel.PlannedDateOptions.Add(new SelectListItem
            {
                Value = "1",
                Text = "All", //await _localizationService.GetResourceAsync("Admin.Reports.PlannedMoves.SearchPublished.PublishedOnly"),
                Selected = true //XD update: default to published
            });
            searchModel.PlannedDateOptions.Add(new SelectListItem
            {
                Value = "0",
                Text = "Past" //await _localizationService.GetResourceAsync("Admin.Reports.PlannedMoves.SearchPublished.All")
            });
            searchModel.PlannedDateOptions.Add(new SelectListItem
            {
                Value = "2",
                Text = "Undated" //await _localizationService.GetResourceAsync("Admin.Reports.PlannedMoves.SearchPublished.UnpublishedOnly")
            });

            //prepare page parameters
            //searchModel.SetGridPageSize();
            searchModel.SetGridPageSize(500); //XD Update: Show 500 per page

            return searchModel;
        }

        /// <summary>
        /// Prepare paged planned moves list model
        /// </summary>
        /// <param name="searchModel">planned moves search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the planned moves list model
        /// </returns>
        public virtual async Task<PlannedMovesListModel> PreparePlannedMovesListModelAsync(PlannedMovesSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get parameters to filter comments
            //var publishedOnly = searchModel.SearchPublishedId == 0 ? null : searchModel.SearchPublishedId == 1 ? true : (bool?)false;

            //get planned moves product and product combinations
            var plannedMoves = await _rigManagementService.GetAllPlannedRigComponentRigMovesAsync();

            var getAllPlannedMoveRecords = (await _rigManagementService.GetAllRigComponentRigMovesAsync()).Where(t => !t.IsComplete && !t.IsCancelled);

            //prepare planned moves  models
            var PlannedMovesModels = new List<PlannedMovesModel>();
            PlannedMovesModels.AddRange(await plannedMoves.SelectAwait(async move =>
            {
                var component = await _rigManagementService.GetRigComponentByIdAsync(move.RigComponentId);

                //string staffMemberName = String.Empty;
                //if (move.StaffMember != null && move.StaffMember.HasValue)
                //{
                //    staffMemberName = await _customerService.GetCustomerFullNameAsync(await _customerService.GetCustomerByIdAsync(move.StaffMember.Value));
                //}
                var plannedToRig = move.RigToId.HasValue ? await _rigManagementService.GetRigByIdAsync(move.RigToId.Value) : null;

                var currentMoveRecord = await _rigManagementService.GetCurrentMoveRecordForComponentAsync(move.RigComponentId);
                var currentRigLocation = currentMoveRecord.RigToId.HasValue ? await _rigManagementService.GetRigByIdAsync(currentMoveRecord.RigToId.Value) : null;

                return new PlannedMovesModel
                {
                    Id = move.Id,
                    Reason = move.Reason, //.HasValue() ? move.Reason : String.Empty, TODO: Check if this is needed. Reason is required field in DB
                    InspectionNotes = move.InspectionNotes,
                    StaffMember = await _rigManagementService.GetStaffMemberNameAsync(move.StaffMember),
                    RigComponentId = move.RigComponentId,
                    RigComponentName = $"{component.ModelName} {component.ModelSizeType}",
                    RigComponentSN = component.SerialNumber,
                    RigComponentColours = component.Colours,
                    RigComponentPlannedMoveCount = getAllPlannedMoveRecords.Count(t => t.RigComponentId == move.RigComponentId),
                    RigFromId = currentMoveRecord.RigToId,
                    RigFromName = currentRigLocation?.Name,
                    LastTextLocation = currentMoveRecord.LocationText,
                    RigToId = move.RigToId,
                    RigToName = plannedToRig?.Name,
                    LocationText = move.LocationText, //.HasValue() ? move.LocationText : String.Empty, TODO: Check if this is needed. LocationText is required field in DB
                    MoveDate = move.MoveDate,
                    CurrentJumpCount = currentMoveRecord.JumpTotal,
                    NextMaintenanceRigComponentDate = component.NextMaintenanceDate,
                    NextMaintenanceRigComponentText = component.NextMaintenanceNotes
                };
            }).ToListAsync());


            PlannedMovesModels = await PlannedMovesModels.OrderBy(move => move.MoveDate).ToListAsync();

            var pagesList = PlannedMovesModels.ToPagedList(searchModel);

            //prepare list model
            var model = new PlannedMovesListModel().PrepareToGrid(searchModel, pagesList, () => pagesList);

            return model;
        }

        #endregion

        #region "Short Term Hire Report"

        public virtual async Task<ShortTermHireSearchModel> PrepareShortTermHireModelAsync(ShortTermHireSearchModel searchModel)
        {

            var allRentalTransactions = await _rigManagementService.GetAllRentalTransactionsAsync();
            var rentalTransactions = allRentalTransactions.Where(t => t.TransactionState == (int)TransactionState.Complete && t.TransactionType == (int)TransactionType.Rental).ToList();

            var rigs = (await _rigManagementService.GetAllRigsAsync()).ToList(); //.Where(r => r.OwnerType == (int)OwnerType.XDream) Removed to include data on rigs no longer XD
            rigs = rigs.OrderBy(t => _rigManagementService.GetSmallestPackVolumeForContainerByRigIdAsync(t.Id).Result?.DisplayIndex).ToList(); //.Result? TODO: Test
            var rentalRigs = new List<Rig>();

            var WeekModelList = new List<ShortTermHireWeekModel>();

            //Get list of rigs which have rentals or are short rent listed
            foreach (var rig in rigs)
            {
                var transactions = rentalTransactions.Where(t => t.RigId.HasValue && t.RigId == rig.Id).ToList();
                if (transactions.Any() || rig.ShortRentListed)
                    rentalRigs.Add(rig);
            }

            searchModel.RigList = rentalRigs.Select(rr => rr.Name).ToList();

            if (searchModel.ReportType == ShortTermHireReportType.ByMonth)
            {
                //var year = searchModel.StartDate.Year;
                //var month = searchModel.StartDate.Month;

                //var endMonth = searchModel.EndDate.Month;
                //var endYear = searchModel.EndDate.Year;

                DateTime current = new DateTime(searchModel.StartDate.Year, searchModel.StartDate.Month, 1);
                DateTime end = searchModel.EndDate;
                while (current <= end)
                {
                    var weekModel = new ShortTermHireWeekModel()
                    {
                        Year = current.Year,
                        WeekNoOrMonthNo = current.Month,
                        WCDate = current,
                        RigJumps = new List<KeyValuePair<string, int>> { }
                    };

                    foreach (var rig in rentalRigs)
                    {
                        var transactions = rentalTransactions.Where(t => t.RigId.HasValue && t.RigId == rig.Id
                        && t.TransactionStartDate > weekModel.WCDate
                        && t.TransactionStartDate < weekModel.WCDate.AddMonths(1));

                        weekModel.RigJumps.Add(new KeyValuePair<string, int>(rig.Name, transactions.Count()));
                    }

                    WeekModelList.Add(weekModel);

                    //if (month == 12)
                    //{
                    //    month = 1;
                    //    year++;
                    //}
                    //else
                    //{
                    //    month++;
                    //}

                    current = current.AddMonths(1);
                }

            }
            else if (searchModel.ReportType == ShortTermHireReportType.ByWeek)
            {
                var year = ISOWeek.GetYear(searchModel.StartDate);
                var week = ISOWeek.GetWeekOfYear(searchModel.StartDate);

                var endWeek = ISOWeek.GetWeekOfYear(searchModel.EndDate);
                var endYear = ISOWeek.GetYear(searchModel.EndDate);

                while (year < endYear || week <= endWeek)
                {
                    var weekModel = new ShortTermHireWeekModel()
                    {
                        Year = year,
                        WeekNoOrMonthNo = week,
                        WCDate = ISOWeek.ToDateTime(year, week, DayOfWeek.Monday),
                        RigJumps = new List<KeyValuePair<string, int>> { }
                    };

                    foreach (var rig in rentalRigs)
                    {
                        var transactions = rentalTransactions.Where(t => t.RigId.HasValue && t.RigId == rig.Id
                        && t.TransactionStartDate > weekModel.WCDate
                        && t.TransactionStartDate < weekModel.WCDate.AddDays(7));

                        weekModel.RigJumps.Add(new KeyValuePair<string, int>(rig.Name, transactions.Count()));
                    }

                    WeekModelList.Add(weekModel);

                    week = ISOWeek.GetWeekOfYear(weekModel.WCDate.AddDays(7));
                    year = ISOWeek.GetYear(weekModel.WCDate.AddDays(7));
                }
            }
            else if (searchModel.ReportType == ShortTermHireReportType.ByHarness)
            {
                //TODO: Refactor. use a strong type instead of a Tuple. Maybe opportunities for cleaner code using RigId instead of Name?

                //Build a temp table of rigIds wth harness size and main size
                //RigId, HarnessMLW, CanopySize
                var rigDataSizes = new List<Tuple<int, int, int>>();

                foreach (var rig in rentalRigs)
                {
                    var getCurrentRigComponents = await _rigManagementService.GetCurrentRigComponentsByRigIdAsync(rig.Id);
                    var getMain = getCurrentRigComponents.FirstOrDefault(t => t.ComponentTypeId == (int)ComponentType.MainCanopy);
                    var getContainer = getCurrentRigComponents.FirstOrDefault(t => t.ComponentTypeId == (int)ComponentType.Container);

                    if (getContainer != null
                        && getContainer.HarnessMLW.HasValue
                        && getMain != null
                        //&& !getMain.ModelSizeType.IsNullOrWhiteSpace()
                        && int.TryParse(getMain.ModelSizeType, out var modelSize))
                    {
                        if (modelSize == 168 || modelSize == 188)
                            modelSize += 2; //Make the Pilots show with the 170s and 190s

                        rigDataSizes.Add(new Tuple<int, int, int>(rig.Id, getContainer.HarnessMLW.Value, modelSize));
                    }
                }

                //RigList is main sizes
                var mainSizes = rigDataSizes.Select(t => t.Item3).Distinct().OrderBy(t => t).ToList();
                searchModel.RigList = mainSizes.Select(t => t.ToString()).ToList();

                //Loop through all harness sizes in the range, even if there are no rigs with a particular size
                var harnessSizes = rigDataSizes.Select(t => t.Item2).ToList();
                for (int mlw = harnessSizes.Min(); mlw < harnessSizes.Max(); mlw++)
                {
                    var weekModel = new ShortTermHireWeekModel()
                    {
                        Year = 0, //Not used
                        WeekNoOrMonthNo = mlw,
                        WCDate = DateTime.Now, //not used
                        RigJumps = new List<KeyValuePair<string, int>> { }
                    };

                    //make the list for this MLW for transaction count for each main size
                    foreach (var mainSize in mainSizes)
                    {
                        var rigsIdsOfSameMLWAndCanopy = rigDataSizes.Where(t => t.Item2 == mlw
                                                                                && t.Item3 == mainSize).Select(t => t.Item1).ToList();

                        var matchingTransactions = rentalTransactions.Where(t => t.RigId.HasValue && rigsIdsOfSameMLWAndCanopy.Contains(t.RigId.Value)).Count();

                        weekModel.RigJumps.Add(new KeyValuePair<string, int>(mainSize.ToString(), matchingTransactions));
                    }

                    WeekModelList.Add(weekModel);
                }


            }

            WeekModelList = await WeekModelList.OrderBy(t => t.WCDate).ToListAsync(); //should already be ordered this way by default?

            var pagedList = WeekModelList.ToPagedList(searchModel);

            //prepare list model
            //var dataModel = new ShortTermHireDataModel().PrepareToGrid(searchModel, pagedList, () => pagedList);


            searchModel.rentalData = WeekModelList;

            return searchModel;

        }

        #endregion

        #region "Service Components"

        public virtual async Task<ServiceComponentsSearchModel> PrepareServiceComponentsSearchModelAsync(ServiceComponentsSearchModel searchModel)
        {
            searchModel.SetGridPageSize(500);

            return searchModel;
        }

        public virtual async Task<List<ServiceComponentModel>> PrepareServiceComponentsListModelAsync(ServiceComponentsSearchModel searchModel)
        {

            var getAllMoves = (await _rigManagementService.GetAllRigComponentRigMovesAsync()).ToList();
            var getAllComponents = (await _rigManagementService.GetAllRigComponentsAsync()).ToList();

            var unservicableComponentMoves = getAllMoves.Where(t => !t.IsServiceable).ToList();

            var componentIds = unservicableComponentMoves.Select(i => i.RigComponentId);
            var unservicableComponents = getAllComponents.Where(t => componentIds.Contains(t.Id)).ToList();

            var result = new List<ServiceComponentModel>();

            foreach (var component in unservicableComponents)
            {
                var movesReversed = getAllMoves.Where(t => t.RigComponentId == component.Id).OrderByDescending(t => t.MoveDate).ToList();
                var recentUnservicableMoves = movesReversed.TakeWhile(t => !t.IsServiceable);

                var componentModel = new ServiceComponentModel();


            }

            return result;
        }

        #endregion

        #region "Rental Deposits"

        //public virtual async Task<RentalDepositsSearchModel> PrepareRentalDepositSearchModelAsync(RentalDepositsSearchModel searchModel)
        //{
        //    if (searchModel == null)
        //        throw new ArgumentNullException(nameof(searchModel));

        //    //var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName);
        //    //var customers = await _customerService.GetAllCustomersAsync(customerRoleIds: new int[] { registeredRole.Id });

        //    var deposits = (await _genericAttributeService.GetAttributesByKeyAsync(RentalSettingNames.DepositHeld)).ToList();
        //    var customers = (await _customerService.GetCustomersByIdsAsync(deposits.Select(t => t.EntityId).ToArray())).ToList();

        //    var depositProductIdsSetting = await _settingService.GetSettingByKeyAsync<string>("rigmanagementsettings.depositproducts");
        //    var depositProductIds = depositProductIdsSetting?.Split(',').Select(int.Parse).ToList() ?? new List<int>();

        //    //var orderItems = (await _orderService.).Where(t => depositProductIds.Contains(t.ProductId)).ToList();

        //    // Get orders for each deposit product ID
        //    var orders = new List<Order>();
        //    foreach (var productId in depositProductIds)
        //    {
        //        var productOrders = await _orderService.SearchOrdersAsync(productId: productId);
        //        orders.AddRange(productOrders);
        //    }

        //    var rentalItems = (await _rigManagementService.GetAllRentalItemsAsync())
        //        .Where(ri => customers.Select(c => c.Id).Contains(ri.CustomerId));

        //    var depositModels = new List<RentalDepositModel>();

        //    foreach (var deposit in deposits)
        //    {
        //        var customer = customers.FirstOrDefault(t => t.Id == deposit.EntityId);
        //        if (customer == null)
        //            continue;

        //        var customerOrders = orders.Where(t => t.CustomerId == customer.Id)
        //                                .OrderByDescending(o => o.PaidDateUtc).ToList();

        //        var customerRentalItems = rentalItems.Where(ri => ri.CustomerId == customer.Id && ri.EndDate.HasValue)
        //            .OrderByDescending(cri => cri.EndDate).ToList();

        //        var customerOrder = customerOrders.FirstOrDefault();

        //        var depositModel = new RentalDepositModel
        //        {
        //            CustomerId = customer.Id,
        //            CustomerName = await _customerService.GetCustomerFullNameAsync(customer),
        //            DepositAmount = CommonHelper.To<decimal>(deposit.Value),
        //            DepositOrderId = customerOrder?.Id,
        //            DepositPlacedDate = customerOrder?.PaidDateUtc,
        //            DepositOrderRefundedAmount = customerOrder?.RefundedAmount,
        //            RentalReturnDate = customerRentalItems.FirstOrDefault()?.EndDate,
        //            DaysSinceReturn = customerRentalItems.FirstOrDefault()?.EndDate.HasValue == true ? (DateTime.UtcNow - customerRentalItems.FirstOrDefault().EndDate.Value).Days : 0,
        //        };
        //        depositModels.Add(depositModel);
        //    }

        //    searchModel.Deposits = depositModels;

        //    return searchModel;
        //}

        #endregion

        //public virtual async Task<RentalWaitingListModel> PrepareRentalWaitingListModelAsync(RentalWaitingListModel searchModel)
        //{
        //    if (searchModel == null)
        //        throw new ArgumentNullException(nameof(searchModel));

        //    // Get all customers
        //    //var customers = await _customerService.GetAllCustomersAsync();

        //    var activeWaitingAttributes = (await _genericAttributeService.GetAttributesByKeyAsync(RentalSettingNames.ActiveWaiting)).ToList();
        //    var activeWaitingBools = activeWaitingAttributes.Where(t => CommonHelper.To<bool>(t.Value)).ToList();
        //    //var i = CommonHelper.To<bool>(value);

        //    var customers = (await _customerService.GetCustomersByIdsAsync(activeWaitingBools.Select(t => t.EntityId).ToArray())).ToList();

        //    // Get all rental items
        //    var rentalItems = await _rigManagementService.GetAllRentalItemsAsync();

        //    // Prepare the waiting list model
        //    var waitingListCustomers = new List<WaitingListCustomer>();

        //    foreach (var customer in customers)
        //    {
        //        var customerModel = await _customerModelFactory.PrepareCustomerModelAsync(null, customer);


        //        //var customerRentalItems = rentalItems.Where(ri => ri.CustomerId == customer.Id).ToList();

        //        var waitingListCustomer = new WaitingListCustomer
        //        {
        //            CustomerId = customer.Id,
        //            CustomerName = await _customerService.GetCustomerFullNameAsync(customer),
        //            //Attributes = await _genericAttributeService.GetAttributesForEntityAsync(customer.Id, "Customer"),
        //            Attributes = new List<CustomerAttributesModel>(),
        //            WaitingListAddedDate = customer.CreatedOnUtc,
        //            ActiveWaiting = customer.Active,
        //            FreshdeskTicketLink = await _genericAttributeService.GetAttributeAsync<string>(customer, RentalSettingNames.FreshdeskTicket),
        //        };

        //        foreach (var att in customerModel.CustomerAttributes)
        //        {
        //            var val = att.DefaultValue;
        //            if (att.AttributeControlType == Core.Domain.Catalog.AttributeControlType.DropdownList)
        //            {
        //                //Get CustomerAttributeValue.Name
        //                //var values = await _customerAttributeParser.ParseCustomerAttributeValuesAsync(customerModel.CustomerAttributes)

        //                //var id = att.Values.Where(v => v.IsPreSelected).FirstOrDefault()?.Id;
        //                var name = att.Values.Where(v => v.IsPreSelected).FirstOrDefault()?.Name;
        //                val = name;

        //                //var attribute  = await _customerAttributeService.GetCustomerAttributeValueByIdAsync(id);
        //                //val = attribute?.Name;
        //            }

        //            if (!string.IsNullOrWhiteSpace(val))
        //            {
        //                waitingListCustomer.Attributes.Add(new CustomerAttributesModel
        //                {
        //                    Name = att.Name,
        //                    Value = val
        //                });
        //            }
        //        }

        //        waitingListCustomers.Add(waitingListCustomer);
        //    }

        //    searchModel.Data = waitingListCustomers;

        //    return searchModel;
        //}


        #endregion
    }
}