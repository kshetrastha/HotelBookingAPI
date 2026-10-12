using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.HotelRoom
{
    public interface IInclusionsRepository 
    {
        void Create(Inclusions model);
        void Update(Inclusions model);
    }
}
