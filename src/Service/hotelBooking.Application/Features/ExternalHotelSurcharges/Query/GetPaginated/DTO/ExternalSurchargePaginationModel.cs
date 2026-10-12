using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;

namespace hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated.DTO
{
    public class ExternalSurchargePaginationModel : PaginationModel
    {
        public ExternalSurchargePaginationModel(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<ExternalSurchargeDto>();
        }
        public List<ExternalSurchargeDto> DataList { get; set; }
    }
    public class ExternalSurchargeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public string SurchargeType { get; set; }
        public int RoomCategory { get; set; }
        public int Source { get; set; }
        public bool IsActive { get; set; }
        public bool isDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid SurchargeId { get; set; }

    }
}
