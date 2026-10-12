using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Blog.Queries.BlogDetail;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto;
using hotelBooking.Application.Features.Blog.Queries.GetPopularBlog;
using hotelBooking.Domain.Entities.Blog.DatabaseModel;
using hotelBooking.Domain.Entities.Blog.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Blog
{
    public interface IBlogRepository : IRepositoryBase<BlogDetail>
    {
        Task<BlogDetailWithImageDto> GetDetail(BlogDetailQuery request);
        Task<BlogPaginationModel> GetList(GetPaginatedBlogQuery request);
        Task<Guid> CreateUpdate(BlogDetail model);
        Task<List<BlogDetailDto>> GetMostViewed(GetPopularBlogQuery model);
    }
}
