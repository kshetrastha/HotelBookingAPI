using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilities
{
    public class GetHotelFacilitiesQueryHandler : IRequestHandler<GetHotelFacilitiesQuery, ResponseModel<List<HotelFacilitiesDto>>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelFacilitiesQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelFacilitiesDto>>> Handle(GetHotelFacilitiesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelFacilitiesRepository.GetFacilities(request);
                data.Where(x => x.HotelDetailsId == new Guid()).ToList().ForEach(i => i.HotelDetailsId = request.HotelId);
                return new ResponseModel<List<HotelFacilitiesDto>>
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
