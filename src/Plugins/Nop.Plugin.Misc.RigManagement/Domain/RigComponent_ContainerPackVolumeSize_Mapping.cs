using Nop.Core;

namespace Nop.Plugin.Misc.RigManagement.Domain
{
    /// <summary>
    /// Represents a pack size volume record.
    /// </summary>
    public partial class RigComponent_ContainerPackVolumeSize_Mapping : BaseEntity
    {
        /// <summary>
        /// Gets or sets the Pack Volume Size Identifier.
        /// </summary>
        //public int Id { get; set; }
        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        public int RigComponentId { get; set; }
        /// <summary>
        /// Gets or sets the Display Index.
        /// </summary>
        public int PackVolumeSizeId { get; set; }
    }
}