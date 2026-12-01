using BarberERP.Api.Modulos.Autenticacao.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberERP.Api.Modulos.Autenticacao.Configuracoes;

/// <summary>
/// Mapeamento da tabela "sessao" no PostgreSQL (snake_case).
/// </summary>
public class SessaoConfiguration : IEntityTypeConfiguration<Sessao>
{
    public void Configure(EntityTypeBuilder<Sessao> builder)
    {
        builder.ToTable("sessao");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.UsuarioId).HasColumnName("usuario_id");
        builder.Property(s => s.AdministradorSistemaId).HasColumnName("administrador_sistema_id");
        builder.Property(s => s.EmpresaId).HasColumnName("empresa_id");
        builder.Property(s => s.Papel).HasColumnName("papel").HasMaxLength(30).IsRequired();
        builder.Property(s => s.HashToken).HasColumnName("hash_token").HasMaxLength(64).IsRequired();
        builder.Property(s => s.EnderecoIp).HasColumnName("endereco_ip").HasMaxLength(45);
        builder.Property(s => s.AgenteUsuario).HasColumnName("agente_usuario").HasMaxLength(500);
        builder.Property(s => s.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(s => s.UltimoAcessoEm).HasColumnName("ultimo_acesso_em").IsRequired();
        builder.Property(s => s.ExpiraEm).HasColumnName("expira_em").IsRequired();
        builder.Property(s => s.RevogadaEm).HasColumnName("revogada_em");

        builder.HasIndex(s => s.HashToken)
            .IsUnique()
            .HasDatabaseName("ux_sessao_hash_token");

        builder.HasIndex(s => s.UsuarioId)
            .HasDatabaseName("ix_sessao_usuario_id");
    }
}
