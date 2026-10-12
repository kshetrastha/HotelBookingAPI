using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeDetail
{
    public class GetHotelRoomTypeDetialQueryHandler : IRequestHandler<GetHotelRoomTypeDetailQuery, ResponseModel<HotelRoomTypeDto>>
    {
        private readonly IRepositoryManager _repositoryManager;
        public GetHotelRoomTypeDetialQueryHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<ResponseModel<HotelRoomTypeDto>> Handle(GetHotelRoomTypeDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repositoryManager.hotelRoomTypeRepository.GetDetails(request);
                return new ResponseModel<HotelRoomTypeDto>
                {
                    Succeeded = true,
                    Message = "Fetched Successfully",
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
