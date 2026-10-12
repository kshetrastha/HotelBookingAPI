using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Front_Desk_SP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_FrontDeskSearch]
										@CheckInDate DATE,
										@CheckOutDate DATE,
										@HotelDetailsId UNIQUEIDENTIFIER
									AS
									BEGIN
									SET NOCOUNT ON;
										DECLARE @sql NVARCHAR(MAX);
										DECLARE @viewName VARCHAR(50);
										IF EXISTS (SELECT 1 FROM sys.views WHERE name = 'HotelRatesDetail1' AND schema_id = SCHEMA_ID('dbo'))
										BEGIN
											SET @viewName = 'HotelRatesDetail1';
										END
										ELSE
										BEGIN
											SET @viewName = 'HotelRatesDetail2';
										END
										SET @sql = '
											DECLARE @Nights INT = DATEDIFF(DAY, @CheckInDate, @CheckOutDate);
											Select Min(vi.Allotments) as Allotments,hrt.Name as RoomName,rp.Name as RatePlan,rp.Code as RateCode,hrt.Id as HotelRoomTypeId,
											vi.RatePlanId,vi.HotelDetailsId,vi.BeddingRoomTypeMatrixId
											from '+ @viewName +' vi
											join Hotel.BeddingRoomTypeMatrix brtm on vi.BeddingRoomTypeMatrixId = brtm.Id
											join hotel.HotelRoomType hrt on hrt.Id = brtm.HotelRoomTypeId
											join HotelRate.RatePlan rp on vi.RatePlanId = rp.Id
											where vi.Date >= @CheckInDate AND vi.Date < @CheckOutDate
											AND vi.Allotments >= 1
											AND hrt.HotelDetailsId = @HotelDetailsId
											GROUP BY
											hrt.Name,
											hrt.Id,
											rp.Name,
											rp.Code,
											vi.RatePlanId,
											vi.HotelDetailsId,
											vi.BeddingRoomTypeMatrixId
											HAVING 
											COUNT(DISTINCT vi.[Date]) = @Nights'
											EXEC sp_executesql @sql,
												N'@CheckInDate DATE, @CheckOutDate DATE, @HotelDetailsId UNIQUEIDENTIFIER',
												@CheckInDate, @CheckOutDate, @HotelDetailsId;
									END");

            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_FrontDeskRates]
											@CheckInDate DATE,
											@CheckOutDate DATE,
											@RatePlanId UNIQUEIDENTIFIER,
											@BeddingRoomTypeMatrixId UNIQUEIDENTIFIER
										AS
										BEGIN
										SET NOCOUNT ON;
											DECLARE @sql NVARCHAR(MAX);
											DECLARE @viewName VARCHAR(50);
											IF EXISTS (SELECT 1 FROM sys.views WHERE name = 'HotelRatesDetail1' AND schema_id = SCHEMA_ID('dbo'))
											BEGIN
												SET @viewName = 'HotelRatesDetail1';
											END
											ELSE
											BEGIN
												SET @viewName = 'HotelRatesDetail2';
											END
											SET @sql = '
												SELECT RateId,RatePlanId,HotelDetailsId,Date,Amount,AdultSurcharge,ChildSurcharge From 
												'+ @viewName +' WHERE Date >= @CheckInDate AND Date < @CheckOutDate
												AND RatePlanId = @RatePlanId AND BeddingRoomTypeMatrixId = @BeddingRoomTypeMatrixId 
												GROUP BY RateId,RatePlanId,HotelDetailsId,Date,Amount,AdultSurcharge,ChildSurcharge;'
												EXEC sp_executesql @sql,
													N'@CheckInDate DATE, @CheckOutDate DATE, @RatePlanId UNIQUEIDENTIFIER, @BeddingRoomTypeMatrixId UNIQUEIDENTIFIER',
													@CheckInDate, @CheckOutDate, @RatePlanId, @BeddingRoomTypeMatrixId;
										END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_FrontDeskSearch");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_FrontDeskRates");
        }
    }
}
