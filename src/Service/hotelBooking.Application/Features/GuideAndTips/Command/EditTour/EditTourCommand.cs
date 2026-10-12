using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Command.EditTour
{
    public class EditTourCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }

    }
}
