using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration
{
    public class GetHotelConfigurationQueryHandler : IRequestHandler<GetHotelConfigurationQuery, ResponseModel<HotelConfigurationDetailModel>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelConfigurationQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelConfigurationDetailModel>> Handle(GetHotelConfigurationQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelConfigurationRepository.GetDetails(request);
            return new ResponseModel<HotelConfigurationDetailModel>(){
                Data = data,
                Succeeded = true,
                Message = "Fetched successfully."
            };
        }
    }
}
