using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateRoomAmenities
{
    public class CreateRoomAmenitiesCommandHandler : IRequestHandler<CreateRoomAmenitiesCommand, ResponseModel<string>>
    {
        private const string _message = "Room Amenities added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateRoomAmenitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateRoomAmenitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomAmenities>(request);
                _repository.roomAmenitiesRepository.Create(data);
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
