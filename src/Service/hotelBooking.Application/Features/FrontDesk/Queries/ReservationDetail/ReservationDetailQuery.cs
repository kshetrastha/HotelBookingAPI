using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.FrontDesk.Queries.ReservationDetail;
public class ReservationDetailQuery : IRequest<ResponseModel<ExendedBookingDetailDto>>
{
    public string Id { get; set; }
    public string? Origin { get; set; } = default!;
}

public class ReservationDetailQueryHandler : IRequestHandler<ReservationDetailQuery, ResponseModel<ExendedBookingDetailDto>>
{
    private readonly IRepositoryManager _repository;

    public ReservationDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<ExendedBookingDetailDto>> Handle(ReservationDetailQuery request, CancellationToken cancellationToken)
    {
        ExendedBookingDetailDto data = new();
        data = await _repository.bookingDetailRepository.GetDetail(request.Id);
        data = await _repository.bookedRoomDetailService.getDetail(data, request.Origin);
        return new ResponseModel<ExendedBookingDetailDto>()
        {
            Data = data,
            Succeeded = true,
        };
    }
}
