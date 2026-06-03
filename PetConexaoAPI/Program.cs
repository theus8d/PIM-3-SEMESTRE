using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.ML;
using AspNetCoreRateLimit;
using StackExchange.Redis;
using Serilog;
using Serilog.Context;
using PetConexaoAPI.Data;
using PetConexaoAPI.Middleware;
using PetConexaoAPI.Services;
using PetConexaoAPI.Validators;
using PetConexaoAPI.Models;
using PetConexaoAPI.DTOs;

// Criar WebApplicationBuilder
var builder = WebApplication.CreateBuilder(args);

<<<<<<< HEAD
// Carregar variáveis do arquivo .env.local se ele existir
var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env.local");
if (File.Exists(envPath))
{
    foreach (var line in File.ReadAllLines(envPath))
    {
        if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
        var parts = line.Split('=', 2);
        if (parts.Length == 2)
        {
            var key = parts[0].Trim();
            var val = parts[1].Trim();
            // Remover aspas se houver
            if (val.StartsWith("\"") && val.EndsWith("\"")) val = val[1..^1];
            if (val.StartsWith("'") && val.EndsWith("'")) val = val[1..^1];
            Environment.SetEnvironmentVariable(key, val);
        }
    }
}

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
// ==================== VALIDAÇÃO DE VARIÁVEIS DE AMBIENTE CRÍTICAS ====================
// Falha rápido se configuração essencial está faltando
var jwtSecretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
    ?? builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtSecretKey) || jwtSecretKey.Length < 32)
{
    throw new InvalidOperationException(
        "❌ CRÍTICO: JWT_SECRET_KEY não configurada ou muito fraca!\n" +
        "Defina a variável de ambiente: JWT_SECRET_KEY com mínimo 32 caracteres.\n" +
        "Exemplo: export JWT_SECRET_KEY='seu-chave-super-secreta-com-32-caracteres-minimo'");
}

var databaseConnection = Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(databaseConnection))
{
    throw new InvalidOperationException(
        "❌ CRÍTICO: DATABASE_URL não configurada!\n" +
        "Configure a string de conexão do banco de dados.");
}

var redisConnection = Environment.GetEnvironmentVariable("REDIS_URL")
    ?? builder.Configuration.GetConnectionString("Redis")
    ?? "localhost:6379";

Log.Information("✅ Variáveis de ambiente críticas validadas");

// ==================== CONFIGURAÇÃO DE LOGGING ====================
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
    .WriteTo.Console()
    .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30)
    .CreateLogger();

builder.Host.UseSerilog();

// ==================== CONFIGURAÇÃO DE SERVIÇOS ====================

// Controllers
builder.Services.AddControllers();
builder.Services.AddHttpClient(); // Para serviços que fazem HTTP requests (CAPTCHA, etc)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Bearer Token - Copie e cole o token aqui",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

<<<<<<< HEAD
Console.WriteLine($"[DEBUG] Resolved JWT_SECRET_KEY: {jwtSecretKey}");
Console.WriteLine($"[DEBUG] Resolved DATABASE_URL: {databaseConnection}");
Console.WriteLine($"[DEBUG] Resolved REDIS_URL: {redisConnection}");

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
// Database
builder.Services.AddDbContext<PetConexaoContext>(options =>
    options.UseMySql(databaseConnection, ServerVersion.AutoDetect(databaseConnection)));

// Authentication com JWT Secret from Environment
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "PetConexaoAPI",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "PetConexaoClient",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero  // ← Sem tolerância para expiração
        };
    });

// Authorization
builder.Services.AddAuthorization(options =>
{
    // Adicionar políticas de autorização por role
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("CuidadorOnly", policy => policy.RequireRole("Cuidador"));
    options.AddPolicy("UserOrAbove", policy => policy.RequireRole("User", "Cuidador", "Admin"));
});

