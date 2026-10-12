using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetAllBedding
{
    public class GetAllBeddingQueryHandler : IRequestHandler<GetAllBeddingQuery, ResponseModel<List<HotelBeddingTypeDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetAllBeddingQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<HotelBeddingTypeDto>>> Handle(GetAllBeddingQuery request, CancellationToken cancellationToken)
        {
            var data = await GetBeddingTypeList(request);
            return new ResponseModel<List<HotelBeddingTypeDto>>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }

        private async Task<List<HotelBeddingTypeDto>> GetBeddingTypeList(GetAllBeddingQuery request)
        {
            if (request.RoomTypeId is null || request.RoomTypeId.Value == Guid.Empty)
                return await _repository.hotelBeddingTypeRepository.GetNewData(request);

            var newReq = new GetHotelBeddingListQuery()
            {
                HotelId = request.HotelId,
                HotelRoomTypeId = request.RoomTypeId.Value
            };
            var newData = await _repository.hotelBeddingTypeRepository.GetNewData(newReq);
            if (newData != null && newData.Any())
            {
                await _repository.hotelBeddingTypeRepository.AddUpdateBasedOnCondition(newData);
                await _repository.SaveAsync();
            }

            return await _repository.hotelBeddingTypeRepository.GetBeddings(newReq);
        }
    }
}
