using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Autenticacao.Dtos;
using BarberERP.Api.Modulos.Autenticacao.Models;
using BarberERP.Api.Modulos.Autenticacao.Repositories;
using BarberERP.Api.Modulos.Autenticacao.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Xunit;

namespace BarberERP.Tests.Modulos.Autenticacao;

public class AutenticacaoServiceTests
{
    [Fact]
    public async Task EntrarAsync_ComUmaBarbearia_DeveCriarSessaoComHashSha256()
    {
        var (service, db, _) = CriarCenario(usuarioId: 10, empresaId: 7, qtdBarbearias: 1);

        var (resposta, tokenBruto) = await service.EntrarAsync(
            new RequisicaoLoginDto { Email = "dono@barber.com", Senha = "Senha123" },
            "127.0.0.1",
            "Chrome");

        Assert.True(resposta.LoginConcluido);
        Assert.False(resposta.RequerSelecaoEmpresa);
        Assert.NotNull(tokenBruto);

        var sessaoSalva = await db.Sessoes.SingleAsync();
        Assert.NotEqual(tokenBruto, sessaoSalva.HashToken);
        Assert.Equal(GeradorTokenSessao.CalcularHash(tokenBruto!), sessaoSalva.HashToken);
        Assert.Equal(7, sessaoSalva.EmpresaId);

        Assert.Single(await db.TentativasLogin.Where(t => t.Sucesso).ToListAsync());
        Assert.Single(await db.EventosSeguranca.Where(e => e.TipoEvento == "LoginSucesso").ToListAsync());
    }

    [Theory]
    [InlineData("naoexiste@barber.com", "Senha123", true)]
    [InlineData("dono@barber.com", "SenhaErrada9", true)]
    [InlineData("dono@barber.com", "Senha123", false)]
    public async Task EntrarAsync_CredencialInvalidaOuInativo_DeveRetornarMesmaMensagem(
        string email,
        string senha,
        bool usuarioAtivo)
    {
        var (service, _, _) = CriarCenario(usuarioId: 10, empresaId: 7, qtdBarbearias: 1, usuarioAtivo: usuarioAtivo);

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() =>
            service.EntrarAsync(new RequisicaoLoginDto { Email = email, Senha = senha }, "127.0.0.1", "Chrome"));

