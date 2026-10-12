using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetBeddingTypeDetail
{
    public class GetBeddingTypeDetailQueryHandler : IRequestHandler<GetBeddingTypeDetailQuery, ResponseModel<BeddingTypeDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetBeddingTypeDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<BeddingTypeDto>> Handle(GetBeddingTypeDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.beddingTypeRepository.GetDetails(request);
            return new ResponseModel<BeddingTypeDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
