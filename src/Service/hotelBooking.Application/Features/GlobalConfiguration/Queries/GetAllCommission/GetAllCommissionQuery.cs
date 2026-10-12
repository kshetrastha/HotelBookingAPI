using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllCommission
{
    public class GetAllCommissionQuery : IRequest<ResponseModel<List<HotelCommissionDto>>>
    {
        public string? Keyword { get; set; }
    }
}
