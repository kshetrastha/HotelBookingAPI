using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelChainDetail
{
    public class GetHotelChainDetailQueryHandler : IRequestHandler<GetHotelChainDetailQuery, ResponseModel<HotelChainDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelChainDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelChainDto>> Handle(GetHotelChainDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelChainRepository.GetDetail(request);
            return new ResponseModel<HotelChainDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
