using Nop.Core;
using Nop.Plugin.Misc.RigManagement.Entities;
using Nop.Plugin.Misc.RigManagement.Domain;
using System.Collections.Generic;
using System;
using Nop.Web.Areas.Admin.Models.Customers;
using System.Runtime.CompilerServices;
using System.ComponentModel.DataAnnotations;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.RigManagement.Models
{
    public class ViewCustomerModel
    {
        public bool Success { get; set; }

        public string Notification { get; set; }

        public int CustomerId { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.Email")]
        public string Email { get; set; }

        public string FullName { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.FirstName")]
        public string FirstName { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.LastName")]
        public string LastName { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.Phone")]
        public string Phone { get; set; }

        [NopResourceDisplayName("Admin.Customers.Customers.Fields.AdminComment")]
        public string AdminComment { get; set; }

        public int RentalCount { get; set; }

        public int PackJobCount { get; set; }

        public decimal PackJobBalance { get; set; }

        public decimal TicketBalance { get; set; }

        public int WiseId { get; set; }

        public List<RentalTransactions> RentalTransactions { get; set; }

        public IPagedList<RentalPeriod> RentalPeriods { get; set; }

        public List<ViewCustomerRentalItem> RentalItems { get; set; }

        public List<Rig> Rigs { get; set; }

        //public CustomerModel CustomerModel { get; set; }

        public bool PhoneEnabled { get; set; }

        public List<CustomerModel.CustomerAttributeModel> CustomerAttributes { get; set; }

        [NopResourceDisplayName("Plugins.RigManagement.Fields.ActiveWaiting")]
        public bool ActiveWaiting { get; set; }

        [NopResourceDisplayName("Plugins.RigManagement.Fields.DDMandate")]
        public string DDMandate { get; set; }

        [NopResourceDisplayName("Plugins.RigManagement.Fields.FreshdeskTicket")]
        public string FreshdeskTicket { get; set; }

        [NopResourceDisplayName("Plugins.RigManagement.Fields.XeroSyncEmailAddress")]
        public string XeroSyncEmailAddress { get; set; }

        [NopResourceDisplayName("Plugins.RigManagement.Fields.WaitingListAddedDate")]
        [UIHint("DateNullable")]
        public DateTime? WaitingListAddedDate { get; set; }

        [NopResourceDisplayName("Plugins.RigManagement.Fields.DepositHeld")]
        public decimal? DepositHeld { get; set; }
    }
}