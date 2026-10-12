using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateExtraBed.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateExtraBed
{
    public class UpdateExtraBedCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }

        public List<RateEBConfigModel> EBConfig { get; set; }
    }
}
