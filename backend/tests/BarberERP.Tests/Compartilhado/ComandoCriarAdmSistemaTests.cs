using BarberERP.Api.Compartilhado.Comandos;
using BarberERP.Api.Compartilhado.Persistencia;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BarberERP.Tests.Compartilhado;

public class ComandoCriarAdmSistemaTests
{
    [Fact]
    public async Task ExecutarAsync_DadosValidos_DeveCriarAdmSistemaComHash()
    {
        await using var db = CriarDb();

        var codigo = await ComandoCriarAdmSistema.ExecutarAsync(db, [
            "criar-admsistema",
            "--nome", "Carlos Admin",
            "--email", "ADMIN@BarberERP.com.br",
            "--senha", "Senha123"
        ]);

        Assert.Equal(0, codigo);

        var adm = await db.AdministradoresSistema.SingleAsync();
        Assert.Equal("Carlos Admin", adm.Nome);
        Assert.Equal("admin@barbererp.com.br", adm.Email);
        Assert.True(adm.ExigeTrocaSenha);
        Assert.True(adm.Ativo);
        Assert.NotEqual("Senha123", adm.HashSenha);
    }

    [Fact]
    public async Task ExecutarAsync_EmailDuplicado_DeveRetornarCodigoErro()
    {
        await using var db = CriarDb();

        await ComandoCriarAdmSistema.ExecutarAsync(db, [
            "criar-admsistema", "--nome", "Adm 1", "--email", "admin@barber.com", "--senha", "Senha123"
        ]);

        var codigoRepetido = await ComandoCriarAdmSistema.ExecutarAsync(db, [
            "criar-admsistema", "--nome", "Adm 2", "--email", "admin@barber.com", "--senha", "Senha456"
        ]);

        Assert.Equal(1, codigoRepetido);
        Assert.Single(await db.AdministradoresSistema.ToListAsync());
    }

    [Fact]
    public async Task ExecutarAsync_SenhaFraca_DeveRetornarCodigoErro()
    {
        await using var db = CriarDb();

        var codigo = await ComandoCriarAdmSistema.ExecutarAsync(db, [
            "criar-admsistema", "--nome", "Adm", "--email", "admin@barber.com", "--senha", "12345"
        ]);

        Assert.Equal(1, codigo);
        Assert.Empty(await db.AdministradoresSistema.ToListAsync());
    }

    private static AppDbContext CriarDb()
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(opcoes);
    }
}
