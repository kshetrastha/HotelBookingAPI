using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class SP_Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "HotelRoomNumberId",
                schema: "Booking",
                table: "SelectedRoomDetail",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "Adult",
                schema: "Booking",
                table: "SelectedRoomDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Child",
                schema: "Booking",
                table: "SelectedRoomDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RoomNumber",
                schema: "Booking",
                table: "SelectedRoomDetail",
                type: "int",
                nullable: false,
                defaultValue: 0);

            //migrationBuilder.Sql(@"CREATE OR ALTER TYPE [dbo].[AdultChildPair] AS TABLE
            //                        (
            //                            Adult INT,
            //                            Child INT
            //                        );");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'dbo.SP_SearchHotel', N'P') IS NOT NULL
                                        DROP PROCEDURE dbo.SP_SearchHotel;
                                ");

            migrationBuilder.Sql(@"IF TYPE_ID(N'dbo.AdultChildPair') IS NOT NULL
                                DROP TYPE [dbo].[AdultChildPair];
                                GO

                                CREATE TYPE [dbo].[AdultChildPair] AS TABLE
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
									SET @CheckInDate = CONVERT(DATE, @CheckInDate);
									SET @CheckOutDate = CONVERT(DATE, @CheckOutDate);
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
                                END");

            migrationBuilder.Sql(@"CREATE OR ALTER PROC [dbo].[SP_GetAvailableBeddingRoomType]
                                        @CheckInDate DATE,                           -- Required check-in date
                                        @CheckOutDate DATE,                          -- Required check-out date
                                        @Room INT,                                   -- Total number of rooms requested
                                        @AdultChildPair dbo.AdultChildPair READONLY, -- TVP: list of adult/child pairs
                                        @Origin VARCHAR(100),                        -- URL origin for building file paths
                                        @HotelId UNIQUEIDENTIFIER                    -- Hotel ID for which to get room types
                                    AS
                                    BEGIN
                                        SET NOCOUNT ON;
	                                    SET @CheckInDate = CONVERT(DATE, @CheckInDate);
	                                    SET @CheckOutDate = CONVERT(DATE, @CheckOutDate);
                                        -- Dynamic SQL variables
                                        DECLARE @sql NVARCHAR(MAX);
                                        DECLARE @viewName VARCHAR(50);

                                        -- Pick the appropriate rates view (some systems switch views dynamically)
                                        IF EXISTS (SELECT 1 FROM sys.views WHERE name = 'HotelRatesDetail1' AND schema_id = SCHEMA_ID('dbo'))
                                        BEGIN
                                            SET @viewName = 'HotelRatesDetail1';
                                        END
                                        ELSE
                                        BEGIN
                                            SET @viewName = 'HotelRatesDetail2';
                                        END

                                        -- Build the dynamic SQL
                                        SET @sql = '
                                            -- Calculate length of stay
                                            DECLARE @Nights INT = DATEDIFF(DAY, @CheckInDate, @CheckOutDate);

                                            -- Get main room images (first image per room type)
                                            WITH RoomImages AS (
                                                SELECT 
                                                    fm.TargetId,
                                                    fd.FileURL,
                                                    fd.ContentType,
                                                    ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
                                                FROM 
                                                    Media.FileMapping fm
                                                    JOIN Media.FileDetail fd ON fm.FileDetailId = fd.Id
                                                    JOIN Hotel.HotelRoomType hrt ON hrt.Id = fm.TargetId
                                                WHERE 
                                                    fm.IsDeleted = 0 AND fd.IsDeleted = 0
                                            )

                                            -- Main query to get bedding room types available for the selected dates & PAX
                                            SELECT
                                                brt.Id,
                                                brt.[Name],
                                                brt.[Description],
                                                brt.HotelDetailsId,
                                                brt.HotelRoomTypeId,
                                                -- Prepend Origin for correct image URL
                                                @Origin + ''/'' + ISNULL(img.FileURL, ''default.jpg'') AS FileURL,
                                                img.ContentType,
                                                rt.RatePlanId,
                                                brt.MaxAdultOccupancy,
                                                brt.MaxChildOccupancy,
                                                rt.Amount,
                                                rt.Allotments,
                                                brt.Id AS BeddingRoomTypeMatrixId,
                                                fac.Name,
                                                fac.IsPaid,
                                                fac.Price,
                                                hc.Id AS CancellationId,
                                                hc.NoticeValue,
                                                hc.NoticeType,
                                                hc.PenaltyType,
                                                hc.NumberOfNight,
                                                hc.Amount AS PenaltyAmount,
                                                hc.IsAmountPercentage,
                                                hc.SelectedDays,
                                                hc.Priority
                                            FROM (
                                                -- Aggregate rates data for the given dates & PAX
                                                SELECT 
                                                    SUM(Amount) AS Amount,
                                                    Allotments,
                                                    RatePlanId,
                                                    HotelDetailsId,
                                                    BeddingRoomTypeMatrixId
                                                FROM (
                                                    SELECT 
                                                        Date,
                                                        Amount,
                                                        Allotments,
                                                        RatePlanId,
                                                        HotelDetailsId,
                                                        BeddingRoomTypeMatrixId
                                                    FROM ' + @viewName + '
                                                        -- ✅ Match ANY row in the TVP
                                                        INNER JOIN @AdultChildPair p
                                                        ON p.Adult = ' + @viewName + '.Adult AND p.Child = ' + @viewName + '.Child
                                                        -- Enough allotments for required rooms
														WHERE 
                                                        Date >= @CheckInDate AND Date < @CheckOutDate
                                                        AND Allotments >= @Room
                                                    GROUP BY Date, Amount, Allotments, RatePlanId, HotelDetailsId, BeddingRoomTypeMatrixId
                                                ) grData
                                                GROUP BY RatePlanId, Allotments, HotelDetailsId, BeddingRoomTypeMatrixId
                                                -- Only if full stay is available for ALL dates
                                                HAVING COUNT(DISTINCT [Date]) = @Nights
                                            ) rt

                                            -- Join bedding room matrix details
                                            INNER JOIN Hotel.BeddingRoomTypeMatrix brt ON brt.Id = rt.BeddingRoomTypeMatrixId

                                            -- Join room facilities
                                            LEFT JOIN (
                                                SELECT 
                                                    mrf.Name, 
                                                    hrf.IsPaid,
                                                    hrf.Price, 
                                                    hrf.HotelRoomTypeId 
                                                FROM Hotel.HotelRoomFacilities hrf
                                                INNER JOIN Master.RoomFacilities mrf ON hrf.RoomFacilitiesId = mrf.Id
                                                WHERE 
                                                    mrf.IsActive = 1 AND mrf.IsDeleted = 0 
                                                    AND hrf.IsActive = 1 AND hrf.IsDeleted = 0 
                                                    AND hrf.IsProvided = 1
                                            ) fac ON brt.HotelRoomTypeId = fac.HotelRoomTypeId

                                            -- Join any valid cancellation policies for the stay dates
                                            LEFT JOIN (
                                                SELECT * 
                                                FROM HotelRate.Cancellation
                                                WHERE StartDate <= @CheckInDate AND EndDate >= @CheckOutDate
                                            ) hc ON hc.RatePlanId = rt.RatePlanId AND brt.HotelRoomTypeId = hc.HotelRoomTypeId

                                            -- Join first image per room type
                                            LEFT JOIN RoomImages img 
                                                ON img.TargetId = brt.HotelRoomTypeId AND img.rn = 1

                                            -- Only active & not deleted
                                            WHERE
                                                rt.HotelDetailsId = @HotelId
                                                AND brt.IsActive = 1 
                                                AND brt.IsDeleted = 0

                                            -- Group final output for uniqueness
                                            GROUP BY
                                                brt.Id,
                                                rt.Amount,
                                                rt.Allotments,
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

                                        -- Execute the dynamic SQL with the TVP included
                                        EXEC sp_executesql @sql,
                                            N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @AdultChildPair dbo.AdultChildPair READONLY, @Origin VARCHAR(100), @HotelId UNIQUEIDENTIFIER',
                                            @CheckInDate, @CheckOutDate, @Room, @AdultChildPair, @Origin, @HotelId;
                                    END");

            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_RoomConfirmation]
                                        @CheckInDate DATE,
                                        @CheckOutDate DATE,
                                        @Room INT,
                                        @AdultChildPair dbo.AdultChildPair READONLY, --  Use TVP instead of single @Adult/@Child
                                        @City VARCHAR(150),
                                        @Origin VARCHAR(100),
                                        @hotelIds VARCHAR(MAX)
                                    AS
                                    BEGIN
                                        SET NOCOUNT ON;
	                                    SET @CheckInDate = CONVERT(DATE, @CheckInDate);
	                                    SET @CheckOutDate = CONVERT(DATE, @CheckOutDate);
                                        DECLARE @sql NVARCHAR(MAX);
                                        DECLARE @viewName VARCHAR(50);

                                        --  Determine which view to use dynamically
                                        IF EXISTS (SELECT 1 FROM sys.views WHERE name = 'HotelRatesDetail1' AND schema_id = SCHEMA_ID('dbo'))
                                            SET @viewName = 'HotelRatesDetail1';
                                        ELSE
                                            SET @viewName = 'HotelRatesDetail2';

                                        --  Construct dynamic SQL
                                        SET @sql = '
                                            DECLARE @Nights INT = DATEDIFF(DAY, @CheckInDate, @CheckOutDate);

                                            WITH HotelImages AS (
                                                SELECT 
                                                    fm.TargetId,
                                                    fd.FileURL,
                                                    fd.ContentType,
                                                    ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
                                                FROM 
                                                    Media.FileMapping fm
                                                JOIN Media.FileDetail fd ON fm.FileDetailId = fd.Id
                                                JOIN Hotel.HotelDetails hrt ON hrt.Id = fm.TargetId
                                                WHERE 
                                                    fm.TargetId IN (' + @hotelIds + ')
                                                    AND fm.IsDeleted = 0 
                                                    AND fd.IsDeleted = 0
                                            )

                                            SELECT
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
                                                SELECT 
                                                    MIN(Amount) as Amount,
                                                    RatePlanId,
                                                    HotelDetailsId,
                                                    BeddingRoomTypeMatrixId
                                                FROM ' + @viewName + '
                                                WHERE 
                                                    HotelDetailsId IN (' + @hotelIds + ')
                                                    AND Date >= @CheckInDate AND Date < @CheckOutDate
                                                    AND EXISTS (
                                                        SELECT 1 FROM @AdultChildPair p 
                                                        WHERE p.Adult = Adult AND p.Child = Child
                                                    )
                                                    AND Allotments >= @Room
                                                GROUP BY
                                                    RatePlanId,
                                                    HotelDetailsId,
                                                    BeddingRoomTypeMatrixId
                                                HAVING 
                                                    COUNT(DISTINCT [Date]) = @Nights
                                            ) rt
                                            JOIN Hotel.HotelDetails hotelDetail ON hotelDetail.Id = rt.HotelDetailsId
                                            JOIN Hotel.HotelAddress hotelAdd ON hotelDetail.Id = hotelAdd.HotelDetailsId
                                            JOIN Region.Country ctry ON ctry.Id = hotelAdd.CountryId
                                            LEFT JOIN HotelImages img ON img.TargetId = hotelDetail.Id AND img.rn = 1
                                            WHERE
                                                hotelDetail.IsActive = 1 AND hotelDetail.IsDeleted = 0
                                                AND hotelAdd.IsActive = 1 AND hotelAdd.IsDeleted = 0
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
                                        '

                                        --  Run dynamic SQL with TVP passed as parameter
                                        EXEC sp_executesql @sql,
                                            N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @AdultChildPair dbo.AdultChildPair READONLY, @Origin VARCHAR(100)',
                                            @CheckInDate, @CheckOutDate, @Room, @AdultChildPair, @Origin;
                                    END
                                    ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adult",
                schema: "Booking",
                table: "SelectedRoomDetail");

            migrationBuilder.DropColumn(
                name: "Child",
                schema: "Booking",
                table: "SelectedRoomDetail");

            migrationBuilder.DropColumn(
                name: "RoomNumber",
                schema: "Booking",
                table: "SelectedRoomDetail");

            migrationBuilder.AlterColumn<Guid>(
                name: "HotelRoomNumberId",
                schema: "Booking",
                table: "SelectedRoomDetail",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}
