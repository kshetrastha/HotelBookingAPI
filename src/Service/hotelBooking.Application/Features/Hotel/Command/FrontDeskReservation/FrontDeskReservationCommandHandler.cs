using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DatabaseModel;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Hotel.Command.FrontDeskReservation;
public class FrontDeskReservationCommandHandler : IRequestHandler<FrontDeskReservationCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly ICurrentUser _currentUser;
    public FrontDeskReservationCommandHandler(IRepositoryManager repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<ResponseModel<string>> Handle(FrontDeskReservationCommand request, CancellationToken cancellationToken)
    {
        var data = await _repository.bookingDetailRepository
            .FindByCondition(x => x.BookingNumber == request.BookingNumber, false)
            .FirstOrDefaultAsync();

        if (data == null)
            return new ResponseModel<string>(false, "Booking not found.", request.BookingNumber);

        var dataList = new List<BookedRoomDetail>();
        foreach (var roomList in request.RoomList)
        {
            foreach (var bookedRoom in roomList.BookedRoomDetail)
            {
                var roomDetail = BookedRoomDetail.Create(bookedRoom.BookedRoomsId, bookedRoom.HotelRoomNumberId);
                foreach (var users in bookedRoom.UserList)
                {
                    var userDetail = BookingUserDetail.Create(users.FullName, users.Country);

                    foreach (var docs in users.DocumentList)
                    {
                        ContactPersonDocument doc = new();
                        doc.IdNo = docs.IdNo;
                        doc.Type = docs.Type;
                        doc.TargetId = userDetail.Id;
                        doc.TargetType = (int)DocumentTargetType.UserDetail;
                        doc.FrontDocumentFileId = docs.FrontDocumentFileId;
                        doc.BackDocumentFileId = docs.BackDocumentFileId;
                        userDetail.DocumentList.Add(doc);
                    }
                    roomDetail.UserList.Add(userDetail);
                }
                dataList.Add(roomDetail);
            }
        }
        await _repository.bookedRoomDetailService.AddRangeAsync(dataList);

        data.BookingStatus = BookingStatusEnum.CheckedIn;
        await _repository.bookingDetailRepository.UpdateAsync(data);

        await _repository.SaveAsync();

        return new ResponseModel<string>(true, "Booking created successfully", request.BookingNumber);
    }
}