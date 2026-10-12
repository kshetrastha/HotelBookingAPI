using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class SP_GetHotelDetails_Update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                                        SELECT pc.Name AS PhotoCategory, 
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
