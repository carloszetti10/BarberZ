using BarberERP.Api.Modulos.Autenticacao.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Modulos.Autenticacao.Configuracoes;

/// <summary>
/// Mapeamento da tabela "evento_seguranca" no PostgreSQL (snake_case).
/// </summary>
public class EventoSegurancaConfiguration : IEntityTypeConfiguration<EventoSeguranca>
{
    public void Configure(EntityTypeBuilder<EventoSeguranca> builder)
    {
        builder.ToTable("evento_seguranca");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.UsuarioId).HasColumnName("usuario_id");
        builder.Property(e => e.EmpresaId).HasColumnName("empresa_id");
        builder.Property(e => e.TipoEvento).HasColumnName("tipo_evento").HasMaxLength(50).IsRequired();
        builder.Property(e => e.Detalhes).HasColumnName("detalhes").HasMaxLength(500);
        builder.Property(e => e.EnderecoIp).HasColumnName("endereco_ip").HasMaxLength(45);
        builder.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(e => new { e.UsuarioId, e.CriadoEm })
            .HasDatabaseName("ix_evento_seguranca_usuario_id_criado_em");
    }
}
