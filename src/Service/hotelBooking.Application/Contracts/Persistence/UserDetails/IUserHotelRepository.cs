using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Users.Commands.AssignHotel;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.UserDetails
{
    public interface IUserHotelRepository : IRepositoryBase<UserHotel>
    {
        Task<List<string>> GetAssignedHotel(Guid userId);
        Task<bool> AssignHotel(AssignHotelCommand request);
    }
}
