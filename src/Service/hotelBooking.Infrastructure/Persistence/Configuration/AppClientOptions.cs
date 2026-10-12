using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Infrastructure.Persistence.Configuration
{
    public class AppClientOptions
    {
        public const string SectionName = "AppClients";
        public Dictionary<string, string> OriginMap { get; set; } = new();
    }
}
