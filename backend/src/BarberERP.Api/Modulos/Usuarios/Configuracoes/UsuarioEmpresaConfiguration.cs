using BarberERP.Api.Modulos.Usuarios.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Modulos.Usuarios.Configuracoes;

public class UsuarioEmpresaConfiguration : IEntityTypeConfiguration<UsuarioEmpresa>
{
    public void Configure(EntityTypeBuilder<UsuarioEmpresa> builder)
    {
        builder.ToTable("usuario_empresa");

        builder.HasKey(ue => ue.Id);

        builder.Property(ue => ue.Id).HasColumnName("id");
        builder.Property(ue => ue.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(ue => ue.EmpresaId).HasColumnName("empresa_id").IsRequired();
        builder.Property(ue => ue.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(ue => ue.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(ue => ue.AtualizadoEm).HasColumnName("atualizado_em");

        builder.HasIndex(ue => new { ue.UsuarioId, ue.EmpresaId })
            .IsUnique()
            .HasDatabaseName("ux_usuario_empresa_usuario_id_empresa_id");

        builder.HasIndex(ue => new { ue.Id, ue.EmpresaId })
            .IsUnique()
            .HasDatabaseName("ux_usuario_empresa_id_empresa_id");

        builder.HasIndex(ue => ue.EmpresaId)
            .HasDatabaseName("ix_usuario_empresa_empresa_id");

        builder.HasOne(ue => ue.Usuario)
            .WithMany()
            .HasForeignKey(ue => ue.UsuarioId);

        builder.HasOne(ue => ue.Empresa)
            .WithMany()
            .HasForeignKey(ue => ue.EmpresaId);
    }
}