        Assert.Equal(StatusCodes.Status401Unauthorized, ex.CodigoStatusHttp);
        Assert.Equal("E-mail ou senha inválidos.", ex.Message);
    }

    [Fact]
    public async Task EntrarAsync_ComVariasBarbearias_DeveSolicitarSelecaoEDepoisConcluir()
    {
        var (service, db, _) = CriarCenario(usuarioId: 10, empresaId: 7, qtdBarbearias: 2);

        // 1ª chamada sem EmpresaId -> devolve lista de barbearias
        var (respostaSelecao, token1) = await service.EntrarAsync(
            new RequisicaoLoginDto { Email = "dono@barber.com", Senha = "Senha123" },
            "127.0.0.1",
            "Chrome");

        Assert.False(respostaSelecao.LoginConcluido);
        Assert.True(respostaSelecao.RequerSelecaoEmpresa);
        Assert.Equal(2, respostaSelecao.EmpresasDisponiveis.Count);
        Assert.Null(token1);
        Assert.Empty(await db.Sessoes.ToListAsync());

        // 2ª chamada informando EmpresaId = 8 -> cria sessão
        var (respostaFinal, token2) = await service.EntrarAsync(
            new RequisicaoLoginDto { Email = "dono@barber.com", Senha = "Senha123", EmpresaId = 8 },
            "127.0.0.1",
            "Chrome");

        Assert.True(respostaFinal.LoginConcluido);
        Assert.NotNull(token2);
        Assert.Equal(8, respostaFinal.Usuario!.EmpresaId);
    }

    [Fact]
    public async Task EntrarAsync_AposCincoFalhasNoEmail_DeveBloquearTemporariamente()
    {
        var (service, _, _) = CriarCenario(usuarioId: 10, empresaId: 7, qtdBarbearias: 1);

        for (int i = 0; i < 5; i++)
        {
            await Assert.ThrowsAsync<AplicacaoExcecao>(() =>
                service.EntrarAsync(new RequisicaoLoginDto { Email = "dono@barber.com", Senha = "Errada1" }, $"10.0.0.{i}", "Chrome"));
        }

        var exBloqueio = await Assert.ThrowsAsync<AplicacaoExcecao>(() =>
            service.EntrarAsync(new RequisicaoLoginDto { Email = "dono@barber.com", Senha = "Senha123" }, "10.0.0.99", "Chrome"));

        Assert.Equal(StatusCodes.Status429TooManyRequests, exBloqueio.CodigoStatusHttp);
    }

    [Fact]
    public async Task EntrarAsync_AposDezTentativasNoMesmoIp_DeveBloquearPorIp()
    {
        var (service, _, _) = CriarCenario(usuarioId: 10, empresaId: 7, qtdBarbearias: 1);

        for (int i = 0; i < 10; i++)
        {
            await Assert.ThrowsAsync<AplicacaoExcecao>(() =>
                service.EntrarAsync(new RequisicaoLoginDto { Email = $"user{i}@barber.com", Senha = "Errada1" }, "192.168.1.50", "Chrome"));
        }

        var exIp = await Assert.ThrowsAsync<AplicacaoExcecao>(() =>
            service.EntrarAsync(new RequisicaoLoginDto { Email = "dono@barber.com", Senha = "Senha123" }, "192.168.1.50", "Chrome"));

        Assert.Equal(StatusCodes.Status429TooManyRequests, exIp.CodigoStatusHttp);
    }

    [Fact]
    public async Task TrocarSenhaAsync_DeveAtualizarHashERevogarOutrasSessoes()
    {
        var (service, db, identidade) = CriarCenario(usuarioId: 10, empresaId: 7, qtdBarbearias: 1, sessaoAtualId: 1);

        db.Sessoes.AddRange(
            new Sessao { Id = 1, UsuarioId = 10, EmpresaId = 7, Papel = "Proprietario", HashToken = "h1", CriadoEm = DateTime.UtcNow, UltimoAcessoEm = DateTime.UtcNow, ExpiraEm = DateTime.UtcNow.AddDays(14) },
            new Sessao { Id = 2, UsuarioId = 10, EmpresaId = 7, Papel = "Proprietario", HashToken = "h2", CriadoEm = DateTime.UtcNow, UltimoAcessoEm = DateTime.UtcNow, ExpiraEm = DateTime.UtcNow.AddDays(14) }
        );
        await db.SaveChangesAsync();

        await service.TrocarSenhaAsync(new TrocarSenhaDto
        {
            SenhaAtual = "Senha123",
            NovaSenha = "NovaSenha456",
            ConfirmacaoNovaSenha = "NovaSenha456"
        }, "127.0.0.1");

        var sessaoAtual = await db.Sessoes.FindAsync(1L);
        var outraSessao = await db.Sessoes.FindAsync(2L);

        Assert.Null(sessaoAtual!.RevogadaEm);
        Assert.NotNull(outraSessao!.RevogadaEm);
        Assert.NotEqual("Senha123", identidade.HashSalvo);
    }

    [Fact]
    public async Task EncerrarSessaoAsync_DeOutroUsuario_DeveLancarNaoEncontrado()
    {
        var (service, db, _) = CriarCenario(usuarioId: 10, empresaId: 7, qtdBarbearias: 1, sessaoAtualId: 1);

        db.Sessoes.Add(new Sessao
        {
            Id = 99,
            UsuarioId = 20, // Outro usuário!
            EmpresaId = 7,
            Papel = "Colaborador",
            HashToken = "outro-hash",
            CriadoEm = DateTime.UtcNow,
            UltimoAcessoEm = DateTime.UtcNow,
            ExpiraEm = DateTime.UtcNow.AddDays(14)
        });
        await db.SaveChangesAsync();

        var ex = await Assert.ThrowsAsync<AplicacaoExcecao>(() => service.EncerrarSessaoAsync(99, "127.0.0.1"));
        Assert.Equal(StatusCodes.Status404NotFound, ex.CodigoStatusHttp);
    }

    [Fact]
    public async Task EntrarAsync_AdmSistema_DeveCriarSessaoGlobalSemExigirBarbearia()
    {
        var (service, db, _) = CriarCenario(usuarioId: 10, empresaId: 7, qtdBarbearias: 0, ehAdmSistema: true);

        var (resposta, tokenBruto) = await service.EntrarAsync(
            new RequisicaoLoginDto { Email = "dono@barber.com", Senha = "Senha123" },
            "127.0.0.1",
            "Chrome");

        Assert.True(resposta.LoginConcluido);
        Assert.NotNull(tokenBruto);
        Assert.Equal(ConstantesAutenticacao.Papeis.AdmSistema, resposta.Usuario!.Papel);
        Assert.Null(resposta.Usuario.EmpresaId);

        var sessao = await db.Sessoes.SingleAsync();
        Assert.Null(sessao.EmpresaId);
        Assert.Equal(ConstantesAutenticacao.Papeis.AdmSistema, sessao.Papel);
    }

    [Fact]
    public async Task AdmSistema_DeveConsultarEuListarERevogarSessoesETrocarSenhaSemEmpresaId()
    {
        var (service, db, identidade) = CriarCenario(
            usuarioId: 1,
            empresaId: 0,
            qtdBarbearias: 0,
            sessaoAtualId: 100,
            ehAdmSistema: true);

        var (respostaLogin, _) = await service.EntrarAsync(
            new RequisicaoLoginDto { Email = "dono@barber.com", Senha = "Senha123", EmpresaId = 999 },
            "127.0.0.1",
            "Chrome");

        Assert.True(respostaLogin.LoginConcluido);
        Assert.Equal(ConstantesAutenticacao.Papeis.AdmSistema, respostaLogin.Usuario!.Papel);
        Assert.Null(respostaLogin.Usuario.EmpresaId);

        var eu = await service.ObterUsuarioAtualAsync();
        Assert.Equal(1, eu.UsuarioId);
        Assert.Null(eu.EmpresaId);
        Assert.Equal(ConstantesAutenticacao.Papeis.AdmSistema, eu.Papel);

        var sessoes = await service.ListarSessoesAtivasAsync();
        Assert.Single(sessoes);

        await service.TrocarSenhaAsync(new TrocarSenhaDto
        {
            SenhaAtual = "Senha123",
            NovaSenha = "NovaSenha123",
            ConfirmacaoNovaSenha = "NovaSenha123"
        }, "127.0.0.1");

        Assert.Equal(
            PasswordVerificationResult.Success,
            new PasswordHasher<object>().VerifyHashedPassword(new object(), identidade.HashSalvo, "NovaSenha123"));

        await service.EncerrarSessaoAsync(sessoes[0].SessaoId, "127.0.0.1");
        Assert.Empty(await service.ListarSessoesAtivasAsync());
        Assert.NotNull((await db.Sessoes.FirstAsync()).RevogadaEm);
    }

    private static (AutenticacaoService Service, AppDbContext Db, ProvedorIdentidadeFalso Identidade) CriarCenario(
        long usuarioId,
        long empresaId,
        int qtdBarbearias,
        bool usuarioAtivo = true,
        long sessaoAtualId = 1,
        bool ehAdmSistema = false)
    {
        var opcoesDb = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(opcoesDb);
        var sessaoRepo = new SessaoRepository(db);
        var rastroRepo = new RastroSegurancaRepository(db);
        var identidade = new ProvedorIdentidadeFalso(usuarioId, empresaId, qtdBarbearias, usuarioAtivo, ehAdmSistema);
        var papel = ehAdmSistema ? ConstantesAutenticacao.Papeis.AdmSistema : ConstantesAutenticacao.Papeis.Proprietario;
        var usuarioLogado = new UsuarioLogadoFalso(usuarioId, empresaId, sessaoAtualId, papel);
        var opcoesAuth = Options.Create(new OpcoesAutenticacao());

        var service = new AutenticacaoService(sessaoRepo, rastroRepo, identidade, usuarioLogado, opcoesAuth);
        return (service, db, identidade);
    }

    private sealed class ProvedorIdentidadeFalso : IProvedorIdentidadeAutenticacao
    {
        private readonly long _usuarioId;
        private readonly long _empresaId;
        private readonly int _qtdBarbearias;
        private readonly bool _ativo;
        private readonly bool _ehAdmSistema;

        public string HashSalvo { get; private set; }

        public ProvedorIdentidadeFalso(long usuarioId, long empresaId, int qtdBarbearias, bool ativo, bool ehAdmSistema = false)
        {
            _usuarioId = usuarioId;
            _empresaId = empresaId;
            _qtdBarbearias = qtdBarbearias;
            _ativo = ativo;
            _ehAdmSistema = ehAdmSistema;
            HashSalvo = new PasswordHasher<object>().HashPassword(new object(), "Senha123");
        }

        public Task<UsuarioCredenciaisDto?> BuscarUsuarioPorEmailAsync(string email)
        {
            if (email != "dono@barber.com")
                return Task.FromResult<UsuarioCredenciaisDto?>(null);

            return Task.FromResult<UsuarioCredenciaisDto?>(new UsuarioCredenciaisDto
            {
                UsuarioId = _usuarioId,
                Nome = "Carlos Dono",
                Email = "dono@barber.com",
                HashSenha = HashSalvo,
                EhAdmSistema = _ehAdmSistema,
                Ativo = _ativo
            });
        }

        public Task<UsuarioCredenciaisDto?> BuscarUsuarioPorIdAsync(long usuarioId, bool ehAdmSistema = false)
        {
            if (usuarioId != _usuarioId || ehAdmSistema != _ehAdmSistema)
                return Task.FromResult<UsuarioCredenciaisDto?>(null);

            return Task.FromResult<UsuarioCredenciaisDto?>(new UsuarioCredenciaisDto
            {
                UsuarioId = _usuarioId,
                Nome = "Carlos Dono",
                Email = "dono@barber.com",
                HashSenha = HashSalvo,
                EhAdmSistema = _ehAdmSistema,
                Ativo = _ativo
            });
        }

        public Task<bool> ValidarAdmSistemaAtivoAsync(long usuarioId) =>
            Task.FromResult(_ativo && _ehAdmSistema && usuarioId == _usuarioId);

        public Task<List<VinculoBarbeariaDto>> ListarBarbeariasAtivasDoUsuarioAsync(long usuarioId)
        {
            var lista = new List<VinculoBarbeariaDto>();
            for (int i = 0; i < _qtdBarbearias; i++)
            {
                lista.Add(new VinculoBarbeariaDto
                {
                    EmpresaId = _empresaId + i,
                    NomeEmpresa = $"Barbearia {i + 1}",
                    Papel = "Proprietario"
                });
            }
            return Task.FromResult(lista);
        }

        public Task<VinculoBarbeariaDto?> ValidarAcessoSessaoAsync(long usuarioId, long empresaId)
        {
            if (!_ativo || usuarioId != _usuarioId)
                return Task.FromResult<VinculoBarbeariaDto?>(null);

            return Task.FromResult<VinculoBarbeariaDto?>(new VinculoBarbeariaDto
            {
                EmpresaId = empresaId,
                NomeEmpresa = "Barbearia 1",
                Papel = "Proprietario"
            });
        }

        public Task AtualizarHashSenhaAsync(long usuarioId, string novoHashSenha, bool ehAdmSistema = false)
        {
            HashSalvo = novoHashSenha;
            return Task.CompletedTask;
        }
    }

    private sealed class UsuarioLogadoFalso(long usuarioId, long empresaId, long sessaoId, string papel) : IUsuarioLogado
    {
        public bool EstaAutenticado => true;
        public long? SessaoId => sessaoId;
        public long UsuarioId => usuarioId;
        public long EmpresaId => papel == ConstantesAutenticacao.Papeis.AdmSistema
            ? throw new InfraestruturaExcecao("Barbearia ativa não identificada na sessão atual.")
            : empresaId;
        public string Papel => papel;
        public string CorrelationId => "corr-teste";
    }
}
