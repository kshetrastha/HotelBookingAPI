using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelSubChainDetail
{
    public class GetHotelSubChainDetailQueryHandler : IRequestHandler<GetHotelSubChainDetailQuery, ResponseModel<HotelSubChainDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelSubChainDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelSubChainDto>> Handle(GetHotelSubChainDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelSubChainRepository.GetDetail(request);
            return new ResponseModel<HotelSubChainDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
