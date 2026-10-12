using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList
{
    public class GetHotelFacilitiesListQueryHandler : IRequestHandler<GetHotelFacilitiesListQuery, ResponseModel<HotelFacilitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelFacilitiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelFacilitiesPaginationDto>> Handle(GetHotelFacilitiesListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelFacilitiesRepository.GetListAsync(request);
                return new ResponseModel<HotelFacilitiesPaginationDto>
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
