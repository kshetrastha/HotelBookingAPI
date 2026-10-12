using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Transfer.TransferPlace;

namespace Application.Interface.SuperAdmin.Transfer;

public interface ITransferPlaceService : ITransientService
{
    Task<TransferPlacePaginationModel> GetList(TransferPlacePaginationModel model);
    Task<TransferPlaceDto> GetDetail(Guid Id);
    Task<ResponseModel<string>> Create(TransferPlaceCreateModel model);
    Task<ResponseModel<string>> Update(TransferPlaceUpdateModel model);
    Task<ResponseModel<string>> Delete(Guid Id);

    Task<List<HotelDropdownModel>> Dropdown(int cityId, string? Keyword);
    Task<List<RegionDropdownModel>> GetCityDropdown(string? Keyword);
}
