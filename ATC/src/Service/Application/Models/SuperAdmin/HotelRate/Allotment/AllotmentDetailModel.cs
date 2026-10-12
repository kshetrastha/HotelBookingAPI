using Application.Enum;

namespace Application.Models.SuperAdmin.HotelRate.Allotment
{
    public class AllotmentDetailModel
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string Name { get; set; }
        public Guid HotelBeddingTypeId { get; set; }
        public string HotelBeddingName { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string HotelRoomName { get; set; }
        public DateOnly Date { get; set; }
        public string Day { get; set; } = default!;
        public int? AllotmentType { get; set; }
        public int CutOffDays { get; set; }
        public bool? OnRequest { get; set; }
        public int Allotments { get; set; }
        public bool? IsExtraBedAvailable { get; set; }
        public int SharedAllotment { get; set; }
        public int BookedRoom { get; set; }

        public string AllotmentTypeText
        {
            get
            {
                return AllotmentType.HasValue ? ((AllotmentTypeEnum)AllotmentType.Value).ToString() : (AllotmentTypeEnum.Normal).ToString();
            }
        }
    }
}
