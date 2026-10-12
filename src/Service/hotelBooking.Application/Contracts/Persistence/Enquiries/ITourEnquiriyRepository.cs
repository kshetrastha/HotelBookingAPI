using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry;
using hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry.Dto;
using hotelBooking.Domain.Entities.Enquiries.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Enquiries
{
    public interface ITourEnquiriyRepository : IRepositoryBase<TourEnquiries>
    {
        Task<EnquiryPaginationModel> GetList(PaginatedEnquiryQuery request);
    }
}
