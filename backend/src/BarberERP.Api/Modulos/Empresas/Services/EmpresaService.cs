using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Modulos.Empresas.Dtos;
using BarberERP.Api.Modulos.Empresas.Models;
using BarberERP.Api.Modulos.Empresas.Repositories;
using BarberERP.Api.Modulos.Usuarios.Models;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Identity;

namespace BarberERP.Api.Modulos.Empresas.Services;

/// <summary>
/// Regras de negócio do painel Master (/api/admin) para gestão de barbearias e seus usuários.
/// </summary>
public class EmpresaService : IEmpresaService
{
    private readonly IEmpresaRepository _empresaRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPerfilRepository _perfilRepository;
    private readonly IPermissaoService _permissaoService;
    private readonly PasswordHasher<object> _passwordHasher = new();

    public EmpresaService(
        IEmpresaRepository empresaRepository,
        IUsuarioRepository usuarioRepository,
        IPerfilRepository perfilRepository,
        IPermissaoService permissaoService)
    {
        _empresaRepository = empresaRepository;
        _usuarioRepository = usuarioRepository;
        _perfilRepository = perfilRepository;
        _permissaoService = permissaoService;
    }

    public async Task<PainelAdminDto> ObterPainelAsync()
    {
        var empresas = await _empresaRepository.ListarEmpresasComResumoAsync();
        var usuarios = await _empresaRepository.ListarUsuariosMasterAsync();

        return new PainelAdminDto
        {
            Empresas = empresas,
            Usuarios = usuarios,
            TotalEmpresas = empresas.Count,
            EmpresasAtivas = empresas.Count(e => e.Ativa),
            TotalUsuarios = usuarios.Count
        };
    }

    public async Task<EmpresaMasterDto> CriarEmpresaAsync(SalvarEmpresaMasterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            throw AplicacaoExcecao.DadoInvalido("O nome da empresa é obrigatório.");

        var slugExplicito = !string.IsNullOrWhiteSpace(dto.Slug);
        var slugBase = GerarSlug(slugExplicito ? dto.Slug! : dto.Nome);
        if (string.IsNullOrWhiteSpace(slugBase))
            throw AplicacaoExcecao.DadoInvalido("Não foi possível gerar um identificador (slug) válido para a empresa.");

        var slugFinal = slugBase;
        if (await _empresaRepository.ExisteSlugAsync(slugFinal))
        {
            if (slugExplicito)
                throw AplicacaoExcecao.Conflito("Já existe uma empresa cadastrada com este slug.");

            var sufixo = 2;
            while (await _empresaRepository.ExisteSlugAsync($"{slugBase}-{sufixo}"))
                sufixo++;
            slugFinal = $"{slugBase}-{sufixo}";
        }

        var corPrimaria = NormalizarCorPrimaria(dto.CorPrimaria);

        var empresa = new Empresa
        {
            Nome = dto.Nome.Trim(),
            Slug = slugFinal,
            FusoHorario = string.IsNullOrWhiteSpace(dto.FusoHorario) ? "America/Sao_Paulo" : dto.FusoHorario.Trim(),
            Ativa = dto.Ativa,
            CorPrimaria = corPrimaria,
            PlanoId = dto.PlanoId,
            DataVencimento = dto.DataVencimento,
            CriadoEm = DateTime.UtcNow
        };

        await _empresaRepository.AdicionarAsync(empresa);
        await _permissaoService.GarantirCatalogoEPerfisPadraoAsync(empresa.Id);

        string? responsavelNome = null;
        string? responsavelEmail = null;
        var totalUsuarios = 0;

        if (!string.IsNullOrWhiteSpace(dto.ResponsavelEmail))
        {
            if (string.IsNullOrWhiteSpace(dto.ResponsavelNome))
                throw AplicacaoExcecao.DadoInvalido("Informe o nome do responsável ao informar o e-mail.");

            var usuarioVinculado = await VincularOuCriarUsuarioAsync(
                empresaId: empresa.Id,
                nome: dto.ResponsavelNome,
                email: dto.ResponsavelEmail,
                telefone: dto.ResponsavelTelefone,
                senhaProvisoria: dto.SenhaProvisoria ?? string.Empty,
                codigoPerfil: ConstantesAutenticacao.CodigosPerfil.Proprietario,
                ativo: true);

            responsavelNome = usuarioVinculado.Nome;
            responsavelEmail = usuarioVinculado.Email;
            totalUsuarios = 1;
        }

        return new EmpresaMasterDto
        {
            Id = empresa.Id,
            Nome = empresa.Nome,
            Slug = empresa.Slug,
            FusoHorario = empresa.FusoHorario,
            Ativa = empresa.Ativa,
            CorPrimaria = empresa.CorPrimaria,
            PlanoId = empresa.PlanoId,
            DataVencimento = empresa.DataVencimento,
            CriadoEm = empresa.CriadoEm,
            ResponsavelNome = responsavelNome,
            ResponsavelEmail = responsavelEmail,
            TotalUsuarios = totalUsuarios
        };
    }

