using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelFileList
{
    public class GetHotelFileListQueryHandler : IRequestHandler<GetHotelFileListQuery, ResponseModel<List<HotelFileDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelFileListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<HotelFileDto>>> Handle(GetHotelFileListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelDetailsRepository.GetAll(request);
                return new ResponseModel<List<HotelFileDto>>
                {
                    Data = data,
                    Succeeded = true,
                    Message = "Fetched Successfully."
                };
            }
            catch (Exception)
            {

                throw;
            }
            throw new NotImplementedException();
        }
    }
}
