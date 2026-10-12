using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferZoneList;
using hotelBooking.Application.Features.Transfer.Queries.TransferZoneList.Dto;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Transfer;
public interface ITransferZoneRepository : IRepositoryBase<TransferZone>
{
    Task<TransferZoneDto> Detail(Guid Id);
    Task<TransferZonePaginationDto> GetList(TransferZoneListQuery Id);
    Task<List<ParentDropdownModel>> GetFromDropdown(string? Keyword);
    Task<List<ParentDropdownModel>> GetToDropdown(Guid Id, string? Keyword);

}
