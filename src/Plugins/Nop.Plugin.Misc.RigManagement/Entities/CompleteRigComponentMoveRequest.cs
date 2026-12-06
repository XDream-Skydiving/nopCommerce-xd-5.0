namespace Nop.Plugin.Misc.RigManagement.Entities
{
    public class CompleteRigComponentMoveRequest
    {
        public int RigComponentId { get; set; }
        public int RigComponentMoveRecordId { get; set; }
        public int? RigFromAADJumpCount { get; set; }
        public int? RigToAADJumpCount { get; set; }
        public bool IsServiceable { get; set; }
        public string InspectionNotes { get; set; }
    }
}
