using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomType
{
    public class CreateHotelRoomTypeCommandHandler : IRequestHandler<CreateHotelRoomTypeCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel room type added successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public CreateHotelRoomTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(CreateHotelRoomTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<HotelRoomType>(request);
                _repository.hotelRoomTypeRepository.Update(data);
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
