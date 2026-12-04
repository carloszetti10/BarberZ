using BarberERP.Api.Modulos.Empresas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Modulos.Empresas.Configuracoes;

public class EmpresaConfiguration : IEntityTypeConfiguration<Empresa>
{
    public void Configure(EntityTypeBuilder<Empresa> builder)
    {
        builder.ToTable("empresa");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(150).IsRequired();
        builder.Property(e => e.Slug).HasColumnName("slug").HasMaxLength(100).IsRequired();
        builder.Property(e => e.FusoHorario).HasColumnName("fuso_horario").HasMaxLength(60).IsRequired();
        builder.Property(e => e.Ativa).HasColumnName("ativa").IsRequired();
        builder.Property(e => e.CorPrimaria).HasColumnName("cor_primaria").HasMaxLength(7);
        builder.Property(e => e.PlanoId).HasColumnName("plano_id");
        builder.Property(e => e.DataVencimento).HasColumnName("data_vencimento");
        builder.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(e => e.Slug)
            .IsUnique()
            .HasDatabaseName("ux_empresa_slug");
    }
}
