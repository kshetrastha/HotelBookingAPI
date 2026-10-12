using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class SP_Updated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
			
			migrationBuilder.Sql(@"
								CREATE OR ALTER PROCEDURE [dbo].[SP_GetHotelDetails]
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
                                            Hotel.HotelDetails parent ON hd.ParentHotelId = parent.Id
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
                                        SELECT TOP 4 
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
                                    END; ");
            migrationBuilder.Sql(@"
                                    CREATE OR ALTER PROCEDURE [dbo].[SP_GetHotelRoomDetails]
                                        @BeddingRoomTypeMatrixId UNIQUEIDENTIFIER,
	                                    @Origin varchar(150)
                                    AS
                                    BEGIN
                                        SET NOCOUNT ON;

                                        -- First query: Retrieve details from Hotel.BeddingRoomTypeMatrix
                                        SELECT 
                                            brtm.Id, 
                                            brtm.HotelRoomTypeId, 
                                            brtm.Name, 
                                            brtm.Description 
                                        FROM 
                                            Hotel.BeddingRoomTypeMatrix brtm 
                                        JOIN 
                                            Hotel.HotelRoomType hrt 
                                        ON 
                                            brtm.HotelRoomTypeId = hrt.Id
                                        WHERE 
                                            brtm.Id = @BeddingRoomTypeMatrixId;

                                        -- Second query: Retrieve room amenities
                                        SELECT 
                                            mra.Name, 
                                            hra.IsPaid, 
                                            hra.Price 
                                        FROM 
                                            Master.RoomAmenities mra 
                                        JOIN 
                                            Hotel.HotelRoomAmenities hra 
                                        ON 
                                            mra.Id = hra.RoomAmenitiesId
                                        JOIN 
                                            Hotel.BeddingRoomTypeMatrix brtm 
                                        ON 
                                            hra.HotelRoomTypeId = brtm.HotelRoomTypeId
                                        WHERE 
                                            hra.IsActive = 1 
                                            AND hra.IsDeleted = 0 
                                            AND hra.IsProvided = 1
                                            AND mra.IsActive = 1 
                                            AND mra.IsDeleted = 0
                                            AND brtm.Id = @BeddingRoomTypeMatrixId;

                                        -- Third query: Retrieve room facilities
                                        SELECT 
                                            mrf.Name, 
                                            hrf.IsPaid, 
                                            hrf.Price 
                                        FROM 
                                            Master.RoomFacilities mrf
                                        JOIN 
                                            Hotel.HotelRoomFacilities hrf 
                                        ON 
                                            mrf.Id = hrf.RoomFacilitiesId
                                        JOIN 
                                            Hotel.BeddingRoomTypeMatrix brtm 
                                        ON 
                                            hrf.HotelRoomTypeId = brtm.HotelRoomTypeId
                                        WHERE 
                                            hrf.IsActive = 1 
                                            AND hrf.IsDeleted = 0 
                                            AND hrf.IsProvided = 1
                                            AND mrf.IsActive = 1 
                                            AND mrf.IsDeleted = 0 
                                            AND brtm.Id = @BeddingRoomTypeMatrixId;

                                        -- Fourth query: Retrieve room attributes
                                        SELECT 
                                            mra.Name, 
                                            hra.Description 
                                        FROM 
                                            Master.RoomAttribute mra 
                                        JOIN 
                                            Hotel.BeddingRoomTypeAttribute hra 
                                        ON 
                                            mra.Id = hra.RoomAttributeId
                                        WHERE 
                                            hra.IsActive = 1 
                                            AND hra.IsDeleted = 0 
                                            AND hra.IsProvided = 1
                                            AND mra.IsActive = 1 
                                            AND mra.IsDeleted = 0
                                            AND hra.BeddingRoomTypeMatrixId = @BeddingRoomTypeMatrixId;

	                                    --Fifth Query
	                                    SELECT 
	                                    rp.Name as PhotoCategory,
	                                    fm.TargetId,
	                                    fd.OriginalName,
	                                    @Origin + '/'+fd.FileURL as FileURL,
	                                    fd.ContentType
                                    FROM 
	                                    Media.FileMapping fm
	                                    JOIN Media.FileDetail fd
	                                    ON fm.FileDetailId = fd.Id
	                                    JOIN Master.RoomPhoto rp on
	                                    rp.Id = fm.FileCategoryId
	                                    JOIN Hotel.BeddingRoomTypeMatrix hrt
	                                    ON hrt.HotelRoomTypeId = fm.TargetId
                                    WHERE 
	                                    fm.IsDeleted = 0 
	                                    AND fd.IsDeleted = 0
	                                    AND hrt.Id = @BeddingRoomTypeMatrixId
                                    END; ");

            migrationBuilder.Sql(@"
									CREATE OR ALTER PROCEDURE [dbo].[SP_Rate_Allotment_View]
										@viewName VARCHAR(50)
										AS
										BEGIN
										SET NOCOUNT ON;
	
										DECLARE @dropViewSQL NVARCHAR(MAX);
										DECLARE @sql NVARCHAR(MAX);

										SET @dropViewSQL ='Drop view '+@viewName+'';

										EXEC sp_executesql @dropViewSQL;

										SET @sql = '
											CREATE VIEW '+ @viewName +' AS
											SELECT 
											rt.Id as RateId,
											alt.Id as AllotmentId,
											alt.RatePlanId,
											rateplan.HotelDetailsId,
											alt.BeddingRoomTypeMatrixId,
											alt.Allotments,
											alt.SharedAllotment,
											ic.Adult,
											ic.Child,
											alt.Date,
											rt.Amount + 
											CASE 
												WHEN rt.IsMarkupPercentage = 1 THEN CAST((rt.Amount * (rt.Markup / 100.0)) AS decimal(18, 2))
												ELSE CAST(rt.Markup AS decimal(18, 2))
											END AS Amount,

											---Surcharge
											s.Id as SurchargeId,
											s.IsChild,
											ms.AccommodationPeriodType,
											ms.AccommodationType,
											COALESCE(
												CASE 
													WHEN s.IsActive = 1 AND s.IsDeleted = 0 AND alt.Date BETWEEN s.StartDate AND s.EndDate AND CHARINDEX(CONVERT(varchar(10), DATEPART(dw, alt.Date)), s.SelectedDays) > 0 THEN
														CASE 
															WHEN s.IsChild = 0 AND s.IsAmountPercentage = 1 THEN CAST((rt.Amount * (s.Amount / 100.0)) AS decimal(18, 2))
															WHEN s.IsChild = 0 THEN CAST(s.Amount AS decimal(18, 2))
															ELSE 0
														END
													ELSE 0
												END, 0) AS AdultSurcharge,
											COALESCE(
												CASE 
													WHEN s.IsActive = 1 AND s.IsDeleted = 0 AND alt.Date BETWEEN s.StartDate AND s.EndDate AND CHARINDEX(CONVERT(varchar(10), DATEPART(dw, alt.Date)), s.SelectedDays) > 0 THEN
														CASE 
															WHEN s.IsChild = 1 AND s.IsAmountPercentage = 1 THEN CAST((rt.Amount * (s.Amount / 100.0)) AS decimal(18, 2))
															WHEN s.IsChild = 1 THEN CAST(s.Amount AS decimal(18, 2))
															ELSE 0
														END
													ELSE 0
												END, 0) AS ChildSurcharge,

											-- Meal Plan
											mealPlan.MealPlanId,
											mealPlan.MealIncluded,
											mealPlan.PaxNo,
											mealPlan.MealAmount,
											mealPlan.MealMarkup,
											mealPlan.MealName,
											mealPlan.ChildMealPlanId,
											mealPlan.ChildMealAmount,
											mealPlan.ChildMealMarkup,
											mealPlan.ChildType,
											mealPlan.FromAge,
											mealPlan.ToAge
										FROM 
											HotelRate.Allotment alt
										JOIN HotelRate.Rate rt
											ON alt.Date = rt.Date AND alt.RatePlanId = rt.RatePlanId AND alt.BeddingRoomTypeMatrixId = rt.BeddingRoomTypeMatrixId
										JOIN HotelRate.RatePlan rateplan 
											ON rateplan.Id = rt.RatePlanId
										JOIN Hotel.BeddingRoomTypeMatrix brtm
											ON brtm.Id = alt.BeddingRoomTypeMatrixId
										JOIN Hotel.InventoryConfiguration ic 
											ON alt.BeddingRoomTypeMatrixId = ic.BeddingRoomTypeMatrixId
	
										------ START SurCharge -----------------------
										LEFT JOIN HotelRate.Surcharge s
											ON s.RatePlanId = alt.RatePlanId AND s.HotelRoomTypeId = brtm.HotelRoomTypeId
										LEFT JOIN Master.SurChargeType ms
											ON s.SurChargeTypeId = ms.Id
										------ END SurCharge -----------------------

										--------START Meal Plan -----------------
										LEFT JOIN 
											(SELECT 
											mp.RateId,
											mp.Id as MealPlanId,
											mp.IsIncluded as MealIncluded, 
											mp.Pax as PaxNo, 
											mp.Charge as MealAmount,
											CASE 
												WHEN mp.IsMarkupPercentage = 1 THEN CAST((mp.Charge* (mp.Markup / 100.0)) AS decimal(18, 2))
												ELSE CAST(mp.Markup AS decimal(18, 2)) 
												END as MealMarkup, 
												mt.Name as MealName, 
												cmp.Id as ChildMealPlanId, 
												cmp.Markup as ChildMealAmount, 
												CASE 
													WHEN cmp.IsMarkupPercentage = 1 THEN CAST((cmp.Charge* (cmp.Markup / 100.0)) AS decimal(18, 2))
													ELSE CAST(cmp.Markup AS decimal(18, 2)) 
												END as ChildMealMarkup, 
												hcf.Name as ChildType, 
												hcf.FromAge, 
												hcf.ToAge 
											FROM HotelRate.MealPlan mp
											INNER JOIN HotelRate.Rate rt
												ON mp.RateId = rt.Id
											INNER JOIN HotelRate.RatePlan rp
												ON rp.Id = rt.RatePlanId
											INNER JOIN Master.MealType mt
												ON mp.MealTypeId = mt.Id
											LEFT JOIN HotelRate.ChildMealPlan cmp
												ON mp.Id= cmp.MealPlanId
											LEFT JOIN 
												(SELECT ccf.*, hc.HotelDetailsId 
													FROM  Hotel.ChildConfig ccf
													INNER JOIN Hotel.HotelConfiguration hc 
													ON ccf.HotelConfigurationId = hc.Id WHERE ccf.IsActive = 1 
													AND ccf.IsDeleted =0 AND hc.IsActive =1 AND hc.IsDeleted =0) AS hcf
												ON cmp.ChildConfigId = hcf.Id AND rp.HotelDetailsId = hcf.HotelDetailsId
											WHERE rp.IsActive =1 AND rp.IsDeleted =0 AND rt.IsActive =1 AND rt.IsDeleted=0
											AND mt.IsActive =1 AND mt.IsDeleted =0 AND mp.IsActive=1 AND mp.IsDeleted=0) as mealPlan
											ON rt.Id = mealPlan.RateId

										--------END Meal Plan -----------------

										WHERE 
											alt.Allotments > 0
											AND alt.Date >= DATEADD(day, -1, CAST(GETDATE() AS date))
											AND alt.IsActive = 1 
											AND alt.IsDeleted = 0
											AND brtm.IsActive = 1 
											AND brtm.IsDeleted = 0 
											AND brtm.IsEnabled = 1
											AND ic.IsActive = 1 
											AND ic.IsDeleted = 0
											AND rt.IsActive = 1 
											AND rt.IsDeleted = 0
											AND rateplan.IsActive = 1
											AND rateplan.IsDeleted = 0;';

									EXEC sp_executesql @sql;

									IF @viewName != 'HotelRatesDetail1'
										EXEC [dbo].[SP_Rate_Allotment_View] @viewName = N'HotelRatesDetail2'

									END");
			migrationBuilder.Sql(@"
									CREATE OR ALTER PROCEDURE [dbo].[SP_RoomConfirmation]
										@CheckInDate DATE,
										@CheckOutDate DATE,
										@Room INT,
										@Adult INT,
										@Child INT,
										@City VARCHAR(150),
										@Origin VARCHAR(100),
										@hotelIds VARCHAR(MAX)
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
												fm.TargetId IN (' + @hotelIds + ') AND
													fm.IsDeleted = 0 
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
											FROM (SELECT MIN(Amount) as Amount, RatePlanId, HotelDetailsId, BeddingRoomTypeMatrixId FROM ' + @viewName + ' WHERE 
													HotelDetailsId IN ('+ @hotelIds +') AND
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
												hotelDetail.IsActive = 1 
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
												img.ContentType;';

									EXEC sp_executesql @sql,
										 N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @Adult INT, @Child INT,@Origin VARCHAR(100)',
										 @CheckInDate, @CheckOutDate, @Room, @Adult, @Child, @Origin;
									END");

			migrationBuilder.Sql(@"
									CREATE OR ALTER PROCEDURE [dbo].[SP_SearchHotel]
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
												SNO BETWEEN @StartRow AND @EndRow
											SELECT 
												COUNT(*) AS TotalCount
											FROM 
												@PagedHotels;
											';

									EXEC sp_executesql @sql,
										 N'@CheckInDate DATE, @CheckOutDate DATE, @Room INT, @Adult INT, @Child INT, @City VARCHAR(150), @Origin VARCHAR(100), @StartRow INT, @EndRow INT',
										 @CheckInDate, @CheckOutDate, @Room, @Adult, @Child, @City, @Origin, @StartRow, @EndRow;
									END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_GetAvailableBeddingRoomType");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_GetHotelDetails");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_GetHotelRoomDetails");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_Rate_Allotment_View");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_RoomConfirmation");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_SearchHotel");
        }
    }
}
