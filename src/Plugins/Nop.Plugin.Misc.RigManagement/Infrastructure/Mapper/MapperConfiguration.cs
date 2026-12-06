using Nop.Core.Infrastructure.Mapper;
using Nop.Plugin.Misc.RigManagement.Domain;
using Nop.Plugin.Misc.RigManagement.Models;
using Nop.Plugin.Misc.RigManagement.Models.Popups;

namespace Nop.Plugin.Misc.RigManagement.Infrastructure.Mapper
{
    /// <summary>
    /// Represents mapping configuration for plugin models
    /// </summary>
    public class MapperConfiguration : BaseMapperProfile, IOrderedMapperProfile
    {
        public override void Init()
        {
            CreateMap<MoveInspectViewModel, RigComponentRigMove>()
                .ForMember(model => model.IsComplete, options => options.Ignore())
                .ForMember(model => model.JumpsSinceLastMove, options => options.Ignore())
                .ForMember(model => model.JumpTotal, options => options.Ignore())
                .ForMember(model => model.IsCurrent, options => options.Ignore())
                .ForMember(model => model.IsCancelled, options => options.Ignore());
        }

        int IOrderedMapperProfile.Order => 1;
    }
}