    public async Task<EmpresaMasterDto> AtualizarEmpresaAsync(long id, SalvarEmpresaMasterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            throw AplicacaoExcecao.DadoInvalido("O nome da empresa é obrigatório.");

        var empresa = await _empresaRepository.ObterPorIdAsync(id);
        if (empresa == null)
            throw AplicacaoExcecao.NaoEncontrado("Empresa não encontrada.");

        if (!string.IsNullOrWhiteSpace(dto.Slug))
        {
            var novoSlug = GerarSlug(dto.Slug);
            if (string.IsNullOrWhiteSpace(novoSlug))
                throw AplicacaoExcecao.DadoInvalido("Slug inválido.");

            if (await _empresaRepository.ExisteSlugAsync(novoSlug, empresa.Id))
                throw AplicacaoExcecao.Conflito("Já existe outra empresa usando este slug.");

            empresa.Slug = novoSlug;
        }

        empresa.Nome = dto.Nome.Trim();
        if (!string.IsNullOrWhiteSpace(dto.FusoHorario))
            empresa.FusoHorario = dto.FusoHorario.Trim();
        empresa.Ativa = dto.Ativa;
        if (dto.CorPrimaria != null)
            empresa.CorPrimaria = NormalizarCorPrimaria(dto.CorPrimaria);
        empresa.PlanoId = dto.PlanoId;
        empresa.DataVencimento = dto.DataVencimento;

        await _empresaRepository.AtualizarAsync(empresa);

        var resumo = (await _empresaRepository.ListarEmpresasComResumoAsync())
            .FirstOrDefault(e => e.Id == empresa.Id);

        return resumo ?? new EmpresaMasterDto
        {
            Id = empresa.Id,
            Nome = empresa.Nome,
            Slug = empresa.Slug,
            FusoHorario = empresa.FusoHorario,
            Ativa = empresa.Ativa,
            CorPrimaria = empresa.CorPrimaria,
            PlanoId = empresa.PlanoId,
            DataVencimento = empresa.DataVencimento,
            CriadoEm = empresa.CriadoEm
        };
    }

    public async Task ExcluirEmpresaAsync(long id)
    {
        var empresa = await _empresaRepository.ObterPorIdAsync(id);
        if (empresa == null)
            throw AplicacaoExcecao.NaoEncontrado("Empresa não encontrada.");

        var usuariosVinculados = await _empresaRepository.ContarUsuariosVinculadosAsync(id);
        if (usuariosVinculados > 0)
            throw AplicacaoExcecao.Conflito("Não é possível excluir uma empresa com usuários vinculados. Desative a empresa em vez de excluí-la.");

        await _empresaRepository.ExcluirAsync(empresa);
    }

