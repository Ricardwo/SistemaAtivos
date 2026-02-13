using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaAtivos.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarCampoPatrimonio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Patrimonio",
                table: "Ativos",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Patrimonio",
                table: "Ativos");
        }
    }
}
