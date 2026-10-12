using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Models.SuperAdmin.HotelRate.Allotment
{
    public class RatPlaneAllotmentUpdateModel
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public int? AllotmentType { get; set; }
        public int CutOffDays { get; set; }
        public bool? OnRequest { get; set; }
        public bool? IsExtraBedAvailable { get; set; }
        public List<UpdateAllotmentDto> AllotmentList { get; set; }
        public bool TopupAllotment { get; set; }
        public int SharedAllotment { get; set; }
    }
    public class UpdateAllotmentDto
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public int Allotments { get; set; }
    }
}
