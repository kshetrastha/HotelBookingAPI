using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.DeleteChargeables
{
    public class DeleteChargeablesCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
