using Microsoft.EntityFrameworkCore.Migrations;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

#nullable disable

namespace PetConexaoAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLgpdGdprTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create UserConsents table
            migrationBuilder.CreateTable(
                name: "UserConsents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", "IdentityColumn"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySQL:CharSet", "utf8mb4"),
                    Granted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    GrantedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IpAddress = table.Column<string>(type: "varchar(45)", maxLength: 45, nullable: true, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySQL:CharSet", "utf8mb4"),
                    UserAgent = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySQL:CharSet", "utf8mb4"),
                    PolicyVersion = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySQL:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserConsents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserConsents_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Create DataDeletionRequests table
            migrationBuilder.CreateTable(
                name: "DataDeletionRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", "IdentityColumn"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ScheduledForDeletion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Reason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySQL:CharSet", "utf8mb4"),
                    IpAddress = table.Column<string>(type: "varchar(45)", maxLength: 45, nullable: true, collation: "utf8mb4_unicode_ci")
                        .Annotation("MySQL:CharSet", "utf8mb4"),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, defaultValue: "PENDING", collation: "utf8mb4_unicode_ci")
                        .Annotation("MySQL:CharSet", "utf8mb4"),
                    ConfirmedViaEmail = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    ConfirmationEmailSentAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataDeletionRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataDeletionRequests_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Create indexes for UserConsents
            migrationBuilder.CreateIndex(
                name: "IX_UserConsents_UsuarioId",
                table: "UserConsents",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_UserConsents_UsuarioId_Type",
                table: "UserConsents",
                columns: new[] { "UsuarioId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_UserConsents_UsuarioId_IsActive",
                table: "UserConsents",
                columns: new[] { "UsuarioId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_UserConsents_GrantedAt",
                table: "UserConsents",
                column: "GrantedAt");

            // Create indexes for DataDeletionRequests
            migrationBuilder.CreateIndex(
                name: "IX_DataDeletionRequests_UsuarioId",
                table: "DataDeletionRequests",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_DataDeletionRequests_Status",
                table: "DataDeletionRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DataDeletionRequests_ScheduledForDeletion",
                table: "DataDeletionRequests",
                column: "ScheduledForDeletion");

            migrationBuilder.CreateIndex(
                name: "IX_DataDeletionRequests_UsuarioId_Status",
                table: "DataDeletionRequests",
                columns: new[] { "UsuarioId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataDeletionRequests");

            migrationBuilder.DropTable(
                name: "UserConsents");
        }
    }
}
