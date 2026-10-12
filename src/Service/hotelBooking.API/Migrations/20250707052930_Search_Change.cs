using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Search_Change : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE TYPE dbo.AdultChildPair AS TABLE
                                    (
                                        Adult INT,
                                        Child INT
                                    );");

            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_SearchHotel]
                                    @CheckInDate DATE,
                                    @CheckOutDate DATE,
                                    @Room INT,
                                    @AdultChildPair dbo.AdultChildPair READONLY,
                                    @City VARCHAR(150),
                                    @Origin VARCHAR(100),
                                    @OrderBy VARCHAR(100),
                                    @IsAsc VARCHAR(100),
                                    @StartRow INT,
                                    @EndRow INT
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
                                        DROP TABLE IF EXISTS #PagedHotels;

                                        CREATE TABLE #PagedHotels(
                                            SNO INT,
                                            Amount DECIMAL(18, 2),
                                            HotelDetailsId UNIQUEIDENTIFIER,
                                            Name NVARCHAR(255),
                                            ImportantNotes NVARCHAR(MAX),
                                            Description NVARCHAR(MAX),
                                            Star INT,
                                            CountryName NVARCHAR(255),
                                            CityName NVARCHAR(255),
                                            FileURL NVARCHAR(255),
                                            ContentType NVARCHAR(255)
                                        );

                                        WITH HotelImages AS (
                                            SELECT 
                                                fm.TargetId,
                                                fd.FileURL,
                                                fd.ContentType,
                                                ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
                                            FROM 
                                                Media.FileMapping fm
                                            JOIN Media.FileDetail fd 
                                                ON fm.FileDetailId = fd.Id
                                            JOIN Hotel.HotelDetails hrt
                                                ON hrt.Id = fm.TargetId
                                            WHERE 
                                                fm.IsDeleted = 0 
                                                AND fd.IsDeleted = 0
                                        )
                                        INSERT INTO #PagedHotels (SNO, Amount, HotelDetailsId, Name, ImportantNotes, Description, Star, CountryName, CityName, FileURL, ContentType)
                                        SELECT 
                                            ROW_NUMBER() OVER (ORDER BY MIN(rt.Amount) ASC) AS SNO,
                                            MIN(rt.Amount) as Amount,
                                            rt.HotelDetailsId,
                                            hotelDetail.Name,
                                            hotelDetail.ImportantNotes,
                                            hotelDetail.Description,
                                            hotelDetail.Star,
                                            ctry.CountryName,
                                            hotelAdd.City,
                                            @Origin + ''/'' + ISNULL(img.FileURL, ''default.jpg'') AS FileURL,
                                            img.ContentType
                                        FROM (
                                            SELECT MIN(Amount) as Amount, RatePlanId, HotelDetailsId, BeddingRoomTypeMatrixId, Adult, Child 
                                            FROM ' + @viewName + '
                                            WHERE 
                                                Date >= @CheckInDate AND Date < @CheckOutDate
                                                AND EXISTS (
                                                    SELECT 1 FROM @AdultChildPair p
                                                    WHERE p.Adult = Adult AND p.Child = Child
                                                )
                                                AND Allotments >= @Room
                                            GROUP BY
                                                RatePlanId,
                                                HotelDetailsId,
                                                BeddingRoomTypeMatrixId,
                                                Adult,
                                                Child
                                            HAVING COUNT(DISTINCT [Date]) = @Nights
                                        ) rt
                                        JOIN Hotel.HotelDetails hotelDetail 
                                            ON hotelDetail.Id = rt.HotelDetailsId
                                        JOIN Hotel.HotelAddress hotelAdd 
                                            ON hotelDetail.Id = hotelAdd.HotelDetailsId
                                        JOIN Region.Country ctry 
                                            ON ctry.Id = hotelAdd.CountryId
                                        LEFT JOIN HotelImages img 
                                            ON img.TargetId = hotelDetail.Id 
                                            AND img.rn = 1
                                        WHERE
                                            hotelAdd.City LIKE ''%'' + @City + ''%'' 
                                            AND hotelDetail.IsActive = 1 
                                            AND hotelDetail.IsDeleted = 0
                                            AND hotelAdd.IsActive = 1 
                                            AND hotelAdd.IsDeleted = 0
                                        GROUP BY 
                                            rt.HotelDetailsId,
                                            hotelDetail.Name,
                                            hotelDetail.ImportantNotes,
                                            hotelDetail.Description,
                                            hotelDetail.Star,
                                            ctry.CountryName,
                                            hotelAdd.City,
                                            img.FileURL,
                                            img.ContentType;

                                        SELECT 
                                            hotel.*, hotel.HotelDetailsId as HotelId, hf.Name, hf.IsPaid, hf.Price
                                        FROM 
                                            #PagedHotels hotel
                                        LEFT JOIN
                                            (
                                                SELECT hf.Id as FacilitiesId, mf.Name, hf.IsPaid, hf.Price, hf.HotelDetailsId 
                                                FROM Hotel.HotelFacilities hf 
                                                JOIN Master.Facilities mf ON hf.FacilitiesId = mf.Id 
                                                WHERE 
                                                    hf.IsProvided = 1 
                                                    AND hf.IsDeleted = 0 
                                                    AND hf.IsActive = 1 
                                                    AND mf.IsActive = 1 
                                                    AND mf.IsDeleted = 0
                                            ) hf 
                                            ON hotel.HotelDetailsId = hf.HotelDetailsId
                                        WHERE 
                                            SNO BETWEEN @StartRow AND @EndRow ';

                                    IF @OrderBy <> ''
                                    BEGIN
                                        SET @sql += ' ORDER BY ' + @OrderBy + ' ' + @IsAsc + '';
                                    END;

                                    SET @sql += '
                                        SELECT COUNT(*) AS TotalCount FROM #PagedHotels;
                                    ';

                                    EXEC sp_executesql @sql,
                                        N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @AdultChildPair dbo.AdultChildPair READONLY, @City VARCHAR(150), @Origin VARCHAR(100), @StartRow INT, @EndRow INT',
                                        @CheckInDate, @CheckOutDate, @Room, @AdultChildPair, @City, @Origin, @StartRow, @EndRow;
                                END
                                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TYPE IF EXISTS dbo.AdultChildPair");
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_SearchHotel]
					                    @CheckInDate DATE,
										@CheckOutDate DATE,
										@Room INT,
										@Adult INT,
										@Child INT,
										@City VARCHAR(150),
										@Origin VARCHAR(100),
										@OrderBy VARCHAR(100),
										@IsAsc VARCHAR(100),
										@StartRow INT,
										@EndRow INT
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
											 DROP TABLE IF EXISTS #PagedHotels;

											CREATE TABLE #PagedHotels(
												SNO INT,
												Amount DECIMAL(18, 2),
												HotelDetailsId UNIQUEIDENTIFIER,
												Name NVARCHAR(255),
												ImportantNotes NVARCHAR(MAX),
												Description NVARCHAR(MAX),
												Star INT,
												CountryName NVARCHAR(255),
												CityName NVARCHAR(255),
												FileURL NVARCHAR(255),
												ContentType NVARCHAR(255)
											);

											WITH HotelImages AS (
												SELECT 
													fm.TargetId,
													fd.FileURL,
													fd.ContentType,
													ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
												FROM 
													Media.FileMapping fm
												JOIN Media.FileDetail fd 
													ON fm.FileDetailId = fd.Id
												JOIN Hotel.HotelDetails hrt
													ON hrt.Id = fm.TargetId
												WHERE 
													fm.IsDeleted = 0 
													AND fd.IsDeleted = 0
											)
											INSERT INTO #PagedHotels (SNO, Amount, HotelDetailsId, Name, ImportantNotes, Description, Star, CountryName, CityName, FileURL, ContentType)
											SELECT 
												ROW_NUMBER() OVER (ORDER BY MIN(rt.Amount) ASC) AS SNO,
												MIN(rt.Amount) as Amount,
												rt.HotelDetailsId,
												hotelDetail.Name,
												hotelDetail.ImportantNotes,
												hotelDetail.Description,
												hotelDetail.Star,
												ctry.CountryName,
												hotelAdd.City,
												@Origin + ''/'' + ISNULL(img.FileURL, ''default.jpg'') AS FileURL,
												img.ContentType
											FROM (SELECT MIN(Amount) as Amount, RatePlanId, HotelDetailsId, BeddingRoomTypeMatrixId FROM ' + @viewName + ' WHERE 
													Date >= @CheckInDate AND Date < @CheckOutDate
													AND Adult = @Adult 
													AND Child = @Child 
													AND Allotments >= @Room
													GROUP BY
													RatePlanId,
													HotelDetailsId,
													BeddingRoomTypeMatrixId
													HAVING 
													COUNT(DISTINCT [Date]) = @Nights) rt
											JOIN Hotel.HotelDetails hotelDetail 
												ON hotelDetail.Id = rt.HotelDetailsId
											JOIN Hotel.HotelAddress hotelAdd 
												ON hotelDetail.Id = hotelAdd.HotelDetailsId
											JOIN Region.Country ctry 
												ON ctry.Id = hotelAdd.CountryId
											LEFT JOIN HotelImages img 
												ON img.TargetId = hotelDetail.Id 
												AND img.rn = 1
											WHERE
												hotelAdd.City LIKE ''%'' + @City + ''%'' 
												AND hotelDetail.IsActive = 1 
												AND hotelDetail.IsDeleted = 0
												AND hotelAdd.IsActive = 1 
												AND hotelAdd.IsDeleted = 0
											GROUP BY 
												rt.HotelDetailsId,
												hotelDetail.Name,
												hotelDetail.ImportantNotes,
												hotelDetail.Description,
												hotelDetail.Star,
												ctry.CountryName,
												hotelAdd.City,
												img.FileURL,
												img.ContentType;


											SELECT 
												hotel.*,hotel.HotelDetailsId as HotelId ,hf.Name,hf.IsPaid,hf.Price
											FROM 
												#PagedHotels hotel
											LEFT JOIN
												(SELECT hf.Id as FacilitiesId,mf.Name,hf.IsPaid,hf.Price,hf.HotelDetailsId FROM Hotel.HotelFacilities hf 
												JOIN Master.Facilities mf on hf.FacilitiesId = mf.Id WHERE 
													hf.IsProvided= 1 
													AND hf.IsDeleted = 0 
													AND hf.IsActive =1 
													AND mf.IsActive =1 
													AND mf.IsDeleted =0) hf 
											ON hotel.HotelDetailsId = hf.HotelDetailsId
											WHERE 
												SNO BETWEEN @StartRow AND @EndRow '

												IF @OrderBy <> ''
												BEGIN
													SET @sql +=' ORDER BY '+ @OrderBy +' '+ @IsAsc +'';
												END;

											SET @sql +=' SELECT 
												COUNT(*) AS TotalCount
											FROM 
												#PagedHotels;
											';

									EXEC sp_executesql @sql,
										 N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @Adult INT, @Child INT, @City VARCHAR(150), @Origin VARCHAR(100), @StartRow INT, @EndRow INT',
										 @CheckInDate, @CheckOutDate, @Room, @Adult, @Child, @City, @Origin, @StartRow, @EndRow;
									END");
        }
    }
}
