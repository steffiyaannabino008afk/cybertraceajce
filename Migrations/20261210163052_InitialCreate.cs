using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CYBERTRACE.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CyberReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ReferenceNumber = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    ReportMethod = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    ContactName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    ContactEmail = table.Column<string>(type: "TEXT", maxLength: 160, nullable: true),
                    ContactPhone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    ReportSubject = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    SubjectRelationship = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SubjectContextNote = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CommunityGroupName = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    CommunityAffectedCount = table.Column<int>(type: "INTEGER", nullable: true),
                    SelectedCategoriesJson = table.Column<string>(type: "TEXT", nullable: false),
                    IncidentDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    DateUnknown = table.Column<bool>(type: "INTEGER", nullable: false),
                    IncidentTime = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    TimeZone = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    ApproximateDateTimeNote = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    PlatformOption = table.Column<string>(type: "TEXT", maxLength: 80, nullable: true),
                    PlatformOtherName = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                    PlatformUnknown = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccountType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    AccountIdentifier = table.Column<string>(type: "TEXT", maxLength: 160, nullable: true),
                    IncidentDescription = table.Column<string>(type: "TEXT", maxLength: 8000, nullable: false),
                    CategoryDetailsJson = table.Column<string>(type: "TEXT", nullable: true),
                    SelectedImpactsJson = table.Column<string>(type: "TEXT", nullable: false),
                    IncidentCurrentStatus = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    OtherPeopleAffected = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    SelectedActionsTakenJson = table.Column<string>(type: "TEXT", nullable: false),
                    ActionsTakenDetails = table.Column<string>(type: "TEXT", maxLength: 1500, nullable: true),
                    ReportedElsewhere = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    PreviousReportDetails = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    AdditionalInformation = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    EvidenceReasonIfNone = table.Column<string>(type: "TEXT", maxLength: 80, nullable: true),
                    ConfirmAccuracy = table.Column<bool>(type: "INTEGER", nullable: false),
                    SubmittedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CyberReports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReportEvidence",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CyberReportId = table.Column<int>(type: "INTEGER", nullable: false),
                    OriginalFileName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    StoredFileName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    FileSizeBytes = table.Column<long>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Sha256Hash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    UploadedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportEvidence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportEvidence_CyberReports_CyberReportId",
                        column: x => x.CyberReportId,
                        principalTable: "CyberReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportTimelineEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CyberReportId = table.Column<int>(type: "INTEGER", nullable: false),
                    EventDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    ApproximateTime = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportTimelineEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportTimelineEntries_CyberReports_CyberReportId",
                        column: x => x.CyberReportId,
                        principalTable: "CyberReports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportEvidence_CyberReportId",
                table: "ReportEvidence",
                column: "CyberReportId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportTimelineEntries_CyberReportId",
                table: "ReportTimelineEntries",
                column: "CyberReportId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReportEvidence");

            migrationBuilder.DropTable(
                name: "ReportTimelineEntries");

            migrationBuilder.DropTable(
                name: "CyberReports");
        }
    }
}
