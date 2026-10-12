using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry
{
    public class PaginatedEnquiryQueryHandler : IRequestHandler<PaginatedEnquiryQuery, ResponseModel<EnquiryPaginationModel>>
    {
        private readonly IRepositoryManager _repository;
        public PaginatedEnquiryQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<EnquiryPaginationModel>> Handle(PaginatedEnquiryQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.tourEnquiriyRepository.GetList(request);
            return new ResponseModel<EnquiryPaginationModel>
            {
                Succeeded = true,
                Message = "Fetched successfully.",
                Data = data
            };
        }
    }
}
