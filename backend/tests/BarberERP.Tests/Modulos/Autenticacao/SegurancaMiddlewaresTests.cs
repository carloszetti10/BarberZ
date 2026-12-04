using System.Text.Encodings.Web;
using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Middlewares;
using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.AdminSistema.Models;
using BarberERP.Api.Modulos.AdminSistema.Repositories;
using BarberERP.Api.Modulos.Autenticacao.Models;
using BarberERP.Api.Modulos.Autenticacao.Repositories;
using BarberERP.Api.Modulos.Autenticacao.Services;
using BarberERP.Api.Modulos.Empresas.Models;
using BarberERP.Api.Modulos.Usuarios.Models;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace BarberERP.Tests.Modulos.Autenticacao;

public class SegurancaMiddlewaresTests
{
    [Fact]
    public async Task ProtecaoCsrfMiddleware_DeveBloquearPostSemCabecalhoEPermitirComCabecalho()
    {
        var proximoChamado = false;
        var middleware = new ProtecaoCsrfMiddleware(_ =>
        {
            proximoChamado = true;
            return Task.CompletedTask;
        });

        // 1. POST em /api sem cabeçalho -> bloqueado com 403
        var contextoSemCabecalho = new DefaultHttpContext();
        contextoSemCabecalho.Request.Method = HttpMethods.Post;
        contextoSemCabecalho.Request.Path = "/api/clientes";
        contextoSemCabecalho.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(contextoSemCabecalho);

        Assert.False(proximoChamado);
        Assert.Equal(StatusCodes.Status403Forbidden, contextoSemCabecalho.Response.StatusCode);

        // 2. POST em /api com cabeçalho correto -> permitido
        var contextoComCabecalho = new DefaultHttpContext();
        contextoComCabecalho.Request.Method = HttpMethods.Post;
        contextoComCabecalho.Request.Path = "/api/clientes";
        contextoComCabecalho.Request.Headers[ConstantesAutenticacao.CabecalhoProtecaoCsrf] = ConstantesAutenticacao.ValorCabecalhoProtecaoCsrf;

        await middleware.InvokeAsync(contextoComCabecalho);

        Assert.True(proximoChamado);
    }

    [Fact]
    public async Task AutenticacaoCookieHandler_DeveAutenticarQuandoCookieUsuarioEVinculoEstiveremAtivos()
    {
        await using var db = CriarDbContextDeTeste();
        var (tokenBruto, hashToken) = await CriarUsuarioEmpresaESessaoAsync(db, usuarioAtivo: true, vinculoAtivo: true);

        var resultado = await ExecutarHandlerAsync(db, tokenBruto);

        Assert.True(resultado.Succeeded);
        Assert.Equal("10", resultado.Principal!.FindFirst(ConstantesAutenticacao.Claims.UsuarioId)?.Value);
        Assert.Equal("7", resultado.Principal!.FindFirst(ConstantesAutenticacao.Claims.EmpresaId)?.Value);
        Assert.Equal("55", resultado.Principal!.FindFirst(ConstantesAutenticacao.Claims.SessaoId)?.Value);
        Assert.Equal(ConstantesAutenticacao.Papeis.Proprietario, resultado.Principal!.FindFirst(ConstantesAutenticacao.Claims.Papel)?.Value);
    }

    [Fact]
    public async Task AutenticacaoCookieHandler_DeveFalharSeUsuarioForDesativadoDepoisDoLogin()
    {
        await using var db = CriarDbContextDeTeste();
        var (tokenBruto, _) = await CriarUsuarioEmpresaESessaoAsync(db, usuarioAtivo: false, vinculoAtivo: true);

        var resultado = await ExecutarHandlerAsync(db, tokenBruto);

        Assert.False(resultado.Succeeded);
    }

