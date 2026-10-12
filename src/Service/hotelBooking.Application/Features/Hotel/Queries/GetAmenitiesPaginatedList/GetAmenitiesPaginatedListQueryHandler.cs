using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList
{
    public class GetAmenitiesPaginatedListQueryHandler : IRequestHandler<GetAmenitiesPaginatedListQuery, ResponseModel<HotelAmenitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetAmenitiesPaginatedListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelAmenitiesPaginationDto>> Handle(GetAmenitiesPaginatedListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelAmenitiesRepository.GetListAsync(request);
                return new ResponseModel<HotelAmenitiesPaginationDto>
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
