using BarberERP.Api.Compartilhado.Auditoria;
using BarberERP.Api.Compartilhado.Autenticacao;
using BarberERP.Api.Compartilhado.Autorizacao;
using BarberERP.Api.Compartilhado.Comandos;
using BarberERP.Api.Compartilhado.Contexto;
using BarberERP.Api.Compartilhado.Excecoes;
using BarberERP.Api.Compartilhado.Middlewares;
using BarberERP.Api.Compartilhado.Persistencia;
using BarberERP.Api.Modulos.AdminSistema.Repositories;
using BarberERP.Api.Modulos.Autenticacao.Repositories;
using BarberERP.Api.Modulos.Autenticacao.Services;
using BarberERP.Api.Modulos.Empresas.Repositories;
using BarberERP.Api.Modulos.Empresas.Services;
using BarberERP.Api.Modulos.Usuarios.Repositories;
using BarberERP.Api.Modulos.Usuarios.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Context;

var builder = WebApplication.CreateBuilder(args);

// 1. Serilog (console + arquivo diário)
builder.Host.UseSerilog((contexto, config) =>
{
    config.ReadFrom.Configuration(contexto.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/barber-erp-.log", rollingInterval: RollingInterval.Day);
});

// 2. Configurações e Contexto
builder.Services.Configure<OpcoesAutenticacao>(
    builder.Configuration.GetSection(OpcoesAutenticacao.SecaoConfiguracao));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioLogado, UsuarioLogado>();
builder.Services.AddScoped<IsolamentoEmpresaInterceptor>();
builder.Services.AddScoped<AuditoriaInterceptor>();

// 3. Banco de Dados (PostgreSQL + Interceptors de Isolamento e Auditoria)
var stringConexao = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection não configurada.");

builder.Services.AddDbContext<AppDbContext>((serviceProvider, opcoes) =>
{
    var isolamentoInterceptor = serviceProvider.GetRequiredService<IsolamentoEmpresaInterceptor>();
    var auditoriaInterceptor = serviceProvider.GetRequiredService<AuditoriaInterceptor>();
    opcoes.UseNpgsql(stringConexao)
        .AddInterceptors(isolamentoInterceptor, auditoriaInterceptor);
});

// 4. Repositórios e Serviços dos Módulos
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IAdmSistemaRepository, AdmSistemaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPerfilRepository, PerfilRepository>();
builder.Services.AddScoped<IPermissaoRepository, PermissaoRepository>();
builder.Services.AddScoped<IProvedorIdentidadeAutenticacao, ProvedorIdentidadeAutenticacao>();
builder.Services.AddScoped<IPermissaoService, PermissaoService>();
builder.Services.AddScoped<IPerfilService, PerfilService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddScoped<IEmpresaService, EmpresaService>();

builder.Services.AddScoped<ISessaoRepository, SessaoRepository>();
builder.Services.AddScoped<IRastroSegurancaRepository, RastroSegurancaRepository>();
builder.Services.AddScoped<IAutenticacaoService, AutenticacaoService>();

// 5. Autenticação por Cookie HttpOnly e Autorização dinâmica por permissões
builder.Services
    .AddAuthentication(AutenticacaoCookieHandler.NomeEsquema)
    .AddScheme<AuthenticationSchemeOptions, AutenticacaoCookieHandler>(
        AutenticacaoCookieHandler.NomeEsquema, _ => { });

builder.Services.AddAuthorization(opcoes =>
{
    opcoes.AddPolicy("SomenteAdmSistema", politica =>
        politica.RequireClaim(ConstantesAutenticacao.Claims.Papel, ConstantesAutenticacao.Papeis.AdmSistema));
});
builder.Services.AddSingleton<IAuthorizationPolicyProvider, ProvedorPoliticasPermissao>();
builder.Services.AddScoped<IAuthorizationHandler, PermissaoAuthorizationHandler>();

// 6. CORS restrito ao frontend (necessário para enviar cookies com credentials: include)
var origensPermitidas = builder.Configuration.GetSection("Cors:OrigensPermitidas").Get<string[]>() ?? [];
builder.Services.AddCors(opcoes =>
{
    opcoes.AddDefaultPolicy(politica =>
    {
        politica.WithOrigins(origensPermitidas)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// 7. Controllers, Tratador Global de Exceções e Swagger
builder.Services.AddControllers();
builder.Services.AddExceptionHandler<TratadorGlobalExcecoes>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Executa comandos administrativos via CLI sem subir o servidor HTTP.
if (args.Length > 0 && args[0].Equals("criar-admsistema", StringComparison.OrdinalIgnoreCase))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var codigoSaida = await ComandoCriarAdmSistema.ExecutarAsync(db, args);
    Environment.ExitCode = codigoSaida;
    return;
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseMiddleware<ProtecaoCsrfMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

// Enriquece todos os logs do Serilog com EmpresaId, UsuarioId e CorrelationId da requisição.
app.Use(async (contexto, proximo) =>
{
    var usuarioLogado = contexto.RequestServices.GetRequiredService<IUsuarioLogado>();
    var temEmpresa = usuarioLogado.EstaAutenticado
        && usuarioLogado.Papel != ConstantesAutenticacao.Papeis.AdmSistema;
    var empresaId = temEmpresa ? usuarioLogado.EmpresaId.ToString() : "-";
    var usuarioId = usuarioLogado.EstaAutenticado ? usuarioLogado.UsuarioId.ToString() : "-";

    using (LogContext.PushProperty("EmpresaId", empresaId))
    using (LogContext.PushProperty("UsuarioId", usuarioId))
    using (LogContext.PushProperty("CorrelationId", usuarioLogado.CorrelationId))
    {
        await proximo();
    }
});

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
