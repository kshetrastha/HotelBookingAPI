using hotelBooking.Application.Contracts.Persistence.Booking;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Booking;
public class BookedRoomDetailService : RepositoryBase<BookedRoomDetail>, IBookedRoomDetailService
{
    private readonly RepositoryContext _repositoryContext;

    public BookedRoomDetailService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
        _repositoryContext = repositoryContext;
    }

    public async Task<ExendedBookingDetailDto> getDetail(ExendedBookingDetailDto model, string Origin)
    {
        // For all booked rooms
        foreach (var roomList in model.RoomList)
        {
            // Always initialize
            roomList.BookedRoomDetail = new();

            // Get booked room details with related HotelRoomNumber + UserList (one query)
            var roomDetailList = _repositoryContext.BookedRoomDetails
                .Where(x => x.BookedRoomsId == roomList.Id)
                .Include(x => x.HotelRoomNumber)
                .Include(x => x.UserList)
                .ToList();

            if (roomDetailList is { Count: > 0 })
            {
                foreach (var detail in roomDetailList)
                {
                    var det = new BookedRoomExtendedDetail
                    {
                        BookedRoomsId = detail.BookedRoomsId,
                        HotelRoomNumberId = detail.HotelRoomNumberId.Value,
                        RoomNumber = detail.HotelRoomNumber.RoomNumber,
                        UserList = new()
                    };

                    if (detail.UserList is { Count: > 0 })
                    {
                        // Batch collect user IDs for this detail
                        var userIds = detail.UserList.Select(u => u.Id).ToList();

                        // Get all document rows for these users in one shot
                        var docQuery = from doc in _repositoryContext.ContactPersonDocument
                                       join front in _repositoryContext.FileDetail on doc.FrontDocumentFileId equals front.Id
                                       join back in _repositoryContext.FileDetail on doc.BackDocumentFileId equals back.Id into backJoin
                                       from back in backJoin.DefaultIfEmpty()
                                       where userIds.Contains(doc.TargetId) && doc.TargetType == (int)DocumentTargetType.UserDetail
                                       select new
                                       {
                                           doc,
                                           FrontURL = Origin + "/" + front.FileURL,
                                           BackURL = back != null ? Origin + "/" + back.FileURL : null
                                       };

                        var allDocs = await docQuery.ToListAsync();

                        foreach (var user in detail.UserList)
                        {
                            var userDet = new ExtendedUserListModel
                            {
                                FullName = user.FullName,
                                Country = user.Country,
                                DocumentList = allDocs
                                    .Where(d => d.doc.TargetId == user.Id)
                                    .Select(d => new ExtendedDocumentListModel
                                    {
                                        Type = d.doc.Type,
                                        IdNo = d.doc.IdNo,
                                        FrontDocumentFileId = d.doc.FrontDocumentFileId,
                                        BackDocumentFileId = d.doc.BackDocumentFileId,
                                        FrontPath = d.FrontURL,
                                        BackPath = d.BackURL
                                    }).ToList()
                            };

                            det.UserList.Add(userDet);
                        }
                    }

                    roomList.BookedRoomDetail.Add(det);
                }
            }
        }
        return model;
    }
}
