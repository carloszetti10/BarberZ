using BarberERP.Api.Modulos.AdminSistema.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Modulos.AdminSistema.Configuracoes;

public class AdministradorSistemaConfiguration : IEntityTypeConfiguration<AdministradorSistema>
{
    public void Configure(EntityTypeBuilder<AdministradorSistema> builder)
    {
        builder.ToTable("administradores_sistema");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.Nome).HasColumnName("nome").HasMaxLength(150).IsRequired();
        builder.Property(a => a.Email).HasColumnName("email").HasMaxLength(200).IsRequired();
        builder.Property(a => a.HashSenha).HasColumnName("hash_senha").HasMaxLength(500).IsRequired();
        builder.Property(a => a.ExigeTrocaSenha).HasColumnName("exige_troca_senha").IsRequired();
        builder.Property(a => a.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(a => a.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(a => a.Email)
            .IsUnique()
            .HasDatabaseName("ux_administradores_sistema_email");
    }
}
