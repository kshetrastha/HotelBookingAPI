using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Enquiries.DataTransferObjects;

namespace hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry.Dto
{
    public class EnquiryPaginationModel : PaginationModel
    {
        public EnquiryPaginationModel(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<TourEnquiryDto>();
        }
        public List<TourEnquiryDto> DataList { get; set; }
    }
}
