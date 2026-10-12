using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Command.UpdateContent
{
    public class UpdateBlogContentCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
    }
}
