using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Blog.Command.IncreaseView
{
    public class IncreaseViewCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
