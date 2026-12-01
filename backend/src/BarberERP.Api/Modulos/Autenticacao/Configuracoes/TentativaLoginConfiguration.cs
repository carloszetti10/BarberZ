using BarberERP.Api.Modulos.Autenticacao.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Modulos.Autenticacao.Configuracoes;

/// <summary>
/// Mapeamento da tabela "tentativa_login" no PostgreSQL (snake_case).
/// </summary>
public class TentativaLoginConfiguration : IEntityTypeConfiguration<TentativaLogin>
{
    public void Configure(EntityTypeBuilder<TentativaLogin> builder)
    {
        builder.ToTable("tentativa_login");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.HashEmail).HasColumnName("hash_email").HasMaxLength(64).IsRequired();
        builder.Property(t => t.EnderecoIp).HasColumnName("endereco_ip").HasMaxLength(45).IsRequired();
        builder.Property(t => t.Sucesso).HasColumnName("sucesso").IsRequired();
        builder.Property(t => t.MotivoFalha).HasColumnName("motivo_falha").HasMaxLength(100);
        builder.Property(t => t.TentadoEm).HasColumnName("tentado_em").IsRequired();

        builder.HasIndex(t => new { t.HashEmail, t.TentadoEm })
            .HasDatabaseName("ix_tentativa_login_hash_email_tentado_em");

        builder.HasIndex(t => new { t.EnderecoIp, t.TentadoEm })
            .HasDatabaseName("ix_tentativa_login_endereco_ip_tentado_em");
    }
}
