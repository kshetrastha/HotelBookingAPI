using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPropertyDetail
{
    public class GetPropertyDetailQueryHandler : IRequestHandler<GetPropertyDetailQuery, ResponseModel<PropertyDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetPropertyDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<PropertyDto>> Handle(GetPropertyDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.propertyRepository.GetDetail(request);
            return new ResponseModel<PropertyDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
