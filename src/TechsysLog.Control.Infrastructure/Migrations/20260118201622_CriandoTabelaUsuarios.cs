using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechsysLog.Control.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CriandoTabelaUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SenhaHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Ativo", "AtualizadoEm", "CriadoEm", "Email", "Nome", "Role", "SenhaHash" },
                values: new object[] { new Guid("453fd732-bcf0-4b98-adcb-8c8f51848f3c"), true, null, new DateTime(2026, 1, 18, 20, 16, 22, 93, DateTimeKind.Utc).AddTicks(765), "admin@techsyslog.com", "Admin TechsysLog", 3, "AQAAAAIAAYagAAAAECO43SdEaNqt8ELa5MZMP1qiy1r7Thceow814jpq64+zwoobaG3yrcbIUggESxf+Ww==" });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
