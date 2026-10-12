using hotelBooking.Application.Contracts.Persistence.AppClients;
using hotelBooking.Shared.Enumerations;

namespace hotelBooking.Infrastructure.Common.AppClients
{
    public class AppClientContext : IAppClientContext
    {
        public Guid? Client { get; private set; }
        public string Name { get; private set; } = string.Empty;

        public void SetClient(Guid client, string name)
        {
            Client = client;
            Name = name;
        }
    }
}
