using Dapper;
using hotelBooking.Application.Contracts.Persistence.Package;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Shared.EmailModel.Booking;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Extensions;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Package;
public class PackageBookingRepository : IPackageBookingRepository
{
    public PackageBookingRepository(IConfiguration configuration, RepositoryContext repositoryContext)
    {
    }

    //public async Task<PackageBookingDetailDto> GetDetail(string bookingNumber)
    //{
    //    var data = new PackageBookingDetailDto();
    //    QueryBuilder _query = new();
    //    _query.Columns = new string[]
    //    {
    //            "bd.Id, bd.BookingStatus,hd.Name as PackageName, bd.PaymentStatus,bd.Nationality, bd.CheckInDate, bd.Room, bd.Adult, bd.Child," +
    //            "bd.BookingNumber,bd.TotalAmount,bd.DiscountAmount,bd.PaidAmount,cp.Id, cp.PackageBookingId, cp.UserId, cp.FullName, cp.Email, cp.PhoneNumber, cp.AddressLine1, " +
    //            "cp.AddressLine2, cp.State, cp.ZipCode, cp.SpecialRequests,sr.PackageBookingId," +
    //            "sr.RoomType, sr.RoomWithPrice, sr.TotalPrice"
    //    };
    //    _query.Table = $"Booking.Detail bd";

    //    _query.JoinCluses.Add(new QueryJoinClause()
    //    {
    //        JoinMethod = JoinOptions.InnerJoin,
    //        Subject = $"Client.ContactPerson cp",
    //        Criteria = "bd.Id = cp.PackageBookingId"
    //    });

    //    _query.JoinCluses.Add(new QueryJoinClause()
    //    {
    //        JoinMethod = JoinOptions.InnerJoin,
    //        Subject = $"Package.RequestRoomPrice sr",
    //        Criteria = "bd.Id = sr.BookingDetailId"
    //    });
    //    _query.JoinCluses.Add(new QueryJoinClause()
    //    {
    //        JoinMethod = JoinOptions.InnerJoin,
    //        Subject = $"Package.StaticDetail hd",
    //        Criteria = "hd.Id = bd.ServiceId"
    //    });
    //    _query.Conditions.Add(new QueryCondition()
    //    {
    //        Operation = Logic.AND,
    //        Condition = $"bd.BookingNumber = '{bookingNumber}'"
    //    });
    //    StringBuilder sql = new StringBuilder();
    //    sql.AppendLine(_query.BuildQuery());
    //    using (var connection = CreateConnection())
    //    {
    //        var lookup = new Dictionary<Guid, PackageBookingDetailDto>();
    //        data = (await connection.QueryAsync<PackageBookingDetailDto, ContactPersonDetailDto, RequestRoomPriceModel, PackageBookingDetailDto>(
    //            sql.ToString(),
    //            (bookingDetail, contactPerson, selectedHotel) =>
    //            {
    //                if (!lookup.TryGetValue(bookingDetail.Id, out var existingData))
    //                {
    //                    existingData = bookingDetail;
    //                    bookingDetail.ContactPerson = new();
    //                    bookingDetail.RoomList = new();
    //                    lookup.Add(existingData.Id, existingData);
    //                }
    //                bookingDetail.ContactPerson = contactPerson;
    //                existingData.RoomList.Add(selectedHotel);
    //                return bookingDetail;
    //            }, splitOn: "PackageBookingId, PackageBookingId")).Distinct().FirstOrDefault();
    //    }
    //    return data;
    //}

    //public async Task<PackageBookingEmailModel> PrepareEmailModel(string BookingNumber)
    //{
    //    var data = await GetDetail(BookingNumber);

    //    var emailModel = new PackageBookingEmailModel()
    //    {
    //        BookingNumber = data.BookingNumber,
    //        PackageName = data.PackageName,
    //        CheckInDate = data.CheckInDate.DayMonthFormat(),
    //        TotalAmount = data.TotalAmount.ToString(),
    //        AmountPaid = data.PaidAmount.ToString(),
    //        BookingStatus = data.BookingStatus.GetDescription(),
    //        DiscountAmount = data.DiscountAmount.ToString(),
    //        Email = data.ContactPerson.Email,
    //        IsAttachEmailAsPdf = true,
    //        PaymentStatus = data.PaymentStatus.GetDescription(),
    //        UserName = data.ContactPerson.FullName,
    //        ContactPerson = new EmailContactPerson()
    //        {
    //            FullName = data.ContactPerson.FullName,
    //            Email = data.ContactPerson.Email,
    //            PhoneNumber = data.ContactPerson.PhoneNumber,
    //            AddressLine1 = data.ContactPerson.AddressLine1,
    //            AddressLine2 = data.ContactPerson.AddressLine2,
    //            State = data.ContactPerson.State,
    //            ZipCode = data.ContactPerson.ZipCode,
    //            SpecialRequests = data.ContactPerson.SpecialRequests
    //        },
    //        RoomList = data.RoomList.Select(x => new PackageEmailRoomSelection()
    //        {
    //            RoomType = x.RoomType,
    //            TotalPrice = x.TotalPrice.ToString(),
    //            RoomWithPrice = x.RoomWithPrice
    //        }).ToList()
    //    };
    //    return emailModel;
    //}
}
