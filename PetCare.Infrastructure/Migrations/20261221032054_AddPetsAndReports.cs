using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPetsAndReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pets",
                columns: table => new
                {
                    pet_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    owner_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    species = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    breed = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    color = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    age = table.Column<int>(type: "int", nullable: true),
                    distinctive_marks = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Home")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pets", x => x.pet_id);
                    table.CheckConstraint("CK_Pets_species", "[species] IN ('Cat','Dog')");
                    table.CheckConstraint("CK_Pets_status", "[status] IN ('Home','Lost','ForAdoption','Adopted')");
                    table.ForeignKey(
                        name: "FK_Pets_Users_owner_id",
                        column: x => x.owner_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "PetImages",
                columns: table => new
                {
                    image_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    pet_id = table.Column<int>(type: "int", nullable: false),
                    image_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PetImages", x => x.image_id);
                    table.ForeignKey(
                        name: "FK_PetImages_Pets_pet_id",
                        column: x => x.pet_id,
                        principalTable: "Pets",
                        principalColumn: "pet_id");
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    report_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    reporter_id = table.Column<int>(type: "int", nullable: false),
                    pet_id = table.Column<int>(type: "int", nullable: true),
                    species = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    breed = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    color = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    distinctive_marks = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    event_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Open"),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    report_type = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    current_care_location = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.report_id);
                    table.CheckConstraint("CK_Reports_report_type", "[report_type] IN ('Lost','Rescued')");
                    table.CheckConstraint("CK_Reports_rescued_has_no_pet", "[report_type] <> 'Rescued' OR [pet_id] IS NULL");
                    table.CheckConstraint("CK_Reports_species", "[species] IN ('Cat','Dog')");
                    table.CheckConstraint("CK_Reports_status", "[status] IN ('Open','NeedsPhoto','Reunited','Closed','Removed')");
                    table.ForeignKey(
                        name: "FK_Reports_Pets_pet_id",
                        column: x => x.pet_id,
                        principalTable: "Pets",
                        principalColumn: "pet_id");
                    table.ForeignKey(
                        name: "FK_Reports_Users_reporter_id",
                        column: x => x.reporter_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "ReportImages",
                columns: table => new
                {
                    image_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    report_id = table.Column<int>(type: "int", nullable: false),
                    image_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    feature_vector = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    model_version = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportImages", x => x.image_id);
                    table.ForeignKey(
                        name: "FK_ReportImages_Reports_report_id",
                        column: x => x.report_id,
                        principalTable: "Reports",
                        principalColumn: "report_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_is_verified_lat_long",
                table: "Organizations",
                columns: new[] { "is_verified", "latitude", "longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_PetImages_pet_id",
                table: "PetImages",
                column: "pet_id");

            migrationBuilder.CreateIndex(
                name: "IX_Pets_owner_id",
                table: "Pets",
                column: "owner_id");

            migrationBuilder.CreateIndex(
                name: "IX_ReportImages_report_id",
                table: "ReportImages",
                column: "report_id");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_latitude_longitude",
                table: "Reports",
                columns: new[] { "latitude", "longitude" });

            migrationBuilder.CreateIndex(
                name: "IX_Reports_pet_id",
                table: "Reports",
                column: "pet_id");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_reporter_id",
                table: "Reports",
                column: "reporter_id");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_status_report_type_species",
                table: "Reports",
                columns: new[] { "status", "report_type", "species" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PetImages");

            migrationBuilder.DropTable(
                name: "ReportImages");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "Pets");

            migrationBuilder.DropIndex(
                name: "IX_Organizations_is_verified_lat_long",
                table: "Organizations");
        }
    }
}
