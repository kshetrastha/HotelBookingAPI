using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Command.CreateTour
{
    public class CreateTourCommand : IRequest<ResponseModel<string>>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<Guid>? Images { get; set; }
    }
}
