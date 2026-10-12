using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Command.UpdateContent
{
    public class UpdateContentCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
    }
}
