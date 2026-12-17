using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CYBERTRACE.Migrations
{
    /// <inheritdoc />
    public partial class AddReportReviewStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CurrentReviewStatus",
                table: "CyberReports",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdatedAtUtc",
                table: "CyberReports",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CyberReportStatusHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CyberReportId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    PublicNote = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ChangedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CyberReportStatusHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CyberReportStatusHistories_CyberReports_CyberReportId",
                        column: x => x.CyberReportId,
                        principalTable: "CyberReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CyberReportStatusHistories_CyberReportId",
                table: "CyberReportStatusHistories",
                column: "CyberReportId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CyberReportStatusHistories");

            migrationBuilder.DropColumn(
                name: "CurrentReviewStatus",
                table: "CyberReports");

            migrationBuilder.DropColumn(
                name: "LastUpdatedAtUtc",
                table: "CyberReports");
        }
    }
}
