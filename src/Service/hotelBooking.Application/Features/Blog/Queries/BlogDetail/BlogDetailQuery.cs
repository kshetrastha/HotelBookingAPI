using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Blog.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Queries.BlogDetail
{
    public class BlogDetailQuery : IRequest<ResponseModel<BlogDetailWithImageDto>>
    {
        public Guid Id { get; set; }
        public string? Origin { get; set; }
    }
}
