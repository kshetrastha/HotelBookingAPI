using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Transfer.Queries.HotelRoomNumberList;
public class HotelRoomNumberListQuery : IRequest<ResponseModel<List<HotelRoomNumberDto>>>
{
    public Guid HotelRoomTypeId { get; set; }
}

public class HotelRoomNumberListQueryHandler : IRequestHandler<HotelRoomNumberListQuery, ResponseModel<List<HotelRoomNumberDto>>>
{
    private readonly IRepositoryManager _repository;
    public HotelRoomNumberListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<HotelRoomNumberDto>>> Handle(HotelRoomNumberListQuery request, CancellationToken cancellationToken)
    {
        var roomNumbers = await _repository.hotelRoomNumberRepository
            .FindByCondition(x => x.HotelRoomTypeId == request.HotelRoomTypeId && !x.IsDeleted, false)
            .Select(x => new HotelRoomNumberDto
            {
                Id = x.Id,
                RoomNumber = x.RoomNumber
            }).ToListAsync(cancellationToken);
        return new ResponseModel<List<HotelRoomNumberDto>>()
        {
            Data = roomNumbers,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}
