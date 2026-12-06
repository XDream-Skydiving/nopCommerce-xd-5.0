using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Components;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Nop.Core;
using Nop.Core.Domain.Common;
//using StackExchange.Profiling.Internal;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Gdpr;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Messages;
using Nop.Core.Domain.Stores;
using Nop.Data;
using Nop.Plugin.Misc.RigManagement.Domain;
using Nop.Plugin.Misc.RigManagement.Enums;
using Nop.Plugin.Misc.RigManagement.Models.Xero;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Orders;
using Nop.Web.Areas.Admin.Models.Customers;
using Xero.NetStandard.OAuth2.Api;
using Xero.NetStandard.OAuth2.Client;
using Xero.NetStandard.OAuth2.Config;
using Xero.NetStandard.OAuth2.Model.Accounting;
using Xero.NetStandard.OAuth2.Token;

namespace Nop.Plugin.Misc.RigManagement.Services
{
    public class XeroRentalSyncService : IXeroRentalSyncService
    {

        protected readonly IRepository<RentalPeriod> _rentalPeriodRepository;
        protected readonly IOptions<XeroConfiguration> _xeroConfig;
        protected readonly ITokenIO _tokenIO;
        protected readonly IAccountingApiAsync _accountingApi;
        protected readonly ICustomerService _customerService;
        protected readonly IOrderService _orderService;
        protected readonly IGenericAttributeService _genericAttributeService;
        //_genericAttributeRepository
        protected readonly IRepository<GenericAttribute> _genericAttributeRepository;
        //_storeRepository
        protected readonly IRepository<Store> _storeRepository;
        //_customerRegistrationService
        protected readonly ICustomerRegistrationService _customerRegistrationService;
        //_customerSettings
        protected readonly CustomerSettings _customerSettings;
        protected readonly IStoreContext _storeContext;
        

        protected XeroOAuth2Token XeroToken => GetXeroOAuth2Token().Result;
        protected string TenantId => _tokenIO.GetTenantIdAsync().Result;

        public XeroRentalSyncService(IRepository<RentalPeriod> rentalPeriodRepository,
            IOptions<XeroConfiguration> xeroConfig,
            ITokenIO tokenIO,
            IAccountingApi accountingApi,
            ICustomerService customerService,
            IOrderService orderService,
            IGenericAttributeService genericAttributeService,
            IRepository<GenericAttribute> genericAttributeRepository,
            IRepository<Store> storeRepository,
            ICustomerRegistrationService customerRegistrationService,
            CustomerSettings customerSettings,
            IStoreContext storeContext)
        {
            _rentalPeriodRepository = rentalPeriodRepository;
            _xeroConfig = xeroConfig;
            _tokenIO = tokenIO;
            _accountingApi = accountingApi;
            _customerService = customerService;
            _orderService = orderService;
            _genericAttributeService = genericAttributeService;
            _genericAttributeRepository = genericAttributeRepository;
            _storeRepository = storeRepository;
            _storeContext = storeContext;
            _customerRegistrationService = customerRegistrationService;
            _customerSettings = customerSettings;
        }

        public async Task<CreateRentalPeriodsFromInvoicesResult> SyncRentalInvoices(DateTime lastSyncDate)
        {
            var whereClause = $"Type==\"ACCREC\"";
            //var whereClause = $"Type==\"ACCREC\" AND Status==\"AUTHORISED\"";
            var allInvoices = new List<Invoice>();
            int page = 1;
            const int pageSize = 100;

            try
            {
                while (true)
                {
                    var getInvoiceResponse = await _accountingApi.GetInvoicesAsync(XeroToken.AccessToken, TenantId, lastSyncDate, where: whereClause, searchTerm: "rent", page: page, pageSize: pageSize);

                    if (getInvoiceResponse != null && getInvoiceResponse._Invoices.Count > 0)
                    {
                        allInvoices.AddRange(getInvoiceResponse._Invoices);

                        if (getInvoiceResponse._Invoices.Count < pageSize)
                        {
                            break;
                        }

                        page++;
                    }
                    else
                    {
                        break;
                    }
                }

                if (allInvoices.Count > 0)
                {
                    var xeroCustomerIds = allInvoices.Where(i => i.Contact.ContactID.HasValue).Select(i => i.Contact.ContactID.Value).Distinct().ToList();
                    var xeroCustomersResponse = await _accountingApi.GetContactsAsync(XeroToken.AccessToken, TenantId); //, iDs: xeroCustomerIds);
                    var xeroCustomers = xeroCustomersResponse._Contacts.ToList();

                    return await CreateRentalPeriodsFromInvoices(allInvoices.OrderBy(i => i.DueDate).ToList(), xeroCustomers);
                }

                return new CreateRentalPeriodsFromInvoicesResult() { Errors = { "No invoices returned" } };
            }
            catch (ApiException ex)
            {
                // Log the full exception details
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Error Code: {ex.ErrorCode}");
                Console.WriteLine($"ErrorContent: {ex.ErrorContent}");
                Console.WriteLine($"InnerException: {ex.InnerException}");
                return new CreateRentalPeriodsFromInvoicesResult() { Errors = { $"Xero API error: {ex.Message}" } };
            }

            //TODO: Get all repeating invoices. Find any active rental periods, change renewaltype to Null if the repeatingInvoiceId isn't in the list

        }

