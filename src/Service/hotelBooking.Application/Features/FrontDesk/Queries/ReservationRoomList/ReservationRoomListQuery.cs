using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Booking.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.FrontDesk.Queries.ReservationRoomList;
public class ReservationRoomListQuery : IRequest<ResponseModel<ReservationRoomListDto>>
{
    public string BookingNumber { get; set; } = default!;
}

public class ReservationRoomListQueryHandler : IRequestHandler<ReservationRoomListQuery, ResponseModel<ReservationRoomListDto>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public ReservationRoomListQueryHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<ReservationRoomListDto>> Handle(ReservationRoomListQuery request, CancellationToken cancellationToken)
    {
        ReservationRoomListDto data = new();
        var reservationRoomList = await _repository.bookingDetailRepository.GetDetail(request.BookingNumber);
        data.BookingNumber = reservationRoomList.BookingNumber;
        data.RoomList = _mapper.Map<List<ReservationRoomListDetailDto>>(reservationRoomList.RoomList);
        return new ResponseModel<ReservationRoomListDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}

