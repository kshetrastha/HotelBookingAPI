using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList
{
    public class GetCancellationPolicyListQueryHandler : IRequestHandler<GetCancellationPolicyListQuery, ResponseModel<CancellationPolicyPaginationDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetCancellationPolicyListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<CancellationPolicyPaginationDto>> Handle(GetCancellationPolicyListQuery request, CancellationToken cancellationToken)
        {

            var data = await _repository.cancellationPolicyRepository.GetListAsync(request);
            return new ResponseModel<CancellationPolicyPaginationDto>
            {
                Succeeded = true,
                Message = "Fetched successfully.",
                Data = data
            };

        }
    }
}
