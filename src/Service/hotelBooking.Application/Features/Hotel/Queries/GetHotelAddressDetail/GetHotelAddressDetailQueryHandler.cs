using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressDetail
{
    public class GetHotelAddressDetailQueryHandler : IRequestHandler<GetHotelAddressDetailQuery, ResponseModel<HotelAddressDto>>
    {
        private const string _message = "Fetched successfully.";
        private readonly IRepositoryManager _repository;
        public GetHotelAddressDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<HotelAddressDto>> Handle(GetHotelAddressDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelAddressRepository.GetHotelAddressDetail(request);
            return new ResponseModel<HotelAddressDto>()
            {
                Data = data,
                Succeeded = true,
                Message = _message
            };
            throw new NotImplementedException();
        }
    }
}
