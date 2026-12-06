using System;

namespace Nop.Plugin.Misc.RigManagement.Entities
{
    public class RigOverview
    {
        public int RigId { get; set; }
        public string Name { get; set; }
        public DateTime? RepackDueDate { get; set; }
        public string RigComponents { get; set; }
        public bool IsCompleteRig { get; set; }
    }
}