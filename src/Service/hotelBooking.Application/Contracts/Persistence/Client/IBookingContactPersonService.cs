using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Client.DatabaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Persistence.Client;
public interface IBookingContactPersonService : IRepositoryBase<ContactPerson>
{

}
