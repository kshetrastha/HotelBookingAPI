using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelName.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelName
{
    public class GetHotelNameQueryHandler : IRequestHandler<GetHotelNameQuery, ResponseModel<HotelNameDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelNameQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<HotelNameDto>> Handle(GetHotelNameQuery request, CancellationToken cancellationToken)
        {
            var data = _repository.hotelDetailsRepository.FindById(request.HotelId);
            return new ResponseModel<HotelNameDto>
            {
                Message = MessageConstants.Fetched,
                Succeeded = true,
                Data = new HotelNameDto { HotelId = data.Id, HotelName = data.Name }
            };
        }
    }
}
