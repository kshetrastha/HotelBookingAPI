using Application.Models.AppSetting;
using Microsoft.Extensions.Options;

namespace Application.ServiceExtension.ServiceConfiguration
{
    public class APISettingsSetup : IConfigureOptions<APISettings>
    {
        private const string SectionName = "APISettings";
        private readonly IConfiguration _configuration;

        public APISettingsSetup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void Configure(APISettings options)
        {
            _configuration
                .GetSection(SectionName)
                .Bind(options);
        }
    }
}
