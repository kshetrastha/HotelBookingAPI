using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.BookingList;
public class BookingListQuery : IRequest<ResponseModel<List<HotelTransactionDetailDto>>>
{
    public Guid HotelId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}

public class BookingListQueryHandler : IRequestHandler<BookingListQuery, ResponseModel<List<HotelTransactionDetailDto>>>
{
    private readonly IRepositoryManager _repository;
    public BookingListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<HotelTransactionDetailDto>>> Handle(BookingListQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.hotelTranscationRepository.GetAll(request);
        return new ResponseModel<List<HotelTransactionDetailDto>>
        {
            Data = data,
            Succeeded = true,
            Message = "Bookings fetched successfully."
        };
    }
}
