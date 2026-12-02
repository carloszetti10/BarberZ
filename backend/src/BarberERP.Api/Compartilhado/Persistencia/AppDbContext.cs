using BarberERP.Api.Compartilhado.Auditoria;
using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Modulos.AdminSistema.Configuracoes;
using BarberERP.Api.Modulos.AdminSistema.Models;
using BarberERP.Api.Modulos.Autenticacao.Configuracoes;
using BarberERP.Api.Modulos.Autenticacao.Models;
using BarberERP.Api.Modulos.Empresas.Configuracoes;
using BarberERP.Api.Modulos.Empresas.Models;
using BarberERP.Api.Modulos.Usuarios.Configuracoes;
using BarberERP.Api.Modulos.Usuarios.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Compartilhado.Persistencia;

/// <summary>
/// DbContext único do monólito modular.
/// Aplica filtro global por EmpresaId quando há usuário de barbearia autenticado.
/// </summary>
public class AppDbContext : DbContext
{
    private readonly IUsuarioLogado? _usuarioLogado;

    private bool UsuarioEstaAutenticado =>
        _usuarioLogado != null
        && _usuarioLogado.EstaAutenticado
        && _usuarioLogado.Papel != ConstantesAutenticacao.Papeis.AdmSistema;
    private long? EmpresaIdFiltro => UsuarioEstaAutenticado ? _usuarioLogado!.EmpresaId : null;

    public AppDbContext(
        DbContextOptions<AppDbContext> opcoes,
        IUsuarioLogado? usuarioLogado = null) : base(opcoes)
    {
        _usuarioLogado = usuarioLogado;
    }

    // Tabelas compartilhadas e SaaS Master
    public DbSet<RegistroAuditoria> Auditorias => Set<RegistroAuditoria>();
    public DbSet<AdministradorSistema> AdministradoresSistema => Set<AdministradorSistema>();

    // Tabelas de Empresas, Usuários e Permissões
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<UsuarioEmpresa> UsuarioEmpresas => Set<UsuarioEmpresa>();
    public DbSet<GrupoPermissao> GruposPermissoes => Set<GrupoPermissao>();
    public DbSet<Permissao> Permissoes => Set<Permissao>();
    public DbSet<GrupoPermissaoItem> GrupoPermissoes => Set<GrupoPermissaoItem>();
    public DbSet<UsuarioPermissao> UsuarioPermissoes => Set<UsuarioPermissao>();

    // Tabelas de Autenticação
    public DbSet<Sessao> Sessoes => Set<Sessao>();
    public DbSet<TentativaLogin> TentativasLogin => Set<TentativaLogin>();
    public DbSet<EventoSeguranca> EventosSeguranca => Set<EventoSeguranca>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new AuditoriaConfiguration());
        modelBuilder.ApplyConfiguration(new AdministradorSistemaConfiguration());
        modelBuilder.ApplyConfiguration(new EmpresaConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioEmpresaConfiguration());
        modelBuilder.ApplyConfiguration(new GrupoPermissaoConfiguration());
        modelBuilder.ApplyConfiguration(new PermissaoConfiguration());
        modelBuilder.ApplyConfiguration(new GrupoPermissaoItemConfiguration());
        modelBuilder.ApplyConfiguration(new UsuarioPermissaoConfiguration());
        modelBuilder.ApplyConfiguration(new SessaoConfiguration());
        modelBuilder.ApplyConfiguration(new TentativaLoginConfiguration());
        modelBuilder.ApplyConfiguration(new EventoSegurancaConfiguration());

        // Filtro global multiempresa: usa EmpresaIdFiltro para evitar avaliar EmpresaId sem sessão.
        modelBuilder.Entity<RegistroAuditoria>()
            .HasQueryFilter(a => !UsuarioEstaAutenticado || a.EmpresaId == EmpresaIdFiltro);

        modelBuilder.Entity<GrupoPermissao>()
            .HasQueryFilter(g => !UsuarioEstaAutenticado || g.EmpresaId == EmpresaIdFiltro);

        modelBuilder.Entity<GrupoPermissaoItem>()
            .HasQueryFilter(gp => !UsuarioEstaAutenticado || gp.Grupo.EmpresaId == EmpresaIdFiltro);
    }
}
