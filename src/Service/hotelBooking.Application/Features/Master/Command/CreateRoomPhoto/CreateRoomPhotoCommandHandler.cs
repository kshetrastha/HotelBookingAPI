using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Command.CreateRoomPhoto
{
    public class CreateRoomPhotoCommandHandler : IRequestHandler<CreateRoomPhotoCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateRoomPhotoCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateRoomPhotoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomPhoto>(request);
                _repository.roomPhotoRepository.Create(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Message = MessageConstants.CreatedSuccess("Room photo"),
                    Succeeded = true
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
