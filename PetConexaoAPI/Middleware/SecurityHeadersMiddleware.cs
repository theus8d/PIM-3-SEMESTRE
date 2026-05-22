using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace PetConexaoAPI.Middleware
{
    /// <summary>
    /// Middleware responsável por adicionar headers de segurança em TODAS as respostas HTTP.
    /// Protege contra: Clickjacking, MIME Sniffing, XSS, etc.
    /// OWASP Top 10: A01 - Broken Access Control, A05 - Security Misconfiguration
    /// </summary>
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SecurityHeadersMiddleware> _logger;

        public SecurityHeadersMiddleware(RequestDelegate next, ILogger<SecurityHeadersMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Adicionar headers de segurança em TODAS as respostas
            context.Response.OnStarting(() =>
            {
                // 1. X-Frame-Options: Protege contra Clickjacking
                // DENY = não pode ser embutida em iframe em nenhum lugar
                if (!context.Response.Headers.ContainsKey("X-Frame-Options"))
                    context.Response.Headers.Add("X-Frame-Options", "DENY");

                // 2. X-Content-Type-Options: Protege contra MIME sniffing
                // nosniff = respeita o Content-Type informado, não detecta automaticamente
                if (!context.Response.Headers.ContainsKey("X-Content-Type-Options"))
                    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");

                // 3. X-XSS-Protection: Ativa proteção contra XSS no navegador
                // mode=block = bloqueia a página se detectar XSS
                if (!context.Response.Headers.ContainsKey("X-XSS-Protection"))
                    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");

                // 4. Content-Security-Policy: Controla quais recursos podem ser carregados
                // Altamente configurável - este é um exemplo restritivo
                if (!context.Response.Headers.ContainsKey("Content-Security-Policy"))
                {
                    var csp = "default-src 'self'; " +
                             "script-src 'self' cdn.jsdelivr.net unpkg.com; " +  // ✅ Removido 'unsafe-inline'
                             "style-src 'self' 'unsafe-inline' fonts.googleapis.com cdn.jsdelivr.net; " +
                             "font-src 'self' fonts.gstatic.com; " +
                             "img-src 'self' data: https:; " +
                             "connect-src 'self' https://viacep.com.br; " +
                             "frame-ancestors 'none'; " +
                             "base-uri 'self'; " +
                             "form-action 'self'";
                    context.Response.Headers.Add("Content-Security-Policy", csp);
                }

                // 5. Referrer-Policy: Controla quanto informação de referrer é compartilhada
                // strict-origin-when-cross-origin = envia apenas origin em requisições cross-origin
                if (!context.Response.Headers.ContainsKey("Referrer-Policy"))
                    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");

                // 6. Permissions-Policy (antigo Feature-Policy): Restringe APIs do navegador
                if (!context.Response.Headers.ContainsKey("Permissions-Policy"))
                {
                    context.Response.Headers.Add("Permissions-Policy",
                        "geolocation=(), " +
                        "microphone=(), " +
                        "camera=(), " +
                        "usb=(), " +
                        "gyroscope=(), " +
                        "magnetometer=(), " +
                        "payment=()");
                }

                // 7. Strict-Transport-Security (HTTPS only): Força HTTPS por 1 ano
                // includeSubDomains = aplica para subdomínios também
                // preload = permite ser incluído no HSTS preload list dos navegadores
                if (!context.Response.Headers.ContainsKey("Strict-Transport-Security") && context.Request.IsHttps)
                {
                    // ✅ Corrigido: Só adicionar em HTTPS (não em HTTP)
                    context.Response.Headers.Add("Strict-Transport-Security",
                        "max-age=31536000; includeSubDomains; preload");
                }

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}
