using BarberERP.Api.Modulos.Usuarios.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Modulos.Usuarios.Configuracoes;

public class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> builder)
    {
        builder.ToTable("perfil");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.EmpresaId).HasColumnName("empresa_id").IsRequired();
        builder.Property(p => p.Nome).HasColumnName("nome").HasMaxLength(80).IsRequired();
        builder.Property(p => p.Descricao).HasColumnName("descricao").HasMaxLength(200);
        builder.Property(p => p.Codigo).HasColumnName("codigo").HasMaxLength(30);
        builder.Property(p => p.Sistema).HasColumnName("sistema").IsRequired();
        builder.Property(p => p.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(p => p.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(p => p.AtualizadoEm).HasColumnName("atualizado_em");

        builder.HasIndex(p => new { p.EmpresaId, p.Nome })
            .IsUnique()
            .HasDatabaseName("ux_perfil_empresa_id_nome");

        builder.HasIndex(p => new { p.Id, p.EmpresaId })
            .IsUnique()
            .HasDatabaseName("ux_perfil_id_empresa_id");

        builder.HasIndex(p => p.EmpresaId)
            .HasDatabaseName("ix_perfil_empresa_id");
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
        builder.Property(p => p.Descricao).HasColumnName("descricao").HasMaxLength(200).IsRequired();
        builder.Property(p => p.Ativo).HasColumnName("ativo").IsRequired();

        builder.HasIndex(p => p.Codigo)
            .IsUnique()
            .HasDatabaseName("ux_permissoes_codigo");
    }
}

public class PerfilPermissaoConfiguration : IEntityTypeConfiguration<PerfilPermissao>
{
    public void Configure(EntityTypeBuilder<PerfilPermissao> builder)
    {
        builder.ToTable("perfil_permissao");
        builder.HasKey(pp => new { pp.PerfilId, pp.PermissaoId });

        builder.Property(pp => pp.EmpresaId).HasColumnName("empresa_id").IsRequired();
        builder.Property(pp => pp.PerfilId).HasColumnName("perfil_id");
        builder.Property(pp => pp.PermissaoId).HasColumnName("permissao_id");
        builder.Property(pp => pp.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(pp => pp.EmpresaId)
            .HasDatabaseName("ix_perfil_permissao_empresa_id");

        builder.HasIndex(pp => pp.PermissaoId)
            .HasDatabaseName("ix_perfil_permissao_permissao_id");

        builder.HasOne(pp => pp.Perfil)
            .WithMany(p => p.Permissoes)
            .HasForeignKey(pp => new { pp.PerfilId, pp.EmpresaId })
            .HasPrincipalKey(p => new { p.Id, p.EmpresaId });

        builder.HasOne(pp => pp.Permissao)
            .WithMany()
            .HasForeignKey(pp => pp.PermissaoId);
    }
}

public class UsuarioPerfilConfiguration : IEntityTypeConfiguration<UsuarioPerfil>
{
    public void Configure(EntityTypeBuilder<UsuarioPerfil> builder)
    {
        builder.ToTable("usuario_perfil");
        builder.HasKey(up => new { up.UsuarioEmpresaId, up.PerfilId });

        builder.Property(up => up.EmpresaId).HasColumnName("empresa_id").IsRequired();
        builder.Property(up => up.UsuarioEmpresaId).HasColumnName("usuario_empresa_id");
        builder.Property(up => up.PerfilId).HasColumnName("perfil_id");
        builder.Property(up => up.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(up => up.EmpresaId)
            .HasDatabaseName("ix_usuario_perfil_empresa_id");

        builder.HasIndex(up => up.PerfilId)
            .HasDatabaseName("ix_usuario_perfil_perfil_id");

        builder.HasOne(up => up.UsuarioEmpresa)
            .WithMany(ue => ue.Perfis)
            .HasForeignKey(up => new { up.UsuarioEmpresaId, up.EmpresaId })
            .HasPrincipalKey(ue => new { ue.Id, ue.EmpresaId });

        builder.HasOne(up => up.Perfil)
            .WithMany(p => p.Usuarios)
            .HasForeignKey(up => new { up.PerfilId, up.EmpresaId })
            .HasPrincipalKey(p => new { p.Id, p.EmpresaId });
    }
}

public class UsuarioPermissaoConfiguration : IEntityTypeConfiguration<UsuarioPermissao>
{
    public void Configure(EntityTypeBuilder<UsuarioPermissao> builder)
    {
        builder.ToTable("usuario_permissoes");
        builder.HasKey(up => up.Id);

        builder.Property(up => up.Id).HasColumnName("id");
        builder.Property(up => up.EmpresaId).HasColumnName("empresa_id").IsRequired();
        builder.Property(up => up.UsuarioEmpresaId).HasColumnName("usuario_empresa_id").IsRequired();
        builder.Property(up => up.PermissaoId).HasColumnName("permissao_id").IsRequired();
        builder.Property(up => up.Concedida).HasColumnName("concedida").IsRequired();
        builder.Property(up => up.Motivo).HasColumnName("motivo").HasMaxLength(200);
        builder.Property(up => up.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(up => up.AtualizadoEm).HasColumnName("atualizado_em");

        builder.HasIndex(up => new { up.UsuarioEmpresaId, up.PermissaoId })
            .IsUnique()
            .HasDatabaseName("ux_usuario_permissoes_usuario_empresa_id_permissao_id");

        builder.HasIndex(up => up.EmpresaId)
            .HasDatabaseName("ix_usuario_permissoes_empresa_id");

        builder.HasOne(up => up.UsuarioEmpresa)
            .WithMany()
            .HasForeignKey(up => new { up.UsuarioEmpresaId, up.EmpresaId })
            .HasPrincipalKey(ue => new { ue.Id, ue.EmpresaId });

        builder.HasOne(up => up.Permissao)
            .WithMany()
            .HasForeignKey(up => up.PermissaoId);
    }
}
