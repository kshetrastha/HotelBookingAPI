using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Queries.GetPopularBlog
{
    public class GetPopularBlogQuery : IRequest<ResponseModel<List<BlogDetailDto>>>
    {
        public string? Origin { get; set; }
    }
}
