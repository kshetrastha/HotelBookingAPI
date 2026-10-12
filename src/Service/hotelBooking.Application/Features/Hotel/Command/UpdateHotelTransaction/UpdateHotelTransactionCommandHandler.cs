using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelTransaction
{
    public class UpdateHotelTransactionCommandHandler : IRequestHandler<UpdateHotelTransactionCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public UpdateHotelTransactionCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(UpdateHotelTransactionCommand request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelTranscationRepository.Update(request);
            return data;
        }
    }
}
