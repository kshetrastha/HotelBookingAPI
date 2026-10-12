using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateMasterRoomType
{
    public class CreateMasterRoomTypeCommandHandler : IRequestHandler<CreateMasterRoomTypeCommand, ResponseModel<string>>
    {
        private const string _message = "Room type added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateMasterRoomTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateMasterRoomTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomType>(request);
                _repository.roomTypeRepository.Create(data);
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
