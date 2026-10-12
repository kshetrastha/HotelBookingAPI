using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.HotelRoom;
public class HotelRoomNumberRepository : RepositoryBase<HotelRoomNumber>, IHotelRoomNumberRepository
{
    public HotelRoomNumberRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }
}
