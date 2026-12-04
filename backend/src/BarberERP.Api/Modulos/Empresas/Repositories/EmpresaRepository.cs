using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.Empresas.Dtos;
using BarberERP.Api.Modulos.Empresas.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Modulos.Empresas.Repositories;

public class EmpresaRepository : IEmpresaRepository
{
    private readonly AppDbContext _db;

    public EmpresaRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<EmpresaMasterDto>> ListarEmpresasComResumoAsync()
    {
        var empresas = await _db.Empresas
            .AsNoTracking()
            .OrderByDescending(e => e.CriadoEm)
            .ToListAsync();

        var vinculos = await _db.UsuarioEmpresas
            .AsNoTracking()
            .Include(ue => ue.Usuario)
            .Include(ue => ue.Perfis)
                .ThenInclude(up => up.Perfil)
            .ToListAsync();

        var porEmpresa = vinculos
            .GroupBy(v => v.EmpresaId)
            .ToDictionary(g => g.Key, g => g.ToList());

        return empresas.Select(e =>
        {
            porEmpresa.TryGetValue(e.Id, out var listaVinculos);
            listaVinculos ??= [];

            var proprietario = listaVinculos.FirstOrDefault(v =>
                v.Perfis.Any(p => p.Perfil.Codigo == ConstantesAutenticacao.CodigosPerfil.Proprietario))
                ?? listaVinculos.FirstOrDefault();

            return new EmpresaMasterDto
            {
                Id = e.Id,
                Nome = e.Nome,
                Slug = e.Slug,
                FusoHorario = e.FusoHorario,
                Ativa = e.Ativa,
                CorPrimaria = e.CorPrimaria,
                PlanoId = e.PlanoId,
                DataVencimento = e.DataVencimento,
                CriadoEm = e.CriadoEm,
                ResponsavelNome = proprietario?.Usuario.Nome,
                ResponsavelEmail = proprietario?.Usuario.Email,
                TotalUsuarios = listaVinculos.Count
            };
        }).ToList();
    }

    public async Task<IReadOnlyList<UsuarioMasterDto>> ListarUsuariosMasterAsync()
    {
        var vinculos = await _db.UsuarioEmpresas
            .AsNoTracking()
            .Include(ue => ue.Usuario)
            .Include(ue => ue.Empresa)
            .Include(ue => ue.Perfis)
                .ThenInclude(up => up.Perfil)
            .OrderByDescending(ue => ue.CriadoEm)
            .ToListAsync();

        return vinculos.Select(ue => new UsuarioMasterDto
        {
            UsuarioEmpresaId = ue.Id,
            UsuarioId = ue.UsuarioId,
            EmpresaId = ue.EmpresaId,
            Nome = ue.Usuario.Nome,
            Email = ue.Usuario.Email,
            Telefone = ue.Usuario.Telefone,
            Empresa = ue.Empresa.Nome,
            Perfil = ue.Perfis.Count > 0
                ? string.Join(", ", ue.Perfis.Select(p => p.Perfil.Nome))
                : "Sem perfil",
            Ativo = ue.Ativo && ue.Usuario.Ativo
        }).ToList();
    }

    public async Task<Empresa?> ObterPorIdAsync(long id)
    {
        return await _db.Empresas.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<bool> ExisteSlugAsync(string slug, long? ignorarEmpresaId = null)
    {
        return await _db.Empresas
            .AsNoTracking()
            .AnyAsync(e => e.Slug == slug && (!ignorarEmpresaId.HasValue || e.Id != ignorarEmpresaId.Value));
    }

    public async Task<int> ContarUsuariosVinculadosAsync(long empresaId)
    {
        return await _db.UsuarioEmpresas
            .AsNoTracking()
            .CountAsync(ue => ue.EmpresaId == empresaId);
    }

    public async Task AdicionarAsync(Empresa empresa)
    {
        _db.Empresas.Add(empresa);
        await _db.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Empresa empresa)
    {
        _db.Empresas.Update(empresa);
        await _db.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Empresa empresa)
    {
        var perfis = await _db.Perfis
            .Where(p => p.EmpresaId == empresa.Id)
            .ToListAsync();

        if (perfis.Count > 0)
            _db.Perfis.RemoveRange(perfis);

        _db.Empresas.Remove(empresa);
        await _db.SaveChangesAsync();
    }
}
