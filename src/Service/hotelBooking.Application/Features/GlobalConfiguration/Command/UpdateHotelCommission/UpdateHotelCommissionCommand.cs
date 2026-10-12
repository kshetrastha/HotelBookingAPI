using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Command.UpdateHotelCommission
{
    public class UpdateHotelCommissionCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public Guid HotelDetailsId { get; set; }
        public decimal CommissionPercentage { get; set; }
    }
}