        //private static string GetCustomerAttributeValue(string xml, int attributeId)
        //{
        //    var xDocument = XDocument.Parse(xml);
        //    var attributeValue = xDocument
        //        .Descendants("CustomerAttribute")
        //        .FirstOrDefault(e => (int)e.Attribute("ID") == attributeId)?
        //        .Element("CustomerAttributeValue")?
        //        .Element("Value")?
        //        .Value;

        //    return attributeValue;
        //}

        private async Task<CreateRentalPeriodsFromInvoicesResult> CreateRentalPeriodsFromInvoices(List<Invoice> invoices, List<Contact> xeroCustomers)
        {
            var result = new CreateRentalPeriodsFromInvoicesResult();

            var xeroCustomerEmails = xeroCustomers.Where(c => !string.IsNullOrWhiteSpace(c.EmailAddress)).Select(c => c.EmailAddress.ToLower().Trim()).Distinct().ToList();
            var nopCustomers = (await _customerService.GetAllCustomersAsync())
                .Where(c => !string.IsNullOrWhiteSpace(c.Email) && xeroCustomerEmails.Contains(c.Email.ToLower().Trim()))
                .ToList();

            var attributeQuery = from ga in _genericAttributeRepository.Table
                        where ga.Key == Nop.Plugin.Misc.RigManagement.Infrastructure.RentalSettingNames.XeroSyncEmailAddress &&
                              ga.KeyGroup == "Customer"
                        select ga;
            var customAttributes = await attributeQuery.ToListAsync();

            var customerIdEmailList = new List<Tuple<int, string>>();
            foreach (var customAttributeSet in customAttributes)
            {
                //var parsedEmail = GetCustomerAttributeValue(customAttributeSet.Value, 11);
                var parsedEmail = customAttributeSet.Value;
                if (string.IsNullOrWhiteSpace(parsedEmail))
                    continue;

                //Override any existing customer with this email address
                //customerIdEmailList.RemoveAll(c => c.Item2 == parsedEmail);

                customerIdEmailList.Add(new Tuple<int, string>(customAttributeSet.EntityId, parsedEmail));                
            }

            var existingRentalPeriods = (await _rentalPeriodRepository.GetAllAsync(rp => rp, null, false)); //.Where(rp => nopCustomers.Select(c => c.Id).Contains(rp.CustomerId)).ToList();

            foreach (var invoice in invoices)
            {
                //var isBreak = invoice.Date.HasValue && DateOnly.FromDateTime(invoice.Date.Value) == new DateOnly(2017, 03, 16);
                var isBreak = invoice.InvoiceNumber == "";

                if (invoice.Status != Invoice.StatusEnum.AUTHORISED &&
                    invoice.Status != Invoice.StatusEnum.PAID)
                    continue;

                if (invoice.Reference.ToLower().Contains("deposit") ||
                    invoice.LineItems.Where(li => li.Description.ToLower().Contains("deposit")).Count() > 0)
                {
                    result.Errors.Add($"Invoice {invoice.InvoiceNumber} skipped for deposit match");
                    continue;
                }

                if (invoice.Reference.ToLower().Contains("motorhome") ||
                    invoice.LineItems.Where(li => li.Description.ToLower().Contains("motorhome")).Count() > 0)
                {
                    result.Errors.Add($"Invoice {invoice.InvoiceNumber} skipped for motorhome match");
                    continue;
                }

                var xeroCustomer = xeroCustomers.FirstOrDefault(c => c.ContactID == invoice.Contact.ContactID);
                if (xeroCustomer == null)
                {
                    result.Errors.Add($"Xero contact {invoice.Contact.ContactID} not found for invoice {invoice.InvoiceNumber}");
                    continue;
                }

                var nopCustomer = nopCustomers.FirstOrDefault(c => c.Email?.ToLower()?.Trim() == xeroCustomer.EmailAddress?.ToLower().Trim());

                //Try to find matching customer by additional attributes search. Do this unconditionally to override if present 
                //if (nopCustomer == null)
                //{
                    //search by additional customer properties
                    var nopCustomerByAttribute = customerIdEmailList.FirstOrDefault(c => c.Item2.ToLower().Trim() == xeroCustomer.EmailAddress?.ToLower().Trim());
                    if(nopCustomerByAttribute != null)
                        nopCustomer = await _customerService.GetCustomerByIdAsync(nopCustomerByAttribute.Item1);
                //}

                //register an account for the customer from their online deposit order (or other order)
                if(nopCustomer == null)
                {
                    nopCustomer = await CreateCustomerAccount(invoice, xeroCustomer);
                }

                if (nopCustomer == null)
                {
                    result.Errors.Add($"NOP Customer not found for invoice {invoice.InvoiceNumber} ({invoice.Contact.Name})");
                    continue;
                }

                    if (!invoice.DueDate.HasValue)
                {
                    result.Errors.Add($"Invoice due date not present for invoice {invoice.InvoiceNumber} ({invoice.Contact.Name})");
                    continue;
                }

                var previousPeriods = existingRentalPeriods.Where(rp => rp.CustomerId == nopCustomer.Id).OrderBy(rp => rp.StartDate);
                var lastPeriod = previousPeriods.LastOrDefault();

                if (lastPeriod != null && lastPeriod.EndDate > invoice.DueDate.Value)
                {
                    //Just a warning, not an error
                    result.Errors.Add($"Invoice due date ({invoice.DueDate.Value}) is before the end of the last rental period ({lastPeriod.EndDate}) for invoice {invoice.InvoiceNumber}");
                }

                var duplicateXeroInvoiceId = existingRentalPeriods.Any(rp => rp.XeroInvoiceId == invoice.InvoiceID);
                if (duplicateXeroInvoiceId)
                {
                    result.Errors.Add($"Invoice {invoice.InvoiceNumber} already exists in the system (xero Id {invoice.InvoiceID})");
                    continue;
                }

                var rentalPeriod = new RentalPeriod
                {
                    CustomerId = nopCustomer.Id,
                    StartDate = invoice.DueDate.Value,
                    RentalFee = invoice.Total.HasValue ? invoice.Total.Value - GetLiabilityFeeFromInvoice(invoice) : 0,
                    LiabilityFee = GetLiabilityFeeFromInvoice(invoice),
                    XeroInvoiceId = invoice.InvoiceID,
                    XeroInvoiceName = invoice.InvoiceNumber,
                    XeroRepeatingInvoiceId = invoice.RepeatingInvoiceID,
                    GCPayment = null,
                    GCMandate = null
                };

                var invoicePeriod = GetRentalPeriodFromInvoice(invoice);

                //Warning only
                if(lastPeriod != null && (int)invoicePeriod != lastPeriod.RenewalType)
                    result.Errors.Add($"Invoice {invoice.InvoiceNumber} has a different rental period ({invoicePeriod}) than the last period ({lastPeriod.RenewalType})");

                rentalPeriod.RenewalType = (int)invoicePeriod;
                switch (invoicePeriod)
                {
                    case RenewalType.Monthly:
                        rentalPeriod.EndDate = rentalPeriod.StartDate.AddMonths(1);
                        break;
                    case RenewalType.Quarterly:
                        rentalPeriod.EndDate = rentalPeriod.StartDate.AddMonths(3);
                        break;
                    case RenewalType.Weekly:
                        rentalPeriod.EndDate = rentalPeriod.StartDate.AddDays(7);
                        break;
                }

                existingRentalPeriods.Add(rentalPeriod); // For previous period check
                result.RentalPeriods.Add(rentalPeriod);
                await _rentalPeriodRepository.InsertAsync(rentalPeriod); //TODO: does this do a DB call within the loop?
            }
            return result;
        }

