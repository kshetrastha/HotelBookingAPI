using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using hotelBooking.Shared.Enumerations.HotelEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateSurchargeType
{
    public class CreateSurChargeTypeCommand : MasterCreateModel, IRequest<ResponseModel<string>>
    {
        public AccommodationType AccommodationType { get; set; }
        public AccommodationPeriodType AccommodationPeriodType { get; set; }
    }
}
