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
        builder.Property(ue => ue.GrupoId).HasColumnName("grupo_id");
        builder.Property(ue => ue.Papel).HasColumnName("papel").HasMaxLength(30).IsRequired();
        builder.Property(ue => ue.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(ue => ue.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(ue => new { ue.UsuarioId, ue.EmpresaId })
            .IsUnique()
            .HasDatabaseName("ux_usuario_empresa_usuario_id_empresa_id");

        builder.HasOne(ue => ue.Usuario)
            .WithMany()
            .HasForeignKey(ue => ue.UsuarioId);

        builder.HasOne(ue => ue.Empresa)
            .WithMany()
            .HasForeignKey(ue => ue.EmpresaId);

        builder.HasOne(ue => ue.Grupo)
            .WithMany()
            .HasForeignKey(ue => ue.GrupoId);
    }
}
