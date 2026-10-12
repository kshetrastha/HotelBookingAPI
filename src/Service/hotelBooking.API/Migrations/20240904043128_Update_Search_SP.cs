using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class Update_Search_SP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
								CREATE OR ALTER PROCEDURE [dbo].[SP_HotelAndLocations]
                        @SearchKey VARCHAR(150)
                    AS
                    BEGIN
                        -- Create temporary table to store results
                        CREATE TABLE #TEMPHOTELANDLOCATION(
                            CityName VARCHAR(500) NULL,
                            HotelId UNIQUEIDENTIFIER NULL,
                            Name VARCHAR(500) NOT NULL
                        );

                        -- Insert CityName and CityId into the temporary table
                        INSERT INTO #TEMPHOTELANDLOCATION (CityName, HotelId, Name)
                        SELECT DISTINCT ha.City, NULL AS HotelId, ha.City + ', ' + ctry.Alpha2Code AS Name
                        FROM Hotel.HotelAddress ha
                        INNER JOIN Region.Country ctry ON ha.CountryId = ctry.Id
						LEFT JOIN HotelRate.RatePlan rp on ha.HotelDetailsId = rp.HotelDetailsId
                        WHERE ha.City LIKE '%' + @SearchKey + '%' OR CountryName LIKE '%' + @SearchKey + '%'
						AND rp.Id is not null

                        -- Insert Hotel details into the temporary table
                        INSERT INTO #TEMPHOTELANDLOCATION (CityName, HotelId, Name)
                        SELECT DISTINCT NULL, ha.HotelDetailsId AS HotelId, hd.Name + ', ' + ctry.Alpha2Code AS Name
                        FROM Hotel.HotelAddress ha
                        INNER JOIN Hotel.HotelDetails hd ON ha.HotelDetailsId = hd.Id
                        INNER JOIN Region.Country ctry ON ha.CountryId = ctry.Id
						LEFT JOIN HotelRate.RatePlan rp on ha.HotelDetailsId = rp.HotelDetailsId
                        WHERE hd.IsActive=1 AND hd.IsDeleted=0 AND hd.Name LIKE '%' + @SearchKey + '%' OR CountryName LIKE '%' + @SearchKey + '%'
						AND rp.Id is not null

                        -- Select from temporary table with Levenshtein distance
                        SELECT *, ALGO.Levenshtein(Name, @SearchKey) AS Distance
                        FROM #TEMPHOTELANDLOCATION
                        ORDER BY Distance, Name DESC;

                        -- Drop temporary table
                        DROP TABLE #TEMPHOTELANDLOCATION;
                    END;");
            
            migrationBuilder.Sql(@"
								CREATE OR ALTER PROC  [dbo].[SP_GetAvailableBeddingRoomType]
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
											Amount,
											brt.Id as BeddingRoomTypeMatrixId,
											fac.Name,
											fac.IsPaid,
											fac.Price
											FROM (SELECT Amount as Amount, 
											RatePlanId,
											HotelDetailsId, 
											BeddingRoomTypeMatrixId 
											FROM ' + @viewName + ' WHERE 
												Date >= @CheckInDate AND Date < @CheckOutDate
												AND Adult = @Adult 
												AND Child = @Child 
												AND Allotments >= @Room
												GROUP BY
												Amount,
												RatePlanId,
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
											LEFT JOIN RoomImages img 
												ON img.TargetId = brt.HotelRoomTypeId
												AND img.rn = 1
											WHERE
												rt.HotelDetailsId = @HotelId
												AND brt.IsActive = 1 AND brt.IsDeleted=0
											GROUP BY
											brt.Id,
											Amount,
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
            migrationBuilder.Sql(@"
								PROCEDURE [dbo].[SP_HotelAndLocations]
                        @SearchKey VARCHAR(150)
                    AS
                    BEGIN
                        -- Create temporary table to store results
                        CREATE TABLE #TEMPHOTELANDLOCATION(
                            CityName VARCHAR(500) NULL,
                            HotelId UNIQUEIDENTIFIER NULL,
                            Name VARCHAR(500) NOT NULL
                        );

                        -- Insert CityName and CityId into the temporary table
                        INSERT INTO #TEMPHOTELANDLOCATION (CityName, HotelId, Name)
                        SELECT DISTINCT ha.City, NULL AS HotelId, ha.City + ', ' + ctry.Alpha2Code AS Name
                        FROM Hotel.HotelAddress ha
                        INNER JOIN Region.Country ctry ON ha.CountryId = ctry.Id
						LEFT JOIN HotelRate.RatePlan rp on ha.HotelDetailsId = rp.HotelDetailsId
                        WHERE ha.City LIKE '%' + @SearchKey + '%' OR CountryName LIKE '%' + @SearchKey + '%'
						AND rp.Id is not null

                        -- Insert Hotel details into the temporary table
                        INSERT INTO #TEMPHOTELANDLOCATION (CityName, HotelId, Name)
                        SELECT DISTINCT NULL, ha.HotelDetailsId AS HotelId, hd.Name + ', ' + ctry.Alpha2Code AS Name
                        FROM Hotel.HotelAddress ha
                        INNER JOIN Hotel.HotelDetails hd ON ha.HotelDetailsId = hd.Id
                        INNER JOIN Region.Country ctry ON ha.CountryId = ctry.Id
						LEFT JOIN HotelRate.RatePlan rp on ha.HotelDetailsId = rp.HotelDetailsId
                        WHERE hd.Name LIKE '%' + @SearchKey + '%' OR CountryName LIKE '%' + @SearchKey + '%'
						AND rp.Id is not null

                        -- Select from temporary table with Levenshtein distance
                        SELECT *, ALGO.Levenshtein(Name, @SearchKey) AS Distance
                        FROM #TEMPHOTELANDLOCATION
                        ORDER BY Distance, Name DESC;

                        -- Drop temporary table
                        DROP TABLE #TEMPHOTELANDLOCATION;
                    END;");

            migrationBuilder.Sql(@"
								CREATE OR ALTER PROC  [dbo].[SP_GetAvailableBeddingRoomType]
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
											Amount,
											brt.Id as BeddingRoomTypeMatrixId,
											fac.Name,
											fac.IsPaid,
											fac.Price
											FROM (SELECT SUM(Amount) as Amount, 
											RatePlanId,
											HotelDetailsId, 
											BeddingRoomTypeMatrixId 
											FROM ' + @viewName + ' WHERE 
												Date >= @CheckInDate AND Date < @CheckOutDate
												AND Adult = @Adult 
												AND Child = @Child 
												AND Allotments > @Room
												GROUP BY
												RatePlanId,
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
											LEFT JOIN RoomImages img 
												ON img.TargetId = brt.HotelRoomTypeId
												AND img.rn = 1
											WHERE
												rt.HotelDetailsId = @HotelId
												AND brt.IsActive = 1 AND brt.IsDeleted=0
											GROUP BY
											brt.Id,
											Amount,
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
											img.FileURL,
											img.ContentType;'

									EXEC sp_executesql @sql,
									 N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @Adult INT, @Child INT, @Origin VARCHAR(100),@HotelId UNIQUEIDENTIFIER',
									 @CheckInDate, @CheckOutDate, @Room, @Adult, @Child,  @Origin,@HotelId;

								END");
        }
    }
}
