using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Master.MealType;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IMealTypeService: ITransientService
    {
        Task<MealTypePaginationModel> GetAllMealType(MealTypePaginationModel model);
        Task<ResponseModel<string>> Create(MealTypeCreateModel model);
        Task<ResponseModel<string>> Update(MealTypeUpdateModel model);
        Task<MealTypeDto> GetDetail(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<List<HotelDropdownModel>>MealDropdown();

    }
}
