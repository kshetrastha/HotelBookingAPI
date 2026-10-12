using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.RoomConfirmation
{
    public class RoomConfirmationQuery : RoomConfirmationDto, IRequest<ResponseModel<RoomConfirmationDto>>
    {

    }
}
