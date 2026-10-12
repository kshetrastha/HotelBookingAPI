using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomType
{
    public class UpdateHotelRoomTypeCommandHandler : IRequestHandler<UpdateHotelRoomTypeCommand, ResponseModel<string>>
    {
        private const string _message = "Hotel room type updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public UpdateHotelRoomTypeCommandHandler(IRepositoryManager repository, IMapper mapper, IMediator mediator)
        {
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
        }
        public async Task<ResponseModel<string>> Handle(UpdateHotelRoomTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<HotelRoomType>(request);
                await _repository.hotelRoomTypeRepository.AddUpdateBasedOnCondition(data);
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