        private decimal GetLiabilityFeeFromInvoice(Invoice invoice)
        {
            var liabilityLineItem = invoice.LineItems.FirstOrDefault(li => li.Description.ToLower().Contains("liability"));
            if (liabilityLineItem != null)
                return liabilityLineItem.UnitAmount ?? 0;

            return 0;
        }

        private RenewalType GetRentalPeriodFromInvoice(Invoice invoice)
        {
            var biggestLineItem = invoice.LineItems.Max(li => li.LineAmount);

            var isQuarterlyDescription = invoice.LineItems.Any(li => li.Description.ToLower().Contains("quarter"));
            if (isQuarterlyDescription)
                return RenewalType.Quarterly;

            var isMonthlyDescription = invoice.LineItems.Any(li => li.Description.ToLower().Contains("month"));
            if (isMonthlyDescription)
                return RenewalType.Monthly;

            var isWeeklyDescription = invoice.LineItems.Any(li => li.Description.ToLower().Contains("week"));
            if (isWeeklyDescription)
                return RenewalType.Weekly;

            var isCompleteRigDescription = invoice.LineItems.Any(li => li.Description.ToLower().Contains("rig rental"))
                                            || invoice.Reference.ToLower().Contains("rig rental");

            var isCanopyDescription = invoice.LineItems.Any(li => li.Description.ToLower().Contains("canopy rental"))
                                            || invoice.Reference.ToLower().Contains("canopy rental");

            var isAADDescription = invoice.LineItems.Any(li => li.Description.ToLower().Contains("aad rental"))
                                            || invoice.Reference.ToLower().Contains("aad rental");

            if (invoice.Total.HasValue)
            {
                if (isCompleteRigDescription)
                {
                    //TODO: put boundaries in settings
                    if (biggestLineItem > 300)
                        return RenewalType.Quarterly;

                    if (biggestLineItem > 150)
                        return RenewalType.Monthly;

                    return RenewalType.Weekly;
                }
                else if (isCanopyDescription)
                {
                    if (biggestLineItem > 160)
                        return RenewalType.Quarterly;

                    return RenewalType.Monthly;
                }
                else if (isAADDescription)
                {
                    if (biggestLineItem > 50)
                        return RenewalType.Quarterly;

                    return RenewalType.Monthly;
                }
            }

            return RenewalType.Monthly;
        }

