using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.ExternalHotelSurcharges.Command.UpdateSurcharge
{
    public class UpdateSurchargeCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; } = string.Empty;
        public Guid SurChargeTypeId { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public int RoomCategory { get; set; }
        public bool IsChild { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int Source { get; set; }
        public Guid SurchargeId { get; set; }
    }
}
