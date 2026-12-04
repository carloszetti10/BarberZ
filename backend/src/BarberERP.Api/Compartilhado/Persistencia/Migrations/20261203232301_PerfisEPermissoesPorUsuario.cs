using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BarberERP.Api.Compartilhado.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class PerfisEPermissoesPorUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_usuario_empresa_grupos_permissoes_grupo_id",
                table: "usuario_empresa");

            migrationBuilder.DropForeignKey(
                name: "FK_usuario_permissoes_usuario_empresa_usuario_empresa_id",
                table: "usuario_permissoes");

            migrationBuilder.DropTable(
                name: "grupo_permissoes");

            migrationBuilder.DropTable(
                name: "grupos_permissoes");

            migrationBuilder.DropIndex(
                name: "IX_usuario_empresa_grupo_id",
                table: "usuario_empresa");

            migrationBuilder.DropColumn(
                name: "grupo_id",
                table: "usuario_empresa");

            migrationBuilder.DropColumn(
                name: "papel",
                table: "usuario_empresa");

            migrationBuilder.RenameColumn(
                name: "permitido",
                table: "usuario_permissoes",
                newName: "concedida");

            migrationBuilder.RenameIndex(
                name: "IX_usuario_empresa_empresa_id",
                table: "usuario_empresa",
                newName: "ix_usuario_empresa_empresa_id");

            migrationBuilder.AddColumn<DateTime>(
                name: "atualizado_em",
                table: "usuario_permissoes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "criado_em",
                table: "usuario_permissoes",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "empresa_id",
                table: "usuario_permissoes",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "motivo",
                table: "usuario_permissoes",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "atualizado_em",
                table: "usuario_empresa",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ativo",
                table: "permissoes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "descricao",
                table: "permissoes",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_usuario_empresa_id_empresa_id",
                table: "usuario_empresa",
                columns: new[] { "id", "empresa_id" });

            migrationBuilder.CreateTable(
                name: "perfil",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    nome = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    descricao = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    sistema = table.Column<bool>(type: "boolean", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_perfil", x => x.id);
                    table.UniqueConstraint("AK_perfil_id_empresa_id", x => new { x.id, x.empresa_id });
                });

            migrationBuilder.CreateTable(
                name: "perfil_permissao",
                columns: table => new
                {
                    perfil_id = table.Column<long>(type: "bigint", nullable: false),
                    permissao_id = table.Column<long>(type: "bigint", nullable: false),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_perfil_permissao", x => new { x.perfil_id, x.permissao_id });
                    table.ForeignKey(
                        name: "FK_perfil_permissao_perfil_perfil_id_empresa_id",
                        columns: x => new { x.perfil_id, x.empresa_id },
                        principalTable: "perfil",
                        principalColumns: new[] { "id", "empresa_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_perfil_permissao_permissoes_permissao_id",
                        column: x => x.permissao_id,
                        principalTable: "permissoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuario_perfil",
                columns: table => new
                {
                    usuario_empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    perfil_id = table.Column<long>(type: "bigint", nullable: false),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario_perfil", x => new { x.usuario_empresa_id, x.perfil_id });
                    table.ForeignKey(
                        name: "FK_usuario_perfil_perfil_perfil_id_empresa_id",
                        columns: x => new { x.perfil_id, x.empresa_id },
                        principalTable: "perfil",
                        principalColumns: new[] { "id", "empresa_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_usuario_perfil_usuario_empresa_usuario_empresa_id_empresa_id",
                        columns: x => new { x.usuario_empresa_id, x.empresa_id },
                        principalTable: "usuario_empresa",
                        principalColumns: new[] { "id", "empresa_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_usuario_permissoes_empresa_id",
                table: "usuario_permissoes",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuario_permissoes_usuario_empresa_id_empresa_id",
                table: "usuario_permissoes",
                columns: new[] { "usuario_empresa_id", "empresa_id" });

            migrationBuilder.CreateIndex(
                name: "ux_usuario_empresa_id_empresa_id",
                table: "usuario_empresa",
                columns: new[] { "id", "empresa_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_perfil_empresa_id",
                table: "perfil",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "ux_perfil_empresa_id_nome",
                table: "perfil",
                columns: new[] { "empresa_id", "nome" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_perfil_id_empresa_id",
                table: "perfil",
                columns: new[] { "id", "empresa_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_perfil_permissao_empresa_id",
                table: "perfil_permissao",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "IX_perfil_permissao_perfil_id_empresa_id",
                table: "perfil_permissao",
                columns: new[] { "perfil_id", "empresa_id" });

            migrationBuilder.CreateIndex(
                name: "ix_perfil_permissao_permissao_id",
                table: "perfil_permissao",
                column: "permissao_id");

            migrationBuilder.CreateIndex(
                name: "ix_usuario_perfil_empresa_id",
                table: "usuario_perfil",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "ix_usuario_perfil_perfil_id",
                table: "usuario_perfil",
                column: "perfil_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuario_perfil_perfil_id_empresa_id",
                table: "usuario_perfil",
                columns: new[] { "perfil_id", "empresa_id" });

            migrationBuilder.CreateIndex(
                name: "IX_usuario_perfil_usuario_empresa_id_empresa_id",
                table: "usuario_perfil",
                columns: new[] { "usuario_empresa_id", "empresa_id" });

            migrationBuilder.AddForeignKey(
                name: "FK_usuario_permissoes_usuario_empresa_usuario_empresa_id_empre~",
                table: "usuario_permissoes",
                columns: new[] { "usuario_empresa_id", "empresa_id" },
                principalTable: "usuario_empresa",
                principalColumns: new[] { "id", "empresa_id" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_usuario_permissoes_usuario_empresa_usuario_empresa_id_empre~",
                table: "usuario_permissoes");

            migrationBuilder.DropTable(
                name: "perfil_permissao");

            migrationBuilder.DropTable(
                name: "usuario_perfil");

            migrationBuilder.DropTable(
                name: "perfil");

            migrationBuilder.DropIndex(
                name: "ix_usuario_permissoes_empresa_id",
                table: "usuario_permissoes");

            migrationBuilder.DropIndex(
                name: "IX_usuario_permissoes_usuario_empresa_id_empresa_id",
                table: "usuario_permissoes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_usuario_empresa_id_empresa_id",
                table: "usuario_empresa");

            migrationBuilder.DropIndex(
                name: "ux_usuario_empresa_id_empresa_id",
                table: "usuario_empresa");

            migrationBuilder.DropColumn(
                name: "atualizado_em",
                table: "usuario_permissoes");

            migrationBuilder.DropColumn(
                name: "criado_em",
                table: "usuario_permissoes");

            migrationBuilder.DropColumn(
                name: "empresa_id",
                table: "usuario_permissoes");

            migrationBuilder.DropColumn(
                name: "motivo",
                table: "usuario_permissoes");

            migrationBuilder.DropColumn(
                name: "atualizado_em",
                table: "usuario_empresa");

            migrationBuilder.DropColumn(
                name: "ativo",
                table: "permissoes");

            migrationBuilder.DropColumn(
                name: "descricao",
                table: "permissoes");

            migrationBuilder.RenameColumn(
                name: "concedida",
                table: "usuario_permissoes",
                newName: "permitido");

            migrationBuilder.RenameIndex(
                name: "ix_usuario_empresa_empresa_id",
                table: "usuario_empresa",
                newName: "IX_usuario_empresa_empresa_id");

            migrationBuilder.AddColumn<long>(
                name: "grupo_id",
                table: "usuario_empresa",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "papel",
                table: "usuario_empresa",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "grupos_permissoes",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    nome = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupos_permissoes", x => x.id);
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

            migrationBuilder.CreateIndex(
                name: "IX_usuario_empresa_grupo_id",
                table: "usuario_empresa",
                column: "grupo_id");

            migrationBuilder.CreateIndex(
                name: "IX_grupo_permissoes_permissao_id",
                table: "grupo_permissoes",
                column: "permissao_id");

            migrationBuilder.CreateIndex(
                name: "ux_grupos_permissoes_empresa_id_nome",
                table: "grupos_permissoes",
                columns: new[] { "empresa_id", "nome" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_usuario_empresa_grupos_permissoes_grupo_id",
                table: "usuario_empresa",
                column: "grupo_id",
                principalTable: "grupos_permissoes",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_usuario_permissoes_usuario_empresa_usuario_empresa_id",
                table: "usuario_permissoes",
                column: "usuario_empresa_id",
                principalTable: "usuario_empresa",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
