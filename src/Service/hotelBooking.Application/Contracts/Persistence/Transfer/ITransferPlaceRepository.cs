using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceList;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceList.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceSearch;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Transfer;
public interface ITransferPlaceRepository : IRepositoryBase<TransferPlace>
{
    Task<TransferPlaceDto> Detail(Guid Id);
    Task<TransferPlacePaginationDto> GetList(TransferPlaceListQuery model);
    Task<List<ParentDropdownModel>> GetData(TransferPlaceSearchQuery model);
    Task<List<RegionDropdownModel>> GetCities(string? Keyword);
}
