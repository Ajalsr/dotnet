using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PipelineLab.Migrations
{
    /// <inheritdoc />
    public partial class AddUserOrderSummaryProc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql("""
                CREATE PROCEDURE dbo.GetUserOrderSummary
                    @MinTotal DECIMAL(18, 2)
                    AS
                    BEGIN

                        SET NOCOUNT ON;

                        SELECT u.Username, COUNT(o.Id) AS OrderCount, COALESCE(SUM(o.Amount), 0) AS Total
                        FROM Users u
                        LEFT JOIN Orders o ON u.Id = o.UserId
                        GROUP BY u.Id, u.Username
                        HAVING COALESCE(SUM(o.Amount), 0) >= @MinTotal
                        ORDER BY Total DESC;
                    END
            
            """);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql("DROP PROCEDURE dbo.GetUserOrderSummary");

        }
    }
}
