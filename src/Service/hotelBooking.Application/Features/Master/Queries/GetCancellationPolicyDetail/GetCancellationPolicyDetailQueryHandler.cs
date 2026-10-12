using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyDetail
{
    public class GetCancellationPolicyDetailQueryHandler : IRequestHandler<GetCancellationPolicyDetailQuery, ResponseModel<CancellationPolicyDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetCancellationPolicyDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<CancellationPolicyDto>> Handle(GetCancellationPolicyDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.cancellationPolicyRepository.GetDetails(request);
            return new ResponseModel<CancellationPolicyDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
