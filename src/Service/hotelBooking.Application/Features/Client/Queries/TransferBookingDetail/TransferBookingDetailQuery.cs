using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.TransferBookingDetail;
public class TransferBookingDetailQuery : IRequest<ResponseModel<TransferBookingDetailDto>>
{
    public string BookingNumber { get; set; }
}

public class TransferBookingDetailQueryHandler : IRequestHandler<TransferBookingDetailQuery, ResponseModel<TransferBookingDetailDto>>
{
    private readonly IRepositoryManager _repository;

    public TransferBookingDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<TransferBookingDetailDto>> Handle(TransferBookingDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.bookingDetailRepository.GetTransferDetail(request.BookingNumber);
        return new ResponseModel<TransferBookingDetailDto>()
        {
            Succeeded = true,
            Data = data,
            Message = MessageConstants.Fetched
        };
    }
}