// CORS - Altamente restritivo (apenas localhost para dev)
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentCors", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5500", "http://127.0.0.1:5500")
              .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
              .WithHeaders("Content-Type", "Authorization", "X-Requested-With")
              .AllowCredentials()
              .WithExposedHeaders("X-Total-Count", "X-Page-number");
    });

    // Política para produção (será mais restritiva)
    options.AddPolicy("ProductionCors", policy =>
    {
        policy.WithOrigins(builder.Configuration["CorsOrigins"]?.Split(';') ?? new[] { "https://petconexao.com.br" })
              .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
              .WithHeaders("Content-Type", "Authorization")
              .AllowCredentials()
              .WithExposedHeaders("X-Total-Count");
    });
});

// Services - Core
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>(); // NOVO FASE 2: Refresh tokens com revogação
builder.Services.AddScoped<ICaptchaService, CaptchaService>(); // NOVO FASE 2: CAPTCHA protection
builder.Services.AddScoped<ICSRFTokenService, CSRFTokenService>(); // NOVO FASE 2: CSRF protection
builder.Services.AddScoped<Database>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IDataSeeder, DataSeeder>();

// Services - LGPD/GDPR Compliance (NOVO FASE 3)
builder.Services.AddScoped<IDataDeletionService, DataDeletionService>(); // Right to be forgotten
builder.Services.AddScoped<IDataExportService, DataExportService>(); // Data portability
builder.Services.AddScoped<IConsentManagementService, ConsentManagementService>(); // Consent management
Log.Information("✅ Serviços LGPD/GDPR registrados");

// Services - Analytics & Machine Learning
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IMLRecommenderService, MLRecommenderService>();
builder.Services.AddScoped<ILibrasService, LibrasService>();

// ML.NET Context (Singleton for model caching)
builder.Services.AddSingleton<MLContext>();

// Validators & HTTP
builder.Services.AddHttpContextAccessor();

// Registrar validadores FluentValidation
builder.Services.AddTransient<IValidator<Usuario>, UsuarioValidator>();
builder.Services.AddTransient<IValidator<LoginRequest>, LoginRequestValidator>();

<<<<<<< HEAD
// Registrar IMemoryCache para fallback
builder.Services.AddMemoryCache();

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
// Redis Cache - NOVO FASE 2: Cache Invalidation
try
{
    var redis = ConnectionMultiplexer.Connect(redisConnection);
    builder.Services.AddSingleton<IConnectionMultiplexer>(redis);
    builder.Services.AddScoped<ICacheService, RedisCacheService>();
    Log.Information("✅ Redis conectado com sucesso para invalidação de cache");
}
catch (Exception ex)
{
<<<<<<< HEAD
    Log.Warning(ex, "❌ Falha ao conectar Redis - ativando fallback de cache em memória local");
    builder.Services.AddScoped<ICacheService, InMemoryCacheService>();
=======
    Log.Warning(ex, "❌ Falha ao conectar Redis - cache em memória desabilitado");
    // Não registrar ICacheService se Redis não estiver disponível
    // Controllers que dependem de ICacheService falharão se Redis estiver inativo
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
}

// ==================== CONSTRUIR APP ====================
var app = builder.Build();

// Migration automática
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PetConexaoContext>();
    try
    {
        if (db.Database.GetMigrations().Any())
        {
            db.Database.Migrate();
            Log.Information("✅ Migrations aplicadas com sucesso");
        }
        else
        {
            db.Database.EnsureCreated();
            Log.Information("✅ Database criado com sucesso");
        }

        // Executar Seeder
        var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        Log.Error(ex, "❌ Erro ao aplicar migrations ou fazer seed");
    }
}

// ==================== CONFIGURAR PIPELINE ====================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware de segurança (aplicar ANTES de tudo)
app.UseMiddleware<SecurityHeadersMiddleware>();

// HTTPS obrigatório em Produção
app.UseHttpsRedirection();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Middleware customizado
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// CORS
var corsPolicyName = app.Environment.IsDevelopment() ? "DevelopmentCors" : "ProductionCors";
app.UseCors(corsPolicyName);

// Autenticação e Autorização
app.UseAuthentication();
app.UseAuthorization();

// NOVO FASE 2: CSRF Protection (após autenticação)
app.UseCSRFProtection();

// Rotas
app.MapControllers();

try
{
    Log.Information("🚀 Iniciando PetConexaoAPI em ambiente: {Environment}", app.Environment.EnvironmentName);
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "❌ Erro fatal na aplicação");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

