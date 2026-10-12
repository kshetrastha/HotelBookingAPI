using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities
{
    public class CreateHotelRoomFacilitiesCommandHandler : IRequestHandler<CreateHotelRoomFacilitiesCommand, ResponseModel<string>>
    {
        private readonly string _message = "Hotel room facilities added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public CreateHotelRoomFacilitiesCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateHotelRoomFacilitiesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<IEnumerable<HotelRoomFacilities>>(request.RoomFacilitiesList);
                await _repository.hotelRoomFacilitiesRepository.AddUpdateBasedOnCondition(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Succeeded = true,
                    Message = _message
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
