using Nop.Web.Framework.Models;

namespace Nop.Web.Areas.Admin.Models.Common;

public partial record CommonStatisticsModel : BaseNopModel
{
    public int NumberOfOrders { get; set; }

    public int NumberOfCustomers { get; set; }

    public int NumberOfPendingReturnRequests { get; set; }

    public int NumberOfLowStockProducts { get; set; }

    //XD Update
    public int NumberOfProducts { get; set; }

    //public int NumberOfCategories { get; set; }

    //public int NumberOfManufacturers { get; set; }

    //public string RentalRigsStockFormatted { get; set; }

    //public string RentalCanopiesStockFormatted { get; set; }

    //public string RentalAADStockFormatted { get; set; }
}