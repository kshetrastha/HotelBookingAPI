using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.PackageMaster.VehicleType;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.PackageMaster;

public interface IVehicleTypeService : ITransientService
{
    Task<VehicleTypePaginationModel> GetAll(VehicleTypePaginationModel model);
    Task<ResponseModel<string>> Create(VehicleTypeDto model);
    Task<VehicleTypeDto> GetDetail(Guid Id);
    Task<ResponseModel<string>> Update(VehicleTypeDto model);
    Task<ResponseModel<string>> Delete(Guid Id);

    Task<List<SelectListItem>> Dropdown(string? Keyword);
}
