using BarberERP.Api.Modulos.Usuarios.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Modulos.Usuarios.Configuracoes;

public class GrupoPermissaoConfiguration : IEntityTypeConfiguration<GrupoPermissao>
{
    public void Configure(EntityTypeBuilder<GrupoPermissao> builder)
    {
        builder.ToTable("grupos_permissoes");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id).HasColumnName("id");
        builder.Property(g => g.EmpresaId).HasColumnName("empresa_id").IsRequired();
        builder.Property(g => g.Nome).HasColumnName("nome").HasMaxLength(80).IsRequired();
        builder.Property(g => g.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(g => new { g.EmpresaId, g.Nome })
            .IsUnique()
            .HasDatabaseName("ux_grupos_permissoes_empresa_id_nome");
    }
}

public class PermissaoConfiguration : IEntityTypeConfiguration<Permissao>
{
    public void Configure(EntityTypeBuilder<Permissao> builder)
    {
        builder.ToTable("permissoes");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.Codigo).HasColumnName("codigo").HasMaxLength(100).IsRequired();
        builder.Property(p => p.Nome).HasColumnName("nome").HasMaxLength(150).IsRequired();
        builder.Property(p => p.Modulo).HasColumnName("modulo").HasMaxLength(60).IsRequired();

        builder.HasIndex(p => p.Codigo)
            .IsUnique()
            .HasDatabaseName("ux_permissoes_codigo");
    }
}

public class GrupoPermissaoItemConfiguration : IEntityTypeConfiguration<GrupoPermissaoItem>
{
    public void Configure(EntityTypeBuilder<GrupoPermissaoItem> builder)
    {
        builder.ToTable("grupo_permissoes");
        builder.HasKey(gp => new { gp.GrupoId, gp.PermissaoId });

        builder.Property(gp => gp.GrupoId).HasColumnName("grupo_id");
        builder.Property(gp => gp.PermissaoId).HasColumnName("permissao_id");

        builder.HasOne(gp => gp.Grupo).WithMany().HasForeignKey(gp => gp.GrupoId);
        builder.HasOne(gp => gp.Permissao).WithMany().HasForeignKey(gp => gp.PermissaoId);
    }
}

public class UsuarioPermissaoConfiguration : IEntityTypeConfiguration<UsuarioPermissao>
{
    public void Configure(EntityTypeBuilder<UsuarioPermissao> builder)
    {
        builder.ToTable("usuario_permissoes");
        builder.HasKey(up => up.Id);

        builder.Property(up => up.Id).HasColumnName("id");
        builder.Property(up => up.UsuarioEmpresaId).HasColumnName("usuario_empresa_id").IsRequired();
        builder.Property(up => up.PermissaoId).HasColumnName("permissao_id").IsRequired();
        builder.Property(up => up.Permitido).HasColumnName("permitido").IsRequired();

        builder.HasIndex(up => new { up.UsuarioEmpresaId, up.PermissaoId })
            .IsUnique()
            .HasDatabaseName("ux_usuario_permissoes_usuario_empresa_id_permissao_id");

        builder.HasOne(up => up.UsuarioEmpresa).WithMany().HasForeignKey(up => up.UsuarioEmpresaId);
        builder.HasOne(up => up.Permissao).WithMany().HasForeignKey(up => up.PermissaoId);
    }
}
