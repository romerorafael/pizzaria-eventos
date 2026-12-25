using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pedidos.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261225230006_CriaEventosPendentes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "eventos_pendentes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Conteudo = table.Column<string>(type: "text", nullable: false),
                CriadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                PublicadoEm = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_eventos_pendentes", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "eventos_pendentes");
    }
}
