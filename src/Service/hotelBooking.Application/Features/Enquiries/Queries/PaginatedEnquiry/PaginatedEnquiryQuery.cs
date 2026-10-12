using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry
{
    public class PaginatedEnquiryQuery : PaginationModel, IRequest<ResponseModel<EnquiryPaginationModel>>
    {
        public string? Keyword { get; set; }
    }
}
