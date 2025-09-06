using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebIndexer.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Seed_WebSite_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Websites",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Url = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    FaviconUrl = table.Column<string>(type: "text", nullable: false),
                    PageCount = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    UpdatedBy = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Websites", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Websites",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DeletedAt", "Description", "FaviconUrl", "PageCount", "Title", "UpdatedAt", "UpdatedBy", "Url" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", null, "Apple Inc. is an American multinational technology company that specializes in consumer electronics, computer software, and online services.", "https://www.apple.com/favicon.ico", 60000000L, "Apple", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mayor", "https://www.apple.com" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", null, "At Microsoft, our mission is to empower every person and every organization on the planet to achieve more.", "https://www.microsoft.com/favicon.ico", 75000000L, "Microsoft", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mayor", "https://www.microsoft.com" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", null, "Stack Overflow is the largest, most trusted online community for developers to learn, share their programming knowledge, and build their careers.", "https://stackoverflow.com/favicon.ico", 25000000L, "Stack Overflow", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mayor", "https://www.stackoverflow.com" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", null, "GitHub is where over 100 million developers shape the future of software, together.", "https://github.com/favicon.ico", 50000000L, "GitHub", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mayor", "https://www.github.com" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", null, "Search the world's information, including webpages, images, videos and more.", "https://www.google.com/favicon.ico", 1000000000L, "Google", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mayor", "https://www.google.com" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Websites_IsDeleted",
                table: "Websites",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Websites_Url",
                table: "Websites",
                column: "Url",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Websites");
        }
    }
}
