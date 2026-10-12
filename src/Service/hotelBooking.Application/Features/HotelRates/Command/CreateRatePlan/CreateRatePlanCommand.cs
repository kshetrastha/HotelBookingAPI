using hotelBooking.Application.Common.Model;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateRatePlan
{
    public class CreateRatePlanCommand : IRequest<ResponseModel<string>>
    {
        [MaxLength(150)]
        public string Name { get; set; }
        [MaxLength(50)]
        public string Code { get; set; }
        public string? Description { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
