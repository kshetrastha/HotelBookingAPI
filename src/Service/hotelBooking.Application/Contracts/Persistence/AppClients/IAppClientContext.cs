using hotelBooking.Shared.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Persistence.AppClients
{
    public interface IAppClientContext
    {
        Guid? Client { get; }
        string Name { get;  }
    }
}
