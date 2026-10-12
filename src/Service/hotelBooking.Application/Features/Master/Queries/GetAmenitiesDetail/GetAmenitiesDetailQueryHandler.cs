using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetAmenitiesDetail
{
    public class GetAmenitiesDetailQueryHandler : IRequestHandler<GetAmenitiesDetailQuery, ResponseModel<AmenitiesDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetAmenitiesDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<AmenitiesDto>> Handle(GetAmenitiesDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.masterAmenitiesRepository.GetAmenitiesDetail(request);
            return new ResponseModel<AmenitiesDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
