namespace Nop.Plugin.Misc.RigManagement.Entities
{
    public class SearchRigMinimal
    {
        public int RigId { get; set; }
        public string Name { get; set; }
        public string ContainerSN { get; set; }

        public bool HasMain { get; set; }
        public int? LatestRigFromAADJumpCount { get; set; }
    }
}