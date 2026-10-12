using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetClientTypeDetail
{
    public class GetClientTypeDetailQueryHandler : IRequestHandler<GetClientTypeDetailQuery, ResponseModel<ClientTypeDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetClientTypeDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<ClientTypeDto>> Handle(GetClientTypeDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.clientTypeRepository.GetDetails(request);
            return new ResponseModel<ClientTypeDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
