namespace Nop.Plugin.Misc.RigManagement.Entities.RentalsApi
{
    public class ProcessWisePayoutRequest
    {
        public string ApiKey { get; set; }
        public string EmailAddress { get; set; }
        public int TicketCount { get; set; }
        public int TotalAmount { get; set; }
        public string TxId { get; set; }
    }
}