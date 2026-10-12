using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList
{
    public class GetRoomBeddingListQueryHandler : IRequestHandler<GetRoomBeddingListQuery, ResponseModel<RoomBeddingListModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetRoomBeddingListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<RoomBeddingListModel>> Handle(GetRoomBeddingListQuery request, CancellationToken cancellationToken)
        {
            RoomBeddingListModel data = new();
            data.HotelDetailsId = request.HotelId;
            data.TotalExtraBed = _repository.hotelConfigurationRepository.FindByCondition(x => x.HotelDetailsId == request.HotelId, true).FirstOrDefault()?.TotalExtraBed ?? 0;
            data.RoomTypeList = await GetRoomTypeList(request.HotelId);
            data.BeddingTypeList = await GetBeddingTypeList(request.HotelId);
            return new ResponseModel<RoomBeddingListModel>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }

        private async Task<List<BasicRoomConfiguration>> GetRoomTypeList(Guid HotelId)
        {
            var newData = await _repository.hotelRoomTypeRepository.GetNewData(HotelId);

            //add new data to database 
            if (newData != null && newData.Any())
            {
                await _repository.hotelRoomTypeRepository.AddUpdateBasedOnCondition(newData);
                await _repository.SaveAsync();
            }

            return await _repository.hotelRoomTypeRepository.GetBasicList(HotelId);
        }

        private async Task<List<BasicRoomConfiguration>> GetBeddingTypeList(Guid HotelId)
        {
            var newData = await _repository.hotelBeddingRepository.GetNewData(HotelId);

            //add new data to database 
            if (newData != null && newData.Any())
            {
                await _repository.hotelBeddingRepository.AddUpdateBasedOnCondition(newData);
                await _repository.SaveAsync();
            }
            return await _repository.hotelBeddingRepository.GetBasicList(HotelId);
        }
    }
}
