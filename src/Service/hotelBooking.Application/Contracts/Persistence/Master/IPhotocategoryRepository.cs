using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList.Dto;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Command.DeletePhotoCategory;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryDetail;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory.Model;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IPhotocategoryRepository
    {
        void Create(PhotoCategory model);
        void Update(PhotoCategory model);
        Task<int> Delete(DeletePhotoCategoryCommand command);
        Task<PhotoCategoryDto> GetDetails(GetPhotoCategoryDetailQuery query);
        Task<PhotoCategoryPaginationDto> GetListAsync(GetPhotoCategoryListQuery model);
        Task<List<BaiscPhotoCategoryDto>> GetAllAsync(GetAllPhotoCategoryQuery model);
    }
}
