using hotelBooking.Application.Features.Master.Command.DeleteMealType;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeDetail;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeDropdown;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IMealTypeRepository
    {
        void Create(MealType model);
        void Update(MealType model);
        Task<MealTypePaginationDto> GetListAsync(GetMealTypeListQuery model);
        Task<int> Delete(DeleteMealTypeCommand model);
        Task<MealTypeDto> GetDetail(GetMealTypeDetailQuery model);
        Task<List<ParentDropdownModel>> GetDropdown(GetMealTypeDropDownQuery query);

    }
}
