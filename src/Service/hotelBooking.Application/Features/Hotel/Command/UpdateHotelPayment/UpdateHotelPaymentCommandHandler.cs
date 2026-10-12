using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelPayment;

public class UpdateHotelPaymentCommandHandler : IRequestHandler<UpdateHotelPaymentCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;

    public UpdateHotelPaymentCommandHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<string>> Handle(UpdateHotelPaymentCommand request, CancellationToken cancellationToken)
    {
        return await _repository.hotelConfigurationRepository.UpdateHotelPayments(request);
    }
}

