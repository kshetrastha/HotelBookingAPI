using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class HotelLocation_SP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE [dbo].[SP_HotelAndLocations]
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
                    END;
                    ");

            migrationBuilder.Sql(@"CREATE SCHEMA ALGO");

            migrationBuilder.Sql(@"CREATE FUNCTION [ALGO].[Levenshtein](@s1 NVARCHAR(MAX), @s2 NVARCHAR(MAX))
                            RETURNS INT
                            AS
                            BEGIN
                                DECLARE @s1_len INT, @s2_len INT, @i INT, @j INT, @s1_char CHAR, @c INT, @c_temp INT
                                DECLARE @cv0 VARBINARY(MAX), @cv1 VARBINARY(MAX)

                                SELECT @s1_len = LEN(@s1), @s2_len = LEN(@s2), @cv1 = 0x0000

                                WHILE @j <= @s2_len
                                    SELECT @cv1 = @cv1 + CAST(@j AS BINARY(2)), @j = @j + 1

                                SELECT @i = 1, @j = 1

                                WHILE @i <= @s1_len
                                BEGIN
                                    SELECT @s1_char = SUBSTRING(@s1, @i, 1), @c = @i, @cv0 = CAST(@i AS BINARY(2)), @j = 1
                                    WHILE @j <= @s2_len
                                    BEGIN
                                        SET @c = @c + 1
                                        SET @c_temp = CAST(SUBSTRING(@cv1, @j + @j - 1, 2) AS INT) + CASE WHEN @s1_char = SUBSTRING(@s2, @j, 1) THEN 0 ELSE 1 END
                                        IF @c > @c_temp SET @c = @c_temp
                                        SET @c_temp = CAST(SUBSTRING(@cv1, @j + @j + 1, 2) AS INT) + 1
                                        IF @c > @c_temp SET @c = @c_temp
                                        SELECT @cv0 = @cv0 + CAST(@c AS BINARY(2)), @j = @j + 1
                                    END
                                    SELECT @cv1 = @cv0, @i = @i + 1
                                END

                                RETURN CASE WHEN @c > 255 THEN 255 ELSE @c END
                            END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS SP_HotelAndLocations");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS [ALGO].[Levenshtein]");
            migrationBuilder.Sql(@"DROP SCHEMA ALGO");
        }
    }

}
