using Nop.Core;

namespace Nop.Plugin.Misc.RigManagement.Domain
{
    /// <summary>
    /// Represents a pack size volume record.
    /// </summary>
    public partial class PackVolumeSize : BaseEntity
    {
        /// <summary>
        /// Gets or sets the Pack Volume Size Identifier.
        /// </summary>
        //public int Id { get; set; }
        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the Display Index.
        /// </summary>
        public int DisplayIndex { get; set; }
        /// <summary>
        /// Gets or sets the List of Default Canopies.
        /// </summary>
        public string DefaultCanopies { get; set; }
        /// <summary>
        /// Gets or sets the List of Default Containers.
        /// </summary>
        public string DefaultContainers { get; set; }
    }
}