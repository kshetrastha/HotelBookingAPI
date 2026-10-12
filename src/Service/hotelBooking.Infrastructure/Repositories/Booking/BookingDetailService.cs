using Dapper;
using hotelBooking.Application.Contracts.Persistence.Booking;
using hotelBooking.Application.Features.Client.Queries.BookingList;
using hotelBooking.Application.Features.Client.Queries.BookingList.Models;
using hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction;
using hotelBooking.Application.Features.Client.Queries.LoyaltyTransaction.Models;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Booking.DataTransferObjects;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.Enquiries.DataTransferObjects;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Infrastructure.Scheduler.Jobs;
using hotelBooking.Shared.EmailModel.Booking;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Extensions;
using Microsoft.Extensions.Configuration;
using Quartz;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Booking
{
    public class BookingDetailService : RepositoryBase<BookingDetail>, IBookingDetailService
    {
        private readonly ISchedulerFactory _schedulerFactory;

        public BookingDetailService(IConfiguration configuration, RepositoryContext repositoryContext, ISchedulerFactory schedulerFactory) : base(configuration, repositoryContext)
        {
            _schedulerFactory = schedulerFactory;
        }

        public async Task<ExendedBookingDetailDto> GetDetail(string Id)
        {
            var data = new ExendedBookingDetailDto();
            QueryBuilder _query = new();
            _query.Columns = new string[]
            {
                "bd.Id, bd.BookingStatus, bd.PaymentStatus, bd.CheckInDate, bd.CheckOutDate,bd.Room, bd.Adult, bd.Child," +
                "bd.BookingNumber,bd.TotalAmount,bd.DiscountAmount,bd.PaidAmount,cp.Id, cp.BookingDetailId, cp.UserId, cp.FullName, cp.Email, cp.PhoneNumber, cp.AddressLine1, " +
                "cp.AddressLine2, cp.State, cp.ZipCode, cp.SpecialRequests,sr.BookingDetailId,sr.Id,sr.RatePlanId, sr.BeddingRoomTypeMatrixId," +
                "sr.HotelId, hd.Name as HotelName ,sr.HotelRoomTypeId,sr.NoOfRoom,sr.RoomName,sr.PriceSelected, sr.Adult, sr.Child"
            };
            _query.Table = $"Booking.Detail bd";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Client.ContactPerson cp",
                Criteria = "bd.Id = cp.BookingDetailId"
            });

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Booking.SelectedRoom sr",
                Criteria = "bd.Id = sr.BookingDetailId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.HotelDetails hd",
                Criteria = "hd.Id = sr.HotelId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"bd.BookingNumber = '{Id}'"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, ExendedBookingDetailDto>();
                data = (await connection.QueryAsync<ExendedBookingDetailDto, ContactPersonDetailDto, HotelRoomWithDetailDto, ExendedBookingDetailDto>(
                    sql.ToString(),
                    (bookingDetail, contactPerson, selectedHotel) =>
                    {
                        if (!lookup.TryGetValue(bookingDetail.Id, out var existingData))
                        {
                            existingData = bookingDetail;
                            bookingDetail.ContactPerson = new();
                            bookingDetail.RoomList = new();
                            lookup.Add(existingData.Id, existingData);
                        }
                        bookingDetail.ContactPerson = contactPerson;
                        existingData.RoomList.Add(selectedHotel);
                        return bookingDetail;
                    }, splitOn: "BookingDetailId, BookingDetailId")).Distinct().FirstOrDefault();
            }
            return data;
        }
        public async Task<BookingPaginationDto> GetList(BookingListQuery model)
        {
            var data = new BookingPaginationDto(model.PaginationSetting);
            var prms = CreateDynamicParameters();

            var orderBy = model.PaginationSetting.OrderBy;

            if (string.IsNullOrWhiteSpace(orderBy))
                orderBy = "CreatedDate";

            orderBy = orderBy.Replace("bd.", "");

            var allowedOrderColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "BookingNumber",
        "CheckInDate",
        "CheckOutDate",
        "Room",
        "Adult",
        "Child",
        "TotalAmount",
        "PaidAmount",
        "BookingStatus",
        "PaymentStatus",
        "CreatedDate"
    };

            if (!allowedOrderColumns.Contains(orderBy))
                orderBy = "CreatedDate";

            var orderDirection = model.PaginationSetting.OrderByAscending ? "ASC" : "DESC";

            var source1Where = new StringBuilder("WHERE 1 = 1");
            var source2Where = new StringBuilder("WHERE 1 = 1");

            if (model.UserId != null && model.UserId != Guid.Empty)
            {
                source1Where.AppendLine(" AND cp.UserId = @UserId");
                source2Where.AppendLine(" AND bo.UserId = @UserId");
                prms.Add("UserId", model.UserId);
            }

            if (model.HotelDetailsId != null && model.HotelDetailsId != Guid.Empty)
            {
                source1Where.AppendLine(" AND bd.ServiceId = @HotelDetailsId");
                prms.Add("HotelDetailsId", model.HotelDetailsId);
            }

            if (model.StartDate != null)
            {
                source1Where.AppendLine(" AND bd.CreatedDate >= @StartDate");
                source2Where.AppendLine(" AND bo.CreatedDate >= @StartDate");
                prms.Add("StartDate", model.StartDate);
            }

            if (model.EndDate != null)
            {
                source1Where.AppendLine(" AND bd.CreatedDate <= @EndDate");
                source2Where.AppendLine(" AND bo.CreatedDate <= @EndDate");
                prms.Add("EndDate", model.EndDate);
            }
            if( model.CurrentAppId!=null)
            {
                source1Where.AppendLine(" AND bd.TenantId = @tenantID");
                source2Where.AppendLine(" AND bo.TenantId = @tenantID");
                prms.Add("tenantID", model.CurrentAppId);
            }

            var sql = new StringBuilder();

            sql.AppendLine($@"
;WITH Source1 AS
(
    SELECT
        bd.Id,
        bd.BookingNumber,
        CAST(bd.CheckInDate AS DATE) AS CheckInDate,
        CAST(bd.CheckOutDate AS DATE) AS CheckOutDate,
        bd.Room,
        bd.Adult,
        bd.Child,
        bd.TotalAmount,
        bd.DiscountAmount,
        bd.PaidAmount,
        bd.BookingStatus,
        bd.PaymentStatus,
        bd.[Message],
        bd.CreatedDate,
        bd.[Service],
        bd.ServiceId,
        CAST(0 AS BIT) AS IsTravelAffiliates,
bd.TenantId
    FROM Booking.Detail bd
    INNER JOIN Client.ContactPerson cp 
        ON cp.BookingDetailId = bd.Id
    {source1Where}
),
BookingJson AS
(
    SELECT
        bo.Id,
        bo.BookingRef,
        CAST(bo.CheckinDate AS DATE) AS CheckInDate,
        CAST(bo.CheckoutDate AS DATE) AS CheckOutDate,
        bo.RoomInfo,
        bo.Amount,
        bo.BookingStatus,
        bo.PaymentStatus,
        bo.CreatedDate,
        CASE 
            WHEN ISJSON(bo.RoomInfo) = 1 THEN bo.RoomInfo 
            ELSE NULL 
        END AS ValidRoomInfo,
		bo.TenantId

    FROM Prologue.BookingOrder bo
    {source2Where}
),
Source2 AS
(
    SELECT
        bj.Id,
        bj.BookingRef AS BookingNumber,
        bj.CheckInDate,
        bj.CheckOutDate,

        COALESCE(NULLIF(pax.RoomCount, 0), root.RoomCount, 0) AS Room,
        COALESCE(NULLIF(pax.AdultCount, 0), root.AdultCount, 0) AS Adult,
        COALESCE(NULLIF(pax.ChildCount, 0), root.ChildCount, 0) AS Child,

        bj.Amount AS TotalAmount,
        CAST(0 AS DECIMAL(18,2)) AS DiscountAmount,
        bj.Amount AS PaidAmount,

        bj.BookingStatus,
        bj.PaymentStatus,
        '' AS [Message],

        bj.CreatedDate,
        1 AS [Service],
        CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER) AS ServiceId,
        CAST(1 AS BIT) AS IsTravelAffiliates,
bj.TenantId
    FROM BookingJson bj

    OUTER APPLY
    (
        SELECT
            TRY_CAST(JSON_VALUE(bj.ValidRoomInfo, '$.Room') AS INT) AS RoomCount,
            TRY_CAST(JSON_VALUE(bj.ValidRoomInfo, '$.Adult') AS INT) AS AdultCount,
            TRY_CAST(JSON_VALUE(bj.ValidRoomInfo, '$.Child') AS INT) AS ChildCount
    ) root

    OUTER APPLY
    (
        SELECT
            COUNT(1) AS RoomCount,
            SUM(ISNULL(j.Adult, 0)) AS AdultCount,
            SUM(ISNULL(j.Child, 0)) AS ChildCount
        FROM OPENJSON(bj.ValidRoomInfo, '$.PAX')
        WITH
        (
            Adult INT '$.Adult',
            Child INT '$.Child'
        ) j
    ) pax
),
Combined AS
(
    SELECT * FROM Source1
    UNION ALL
    SELECT * FROM Source2
),
Paged AS
(
    SELECT
        ROW_NUMBER() OVER (ORDER BY {orderBy} {orderDirection}) AS SNO,
        COUNT(*) OVER() AS TotalRows,
         c.*,
		s.Name as TenantName
    FROM Combined c  
	left join Setting.tenants s on s.id=c.TenantId
)
SELECT *
FROM Paged
WHERE SNO BETWEEN @start_row AND @end_row
ORDER BY SNO;
");

            prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
            prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);

            using (var connection = CreateConnection())
            {
                var result = (await connection.QueryAsync<BookingListDetailDto>(
                    sql.ToString(),
                    prms,
                    commandType: CommandType.Text
                )).ToList();

                data.DataList = result;
                data.PaginationSetting.TotalRows = result.FirstOrDefault()?.TotalRows ?? 0;
            }

            return data;
        }

        //public async Task<BookingPaginationDto> GetList(BookingListQuery model)
        //{
        //    var data = new BookingPaginationDto(model.PaginationSetting);
        //    try
        //    {
        //        var ord = model.PaginationSetting.OrderBy;
        //        if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
        //            ord = "bd.CreatedDate";

        //        var prms = CreateDynamicParameters();
        //        var query1 = new QueryBuilder();
        //        query1.Columns = new string[]
        //        {
        //            "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
        //            "bd.Id,bd.BookingNumber,bd.CheckInDate,bd.CheckOutDate,bd.Room,bd.Adult,bd.Child,bd.TotalAmount,bd.DiscountAmount,bd.PaidAmount," +
        //            "bd.BookingStatus,bd.PaymentStatus,bd.[Message],bd.CreatedDate,[Service],ServiceId"
        //        };
        //        query1.Table = "Booking.Detail bd";
        //        query1.JoinCluses.Add(new QueryJoinClause()
        //        {
        //            JoinMethod = JoinOptions.InnerJoin,
        //            Subject = "Client.ContactPerson cp",
        //            Criteria = "cp.BookingDetailId = bd.Id"
        //        });
        //        if (model.UserId != null && model.UserId != new Guid())
        //        {
        //            query1.Conditions.Add(new QueryCondition()
        //            {
        //                Operation = Logic.AND,
        //                Condition = $"(cp.UserId = '{model.UserId}')"
        //            });
        //        }
        //        if (model.HotelDetailsId != null && model.HotelDetailsId != new Guid())
        //        {
        //            query1.Conditions.Add(new QueryCondition()
        //            {
        //                Operation = Logic.AND,
        //                Condition = $"(bd.ServiceId = '{model.HotelDetailsId}')"
        //            });
        //        }
        //        if (model.StartDate != null)
        //        {
        //            query1.Conditions.Add(new QueryCondition()
        //            {
        //                Operation = Logic.AND,
        //                Condition = $"bd.CreatedDate >= '{model.StartDate}'"
        //            });
        //        }
        //        if (model.EndDate != null)
        //        {
        //            query1.Conditions.Add(new QueryCondition()
        //            {
        //                Operation = Logic.AND,
        //                Condition = $"bd.CreatedDate <= '{model.EndDate}'"
        //            });
        //        }


        //        StringBuilder sql = new StringBuilder();
        //        sql.AppendLine(";WITH PAGED AS (");
        //        sql.AppendLine(query1.BuildQuery());
        //        sql.AppendLine(")");
        //        sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
        //        sql.AppendLine(query1.BuildCountQuery());
        //        prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
        //        prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);

        //        using (var connection = CreateConnection())
        //        {
        //            var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
        //            data.DataList = ds.Read<BookingListDetailDto>().ToList();
        //            data.PaginationSetting.TotalRows = ds.Read<int>().Single();
        //        }
        //        return data;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        public async Task<LoyaltyTransactionPaginationDto> GetList(LoyaltyTransactionQuery model)
        {
            var data = new LoyaltyTransactionPaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "bd.CreatedDate";

                string preQuery = @"WITH LatestTransaction AS (
                                        SELECT *,
                                               ROW_NUMBER() OVER (PARTITION BY BookingNumber ORDER BY CreatedDate DESC) AS rn
                                        FROM Users.[Transaction]
                                        WHERE AspNetUserId = '9c099009-7e8b-4708-b887-d6252fb15cb7'
                                    ),
                                    LatestSelectedRoom AS (
                                        SELECT *,
                                               ROW_NUMBER() OVER (PARTITION BY BookingDetailId ORDER BY CreatedDate DESC) AS rn
                                        FROM Booking.SelectedRoom
                                    )";

                var prms = CreateDynamicParameters();
                var query1 = new QueryBuilder();
                query1.Columns = new string[]
                {
                    "bd.Id, bd.TotalAmount, bd.DiscountAmount, bd.PaidAmount, bd.BookingNumber,ut.AspNetUserId AS UserId, " +
                    "ud.FirstName + ' ' + ud.LastName AS UserName,ut.PointUsed, ut.PointGained, bd.ServiceId," +
                    "CASE " +
                    "WHEN bd.Service = 1 THEN hd.Name " +
                    "WHEN bd.Service = 2 THEN sd.Name " +
                    "END AS ServiceName," +
                    "CASE WHEN bd.Service = 1 THEN 'Hotel' WHEN bd.Service = 2 THEN 'Package' END AS Type,bd.CreatedDate"
                };
                query1.Table = "Booking.Detail bd";
                query1.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "LatestTransaction ut ",
                    Criteria = "ut.BookingNumber = bd.BookingNumber AND ut.rn = 1"
                });
                query1.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "LatestSelectedRoom bsr",
                    Criteria = "bsr.BookingDetailId = bd.Id AND bsr.rn = 1 AND bd.Service = 1"
                });
                query1.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Hotel.HotelDetails hd ",
                    Criteria = "hd.Id = bsr.HotelId AND bd.Service = 1"
                });
                query1.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Package.StaticDetail sd",
                    Criteria = "sd.Id = bd.ServiceId AND bd.Service = 2"
                });
                query1.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Users.UserDetail ud ",
                    Criteria = "ud.AspNetUserId = ut.AspNetUserId"
                });
                query1.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"(bd.PaymentStatus = {(int)PaymentStatusEnum.Paid})"
                });
                if (model.UserId != null && model.UserId != Guid.NewGuid())
                {
                    query1.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"(ud.AspNetUserId = '{model.UserId}')"
                    });
                }
                if (model.HotelDetailsId != null && model.HotelDetailsId != new Guid())
                {
                    query1.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"(bsr.HotelId = '{model.HotelDetailsId}')"
                    });
                }
                if (model.StartDate != null)
                {
                    query1.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"bd.CreatedDate >= '{model.StartDate}'"
                    });
                }
                if (model.EndDate != null)
                {
                    query1.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"bd.CreatedDate <= '{model.EndDate}'"
                    });
                }

                StringBuilder sql = new StringBuilder();
                sql.AppendLine($"{preQuery},CombinedBookings AS ( {query1.BuildQuery()} )");

                sql.AppendLine($"SELECT * FROM CombinedBookings ORDER BY CreatedDate DESC OFFSET ({model.PaginationSetting.PageNum - 1}) " +
                    $"* {model.PaginationSetting.PageSize} ROWS FETCH NEXT {model.PaginationSetting.PageSize} ROWS ONLY;");

                sql.AppendLine($"{preQuery},CombinedBookings AS ( {query1.BuildQuery()} )");
                sql.AppendLine($"SELECT COUNT(*) AS TotalRows FROM CombinedBookings");

                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data.DataList = ds.Read<LoyaltyPointDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<BookingEmailModel> PrepareEmailModel(string BookingNumber)
        {
            var bookingDetail = await GetDetail(BookingNumber);
            var emailModel = new BookingEmailModel
            {
                UserName = bookingDetail.ContactPerson.FullName,
                Email = bookingDetail.ContactPerson.Email,
                IsAttachEmailAsPdf = true,
                BookingNumber = bookingDetail.BookingNumber,
                BookingStatus = bookingDetail.BookingStatus.GetDescription(),
                PaymentStatus = bookingDetail.PaymentStatus.GetDescription(),
                CheckInDate = bookingDetail.CheckInDate.DayMonthFormat(),
                CheckOutDate = bookingDetail.CheckOutDate.DayMonthFormat(),
                TotalAmount = bookingDetail.TotalAmount.ToString(),
                DiscountAmount = bookingDetail.DiscountAmount.ToString(),
                AmountPaid = bookingDetail.PaidAmount.ToString(),
                ContactPerson = new EmailContactPerson()
                {
                    FullName = bookingDetail.ContactPerson.FullName,
                    Email = bookingDetail.ContactPerson.Email,
                    PhoneNumber = bookingDetail.ContactPerson.PhoneNumber,
                    AddressLine1 = bookingDetail.ContactPerson.AddressLine1,
                    AddressLine2 = bookingDetail.ContactPerson.AddressLine2,
                    State = bookingDetail.ContactPerson.State,
                    ZipCode = bookingDetail.ContactPerson.ZipCode,
                    SpecialRequests = bookingDetail.ContactPerson.SpecialRequests
                }
            };
            emailModel.RoomList = bookingDetail.RoomList.Select(x => new EmailRoomSelection()
            {
                HotelId = x.HotelId,
                HotelName = x.HotelName,
                NoOfRoom = x.NoOfRoom,
                RoomName = x.RoomName,
                PriceSelected = x.PriceSelected
            }).ToList();
            return emailModel;
        }

        public async Task<PackageBookingDetailDto> GetPackageDetail(string bookingNumber)
        {
            var data = new PackageBookingDetailDto();
            QueryBuilder _query = new();
            _query.Columns = new string[]
            {
                "bd.Id, bd.BookingStatus,hd.Name as PackageName, bd.PaymentStatus, bd.CheckInDate, bd.Room, bd.Adult, bd.Child," +
                "bd.BookingNumber,bd.TotalAmount,bd.DiscountAmount,bd.PaidAmount,cp.Id, cp.BookingDetailId, cp.UserId, cp.FullName, cp.Email, cp.PhoneNumber, cp.AddressLine1, " +
                "cp.AddressLine2, cp.State, cp.ZipCode, cp.SpecialRequests,sr.BookingDetailId," +
                "sr.RoomType, sr.RoomWithPrice, sr.TotalPrice"
            };
            _query.Table = $"Booking.Detail bd";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Client.ContactPerson cp",
                Criteria = "bd.Id = cp.BookingDetailId"
            });

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Package.RequestRoomPrice sr",
                Criteria = "bd.Id = sr.BookingDetailId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Package.StaticDetail hd",
                Criteria = "hd.Id = bd.ServiceId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"bd.BookingNumber = '{bookingNumber}'"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, PackageBookingDetailDto>();
                data = (await connection.QueryAsync<PackageBookingDetailDto, ContactPersonDetailDto, RequestRoomPriceModel, PackageBookingDetailDto>(
                    sql.ToString(),
                    (bookingDetail, contactPerson, selectedHotel) =>
                    {
                        if (!lookup.TryGetValue(bookingDetail.Id, out var existingData))
                        {
                            existingData = bookingDetail;
                            bookingDetail.ContactPerson = new();
                            bookingDetail.RoomList = new();
                            lookup.Add(existingData.Id, existingData);
                        }
                        bookingDetail.ContactPerson = contactPerson;
                        existingData.RoomList.Add(selectedHotel);
                        return bookingDetail;
                    }, splitOn: "BookingDetailId, BookingDetailId")).Distinct().FirstOrDefault();
            }
            return data;
        }

        public async Task<PackageBookingEmailModel> PreparePackageEmailModel(string BookingNumber)
        {
            var data = await GetPackageDetail(BookingNumber);

            var emailModel = new PackageBookingEmailModel()
            {
                BookingNumber = data.BookingNumber,
                PackageName = data.PackageName,
                CheckInDate = data.CheckInDate.DayMonthFormat(),
                TotalAmount = data.TotalAmount.ToString(),
                AmountPaid = data.PaidAmount.ToString(),
                BookingStatus = data.BookingStatus.GetDescription(),
                DiscountAmount = data.DiscountAmount.ToString(),
                Email = data.ContactPerson.Email,
                IsAttachEmailAsPdf = true,
                PaymentStatus = data.PaymentStatus.GetDescription(),
                UserName = data.ContactPerson.FullName,
                ContactPerson = new EmailContactPerson()
                {
                    FullName = data.ContactPerson.FullName,
                    Email = data.ContactPerson.Email,
                    PhoneNumber = data.ContactPerson.PhoneNumber,
                    AddressLine1 = data.ContactPerson.AddressLine1,
                    AddressLine2 = data.ContactPerson.AddressLine2,
                    State = data.ContactPerson.State,
                    ZipCode = data.ContactPerson.ZipCode,
                    SpecialRequests = data.ContactPerson.SpecialRequests
                },
                RoomList = data.RoomList.Select(x => new PackageEmailRoomSelection()
                {
                    RoomType = x.RoomType,
                    TotalPrice = x.TotalPrice.ToString(),
                    RoomWithPrice = x.RoomWithPrice
                }).ToList()
            };
            return emailModel;
        }

        public async Task<TransferBookingDetailDto> GetTransferDetail(string bookingNumber)
        {
            var data = new TransferBookingDetailDto();
            QueryBuilder _query = new();
            _query.Columns = new string[]
            {
                "bd.Id, bd.BookingStatus, bd.PaymentStatus, bd.CheckInDate, bd.Room, bd.Adult, bd.Child," +
                "bd.BookingNumber,bd.TotalAmount,bd.DiscountAmount,bd.PaidAmount,rq.[From],rq.[To],fromPlace.Name as FromName,toPlace.Name as ToName," +
                "cp.Id, cp.BookingDetailId, cp.UserId, cp.FullName, cp.Email, cp.PhoneNumber, cp.AddressLine1,cp.AddressLine2, cp.State, cp.ZipCode, cp.SpecialRequests"
            };
            _query.Table = $"Booking.Detail bd";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Client.ContactPerson cp",
                Criteria = "bd.Id = cp.BookingDetailId"
            });

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.Request rq",
                Criteria = "rq.BookingDetailId = bd.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.Place fromPlace",
                Criteria = "fromPlace.Id = rq.[From]"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.Place toPlace",
                Criteria = "toPlace.Id = rq.[To]"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"bd.BookingNumber = '{bookingNumber}'"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, TransferBookingDetailDto>();
                data = (await connection.QueryAsync<TransferBookingDetailDto, ContactPersonDetailDto, TransferBookingDetailDto>(
                    sql.ToString(),
                    (bookingDetail, contactPerson) =>
                    {
                        if (!lookup.TryGetValue(bookingDetail.Id, out var existingData))
                        {
                            existingData = bookingDetail;
                            bookingDetail.ContactPerson = new();
                            lookup.Add(existingData.Id, existingData);
                        }
                        bookingDetail.ContactPerson = contactPerson;
                        return bookingDetail;
                    }, splitOn: "BookingDetailId, BookingDetailId")).Distinct().FirstOrDefault();
            }
            return data;
        }

        public async Task<TransferBookingEmailModel> PrepareTransferEmailModel(string BookingNumber)
        {
            var data = await GetTransferDetail(BookingNumber);

            var emailModel = new TransferBookingEmailModel()
            {
                BookingNumber = data.BookingNumber,
                CheckInDate = data.CheckInDate.DayMonthFormat(),
                From = data.FromName,
                To = data.ToName,
                Time = data.CheckInTime.ToString(),
                TotalAmount = data.TotalAmount.ToString(),
                AmountPaid = data.PaidAmount.ToString(),
                BookingStatus = data.BookingStatus.GetDescription(),
                DiscountAmount = data.DiscountAmount.ToString(),
                Email = data.ContactPerson.Email,
                IsAttachEmailAsPdf = true,
                PaymentStatus = data.PaymentStatus.GetDescription(),
                UserName = data.ContactPerson.FullName,
                ContactPerson = new EmailContactPerson()
                {
                    FullName = data.ContactPerson.FullName,
                    Email = data.ContactPerson.Email,
                    PhoneNumber = data.ContactPerson.PhoneNumber,
                    AddressLine1 = data.ContactPerson.AddressLine1,
                    AddressLine2 = data.ContactPerson.AddressLine2,
                    State = data.ContactPerson.State,
                    ZipCode = data.ContactPerson.ZipCode,
                    SpecialRequests = data.ContactPerson.SpecialRequests
                }
            };
            return emailModel;
        }

        public async Task StartCancelAfterLimitJob(string bookingId)
        {
            var scheduler = await _schedulerFactory.GetScheduler();

            var jobKey = new JobKey($"cancel-booking-{bookingId}", "booking-cancellations");

            var job = JobBuilder.Create<CancelPendingBookingJob>()
                .WithIdentity(jobKey)
                .UsingJobData("bookingId", bookingId.ToString())
                .UsingJobData("bookingSource", CregisBookingSource.Hotel.ToString())
                .StoreDurably(false)
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithIdentity($"trigger-cancel-{bookingId}", "booking-cancellations")
                .StartAt(DateTimeOffset.UtcNow.AddHours(1))
                .Build();

            await scheduler.ScheduleJob(job, trigger);
        }

    }
}
