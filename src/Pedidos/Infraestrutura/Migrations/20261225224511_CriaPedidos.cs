using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pedidos.Infraestrutura.Migrations;

/// <inheritdoc />
public partial class _20261225224511_CriaPedidos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "pedidos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Cliente = table.Column<string>(type: "text", nullable: false),
                Sabor = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_pedidos", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "pedidos");
    }
}
