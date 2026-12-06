using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.RigManagement.Models.Payments
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);

    public class WiseRecipientsResponse
    {
        public List<WiseRecipient> content { get; set; }
        public int seekPositionForNext { get; set; }
        //public Sort sort { get; set; }
        public int size { get; set; }
    }

    //public class Sort
    //{
    //    public bool sorted { get; set; }
    //    public bool unsorted { get; set; }
    //    public bool empty { get; set; }
    //}

    public class WiseRecipient
    {
        //public int id { get; set; }
        //public int business { get; set; }
        //public int profile { get; set; }
        //public string accountHolderName { get; set; }
        //public string currency { get; set; }
        //public string country { get; set; }
        //public string type { get; set; }
        //public Details details { get; set; }
        //public int user { get; set; }
        //public bool active { get; set; }
        //public bool ownedByCustomer { get; set; }

        public int id { get; set; }
        public int creatorId { get; set; }
        public int profileId { get; set; }
        //public Name name { get; set; }
        public string currency { get; set; }
        public string country { get; set; }
        public string type { get; set; }
        public string legalEntityType { get; set; }
        public string email { get; set; }
        public bool active { get; set; }
        public Details details { get; set; }
        //public CommonFieldMap commonFieldMap { get; set; }
        public bool isDefaultAccount { get; set; }
        public string hash { get; set; }
        public string accountSummary { get; set; }
        public string longAccountSummary { get; set; }
        //public List<DisplayField> displayFields { get; set; }
        public bool isInternal { get; set; }
        public bool ownedByCustomer { get; set; }
        public Address address { get; set; }

        public class Address
        {
            public string country { get; set; }
            public string countryCode { get; set; }
            public string firstLine { get; set; }
            public string postCode { get; set; }
            public string city { get; set; }
            public object state { get; set; }
        }

        public class Details
        {
            public Address address { get; set; }
            public string email { get; set; }
            public string legalType { get; set; }
            public string accountHolderName { get; set; }
            public string accountNumber { get; set; }
            public string sortCode { get; set; }
            public string abartn { get; set; }
            public string accountType { get; set; }
            public string bankgiroNumber { get; set; }
            public string ifscCode { get; set; }
            public string bsbCode { get; set; }
            public string institutionNumber { get; set; }
            public string transitNumber { get; set; }
            public string phoneNumber { get; set; }
            public string bankCode { get; set; }
            public string russiaRegion { get; set; }
            public string routingNumber { get; set; }
            public string branchCode { get; set; }
            public string cpf { get; set; }
            public string cardToken { get; set; }
            public string idType { get; set; }
            public string idNumber { get; set; }
            public string idCountryIso3 { get; set; }
            public string idValidFrom { get; set; }
            public string idValidTo { get; set; }
            public string clabe { get; set; }
            public string swiftCode { get; set; }
            public string dateOfBirth { get; set; }
            public string clearingNumber { get; set; }
            public string bankName { get; set; }
            public string branchName { get; set; }
            public string businessNumber { get; set; }
            public string province { get; set; }
            public string city { get; set; }
            public string rut { get; set; }
            public string token { get; set; }
            public string cnpj { get; set; }
            public string payinReference { get; set; }
            public string pspReference { get; set; }
            public string orderId { get; set; }
            public string idDocumentType { get; set; }
            public string idDocumentNumber { get; set; }
            public string identificationNumber { get; set; }
            public string targetProfile { get; set; }
            public string targetUserId { get; set; }
            public string taxId { get; set; }
            //public object job { get; set; }
            //public object nationality { get; set; }
            //public object interacAccount { get; set; }
            //public object bban { get; set; }
            //public object town { get; set; }
            //public object postCode { get; set; }
            //public object language { get; set; }
            //public object billerCode { get; set; }
            //public object customerReferenceNumber { get; set; }
            //public object prefix { get; set; }
            //public object relationship { get; set; }
            //public object IBAN { get; set; }
            //public object iban { get; set; }
            //public object BIC { get; set; }
            //public object bic { get; set; }
        }

    }
}
