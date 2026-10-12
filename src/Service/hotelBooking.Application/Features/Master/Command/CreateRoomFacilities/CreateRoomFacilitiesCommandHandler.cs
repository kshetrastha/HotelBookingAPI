using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateRoomFacilities
{
    public class CreateRoomFacilitiesCommandHandler : IRequestHandler<CreateRoomFacilitiesCommand, ResponseModel<string>>
    {
        private readonly string _message = "Room facilities created successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateRoomFacilitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateRoomFacilitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomFacilities>(request);
                _repository.roomFacilitiesRepository.Create(data);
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
