using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateRoomAmenities
{
    public class UpdateRoomAmenitiesCommandHandler : IRequestHandler<UpdateRoomAmenitiesCommand, ResponseModel<string>>
    {
        private const string _message = "Room Amenities updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateRoomAmenitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateRoomAmenitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<RoomAmenities>(request);
                _repository.roomAmenitiesRepository.Update(data);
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
