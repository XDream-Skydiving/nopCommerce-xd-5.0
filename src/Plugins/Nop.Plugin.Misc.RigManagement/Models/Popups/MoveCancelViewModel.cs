namespace Nop.Plugin.Misc.RigManagement.Models.Popups
{
    public class MoveCancelViewModel
    {
        public string RigName { get; set; }
        public string RigComponentName { get; set; }
        public int RigComponentMoveRecordId { get; set; }
        public string Notification { get; set; }
        public string NotificationLevel { get; set; }
    }
}