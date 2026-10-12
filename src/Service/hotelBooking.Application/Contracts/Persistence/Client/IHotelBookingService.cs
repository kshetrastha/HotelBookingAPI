using hotelBooking.Application.Features.Client.Queries.RoomConfirmation;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Client
{
    public interface IHotelBookingService
    {
        Task<RoomConfirmationDto> GetData(RoomConfirmationQuery query);
    }
}
