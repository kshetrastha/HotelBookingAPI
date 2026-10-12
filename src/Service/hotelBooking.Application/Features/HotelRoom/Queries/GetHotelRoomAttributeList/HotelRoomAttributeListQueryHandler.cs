using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomAmenitiesList;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList
{
    public class HotelRoomAttributeListQueryHandler : IRequestHandler<HotelRoomAttributeListQuery,ResponseModel<List<HotelRoomAttributeDto>>>
    {
        private readonly IRepositoryManager _repository;
        public HotelRoomAttributeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelRoomAttributeDto>>> Handle(HotelRoomAttributeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelRoomAttributeRepository.GetList(request);
                data.Where(x => x.BeddingRoomTypeMatrixId == new Guid()).ToList().ForEach(i => i.BeddingRoomTypeMatrixId = request.BeddingRoomTypeMatrixId);
                return new ResponseModel<List<HotelRoomAttributeDto>>()
                {
                    Data = data,
                    Succeeded = true,
                    Message = MessageConstants.Fetched
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
