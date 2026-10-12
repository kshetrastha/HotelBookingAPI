using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.FrontDesk.Queries.RoomNumberList;
public class RoomNumberListQuery : IRequest<ResponseModel<List<HotelRoomNumberDto>>>
{
    public List<Guid> RoomTypeId { get; set; } = new();
}

public class RoomNumberListQueryHandler : IRequestHandler<RoomNumberListQuery, ResponseModel<List<HotelRoomNumberDto>>>
{
    private readonly IRepositoryManager _repository;

    public RoomNumberListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<List<HotelRoomNumberDto>>> Handle(RoomNumberListQuery request, CancellationToken cancellationToken)
    {
        var roomNumbers = await _repository.hotelRoomNumberRepository
            .FindByCondition(x => request.RoomTypeId.Contains(x.HotelRoomTypeId) && !x.IsDeleted, false)
            .Select(x => new HotelRoomNumberDto
            {
                Id = x.Id,
                HotelRoomTypeId = x.HotelRoomTypeId,
                RoomNumber = x.RoomNumber
            }).ToListAsync(cancellationToken);
        return new ResponseModel<List<HotelRoomNumberDto>>
        {
            Data = roomNumbers,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
