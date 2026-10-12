using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetHotelChainList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetHotelSubChainList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelSubChainList
{
    public class GetHotelSubChainListQueryHandler : IRequestHandler<GetHotelSubChainListQuery, ResponseModel<HotelSubChainPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelSubChainListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<HotelSubChainPaginationDto>> Handle(GetHotelSubChainListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelSubChainRepository.GetList(request);
                return new ResponseModel<HotelSubChainPaginationDto>
                {
                    Succeeded = true,
                    Message = "Fetched successfully.",
                    Data = data
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
