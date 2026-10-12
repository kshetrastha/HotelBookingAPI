using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateMasterRoomType
{
    public class UpdateMasterRoomTypeCommandHandler : IRequestHandler<UpdateMasterRoomTypeCommand, ResponseModel<string>>
    {
        private const string _message = "Room type updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateMasterRoomTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateMasterRoomTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomType>(request);
                _repository.roomTypeRepository.Update(data);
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