    [Fact]
    public async Task AutenticacaoCookieHandler_AdmSistemaAtivo_DeveAutenticarSemEmpresaId()
    {
        await using var db = CriarDbContextDeTeste();
        var (tokenBruto, hashToken) = GeradorTokenSessao.Gerar();

        db.AdministradoresSistema.Add(new AdministradorSistema { Id = 1, Nome = "Adm", Email = "adm@barber.com", HashSenha = "hash", Ativo = true });
        db.Sessoes.Add(new Sessao
        {
            Id = 77,
            UsuarioId = null,
            AdministradorSistemaId = 1,
            EmpresaId = null,
            Papel = ConstantesAutenticacao.Papeis.AdmSistema,
            HashToken = hashToken,
            CriadoEm = DateTime.UtcNow,
            UltimoAcessoEm = DateTime.UtcNow,
            ExpiraEm = DateTime.UtcNow.AddDays(14)
        });
        await db.SaveChangesAsync();

        var resultado = await ExecutarHandlerAsync(db, tokenBruto);

        Assert.True(resultado.Succeeded);
        Assert.Equal(ConstantesAutenticacao.Papeis.AdmSistema, resultado.Principal!.FindFirst(ConstantesAutenticacao.Claims.Papel)?.Value);
        Assert.Null(resultado.Principal!.FindFirst(ConstantesAutenticacao.Claims.EmpresaId));
    }

    private static AppDbContext CriarDbContextDeTeste()
    {
        var opcoesDb = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(opcoesDb);
    }

    private static async Task<(string TokenBruto, string HashToken)> CriarUsuarioEmpresaESessaoAsync(
        AppDbContext db,
        bool usuarioAtivo,
        bool vinculoAtivo)
    {
        var (tokenBruto, hashToken) = GeradorTokenSessao.Gerar();

        db.Empresas.Add(new Empresa { Id = 7, Nome = "Barbearia Dom Pedro", Slug = "dom-pedro", Ativa = true });
        db.Usuarios.Add(new Usuario { Id = 10, Nome = "Camila", Email = "camila@barber.com", HashSenha = "hash", Ativo = usuarioAtivo });
        db.Perfis.Add(new BarberERP.Api.Modulos.Usuarios.Models.Perfil
        {
            Id = 1,
            EmpresaId = 7,
            Nome = "Proprietário",
            Codigo = ConstantesAutenticacao.CodigosPerfil.Proprietario,
            Sistema = true,
            Ativo = true
        });
        db.UsuarioEmpresas.Add(new UsuarioEmpresa
        {
            Id = 1,
            UsuarioId = 10,
            EmpresaId = 7,
            Ativo = vinculoAtivo
        });
        db.UsuarioPerfis.Add(new BarberERP.Api.Modulos.Usuarios.Models.UsuarioPerfil
        {
            EmpresaId = 7,
            UsuarioEmpresaId = 1,
            PerfilId = 1
        });
        db.Sessoes.Add(new Sessao
        {
            Id = 55,
            UsuarioId = 10,
            EmpresaId = 7,
            Papel = ConstantesAutenticacao.Papeis.Proprietario,
            HashToken = hashToken,
            CriadoEm = DateTime.UtcNow,
            UltimoAcessoEm = DateTime.UtcNow,
            ExpiraEm = DateTime.UtcNow.AddDays(14)
        });
        await db.SaveChangesAsync();

        return (tokenBruto, hashToken);
    }

    private static async Task<AuthenticateResult> ExecutarHandlerAsync(AppDbContext db, string tokenBruto)
    {
        var sessaoRepo = new SessaoRepository(db);
        var identidade = new ProvedorIdentidadeAutenticacao(new UsuarioRepository(db), new AdmSistemaRepository(db));
        var opcoesMonitor = new MonitorOpcoesSimples(new AuthenticationSchemeOptions());

        var handler = new AutenticacaoCookieHandler(
            opcoesMonitor,
            NullLoggerFactory.Instance,
            UrlEncoder.Default,
            sessaoRepo,
            identidade,
            Options.Create(new OpcoesAutenticacao()));

        var contexto = new DefaultHttpContext();
        contexto.Request.Headers.Cookie = $"{ConstantesAutenticacao.NomeCookieSessao}={tokenBruto}";

        await handler.InitializeAsync(
            new AuthenticationScheme(AutenticacaoCookieHandler.NomeEsquema, null, typeof(AutenticacaoCookieHandler)),
            contexto);

        return await handler.AuthenticateAsync();
    }

    private sealed class MonitorOpcoesSimples(AuthenticationSchemeOptions opcoes) : IOptionsMonitor<AuthenticationSchemeOptions>
    {
        public AuthenticationSchemeOptions CurrentValue => opcoes;
        public AuthenticationSchemeOptions Get(string? name) => opcoes;
        public IDisposable? OnChange(Action<AuthenticationSchemeOptions, string?> listener) => null;
    }
}