    public async Task<UsuarioMasterDto> CriarUsuarioMasterAsync(CriarUsuarioMasterDto dto)
    {
        if (dto.EmpresaId <= 0)
            throw AplicacaoExcecao.DadoInvalido("Selecione uma empresa válida.");

        if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Email))
            throw AplicacaoExcecao.DadoInvalido("Nome e e-mail são obrigatórios.");

        var empresa = await _empresaRepository.ObterPorIdAsync(dto.EmpresaId);
        if (empresa == null)
            throw AplicacaoExcecao.NaoEncontrado("Empresa não encontrada.");

        await _permissaoService.GarantirCatalogoEPerfisPadraoAsync(empresa.Id);

        var codigoPerfil = string.IsNullOrWhiteSpace(dto.CodigoPerfil)
            ? ConstantesAutenticacao.CodigosPerfil.Proprietario
            : dto.CodigoPerfil.Trim().ToUpperInvariant();

        var resultado = await VincularOuCriarUsuarioAsync(
            empresaId: empresa.Id,
            nome: dto.Nome,
            email: dto.Email,
            telefone: dto.Telefone,
            senhaProvisoria: dto.SenhaProvisoria,
            codigoPerfil: codigoPerfil,
            ativo: dto.Ativo);

        resultado.Empresa = empresa.Nome;
        return resultado;
    }

    private async Task<UsuarioMasterDto> VincularOuCriarUsuarioAsync(
        long empresaId,
        string nome,
        string email,
        string? telefone,
        string senhaProvisoria,
        string codigoPerfil,
        bool ativo)
    {
        var perfisEmpresa = await _perfilRepository.ListarTodosDaEmpresaAsync(empresaId);
        var perfilAlvo = perfisEmpresa.FirstOrDefault(p => p.Codigo == codigoPerfil && p.Ativo)
            ?? perfisEmpresa.FirstOrDefault(p => p.Ativo);

        if (perfilAlvo == null)
            throw AplicacaoExcecao.DadoInvalido("Nenhum perfil ativo encontrado para a empresa selecionada.");

        var emailNormalizado = email.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);

        if (usuario == null)
        {
            if (string.IsNullOrWhiteSpace(senhaProvisoria) || senhaProvisoria.Length < 8)
                throw AplicacaoExcecao.DadoInvalido("A senha provisória deve ter no mínimo 8 caracteres.");

            usuario = new Usuario
            {
                Nome = nome.Trim(),
                Email = emailNormalizado,
                Telefone = telefone?.Trim(),
                HashSenha = _passwordHasher.HashPassword(new object(), senhaProvisoria),
                ExigeTrocaSenha = true,
                Ativo = true,
                CriadoEm = DateTime.UtcNow
            };

            await _usuarioRepository.AdicionarUsuarioAsync(usuario);
        }
        else
        {
            var jaVinculado = await _usuarioRepository.ExisteVinculoNaEmpresaAsync(usuario.Id, empresaId);
            if (jaVinculado)
                throw AplicacaoExcecao.Conflito("Este e-mail já está vinculado a esta empresa.");
        }

        var vinculo = new UsuarioEmpresa
        {
            UsuarioId = usuario.Id,
            EmpresaId = empresaId,
            Ativo = ativo,
            CriadoEm = DateTime.UtcNow
        };

        await _usuarioRepository.AdicionarVinculoAsync(vinculo);
        await _usuarioRepository.DefinirPerfisDoVinculoAsync(vinculo.Id, empresaId, [perfilAlvo.Id]);

        return new UsuarioMasterDto
        {
            UsuarioEmpresaId = vinculo.Id,
            UsuarioId = usuario.Id,
            EmpresaId = empresaId,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Telefone = usuario.Telefone,
            Perfil = perfilAlvo.Nome,
            Ativo = vinculo.Ativo && usuario.Ativo
        };
    }

    private static string? NormalizarCorPrimaria(string? cor)
    {
        if (string.IsNullOrWhiteSpace(cor))
            return null;

        var valor = cor.Trim().ToUpperInvariant();
        if (!Regex.IsMatch(valor, @"^#[0-9A-F]{6}$"))
            throw AplicacaoExcecao.DadoInvalido("Cor primária inválida. Informe no formato hexadecimal #RRGGBB.");

        return valor;
    }

    private static string GerarSlug(string texto)
    {
        var normalizado = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalizado.Length);
        foreach (var c in normalizado)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        var semAcentos = sb.ToString().Normalize(NormalizationForm.FormC);
        var slug = Regex.Replace(semAcentos, @"[^a-z0-9]+", "-").Trim('-');
        return slug.Length > 100 ? slug[..100].TrimEnd('-') : slug;
    }
}
