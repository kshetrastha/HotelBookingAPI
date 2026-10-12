using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class HotelSearch_SP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_SearchHotel]
                                    @CheckInDate DATE,
                                    @CheckOutDate DATE,
                                    @Room INT,
                                    @Adult INT,
                                    @Child INT,
                                    @City VARCHAR(150),
                                    @Origin VARCHAR(100),
                                    @StartRow INT,
                                    @EndRow INT
                                AS
                                BEGIN
                                    SET NOCOUNT ON;

                                    -- Declare a variable for the number of nights
                                    DECLARE @Nights INT = DATEDIFF(DAY, @CheckInDate, @CheckOutDate) + 1;

                                    -- Declare a table variable to store intermediate results
                                    DECLARE @PagedHotels TABLE (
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

                                    -- Insert data into the table variable
                                    WITH FilteredAllotments AS (
                                        SELECT 
                                            alt.RatePlanId,
                                            alt.BeddingRoomTypeMatrixId,
                                            alt.Date
                                        FROM 
                                            HotelRate.Allotment alt
                                        JOIN Hotel.BeddingRoomTypeMatrix brtm
                                            ON brtm.Id = alt.BeddingRoomTypeMatrixId
                                        JOIN Hotel.InventoryConfiguration ic 
                                            ON alt.BeddingRoomTypeMatrixId = ic.BeddingRoomTypeMatrixId
                                        WHERE 
                                            ic.Adult = @Adult 
                                            AND ic.Child = @Child 
                                            AND alt.Allotments > @Room
                                            AND alt.Date BETWEEN @CheckInDate AND @CheckOutDate
                                            AND alt.IsActive = 1 
                                            AND alt.IsDeleted = 0
                                            AND brtm.IsActive = 1 
                                            AND brtm.IsDeleted = 0 
                                            AND brtm.IsEnabled = 1
                                            AND ic.IsActive = 1 
                                            AND ic.IsDeleted = 0
                                    ),
                                    ValidBeddingTypes AS (
                                        SELECT
                                            fa.RatePlanId,
                                            fa.BeddingRoomTypeMatrixId
                                        FROM 
                                            FilteredAllotments fa
                                        GROUP BY 
                                            fa.RatePlanId,
                                            fa.BeddingRoomTypeMatrixId
                                        HAVING 
                                            COUNT(DISTINCT fa.Date) = @Nights
                                    ),
                                    HotelImages AS (
                                        SELECT 
                                            fm.TargetId,
                                            fd.FileURL,
                                            fd.ContentType,
                                            ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
                                        FROM 
                                            Media.FileMapping fm
                                        JOIN Media.FileDetail fd 
                                            ON fm.FileDetailId = fd.Id
                                        WHERE 
                                            fm.IsDeleted = 0 
                                            AND fd.IsDeleted = 0
                                    )
                                    INSERT INTO @PagedHotels (SNO, Amount, HotelDetailsId, Name, ImportantNotes, Description, Star, CountryName, CityName, FileURL, ContentType)
                                    SELECT 
                                        ROW_NUMBER() OVER (ORDER BY MIN(rt.Amount) ASC) AS SNO,
                                        MIN(rt.Amount) AS Amount,
                                        rateplan.HotelDetailsId,
                                        hotelDetail.Name,
                                        hotelDetail.ImportantNotes,
                                        hotelDetail.Description,
                                        hotelDetail.Star,
                                        ctry.CountryName,
		                                hotelAdd.City,
                                        @Origin + '/' + ISNULL(img.FileURL, 'default.jpg') AS FileURL,
                                        img.ContentType
                                    FROM 
                                        HotelRate.Rate rt
                                    JOIN FilteredAllotments alt 
                                        ON rt.RatePlanId = alt.RatePlanId
                                        AND rt.BeddingRoomTypeMatrixId = alt.BeddingRoomTypeMatrixId
                                        AND rt.Date = alt.Date
                                    JOIN ValidBeddingTypes vbt 
                                        ON rt.RatePlanId = vbt.RatePlanId
                                        AND rt.BeddingRoomTypeMatrixId = vbt.BeddingRoomTypeMatrixId
                                    JOIN HotelRate.RatePlan rateplan 
                                        ON rateplan.Id = rt.RatePlanId
                                    JOIN Hotel.HotelDetails hotelDetail 
                                        ON hotelDetail.Id = rateplan.HotelDetailsId
                                    JOIN Hotel.HotelAddress hotelAdd 
                                        ON hotelDetail.Id = hotelAdd.HotelDetailsId
                                    JOIN Region.Country ctry 
                                        ON ctry.Id = hotelAdd.CountryId
                                    LEFT JOIN HotelImages img 
                                        ON img.TargetId = hotelDetail.Id 
                                        AND img.rn = 1
                                    WHERE
		                                hotelAdd.City like '%'+@City+'%' AND
                                        rt.Date BETWEEN @CheckInDate AND @CheckOutDate
                                        AND rt.IsActive = 1 
                                        AND rt.IsDeleted = 0
                                        AND rateplan.IsActive = 1 
                                        AND rateplan.IsDeleted = 0
                                        AND hotelDetail.IsActive = 1 
                                        AND hotelDetail.IsDeleted = 0
                                        AND hotelAdd.IsActive = 1 
                                        AND hotelAdd.IsDeleted = 0
                                    GROUP BY 
                                        rateplan.HotelDetailsId,
                                        hotelDetail.Name,
                                        hotelDetail.ImportantNotes,
                                        hotelDetail.Description,
                                        hotelDetail.Star,
                                        ctry.CountryName,
                                        hotelAdd.City,
                                        img.FileURL,
                                        img.ContentType;

                                    -- Select paginated results from the table variable
                                    SELECT 
                                        *
                                    FROM 
                                        @PagedHotels
                                    WHERE 
                                        SNO BETWEEN @StartRow AND @EndRow;

                                    -- Select the total count of results
                                    SELECT 
                                        COUNT(*) AS TotalCount
                                    FROM 
                                        @PagedHotels;
                                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_SearchHotel");
        }
    }
}
