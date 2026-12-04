using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberERP.Api.Compartilhado.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class AddCorPrimariaEmpresa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cor_primaria",
                table: "empresa",
                type: "character varying(7)",
                maxLength: 7,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cor_primaria",
                table: "empresa");
        }
    }
}
