using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.FrontDesk;
using hotelBooking.Domain.Entities.FrontDesk.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.FrontDesk.Queries.RoomTypeWithAllotment;
public class RoomTypeWithAllotmentQuery : IRequest<ResponseModel<List<RoomTypeAllotmentDto>>>
{
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public Guid HotelDetailsId { get; set; }
}

public class RoomTypeWithAllotmentQueryHandler : IRequestHandler<RoomTypeWithAllotmentQuery, ResponseModel<List<RoomTypeAllotmentDto>>>
{
    private readonly IFrontDeskService _frontDeskService;
    public RoomTypeWithAllotmentQueryHandler(IFrontDeskService frontDeskService)
    {
        _frontDeskService = frontDeskService;
    }

    public async Task<ResponseModel<List<RoomTypeAllotmentDto>>> Handle(RoomTypeWithAllotmentQuery request, CancellationToken cancellationToken)
    {
        var result = await _frontDeskService.GetRoomType(request);
        return new ResponseModel<List<RoomTypeAllotmentDto>>()
        {
            Succeeded = true,
            Message = MessageConstants.Fetched,
            Data = result,
        };
    }
}
