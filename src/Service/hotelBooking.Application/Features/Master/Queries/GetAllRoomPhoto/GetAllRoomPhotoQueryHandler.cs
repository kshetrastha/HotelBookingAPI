using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory.Model;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory;
using hotelBooking.Application.Features.Master.Queries.GetAllRoomPhoto.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Shared.ResponseMessage;

namespace hotelBooking.Application.Features.Master.Queries.GetAllRoomPhoto
{
    public class GetAllRoomPhotoQueryHandler :IRequestHandler<GetAllRoomPhotoQuery, ResponseModel<List<BasicRoomPhotoDto>>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public GetAllRoomPhotoQueryHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }
        public async Task<ResponseModel<List<BasicRoomPhotoDto>>> Handle(GetAllRoomPhotoQuery request, CancellationToken cancellationToken)
        {
            var data = await _repositoryManager.roomPhotoRepository.GetAllAsync(request);
            return new ResponseModel<List<BasicRoomPhotoDto>>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
