using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateHotelCancellation
{
    public class UpdateHotelCancellationCommandHandler : IRequestHandler<UpdateHotelCancellationCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateHotelCancellationCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UpdateHotelCancellationCommand request, CancellationToken cancellationToken)
        {
            var model = _mapper.Map<HotelCancellation>(request);
            _repository.hotelCancellationRepository.Update(model);
            await _repository.SaveAsync();
            return new ResponseModel<string>() { Succeeded = true, Message = MessageConstants.UpdatedSuccess("Cancellation policy") };
        }
    }
}
