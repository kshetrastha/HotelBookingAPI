using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateRoomAttribute
{
    public class CreateRoomAttributeCommandHandler : IRequestHandler<CreateRoomAttributeCommand, ResponseModel<string>>
    {
        private const string _message = "Room Attributes added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateRoomAttributeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(CreateRoomAttributeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomAttribute>(request);
                _repository.roomAttributeRepository.Create(data);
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
