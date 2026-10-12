using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Command.CreateGlobalSetting
{
    public class CreateGlobalSettingCommand : IRequest<ResponseModel<string>>
    {
        public GlobalSettingEnum SettingType { get; set; }
        public string Value { get; set; }
    }
}
