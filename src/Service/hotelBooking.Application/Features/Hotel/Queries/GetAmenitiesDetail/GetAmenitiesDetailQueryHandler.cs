using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesDetail
{
    public class GetAmenitiesDetailQueryHandler : IRequestHandler<GetAmenitiesDetailQuery, ResponseModel<HotelAmenitiesDto>>
    {
        private readonly string _message = "Fetched Successfully.";
        private readonly IRepositoryManager _manager;
        public GetAmenitiesDetailQueryHandler(IRepositoryManager manager)
        {
            _manager = manager;
        }
        public async Task<ResponseModel<HotelAmenitiesDto>> Handle(GetAmenitiesDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _manager.hotelAmenitiesRepository.GetHotelAmenitiesByIdAsync(request);
            return new ResponseModel<HotelAmenitiesDto>
            {
                Data = data,
                Succeeded = true,
                Message = _message
            };
            throw new NotImplementedException();
        }
    }
}
