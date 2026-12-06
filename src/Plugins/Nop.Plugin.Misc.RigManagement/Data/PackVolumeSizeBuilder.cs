using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.RigManagement.Domain;

//namespace Nop.Plugin.Misc.RigManagement.Data
//{
//    public class PackVolumeSizeBuilder : NopEntityBuilder<PackVolumeSize>
//    {
//        public override void MapEntity(CreateTableExpressionBuilder table)
//        {
//            table
//                .WithColumn(nameof(PackVolumeSize.Name))
//                .AsString(63)
//                .WithColumn(nameof(PackVolumeSize.DisplayIndex))
//                .AsInt32()
//                .WithColumn(nameof(PackVolumeSize.DefaultCanopies))
//                .AsString();
//        }
//    }
//}