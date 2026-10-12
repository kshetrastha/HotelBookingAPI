using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.TravelPrologue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Persistence.TravelPrologues
{
    public interface IInternalHotelRepository : IRepositoryBase<InternalHotels>
    {
    }
}
