using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelAmenitiesList
{
    public class GetAmenitiesListQueryHandler : IRequestHandler<GetHotelAmenitiesListQuery, ResponseModel<List<HotelAmenitiesDto>>>
    {
        private readonly IRepositoryManager _repository;
        public GetAmenitiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelAmenitiesDto>>> Handle(GetHotelAmenitiesListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelAmenitiesRepository.GetAmenities(request);
            data.Where(x => x.HotelDetailsId == new Guid()).ToList().ForEach(i => i.HotelDetailsId = request.HotelId);
            return new ResponseModel<List<HotelAmenitiesDto>>
            {
                Succeeded = true,
                Message = "Fetched successfully.",
                Data = data
            };
        }
    }
}
