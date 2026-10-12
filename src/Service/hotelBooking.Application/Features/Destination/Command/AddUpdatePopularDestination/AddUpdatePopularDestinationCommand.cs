using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Destination.Command.AddUpdatePopularDestination
{
    public class AddUpdatePopularDestinationCommand : PopularDestinationDto, IRequest<ResponseModel<Guid>>
    {
    }
}
