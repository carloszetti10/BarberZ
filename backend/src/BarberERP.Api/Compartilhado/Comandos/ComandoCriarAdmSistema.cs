using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.AdminSistema.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BarberERP.Api.Compartilhado.Comandos;

/// <summary>
/// Comando CLI para criar o Administrador Master do sistema na tabela "administradores_sistema".
/// Uso:
/// dotnet run --project backend/src/BarberERP.Api/BarberERP.Api.csproj -- criar-admsistema --nome "Carlos" --email "admin@barbererp.com.br" --senha "Senha123"
/// </summary>
public static class ComandoCriarAdmSistema
{
    public static async Task<int> ExecutarAsync(AppDbContext db, string[] args)
    {
        var nome = LerArgumento(args, "--nome");
        var email = LerArgumento(args, "--email");
        var senha = LerArgumento(args, "--senha");

        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
        {
            Console.WriteLine("Uso: criar-admsistema --nome \"Nome\" --email \"admin@dominio.com\" --senha \"Senha123\"");
            return 1;
        }

        if (senha.Length < 8 || !senha.Any(char.IsLetter) || !senha.Any(char.IsDigit))
        {
            Console.WriteLine("Erro: a senha deve ter no mínimo 8 caracteres contendo letras e números.");
            return 1;
        }

        var emailNormalizado = email.Trim().ToLowerInvariant();
        var jaExiste = await db.AdministradoresSistema.AnyAsync(a => a.Email == emailNormalizado);

        if (jaExiste)
        {
            Console.WriteLine($"Já existe um Administrador Master cadastrado com o e-mail {emailNormalizado}.");
            return 1;
        }

        var passwordHasher = new PasswordHasher<object>();
        var adm = new AdministradorSistema
        {
            Nome = nome.Trim(),
            Email = emailNormalizado,
            HashSenha = passwordHasher.HashPassword(new object(), senha),
            ExigeTrocaSenha = true,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };

        db.AdministradoresSistema.Add(adm);
        await db.SaveChangesAsync();

        Console.WriteLine($"Administrador Master criado com sucesso! Id={adm.Id}, Email={adm.Email}");
        return 0;
    }

    private static string? LerArgumento(string[] args, string chave)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i].Equals(chave, StringComparison.OrdinalIgnoreCase))
                return args[i + 1];
        }

        return null;
    }
}
