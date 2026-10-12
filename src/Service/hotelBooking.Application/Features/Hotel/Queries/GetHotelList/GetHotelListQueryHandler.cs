using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelList
{
    public class GetHotelListQueryHandler : IRequestHandler<GetHotelListQuery, ResponseModel<HotelPaginationModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelPaginationModel>> Handle(GetHotelListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelDetailsRepository.GetAll(request);
                return new ResponseModel<HotelPaginationModel>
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
