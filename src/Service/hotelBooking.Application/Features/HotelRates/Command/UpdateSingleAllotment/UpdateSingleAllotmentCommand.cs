using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateAllotment;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateSingleAllotment
{
    public class UpdateSingleAllotmentCommand : UpdateAllotmentModel, IRequest<ResponseModel<string>> 
    {
        public int? AllotmentType { get; set; }
        public int CutOffDays { get; set; }
        public bool? OnRequest { get; set; }
        public bool? IsExtraBedAvailable { get; set; }
    }
}
