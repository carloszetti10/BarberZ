using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BarberERP.Api.Compartilhado.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class SeparacaoMasterEPermissoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "eh_adm_sistema",
                table: "usuario",
                newName: "exige_troca_senha");

            migrationBuilder.AddColumn<long>(
                name: "grupo_id",
                table: "usuario_empresa",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "telefone",
                table: "usuario",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "usuario_id",
                table: "sessao",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "administrador_sistema_id",
                table: "sessao",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "data_vencimento",
                table: "empresa",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "plano_id",
                table: "empresa",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "administradores_sistema",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    hash_senha = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    exige_troca_senha = table.Column<bool>(type: "boolean", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_administradores_sistema", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "grupos_permissoes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    nome = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupos_permissoes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permissoes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    modulo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_permissoes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "grupo_permissoes",
                columns: table => new
                {
                    grupo_id = table.Column<long>(type: "bigint", nullable: false),
                    permissao_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupo_permissoes", x => new { x.grupo_id, x.permissao_id });
                    table.ForeignKey(
                        name: "FK_grupo_permissoes_grupos_permissoes_grupo_id",
                        column: x => x.grupo_id,
                        principalTable: "grupos_permissoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_grupo_permissoes_permissoes_permissao_id",
                        column: x => x.permissao_id,
                        principalTable: "permissoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuario_permissoes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    usuario_empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    permissao_id = table.Column<long>(type: "bigint", nullable: false),
                    permitido = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario_permissoes", x => x.id);
                    table.ForeignKey(
                        name: "FK_usuario_permissoes_permissoes_permissao_id",
                        column: x => x.permissao_id,
                        principalTable: "permissoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_usuario_permissoes_usuario_empresa_usuario_empresa_id",
                        column: x => x.usuario_empresa_id,
                        principalTable: "usuario_empresa",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_usuario_empresa_grupo_id",
                table: "usuario_empresa",
                column: "grupo_id");

            migrationBuilder.CreateIndex(
                name: "ux_administradores_sistema_email",
                table: "administradores_sistema",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_grupo_permissoes_permissao_id",
                table: "grupo_permissoes",
                column: "permissao_id");

            migrationBuilder.CreateIndex(
                name: "ux_grupos_permissoes_empresa_id_nome",
                table: "grupos_permissoes",
                columns: new[] { "empresa_id", "nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_permissoes_codigo",
                table: "permissoes",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuario_permissoes_permissao_id",
                table: "usuario_permissoes",
                column: "permissao_id");

            migrationBuilder.CreateIndex(
                name: "ux_usuario_permissoes_usuario_empresa_id_permissao_id",
                table: "usuario_permissoes",
                columns: new[] { "usuario_empresa_id", "permissao_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_usuario_empresa_grupos_permissoes_grupo_id",
                table: "usuario_empresa",
                column: "grupo_id",
                principalTable: "grupos_permissoes",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_usuario_empresa_grupos_permissoes_grupo_id",
                table: "usuario_empresa");

            migrationBuilder.DropTable(
                name: "administradores_sistema");

            migrationBuilder.DropTable(
                name: "grupo_permissoes");

            migrationBuilder.DropTable(
                name: "usuario_permissoes");

            migrationBuilder.DropTable(
                name: "grupos_permissoes");

            migrationBuilder.DropTable(
                name: "permissoes");

            migrationBuilder.DropIndex(
                name: "IX_usuario_empresa_grupo_id",
                table: "usuario_empresa");

            migrationBuilder.DropColumn(
                name: "grupo_id",
                table: "usuario_empresa");

            migrationBuilder.DropColumn(
                name: "telefone",
                table: "usuario");

            migrationBuilder.DropColumn(
                name: "administrador_sistema_id",
                table: "sessao");

            migrationBuilder.DropColumn(
                name: "data_vencimento",
                table: "empresa");

            migrationBuilder.DropColumn(
                name: "plano_id",
                table: "empresa");

            migrationBuilder.RenameColumn(
                name: "exige_troca_senha",
                table: "usuario",
                newName: "eh_adm_sistema");

            migrationBuilder.AlterColumn<long>(
                name: "usuario_id",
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