        /// <summary>
        /// Retrieve a valid Xero OAuth2 token
        /// </summary>
        /// <returns>Returns a valid Xero OAuth2 token</returns>
        private async Task<XeroOAuth2Token> GetXeroOAuth2Token()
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

        private async Task<Customer> CreateCustomerAccount(Invoice invoice, Contact xeroCustomer)
        {
            //Get customer account from NOP order with matching email
            var customerOrders = await _orderService.SearchOrdersAsync(billingEmail: xeroCustomer.EmailAddress);
            var customerOrder = customerOrders.FirstOrDefault();

            Customer nopCustomer = null;

            if (customerOrder != null)
                nopCustomer = await _customerService.GetCustomerByIdAsync(customerOrder.CustomerId);

            if (nopCustomer == null)
                nopCustomer = await _customerService.GetCustomerByEmailAsync(xeroCustomer.EmailAddress);

            if (nopCustomer == null)
            {
                nopCustomer = new Customer() { CreatedOnUtc = DateTime.UtcNow, AdminComment = "Created Automatically by Xero invoice imports" };
                await _customerService.InsertCustomerAsync(nopCustomer);
            }

                var registrationRequest = new CustomerRegistrationRequest(nopCustomer,
                    xeroCustomer.EmailAddress,
                    xeroCustomer.EmailAddress,
                    Guid.NewGuid().ToString(),
                    _customerSettings.DefaultPasswordFormat,
                    (await _storeContext.GetCurrentStoreAsync()).Id,
                    false);
            var registrationResult = await _customerRegistrationService.RegisterCustomerAsync(registrationRequest);
            if (registrationResult.Success)
            {
                var fName = xeroCustomer.Name.Split(' ')[0];
                var firstName = !string.IsNullOrWhiteSpace(xeroCustomer.FirstName) ? xeroCustomer.FirstName.Trim() : fName.Trim();
                var lastName = !string.IsNullOrWhiteSpace(xeroCustomer.LastName) ? xeroCustomer.LastName.Trim() : (invoice.Contact.Name.Substring(fName.Length)).Trim();

                //name fields
                //if (_customerSettings.FirstNameEnabled)
                //    await _genericAttributeService.SaveAttributeAsync(nopCustomer, NopCustomerDefaults.FirstNameAttribute, firstName);
                //if (_customerSettings.LastNameEnabled)
                //    await _genericAttributeService.SaveAttributeAsync(nopCustomer, NopCustomerDefaults.LastNameAttribute, lastName);
                nopCustomer.FirstName = firstName;
                nopCustomer.LastName = lastName;
            }

            return nopCustomer;
        }

    }
}
