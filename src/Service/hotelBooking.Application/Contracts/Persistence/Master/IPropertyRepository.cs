using hotelBooking.Application.Features.Master.Command.DeleteProperty;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.Master.Queries.GetPropertiesList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetPropertiesList;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetPropertyDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomTypeDropdown;
using hotelBooking.Application.Features.Master.Queries.GetPropertyDropdown;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IPropertyRepository
    {
        void Create(Property model);
        void Update(Property model);
        Task<PropertyDto> GetDetail(GetPropertyDetailQuery model);
        Task<int> Delete(DeletePropertyCommand model);
        Task<List<ParentDropdownModel>> GetDropdown(GetPropertyDropdownQuery query);
        Task<PropertyPaginationDto> GetListAsync(GetPropertiesListQuery model);
    }
}
