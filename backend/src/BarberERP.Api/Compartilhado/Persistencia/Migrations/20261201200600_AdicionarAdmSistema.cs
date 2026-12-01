using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberERP.Api.Compartilhado.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarAdmSistema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "eh_adm_sistema",
                table: "usuario",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<long>(
                name: "empresa_id",
                table: "sessao",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "eh_adm_sistema",
                table: "usuario");

            migrationBuilder.AlterColumn<long>(
                name: "empresa_id",
                table: "sessao",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
