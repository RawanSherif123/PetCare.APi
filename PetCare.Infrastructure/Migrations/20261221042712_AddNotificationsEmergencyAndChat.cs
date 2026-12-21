using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationsEmergencyAndChat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    conversation_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    report_id = table.Column<int>(type: "int", nullable: true),
                    pet_id = table.Column<int>(type: "int", nullable: true),
                    initiator_id = table.Column<int>(type: "int", nullable: false),
                    recipient_id = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.conversation_id);
                    table.CheckConstraint("CK_Conversations_report_or_pet", "[report_id] IS NOT NULL OR [pet_id] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_Conversations_Pets_pet_id",
                        column: x => x.pet_id,
                        principalTable: "Pets",
                        principalColumn: "pet_id");
                    table.ForeignKey(
                        name: "FK_Conversations_Reports_report_id",
                        column: x => x.report_id,
                        principalTable: "Reports",
                        principalColumn: "report_id");
                    table.ForeignKey(
                        name: "FK_Conversations_Users_initiator_id",
                        column: x => x.initiator_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                    table.ForeignKey(
                        name: "FK_Conversations_Users_recipient_id",
                        column: x => x.recipient_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "EmergencyReports",
                columns: table => new
                {
                    emergency_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    reporter_id = table.Column<int>(type: "int", nullable: false),
                    photo_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    latitude = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    longitude = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    status = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false, defaultValue: "Pending"),
                    responding_org_id = table.Column<int>(type: "int", nullable: true),
                    responded_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    resolved_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyReports", x => x.emergency_id);
                    table.CheckConstraint("CK_EmergencyReports_status", "[status] IN ('Pending','Responded','Resolved','NeedsFollowUp')");
                    table.ForeignKey(
                        name: "FK_EmergencyReports_Organizations_responding_org_id",
                        column: x => x.responding_org_id,
                        principalTable: "Organizations",
                        principalColumn: "org_id");
                    table.ForeignKey(
                        name: "FK_EmergencyReports_Users_reporter_id",
                        column: x => x.reporter_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    notification_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ref_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ref_id = table.Column<int>(type: "int", nullable: true),
                    content = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    is_read = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.notification_id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    message_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    conversation_id = table.Column<int>(type: "int", nullable: false),
                    sender_id = table.Column<int>(type: "int", nullable: false),
                    text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    image_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    is_read = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    sent_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.message_id);
                    table.CheckConstraint("CK_Messages_text_or_image", "[text] IS NOT NULL OR [image_url] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_Messages_Conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "Conversations",
                        principalColumn: "conversation_id");
                    table.ForeignKey(
                        name: "FK_Messages_Users_sender_id",
                        column: x => x.sender_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "EmergencyAlerts",
                columns: table => new
                {
                    alert_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    emergency_id = table.Column<int>(type: "int", nullable: false),
                    org_id = table.Column<int>(type: "int", nullable: false),
                    is_seen = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    sent_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyAlerts", x => x.alert_id);
                    table.ForeignKey(
                        name: "FK_EmergencyAlerts_EmergencyReports_emergency_id",
                        column: x => x.emergency_id,
                        principalTable: "EmergencyReports",
                        principalColumn: "emergency_id");
                    table.ForeignKey(
                        name: "FK_EmergencyAlerts_Organizations_org_id",
                        column: x => x.org_id,
                        principalTable: "Organizations",
                        principalColumn: "org_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_initiator_id",
                table: "Conversations",
                column: "initiator_id");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_pet_id",
                table: "Conversations",
                column: "pet_id");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_recipient_id",
                table: "Conversations",
                column: "recipient_id");

            migrationBuilder.CreateIndex(
                name: "UQ_Conversations_report_initiator_recipient",
                table: "Conversations",
                columns: new[] { "report_id", "initiator_id", "recipient_id" },
                unique: true,
                filter: "[report_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyAlerts_org_id",
                table: "EmergencyAlerts",
                column: "org_id");

            migrationBuilder.CreateIndex(
                name: "UQ_EmergencyAlerts_emergency_id_org_id",
                table: "EmergencyAlerts",
                columns: new[] { "emergency_id", "org_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyReports_reporter_id",
                table: "EmergencyReports",
                column: "reporter_id");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyReports_responding_org_id",
                table: "EmergencyReports",
                column: "responding_org_id");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_conversation_id_sent_at",
                table: "Messages",
                columns: new[] { "conversation_id", "sent_at" });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_sender_id",
                table: "Messages",
                column: "sender_id");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_user_id_is_read_created_at",
                table: "Notifications",
                columns: new[] { "user_id", "is_read", "created_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmergencyAlerts");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "EmergencyReports");

            migrationBuilder.DropTable(
                name: "Conversations");
        }
    }
}
