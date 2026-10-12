using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllSetting
{
    public class GetAllSettingQuery : IRequest<ResponseModel<List<GlobalSettingDto>>>
    {

    }
}
