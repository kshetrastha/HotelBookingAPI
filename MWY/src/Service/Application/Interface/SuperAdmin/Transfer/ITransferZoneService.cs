using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Transfer.TransferZone;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.Transfer;

public interface ITransferZoneService : ITransientService
{
    Task<TransferZonePaginationModel> GetList(TransferZonePaginationModel model);
    Task<TransferZoneDto> GetDetail(Guid Id);
    Task<ResponseModel<string>> Create(TransferZoneCreateModel model);
    Task<ResponseModel<string>> Update(TransferZoneUpdateModel model);

    Task<List<SelectListItem>> Dropdown(int cityId, string? Keyword);
}
