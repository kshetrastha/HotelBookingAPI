using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class PopularDestination : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PopularDestiation",
                schema: "Tour",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Visiting = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CulturalExp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tips = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GettingThere = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Conversion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PopularDestiation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PopularDestiation_Country_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "Region",
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PopularDestiation_State_StateId",
                        column: x => x.StateId,
                        principalSchema: "Region",
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BestVisitTime",
                schema: "Tour",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PopularDestiationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BestVisitTime", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BestVisitTime_PopularDestiation_PopularDestiationId",
                        column: x => x.PopularDestiationId,
                        principalSchema: "Tour",
                        principalTable: "PopularDestiation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LocalWeather",
                schema: "Tour",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartMonth = table.Column<int>(type: "int", nullable: false),
                    StartTemp = table.Column<int>(type: "int", nullable: false),
                    EndMonth = table.Column<int>(type: "int", nullable: false),
                    EndTemp = table.Column<int>(type: "int", nullable: false),
                    PopularDestiationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalWeather", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocalWeather_PopularDestiation_PopularDestiationId",
                        column: x => x.PopularDestiationId,
                        principalSchema: "Tour",
                        principalTable: "PopularDestiation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BestVisitTime_PopularDestiationId",
                schema: "Tour",
                table: "BestVisitTime",
                column: "PopularDestiationId");

            migrationBuilder.CreateIndex(
                name: "IX_LocalWeather_PopularDestiationId",
                schema: "Tour",
                table: "LocalWeather",
                column: "PopularDestiationId");

            migrationBuilder.CreateIndex(
                name: "IX_PopularDestiation_CountryId",
                schema: "Tour",
                table: "PopularDestiation",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_PopularDestiation_StateId",
                schema: "Tour",
                table: "PopularDestiation",
                column: "StateId");

            migrationBuilder.Sql(@"
									CREATE OR ALTER   PROCEDURE [dbo].[SP_SearchHotel]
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

            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_GetHotelDetails]
                                        @HotelId UNIQUEIDENTIFIER,
                                        @Origin VARCHAR(255)
                                    AS
                                    BEGIN
                                        SET NOCOUNT ON;

                                        -- Hotel Details
                                        SELECT 
                                            hd.Id,
                                            hd.Name AS HotelName,
                                            hd.Description,
                                            hd.Star,
                                            hd.EstablishedYear,
                                            hd.ImportantNotes,
                                            hd.HotelStrength,
											hd.Website,
                                            parent.Name AS ParentHotel,
                                            mp.Name AS PropertyType,
                                            country.CountryName,
                                            ha.City AS CityName,
                                            ha.AddressLine1,
                                            ha.AddressLine2,
                                            ha.Zip,
                                            state.Name AS StateName,
                                            country.Alpha2Code,
                                            img.FileURL,
                                            imgCount.TotalImage
                                        FROM 
                                            Hotel.HotelDetails hd
                                        JOIN 
                                            Hotel.HotelAddress ha ON hd.Id = ha.HotelDetailsId
                                        JOIN 
                                            Region.Country country ON ha.CountryId = country.Id
                                        JOIN 
                                            Region.State state ON ha.StateId = state.Id
                                        LEFT JOIN 
                                            Master.HotelChain parent ON hd.HotelChainId = parent.Id
                                        LEFT JOIN 
                                            Master.Property mp ON hd.PropertyId = mp.Id
                                        LEFT JOIN 
                                            (SELECT TOP 1 
                                                TargetId AS HotelId, 
                                                @Origin + '/' + ISNULL(fd.FileURL, 'default.jpg') AS FileURL 
                                             FROM 
                                                Media.FileDetail fd
                                             JOIN 
                                                Media.FileMapping fm ON fd.Id = fm.FileDetailId
                                             JOIN 
                                                Master.PhotoCategory pc ON fm.FileCategoryId = pc.Id
                                             WHERE 
                                                fm.IsActive = 1 AND fm.IsDeleted = 0 
                                                AND pc.IsActive = 1 AND pc.IsDeleted = 0 
                                                AND fd.IsActive = 1 AND fd.IsDeleted = 0 
                                                AND TargetId = @HotelId) img ON hd.Id = img.HotelId
                                        LEFT JOIN 
                                            (SELECT 
                                                COUNT(*) AS TotalImage, 
                                                TargetId AS HotelId 
                                             FROM 
                                                Media.FileDetail fd
                                             JOIN 
                                                Media.FileMapping fm ON fd.Id = fm.FileDetailId
                                             JOIN 
                                                Master.PhotoCategory pc ON fm.FileCategoryId = pc.Id
                                             WHERE 
                                                fm.IsActive = 1 AND fm.IsDeleted = 0 
                                                AND pc.IsActive = 1 AND pc.IsDeleted = 0 
                                                AND fd.IsActive = 1 AND fd.IsDeleted = 0 
                                                AND TargetId = @HotelId 
                                             GROUP BY 
                                                TargetId) imgCount ON hd.Id = imgCount.HotelId
                                        WHERE 
                                            hd.Id = @HotelId;

                                        -- Hotel Images
                                        SELECT 
                                            pc.Name AS PhotoCategory, 
                                            @Origin + '/' + ISNULL(fd.FileURL, 'default.jpg') AS FileURL, 
                                            fd.OriginalName, 
                                            fd.ContentType 
                                        FROM 
                                            Media.FileDetail fd
                                        JOIN 
                                            Media.FileMapping fm ON fd.Id = fm.FileDetailId
                                        JOIN 
                                            Master.PhotoCategory pc ON fm.FileCategoryId = pc.Id
                                        WHERE 
                                            fm.IsActive = 1 AND fm.IsDeleted = 0 
                                            AND pc.IsActive = 1 AND pc.IsDeleted = 0 
                                            AND fd.IsActive = 1 AND fd.IsDeleted = 0 
                                            AND TargetId = @HotelId;

                                        -- Hotel Amenities
                                        SELECT 
                                            ma.Name, 
                                            ha.IsPaid, 
                                            ha.Price 
                                        FROM 
                                            Hotel.HotelAmenities ha 
                                        JOIN 
                                            Master.Amenities ma ON ha.AmenitiesId = ma.Id
                                        WHERE 
                                            ha.IsActive = 1 AND ha.IsDeleted = 0 
                                            AND ma.IsActive = 1 AND ma.IsDeleted = 0 
                                            AND ha.IsProvided = 1 
                                            AND ha.HotelDetailsId = @HotelId;

                                        -- Hotel Facilities
                                        SELECT 
                                            mf.Name, 
                                            hf.IsPaid, 
                                            hf.Price 
                                        FROM 
                                            Hotel.HotelFacilities hf 
                                        JOIN 
                                            Master.Facilities mf ON hf.FacilitiesId = mf.Id
                                        WHERE 
                                            hf.IsActive = 1 AND hf.IsDeleted = 0 
                                            AND mf.IsActive = 1 AND mf.IsDeleted = 0 
                                            AND hf.IsProvided = 1 
                                            AND hf.HotelDetailsId = @HotelId;

		                                    -- Popular Landmark
                                        SELECT
		                                    pl.Type,
                                            pl.Name, 
                                            pl.Distance
                                        FROM 
                                            Hotel.PopularLandmark pl 
                                        WHERE 
                                            pl.IsActive = 1 AND pl.IsDeleted = 0 
                                            AND pl.HotelDetailId = @HotelId;
                                    END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BestVisitTime",
                schema: "Tour");

            migrationBuilder.DropTable(
                name: "LocalWeather",
                schema: "Tour");

            migrationBuilder.DropTable(
                name: "PopularDestiation",
                schema: "Tour");

            migrationBuilder.Sql(@"
									CREATE OR ALTER PROCEDURE [dbo].[SP_SearchHotel]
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
											INSERT INTO @PagedHotels (SNO, Amount, HotelDetailsId, Name, ImportantNotes, Description, Star, CountryName, CityName, FileURL, ContentType)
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
													AND Allotments > @Room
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
												@PagedHotels hotel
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
												@PagedHotels;
											';

									EXEC sp_executesql @sql,
										 N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @Adult INT, @Child INT, @City VARCHAR(150), @Origin VARCHAR(100), @StartRow INT, @EndRow INT',
										 @CheckInDate, @CheckOutDate, @Room, @Adult, @Child, @City, @Origin, @StartRow, @EndRow;
									END");

            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_GetHotelDetails]
                                        @HotelId UNIQUEIDENTIFIER,
                                        @Origin VARCHAR(255)
                                    AS
                                    BEGIN
                                        SET NOCOUNT ON;

                                        -- Hotel Details
                                        SELECT 
                                            hd.Id,
                                            hd.Name AS HotelName,
                                            hd.Description,
                                            hd.Star,
                                            hd.EstablishedYear,
                                            hd.ImportantNotes,
                                            hd.HotelStrength,
                                            parent.Name AS ParentHotel,
                                            mp.Name AS PropertyType,
                                            country.CountryName,
                                            ha.City AS CityName,
                                            ha.AddressLine1,
                                            ha.AddressLine2,
                                            ha.Zip,
                                            state.Name AS StateName,
                                            country.Alpha2Code,
                                            img.FileURL,
                                            imgCount.TotalImage
                                        FROM 
                                            Hotel.HotelDetails hd
                                        JOIN 
                                            Hotel.HotelAddress ha ON hd.Id = ha.HotelDetailsId
                                        JOIN 
                                            Region.Country country ON ha.CountryId = country.Id
                                        JOIN 
                                            Region.State state ON ha.StateId = state.Id
                                        LEFT JOIN 
                                            Master.HotelChain parent ON hd.HotelChainId = parent.Id
                                        LEFT JOIN 
                                            Master.Property mp ON hd.PropertyId = mp.Id
                                        LEFT JOIN 
                                            (SELECT TOP 1 
                                                TargetId AS HotelId, 
                                                @Origin + '/' + ISNULL(fd.FileURL, 'default.jpg') AS FileURL 
                                             FROM 
                                                Media.FileDetail fd
                                             JOIN 
                                                Media.FileMapping fm ON fd.Id = fm.FileDetailId
                                             JOIN 
                                                Master.PhotoCategory pc ON fm.FileCategoryId = pc.Id
                                             WHERE 
                                                fm.IsActive = 1 AND fm.IsDeleted = 0 
                                                AND pc.IsActive = 1 AND pc.IsDeleted = 0 
                                                AND fd.IsActive = 1 AND fd.IsDeleted = 0 
                                                AND TargetId = @HotelId) img ON hd.Id = img.HotelId
                                        LEFT JOIN 
                                            (SELECT 
                                                COUNT(*) AS TotalImage, 
                                                TargetId AS HotelId 
                                             FROM 
                                                Media.FileDetail fd
                                             JOIN 
                                                Media.FileMapping fm ON fd.Id = fm.FileDetailId
                                             JOIN 
                                                Master.PhotoCategory pc ON fm.FileCategoryId = pc.Id
                                             WHERE 
                                                fm.IsActive = 1 AND fm.IsDeleted = 0 
                                                AND pc.IsActive = 1 AND pc.IsDeleted = 0 
                                                AND fd.IsActive = 1 AND fd.IsDeleted = 0 
                                                AND TargetId = @HotelId 
                                             GROUP BY 
                                                TargetId) imgCount ON hd.Id = imgCount.HotelId
                                        WHERE 
                                            hd.Id = @HotelId;

                                        -- Hotel Images
                                        SELECT 
                                            pc.Name AS PhotoCategory, 
                                            @Origin + '/' + ISNULL(fd.FileURL, 'default.jpg') AS FileURL, 
                                            fd.OriginalName, 
                                            fd.ContentType 
                                        FROM 
                                            Media.FileDetail fd
                                        JOIN 
                                            Media.FileMapping fm ON fd.Id = fm.FileDetailId
                                        JOIN 
                                            Master.PhotoCategory pc ON fm.FileCategoryId = pc.Id
                                        WHERE 
                                            fm.IsActive = 1 AND fm.IsDeleted = 0 
                                            AND pc.IsActive = 1 AND pc.IsDeleted = 0 
                                            AND fd.IsActive = 1 AND fd.IsDeleted = 0 
                                            AND TargetId = @HotelId;

                                        -- Hotel Amenities
                                        SELECT 
                                            ma.Name, 
                                            ha.IsPaid, 
                                            ha.Price 
                                        FROM 
                                            Hotel.HotelAmenities ha 
                                        JOIN 
                                            Master.Amenities ma ON ha.AmenitiesId = ma.Id
                                        WHERE 
                                            ha.IsActive = 1 AND ha.IsDeleted = 0 
                                            AND ma.IsActive = 1 AND ma.IsDeleted = 0 
                                            AND ha.IsProvided = 1 
                                            AND ha.HotelDetailsId = @HotelId;

                                        -- Hotel Facilities
                                        SELECT 
                                            mf.Name, 
                                            hf.IsPaid, 
                                            hf.Price 
                                        FROM 
                                            Hotel.HotelFacilities hf 
                                        JOIN 
                                            Master.Facilities mf ON hf.FacilitiesId = mf.Id
                                        WHERE 
                                            hf.IsActive = 1 AND hf.IsDeleted = 0 
                                            AND mf.IsActive = 1 AND mf.IsDeleted = 0 
                                            AND hf.IsProvided = 1 
                                            AND hf.HotelDetailsId = @HotelId;

		                                    -- Popular Landmark
                                        SELECT
		                                    pl.Type,
                                            pl.Name, 
                                            pl.Distance
                                        FROM 
                                            Hotel.PopularLandmark pl 
                                        WHERE 
                                            pl.IsActive = 1 AND pl.IsDeleted = 0 
                                            AND pl.HotelDetailId = @HotelId;
                                    END;");
        }
    }
}
