using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingList
{
    public class GetHotelBeddingListQueryHandler : IRequestHandler<GetHotelBeddingListQuery, ResponseModel<List<HotelBeddingTypeDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelBeddingListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelBeddingTypeDto>>> Handle(GetHotelBeddingListQuery request, CancellationToken cancellationToken)
        {
            var newData = await _repository.hotelBeddingTypeRepository.GetNewData(request);
            if (newData != null && newData.Any())
            {
                await _repository.hotelBeddingTypeRepository.AddUpdateBasedOnCondition(newData);
                await _repository.SaveAsync();
            }

            var data = await _repository.hotelBeddingTypeRepository.GetBeddings(request);
            return new ResponseModel<List<HotelBeddingTypeDto>>
            {
                Succeeded = true,
                Message = "Fetched successfully.",
                Data = data
            };
        }
    }
}
