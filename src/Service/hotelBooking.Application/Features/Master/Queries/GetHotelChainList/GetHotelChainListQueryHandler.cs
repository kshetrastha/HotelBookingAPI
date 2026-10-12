using hotelBooking.Application.Common.Model;
using MediatR;
using hotelBooking.Application.Features.Master.Queries.GetHotelChainList.Dto;
using hotelBooking.Application.Contracts.Persistence.Base;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelChainList
{
    public class GetHotelChainListQueryHandler : IRequestHandler<GetHotelChainListQuery, ResponseModel<HotelChainPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelChainListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<HotelChainPaginationDto>> Handle(GetHotelChainListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelChainRepository.GetList(request);
                return new ResponseModel<HotelChainPaginationDto>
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
