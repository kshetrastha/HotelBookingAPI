using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations.BlogEnumeration;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Command.CreateBlog
{
    public class CreateBlogCommand : IRequest<ResponseModel<Guid>>
    {
        public Guid Id { get; set; }
        public BlogEnum Category { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
    }
}
