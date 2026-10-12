using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateAllotment
{
    public class UpdateAllotmentCommand :IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public int? AllotmentType { get; set; }
        public int CutOffDays { get; set; }
        public bool? OnRequest { get; set; }
        public bool? IsExtraBedAvailable { get; set; }
        public int SharedAllotment { get; set; }
        public List<UpdateAllotmentModel> AllotmentList { get; set; }
    }

    public class UpdateAllotmentModel
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public int Allotments { get; set; }
    }

}
