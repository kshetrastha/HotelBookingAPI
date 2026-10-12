using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelStatus
{
    public class UpdateHotelStatusCommandHandler : IRequestHandler<UpdateHotelStatusCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public UpdateHotelStatusCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(UpdateHotelStatusCommand request, CancellationToken cancellationToken)
        {
            var hotel = _repository.hotelDetailsRepository.FindById(request.Id);
            hotel.IsActive = request.IsActive;
            _repository.hotelDetailsRepository.Update(hotel);
            await _repository.SaveAsync();
            return new ResponseModel<string>()
            {
                Message = "Update Success",
                Succeeded = true,
            };
        }
    }
}
