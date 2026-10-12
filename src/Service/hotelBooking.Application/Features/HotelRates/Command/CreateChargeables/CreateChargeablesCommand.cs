using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateChargeables
{
    public class CreateChargeablesCommand : IRequest<ResponseModel<string>>
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public decimal Markup { get; set; }
        public bool IsChargedUpfront { get; set; }
        public bool IsPerNightPerPax { get; set; }
        public bool IsChild { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid RatePlanId { get; set; }
    }
}
