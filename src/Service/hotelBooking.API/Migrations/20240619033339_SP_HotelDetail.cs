using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class SP_HotelDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_GetAvailableBeddingRoomType]
												@CheckInDate DATE,
												@CheckOutDate DATE,
												@Room INT,
												@Adult INT,
												@Child INT,
												@HotelId UNIQUEIDENTIFIER
									AS BEGIN
										SET NOCOUNT ON;

										-- Declare a variable for the number of nights
										DECLARE @Nights INT = DATEDIFF(DAY, @CheckInDate, @CheckOutDate) + 1;
		
										WITH FilteredAllotments AS (
													SELECT 
													alt.Allotments,
													alt.RatePlanId,
													alt.BeddingRoomTypeMatrixId, 
													alt.Date
												FROM 
													HotelRate.Allotment alt
												INNER JOIN
													Hotel.BeddingRoomTypeMatrix brtm
													ON brtm.Id = alt.BeddingRoomTypeMatrixId
												INNER JOIN 
													Hotel.InventoryConfiguration ic on alt.BeddingRoomTypeMatrixId = ic.BeddingRoomTypeMatrixId
												WHERE 
													brtm.HotelDetailsId = @HotelId AND
													ic.Adult = @Adult AND ic.Child = @Child 
													AND alt.Allotments >= @Room
													AND alt.Date BETWEEN @CheckInDate AND @CheckOutDate
													AND alt.IsActive = 1 AND alt.IsDeleted=0
													AND brtm.IsActive = 1 AND brtm.IsDeleted=0 AND brtm.IsEnabled = 1
													AND ic.IsActive = 1 AND ic.IsDeleted=0										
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
											)
											Select
											brt.Id,
											Amount,
											brt.[Name], 
											brt.[Description],
											brt.HotelDetailsId,
											brt.HotelRoomTypeId,
											inc.[Name] AS InclusionName,
											inc.[Description] AS InclusionDescription
											FROM HotelRate.Rate rt
											INNER JOIN 
												 FilteredAllotments alt ON rt.RatePlanId = alt.RatePlanId
																		   AND rt.BeddingRoomTypeMatrixId = alt.BeddingRoomTypeMatrixId
																		   AND rt.Date = alt.Date
											INNER JOIN 
												  ValidBeddingTypes vbt ON rt.RatePlanId = vbt.RatePlanId
																		  AND rt.BeddingRoomTypeMatrixId = vbt.BeddingRoomTypeMatrixId
											INNER JOIN 
											   HotelRate.RatePlan  rp   ON  rp.Id = rt.RatePlanId
											INNER JOIN  
											   Hotel.BeddingRoomTypeMatrix brt  ON brt.Id = rt.BeddingRoomTypeMatrixId
											LEFT JOIN 
											   Hotel.Inclusions inc ON inc.BeddingRoomTypeMatrixId = brt.Id
											WHERE
												rp.HotelDetailsId = @HotelId AND
												rt.Date BETWEEN @CheckInDate AND @CheckOutDate
												AND rt.IsActive = 1 AND rt.IsDeleted=0
												AND brt.IsActive = 1 AND brt.IsDeleted=0
											GROUP BY
											brt.Id,
											Amount,
											brt.[Name],
											brt.[Description],
											inc.[Name],
											brt.HotelDetailsId,
											brt.HotelRoomTypeId,
											inc.[Description] 
									END");

            // Indexes for HotelRate.Allotment
            migrationBuilder.Sql("CREATE INDEX IDX_Allotment_BeddingRoomTypeMatrixId ON HotelRate.Allotment (BeddingRoomTypeMatrixId);");
            migrationBuilder.Sql("CREATE INDEX IDX_Allotment_RatePlanId ON HotelRate.Allotment (RatePlanId);");
            migrationBuilder.Sql("CREATE INDEX IDX_Allotment_Date ON HotelRate.Allotment (Date);");

            // Indexes for Hotel.BeddingRoomTypeMatrix
            migrationBuilder.Sql("CREATE INDEX IDX_BeddingRoomTypeMatrix_Id ON Hotel.BeddingRoomTypeMatrix (Id);");

            // Indexes for Hotel.InventoryConfiguration
            migrationBuilder.Sql("CREATE INDEX IDX_InventoryConfiguration_BeddingRoomTypeMatrixId ON Hotel.InventoryConfiguration (BeddingRoomTypeMatrixId);");
            migrationBuilder.Sql("CREATE INDEX IDX_InventoryConfiguration_Adult ON Hotel.InventoryConfiguration (Adult);");
            migrationBuilder.Sql("CREATE INDEX IDX_InventoryConfiguration_Child ON Hotel.InventoryConfiguration (Child);");

            // Indexes for HotelRate.Rate
            migrationBuilder.Sql("CREATE INDEX IDX_Rate_RatePlanId ON HotelRate.Rate (RatePlanId);");
            migrationBuilder.Sql("CREATE INDEX IDX_Rate_BeddingRoomTypeMatrixId ON HotelRate.Rate (BeddingRoomTypeMatrixId);");
            migrationBuilder.Sql("CREATE INDEX IDX_Rate_Date ON HotelRate.Rate (Date);");

            // Indexes for HotelRate.RatePlan
            migrationBuilder.Sql("CREATE INDEX IDX_RatePlan_Id ON HotelRate.RatePlan (Id);");

            // Indexes for Hotel.HotelDetails
            migrationBuilder.Sql("CREATE INDEX IDX_HotelDetails_Id ON Hotel.HotelDetails (Id);");
            migrationBuilder.Sql("CREATE INDEX IDX_HotelDetails_Name ON Hotel.HotelDetails (Name);");


            // Indexes for Hotel.HotelAddress
            migrationBuilder.Sql("CREATE INDEX IDX_HotelAddress_HotelDetailsId ON Hotel.HotelAddress (HotelDetailsId);");
            migrationBuilder.Sql("CREATE INDEX IDX_HotelAddress_CountryId ON Hotel.HotelAddress (CountryId);");
            migrationBuilder.Sql("CREATE INDEX IDX_HotelAddress_StateId ON Hotel.HotelAddress (StateId);");

            // Indexes for Region.Country
            migrationBuilder.Sql("CREATE INDEX IDX_Country_Id ON Region.Country (Id);");

            // Indexes for Region.State
            migrationBuilder.Sql("CREATE INDEX IDX_State_Id ON Region.State (Id);");

            // Indexes for Media.FileMapping
            migrationBuilder.Sql("CREATE INDEX IDX_FileMapping_TargetId ON Media.FileMapping (TargetId);");
            migrationBuilder.Sql("CREATE INDEX IDX_FileMapping_FileDetailId ON Media.FileMapping (FileDetailId);");

            // Indexes for Media.FileDetail
            migrationBuilder.Sql("CREATE INDEX IDX_FileDetail_Id ON Media.FileDetail (Id);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_GetAvailableBeddingRoomType");

            // Drop indexes if necessary
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_Allotment_BeddingRoomTypeMatrixId ON HotelRate.Allotment;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_Allotment_RatePlanId ON HotelRate.Allotment;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_Allotment_Date ON HotelRate.Allotment;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_BeddingRoomTypeMatrix_Id ON Hotel.BeddingRoomTypeMatrix;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_InventoryConfiguration_BeddingRoomTypeMatrixId ON Hotel.InventoryConfiguration;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_InventoryConfiguration_Adult ON Hotel.InventoryConfiguration;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_InventoryConfiguration_Child ON Hotel.InventoryConfiguration;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_Rate_RatePlanId ON HotelRate.Rate;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_Rate_BeddingRoomTypeMatrixId ON HotelRate.Rate;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_Rate_Date ON HotelRate.Rate;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_RatePlan_Id ON HotelRate.RatePlan;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_HotelDetails_Id ON Hotel.HotelDetails;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_HotelDetails_Name ON Hotel.HotelDetails;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_HotelAddress_HotelDetailsId ON Hotel.HotelAddress;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_HotelAddress_CountryId ON Hotel.HotelAddress;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_HotelAddress_StateId ON Hotel.HotelAddress;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_State_Id ON Region.State;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_Country_Id ON Region.Country;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_FileMapping_TargetId ON Media.FileMapping;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_FileMapping_FileDetailId ON Media.FileMapping;");

            migrationBuilder.Sql("DROP INDEX IF EXISTS IDX_FileDetail_Id ON Media.FileDetail;");
        }
    }
}

