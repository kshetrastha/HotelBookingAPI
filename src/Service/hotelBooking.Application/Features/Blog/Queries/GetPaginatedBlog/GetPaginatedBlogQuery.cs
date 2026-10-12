using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog
{
    public class GetPaginatedBlogQuery : PaginationModel, IRequest<ResponseModel<BlogPaginationModel>>
    {
        public int? Category { get; set; }
        public string? Origin { get; set; }
        public string? Keyword { get; set; }
    }
}
