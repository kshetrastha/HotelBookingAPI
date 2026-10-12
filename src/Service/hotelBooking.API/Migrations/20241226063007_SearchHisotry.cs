using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class SearchHisotry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SearchHistory",
                schema: "Client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Keyword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HotelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CheckInDate = table.Column<DateTime>(type: "date", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "date", nullable: false),
                    Room = table.Column<int>(type: "int", nullable: false),
                    Adult = table.Column<int>(type: "int", nullable: false),
                    Child = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchHistory", x => x.Id);
                });

            migrationBuilder.Sql(@"
                    ALTER   PROCEDURE [dbo].[SP_HotelAndLocations]
                        @SearchKey VARCHAR(150),
						@UserId UNIQUEIDENTIFIER NULL

                    AS
                    BEGIN
                        -- Create temporary table to store results
                        CREATE TABLE #TEMPHOTELANDLOCATION(
                            CityName VARCHAR(500) NULL,
                            HotelId UNIQUEIDENTIFIER NULL,
                            Name VARCHAR(500) NOT NULL,
							IsSearched bit NOT NULL,
                        );

                        -- Insert CityName and CityId into the temporary table
                        INSERT INTO #TEMPHOTELANDLOCATION (CityName, HotelId, Name,IsSearched)
                        SELECT DISTINCT ha.City, NULL AS HotelId, ha.City + ', ' + ctry.Alpha2Code AS Name, 0
                        FROM Hotel.HotelAddress ha
                        INNER JOIN Region.Country ctry ON ha.CountryId = ctry.Id
						LEFT JOIN HotelRate.RatePlan rp on ha.HotelDetailsId = rp.HotelDetailsId
                        WHERE ha.City LIKE '%' + @SearchKey + '%' OR CountryName LIKE '%' + @SearchKey + '%'
						AND rp.Id is not null OR @SearchKey IS NULL

                        -- Insert Hotel details into the temporary table
                        INSERT INTO #TEMPHOTELANDLOCATION (CityName, HotelId, Name,IsSearched)
                        SELECT DISTINCT NULL, ha.HotelDetailsId AS HotelId, hd.Name + ', ' + ctry.Alpha2Code AS Name,0
                        FROM Hotel.HotelAddress ha
                        INNER JOIN Hotel.HotelDetails hd ON ha.HotelDetailsId = hd.Id
                        INNER JOIN Region.Country ctry ON ha.CountryId = ctry.Id
						LEFT JOIN HotelRate.RatePlan rp on ha.HotelDetailsId = rp.HotelDetailsId
                        WHERE hd.IsActive=1 AND hd.IsDeleted=0 AND hd.Name LIKE '%' + @SearchKey + '%' OR CountryName LIKE '%' + @SearchKey + '%'
						AND rp.Id is not null OR @SearchKey IS NULL

						INSERT INTO #TEMPHOTELANDLOCATION (CityName, HotelId, Name,IsSearched)
						SELECT DISTINCT
							CASE 
								WHEN hk.HotelId IS NULL THEN hk.Keyword 
								ELSE NULL 
							END AS CityName,
							hk.HotelId, 
							hk.Keyword AS Name,
							1 AS IsSearched 
						FROM Client.SearchHistory hk WHERE (hk.Keyword like '%' + @SearchKey + '%' OR @SearchKey IS NULL)
						AND hk.UserId = @UserId;

                        -- Select from temporary table with Levenshtein distance
                        SELECT *, ALGO.Levenshtein(Name, @SearchKey) AS Distance
                        FROM #TEMPHOTELANDLOCATION
                        ORDER BY Distance,IsSearched, Name DESC;

                        -- Drop temporary table
                        DROP TABLE #TEMPHOTELANDLOCATION;
                    END;

                ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SearchHistory",
                schema: "Client");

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
    }
}
