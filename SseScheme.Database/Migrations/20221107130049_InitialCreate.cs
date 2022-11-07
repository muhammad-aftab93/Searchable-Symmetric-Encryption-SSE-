using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SseScheme.Database.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SseCspKeywords",
                columns: table => new
                {
                    CspKeywordsId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CspKeywordsAddress = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CspKeywordValue = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SseCspKeywords", x => x.CspKeywordsId);
                });

            migrationBuilder.CreateTable(
                name: "SseKeywords",
                columns: table => new
                {
                    SseKeywordsId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SseKeyword = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    SseKeywordNumFiles = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    SseKeywordNumSearch = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SseKeywords", x => x.SseKeywordsId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SseCspKeywords");

            migrationBuilder.DropTable(
                name: "SseKeywords");
        }
    }
}
