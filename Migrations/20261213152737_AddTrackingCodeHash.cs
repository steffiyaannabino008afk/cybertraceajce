using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CYBERTRACE.Migrations
{
    /// <inheritdoc />
    public partial class AddTrackingCodeHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TrackingCodeHash",
                table: "CyberReports",
                type: "TEXT",
                maxLength: 64,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TrackingCodeHash",
                table: "CyberReports");
        }
    }
}
