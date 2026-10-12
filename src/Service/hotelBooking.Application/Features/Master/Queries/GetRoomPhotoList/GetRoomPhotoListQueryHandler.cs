using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Queries.GetPropertiesList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetPropertiesList;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Shared.ResponseMessage;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList
{
    public class GetRoomPhotoListQueryHandler : IRequestHandler<GetRoomPhotoListQuery,ResponseModel<RoomPhotoPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetRoomPhotoListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<RoomPhotoPaginationDto>> Handle(GetRoomPhotoListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.roomPhotoRepository.GetListAsync(request);
                return new ResponseModel<RoomPhotoPaginationDto>
                {
                    Succeeded = true,
                    Message = MessageConstants.Fetched,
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
