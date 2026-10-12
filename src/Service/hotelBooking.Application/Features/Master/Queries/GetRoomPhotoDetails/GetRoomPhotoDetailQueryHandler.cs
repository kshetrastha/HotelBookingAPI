using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetPropertyDetail;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomPhotoDetails
{
    public class GetRoomPhotoDetailQueryHandler: IRequestHandler<GetRoomPhotoDetailQuery, ResponseModel<RoomPhotoDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetRoomPhotoDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<RoomPhotoDto>> Handle(GetRoomPhotoDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.roomPhotoRepository.GetDetail(request);
            return new ResponseModel<RoomPhotoDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
