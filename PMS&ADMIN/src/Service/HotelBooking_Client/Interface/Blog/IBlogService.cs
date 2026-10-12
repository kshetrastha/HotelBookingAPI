using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Blog;

namespace HotelBooking_Client.Interface.Blog
{
    public interface IBlogService : ITransientService
    {
        Task<List<BlogListViewModel>> GetPopular();
        Task<BlogDetailViewModel> GetDetail(Guid Id);
        Task ViewCount(Guid Id);
        Task<BlogPaginationModel> GetAll(BlogPaginationModel model);
        Task<List<BlogCategoryCountModel>> CategoryCount();
    }
}
