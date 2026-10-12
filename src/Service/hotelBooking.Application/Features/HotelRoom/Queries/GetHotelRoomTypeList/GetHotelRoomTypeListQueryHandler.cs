using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeList
{
    public class GetHotelRoomTypeListQueryHandler : IRequestHandler<GetHotelRoomTypeListQuery, ResponseModel<List<HotelRoomTypeDetailDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelRoomTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelRoomTypeDetailDto>>> Handle(GetHotelRoomTypeListQuery request, CancellationToken cancellationToken)
        {
            //var newData = await _repository.hotelRoomTypeRepository.GetNewData(request.HotelId);

            ////add new data to database 
            //if (newData != null && newData.Any())
            //{
            //    await _repository.hotelRoomTypeRepository.AddUpdateBasedOnCondition(newData);
            //    await _repository.SaveAsync();
            //}

            //get list
            var data = await _repository.hotelRoomTypeRepository.GetList(request);
            return new ResponseModel<List<HotelRoomTypeDetailDto>>
            {
                Succeeded = true,
                Message = "Fetched successfully.",
                Data = data
            };
        }
    }
}
