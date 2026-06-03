using System.Security.Claims;
using PetConexaoAPI.Services;

namespace PetConexaoAPI.Middleware
{
    /// <summary>
    /// Middleware CSRF Protection
    /// Valida tokens CSRF em POST, PUT, DELETE, PATCH
    /// Ignora GET, HEAD, OPTIONS (métodos idempotentes)
    /// NOVO FASE 2: Problema 4 - CSRF Protection
    /// </summary>
    public class CSRFProtectionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CSRFProtectionMiddleware> _logger;
        
        // Métodos que requerem proteção CSRF
        private static readonly HashSet<string> ProtectedMethods = new()
        {
            "POST",
            "PUT",
            "DELETE",
            "PATCH"
        };

        // Rotas que NÃO requerem CSRF (ex: geração de token, públicas)
        private static readonly HashSet<string> ExemptedRoutes = new()
        {
            "/api/v1/usuarios/csrf-token",      // GET token
            "/api/v1/usuarios/login",            // Login público
            "/api/v1/usuarios/cadastro",         // Cadastro público
<<<<<<< HEAD
            "/api/v1/usuarios/cadastro-cuidador", // Cadastro de cuidador público
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
            "/api/v1/usuarios/logout",           // Logout usa refresh token
            "/health",                           // Health check
            "/swagger",                          // Swagger/documentação
        };

        public CSRFProtectionMiddleware(RequestDelegate next, ILogger<CSRFProtectionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ICSRFTokenService csrfTokenService)
        {
            // Verificar se método requer CSRF
            if (!ProtectedMethods.Contains(context.Request.Method))
            {
                await _next(context);
                return;
            }

            // Verificar se rota está isenta
            var path = context.Request.Path.Value?.ToLower() ?? "";
            if (ExemptedRoutes.Any(r => path.Contains(r.ToLower())))
            {
                await _next(context);
                return;
            }

            // Verificar se usuário autenticado (tokens CSRF só válidos para usuários autenticados)
            var usuarioIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
            if (usuarioIdClaim == null || !int.TryParse(usuarioIdClaim.Value, out var usuarioId))
            {
                _logger.LogWarning("⚠️  Tentativa de {Method} sem autenticação em {Path}", context.Request.Method, path);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(new
                {
                    sucesso = false,
                    mensagem = "Autenticação requerida"
                });
                return;
            }

            // Obter token CSRF do header X-CSRF-TOKEN
            var csrfToken = context.Request.Headers["X-CSRF-TOKEN"].ToString();

            if (string.IsNullOrWhiteSpace(csrfToken))
            {
                _logger.LogWarning("⚠️  {Method} em {Path} sem token CSRF para usuário {UserId}", 
                    context.Request.Method, path, usuarioId);
                
                context.Response.StatusCode = 403;
                await context.Response.WriteAsJsonAsync(new
                {
                    sucesso = false,
                    mensagem = "Token CSRF faltando ou inválido"
                });
                return;
            }

            // Validar token CSRF
            var isValid = await csrfTokenService.ValidateTokenAsync(csrfToken, usuarioId);

            if (!isValid)
            {
                _logger.LogWarning("🚨 Tentativa de CSRF detectada: {Method} {Path} usuário {UserId} token {Token}", 
                    context.Request.Method, path, usuarioId, csrfToken[..10]);
                
                context.Response.StatusCode = 403;
                await context.Response.WriteAsJsonAsync(new
                {
                    sucesso = false,
                    mensagem = "Token CSRF inválido ou expirado"
                });
                return;
            }

            _logger.LogInformation("✅ CSRF validado: {Method} {Path} usuário {UserId}", 
                context.Request.Method, path, usuarioId);

            await _next(context);
        }
    }

    /// <summary>
    /// Extensão para registrar CSRFProtectionMiddleware na pipeline
    /// </summary>
    public static class CSRFProtectionMiddlewareExtensions
    {
        public static IApplicationBuilder UseCSRFProtection(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<CSRFProtectionMiddleware>();
        }
    }
}
