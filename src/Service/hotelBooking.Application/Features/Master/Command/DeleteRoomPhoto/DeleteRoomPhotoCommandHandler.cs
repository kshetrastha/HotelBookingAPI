using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Command.DeleteRoomPhoto
{
    public class DeleteRoomPhotoCommandHandler: IRequestHandler<DeleteRoomPhotoCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteRoomPhotoCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteRoomPhotoCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.roomPhotoRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
