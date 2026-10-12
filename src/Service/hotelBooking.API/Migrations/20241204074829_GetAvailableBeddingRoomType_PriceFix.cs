using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class GetAvailableBeddingRoomType_PriceFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Enquiries");

            migrationBuilder.CreateTable(
                name: "Detail",
                schema: "Enquiries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Detail", x => x.Id);
                });

            migrationBuilder.Sql(@"
								CREATE OR ALTER   PROC  [dbo].[SP_GetAvailableBeddingRoomType]
												@CheckInDate DATE,
												@CheckOutDate DATE,
												@Room INT,
												@Adult INT,
												@Child INT,
												@Origin VARCHAR(100),
												@HotelId UNIQUEIDENTIFIER
									AS BEGIN
										SET NOCOUNT ON;
										DECLARE @sql NVARCHAR(MAX);
										DECLARE @viewName VARCHAR(50);
										-- Declare a variable for the number of nights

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
			
											WITH RoomImages AS (
													SELECT 
														fm.TargetId,
														fd.FileURL,
														fd.ContentType,
														ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
													FROM 
														Media.FileMapping fm
														JOIN Media.FileDetail fd 
														ON fm.FileDetailId = fd.Id
														JOIN Hotel.HotelRoomType hrt
														ON hrt.Id = fm.TargetId
													WHERE 
														fm.IsDeleted = 0 
														AND fd.IsDeleted = 0
													)
											Select
											brt.Id,
											brt.[Name], 
											brt.[Description],
											brt.HotelDetailsId,
											brt.HotelRoomTypeId,
											@Origin + ''/'' + ISNULL(img.FileURL, ''default.jpg'') AS FileURL,
											img.ContentType,
											rt.RatePlanId,
											brt.MaxAdultOccupancy,
											brt.MaxChildOccupancy,
											rt.Amount,
											brt.Id as BeddingRoomTypeMatrixId,
											fac.Name,
											fac.IsPaid,
											fac.Price,
											hc.Id as CancellationId,
											hc.NoticeValue,
											hc.NoticeType,
											hc.PenaltyType,
											hc.NumberOfNight,
											hc.Amount as PenaltyAmount,
											hc.IsAmountPercentage,
											hc.SelectedDays,
											hc.Priority
											FROM (SELECT SUM(Amount) as Amount, 
											RatePlanId,
											HotelDetailsId, 
											BeddingRoomTypeMatrixId 
											FROM (SELECT Date,Amount, RatePlanId,HotelDetailsId, BeddingRoomTypeMatrixId
												FROM ' + @viewName + ' WHERE 
												Date >= @CheckInDate AND Date < @CheckOutDate
												AND Adult = @Adult 
												AND Child = @Child 
												AND Allotments >= @Room
												GROUP BY Date,Amount,RatePlanId,HotelDetailsId,BeddingRoomTypeMatrixId) grData
												GROUP BY RatePlanId,
												HotelDetailsId,
												BeddingRoomTypeMatrixId
												HAVING 
												COUNT(DISTINCT [Date]) = @Nights) rt
											INNER JOIN  
											   Hotel.BeddingRoomTypeMatrix brt  ON brt.Id = rt.BeddingRoomTypeMatrixId
											LEFT JOIN 
											(Select mrf.Name, hrf.IsPaid,hrf.Price, hrf.HotelRoomTypeId from Hotel.HotelRoomFacilities hrf 
											INNER JOIN Master.RoomFacilities mrf on hrf.RoomFacilitiesId = mrf.Id where mrf.IsActive = 1 AND 
											mrf.IsDeleted=0 AND hrf.IsActive = 1 AND hrf.IsDeleted =0 AND hrf.IsProvided = 1 ) fac
											on brt.HotelRoomTypeId = fac.HotelRoomTypeId
											LEFT JOIN (Select * from HotelRate.Cancellation where 
											StartDate <= @CheckInDate AND EndDate >= @CheckOutDate) hc
											on hc.RatePlanId = rt.RatePlanId and brt.HotelRoomTypeId = hc.HotelRoomTypeId 
											LEFT JOIN RoomImages img 
												ON img.TargetId = brt.HotelRoomTypeId
												AND img.rn = 1
											WHERE
												rt.HotelDetailsId = @HotelId
												AND brt.IsActive = 1 AND brt.IsDeleted=0
											GROUP BY
											brt.Id,
											rt.Amount,
											brt.[Name],
											brt.[Description],
											brt.HotelDetailsId,
											brt.HotelRoomTypeId,
											brt.MaxAdultOccupancy,
											brt.MaxChildOccupancy,
											rt.RatePlanId,
											fac.Name,
											fac.IsPaid,
											fac.Price,
											hc.Id,
											hc.NoticeValue,
											hc.NoticeType,
											hc.PenaltyType,
											hc.NumberOfNight,
											hc.Amount,
											hc.IsAmountPercentage,
											hc.SelectedDays,
											hc.Priority,
											img.FileURL,
											img.ContentType;'

									EXEC sp_executesql @sql,
									 N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @Adult INT, @Child INT, @Origin VARCHAR(100),@HotelId UNIQUEIDENTIFIER',
									 @CheckInDate, @CheckOutDate, @Room, @Adult, @Child,  @Origin,@HotelId;

								END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Detail",
                schema: "Enquiries");
            migrationBuilder.Sql(@"
									CREATE OR ALTER   PROC  [dbo].[SP_GetAvailableBeddingRoomType]
												@CheckInDate DATE,
												@CheckOutDate DATE,
												@Room INT,
												@Adult INT,
												@Child INT,
												@Origin VARCHAR(100),
												@HotelId UNIQUEIDENTIFIER
									AS BEGIN
										SET NOCOUNT ON;
										DECLARE @sql NVARCHAR(MAX);
										DECLARE @viewName VARCHAR(50);
										-- Declare a variable for the number of nights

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
			
											WITH RoomImages AS (
													SELECT 
														fm.TargetId,
														fd.FileURL,
														fd.ContentType,
														ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
													FROM 
														Media.FileMapping fm
														JOIN Media.FileDetail fd 
														ON fm.FileDetailId = fd.Id
														JOIN Hotel.HotelRoomType hrt
														ON hrt.Id = fm.TargetId
													WHERE 
														fm.IsDeleted = 0 
														AND fd.IsDeleted = 0
													)
											Select
											brt.Id,
											brt.[Name], 
											brt.[Description],
											brt.HotelDetailsId,
											brt.HotelRoomTypeId,
											@Origin + ''/'' + ISNULL(img.FileURL, ''default.jpg'') AS FileURL,
											img.ContentType,
											rt.RatePlanId,
											brt.MaxAdultOccupancy,
											brt.MaxChildOccupancy,
											rt.Amount,
											brt.Id as BeddingRoomTypeMatrixId,
											fac.Name,
											fac.IsPaid,
											fac.Price,
											hc.Id as CancellationId,
											hc.NoticeValue,
											hc.NoticeType,
											hc.PenaltyType,
											hc.NumberOfNight,
											hc.Amount as PenaltyAmount,
											hc.IsAmountPercentage,
											hc.SelectedDays,
											hc.Priority
											FROM (SELECT SUM(Amount) as Amount, 
											RatePlanId,
											HotelDetailsId, 
											BeddingRoomTypeMatrixId 
											FROM (SELECT Date,Amount, RatePlanId,HotelDetailsId, BeddingRoomTypeMatrixId
												FROM ' + @viewName + ' WHERE 
												Date >= @CheckInDate AND Date < @CheckOutDate
												AND Adult = @Adult 
												AND Child = @Child 
												AND Allotments >= @Room
												GROUP BY Date,Amount,RatePlanId,HotelDetailsId,BeddingRoomTypeMatrixId) grData
												GROUP BY RatePlanId,
												HotelDetailsId,
												BeddingRoomTypeMatrixId
												HAVING 
												COUNT(DISTINCT [Date]) = @Nights) rt
											INNER JOIN  
											   Hotel.BeddingRoomTypeMatrix brt  ON brt.Id = rt.BeddingRoomTypeMatrixId
											LEFT JOIN 
											(Select mrf.Name, hrf.IsPaid,hrf.Price, hrf.HotelRoomTypeId from Hotel.HotelRoomFacilities hrf 
											INNER JOIN Master.RoomFacilities mrf on hrf.RoomFacilitiesId = mrf.Id where mrf.IsActive = 1 AND 
											mrf.IsDeleted=0 AND hrf.IsActive = 1 AND hrf.IsDeleted =0 AND hrf.IsProvided = 1 ) fac
											on brt.HotelRoomTypeId = fac.HotelRoomTypeId
											LEFT JOIN (Select * from HotelRate.Cancellation where 
											StartDate <= @CheckInDate AND EndDate >= @CheckOutDate) hc
											on hc.RatePlanId = rt.RatePlanId and brt.HotelRoomTypeId = hc.HotelRoomTypeId 
											LEFT JOIN RoomImages img 
												ON img.TargetId = brt.HotelRoomTypeId
												AND img.rn = 1
											WHERE
												rt.HotelDetailsId = @HotelId
												AND brt.IsActive = 1 AND brt.IsDeleted=0
											GROUP BY
											brt.Id,
											rt.Amount,
											brt.[Name],
											brt.[Description],
											brt.HotelDetailsId,
											brt.HotelRoomTypeId,
											brt.MaxAdultOccupancy,
											brt.MaxChildOccupancy,
											rt.RatePlanId,
											fac.Name,
											fac.IsPaid,
											fac.Price,
											hc.Id,
											hc.NoticeValue,
											hc.NoticeType,
											hc.PenaltyType,
											hc.NumberOfNight,
											hc.Amount,
											hc.IsAmountPercentage,
											hc.SelectedDays,
											hc.Priority,
											img.FileURL,
											img.ContentType;'

									EXEC sp_executesql @sql,
									 N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @Adult INT, @Child INT, @Origin VARCHAR(100),@HotelId UNIQUEIDENTIFIER',
									 @CheckInDate, @CheckOutDate, @Room, @Adult, @Child,  @Origin,@HotelId;

								END");
        }
    }
}
