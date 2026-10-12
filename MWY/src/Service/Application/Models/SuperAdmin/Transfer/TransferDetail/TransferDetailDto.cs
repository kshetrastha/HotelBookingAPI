using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.Transfer.TransferDetail;

public class TransferDetailDto : TransferDetailCreateModel
{
    public Guid Id { get; set; }

    public string CityFromName { get; set; }
    public string CityToName { get; set; }

    public bool IsActive { get; set; }
    public List<SelectListItem> SubCategoryList { get; set; }
    public List<SelectListItem> VehicleTypeList { get; set; }
    public List<SelectListItem> ZoneFromList { get; set; }
    public List<SelectListItem> ZoneToList { get; set; }

}
