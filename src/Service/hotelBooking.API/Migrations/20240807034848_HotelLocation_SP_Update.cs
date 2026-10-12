using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class HotelLocation_SP_Update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    ALTER PROCEDURE [dbo].[SP_HotelAndLocations]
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
                    END;
                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    ALTER PROCEDURE [dbo].[SP_HotelAndLocations]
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
                        WHERE ha.City LIKE '%' + @SearchKey + '%' OR CountryName LIKE '%' + @SearchKey + '%'

                        -- Insert Hotel details into the temporary table
                        INSERT INTO #TEMPHOTELANDLOCATION (CityName, HotelId, Name)
                        SELECT DISTINCT NULL, ha.HotelDetailsId AS HotelId, hd.Name + ', ' + ctry.Alpha2Code AS Name
                        FROM Hotel.HotelAddress ha
                        INNER JOIN Hotel.HotelDetails hd ON ha.HotelDetailsId = hd.Id
                        INNER JOIN Region.Country ctry ON ha.CountryId = ctry.Id
                        WHERE hd.Name LIKE '%' + @SearchKey + '%' OR CountryName LIKE '%' + @SearchKey + '%'

                        -- Select from temporary table with Levenshtein distance
                        SELECT *, ALGO.Levenshtein(Name, @SearchKey) AS Distance
                        FROM #TEMPHOTELANDLOCATION
                        ORDER BY Distance, Name DESC;

                        -- Drop temporary table
                        DROP TABLE #TEMPHOTELANDLOCATION;
                    END;");
        }
    }
}
