using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateChargeables
{
    public class UpdateChargeablesCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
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
