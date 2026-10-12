using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateRoomFacilities
{
    public class UpdateRoomFacilitiesCommandHandler : IRequestHandler<UpdateRoomFacilitiesCommand, ResponseModel<string>>
    {
        private readonly string _message = "Room facilities updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateRoomFacilitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateRoomFacilitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomFacilities>(request);
                _repository.roomFacilitiesRepository.Update(data);
                await _repository.SaveAsync();
                return new ResponseModel<string> { Succeeded = true, Message = _message };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
