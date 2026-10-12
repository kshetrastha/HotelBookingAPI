using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateRoomAttribute
{
    public class UpdateRoomAttributeCommandHandler : IRequestHandler<UpdateRoomAttributeCommand, ResponseModel<string>>
    {
        private const string _message = "Room Attribute updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateRoomAttributeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateRoomAttributeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomAttribute>(request);
                _repository.roomAttributeRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Message = _message,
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
