using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Compartilhado.Auditoria;

/// <summary>
/// Configuração do Entity Framework Core para a tabela "auditoria".
/// </summary>
public class AuditoriaConfiguration : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> builder)
    {
        builder.ToTable("auditoria");

        builder.HasKey(registro => registro.Id);

        builder.Property(registro => registro.Id)
            .HasColumnName("id");

        builder.Property(registro => registro.EmpresaId)
            .HasColumnName("empresa_id")
            .IsRequired();

        builder.Property(registro => registro.UsuarioId)
            .HasColumnName("usuario_id");

        builder.Property(registro => registro.Entidade)
            .HasColumnName("entidade")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(registro => registro.EntidadeId)
            .HasColumnName("entidade_id")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(registro => registro.Acao)
            .HasColumnName("acao")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(registro => registro.ValoresAntes)
            .HasColumnName("valores_antes")
            .HasColumnType("jsonb");

        builder.Property(registro => registro.ValoresDepois)
            .HasColumnName("valores_depois")
            .HasColumnType("jsonb");

        builder.Property(registro => registro.CriadoEm)
            .HasColumnName("criado_em")
            .IsRequired();

        builder.Property(registro => registro.CorrelationId)
            .HasColumnName("correlation_id")
            .HasMaxLength(100)
            .IsRequired();

        // Índices sempre iniciando por empresa_id para consultas rápidas no painel do proprietário.
        builder.HasIndex(registro => new { registro.EmpresaId, registro.CriadoEm })
            .HasDatabaseName("ix_auditoria_empresa_id_criado_em");

        builder.HasIndex(registro => new { registro.EmpresaId, registro.Entidade, registro.CriadoEm })
            .HasDatabaseName("ix_auditoria_empresa_id_entidade_criado_em");
    }
}
