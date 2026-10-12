using HotelBooking_Client.Models.APISettings;
using Microsoft.Extensions.Options;

namespace HotelBooking_Client.ServiceExtension.ServiceConfiguration
{
    public class APISettingsSetup :IConfigureOptions<APISettingsOptions>
    {
        private const string SectionName = "APISettings";
        private readonly IConfiguration _configuration;

        public APISettingsSetup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void Configure(APISettingsOptions options)
        {
            _configuration
                .GetSection(SectionName)
                .Bind(options);
        }
    }
}
