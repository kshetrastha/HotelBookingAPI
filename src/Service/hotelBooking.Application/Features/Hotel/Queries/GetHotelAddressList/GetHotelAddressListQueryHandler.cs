using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressList
{
    public class GetHotelAddressListQueryHandler : IRequestHandler<GetHotelAddressListQuery, ResponseModel<List<HotelAddressDto>>>
    {
        private const string _message = "Fetched successfully.";
        private readonly IRepositoryManager _repository;
        public GetHotelAddressListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelAddressDto>>> Handle(GetHotelAddressListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelAddressRepository.GetAll(request);
            return new ResponseModel<List<HotelAddressDto>>()
            {
                Data = data,
                Succeeded = true,
                Message = _message
            };
        }
    }
}
