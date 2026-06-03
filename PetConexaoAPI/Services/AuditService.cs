using PetConexaoAPI.Data;
using PetConexaoAPI.Models;
using Serilog.Context;
using System.Text.Json;

namespace PetConexaoAPI.Services
{
    public interface IAuditService
    {
        Task LogAuditAsync(int usuarioId, string entidade, string acao, string? entityId, object? detalhes);
    }

    public class AuditService : IAuditService
    {
        private readonly PetConexaoContext _context;
        private readonly ILogger<AuditService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditService(
            PetConexaoContext context, 
            ILogger<AuditService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAuditAsync(int usuarioId, string entidade, string acao, string? entityId, object? detalhes)
        {
            try
            {
                var httpContext = _httpContextAccessor?.HttpContext;
                var correlationId = httpContext?.Items["X-Correlation-Id"]?.ToString() ?? "N/A";
                var ipAddress = httpContext?.Connection?.RemoteIpAddress?.ToString() ?? "N/A";
                var userAgent = httpContext?.Request.Headers["User-Agent"].ToString() ?? "N/A";

                var auditLog = new AuditLog
                {
                    UsuarioId = usuarioId,
                    EntityName = entidade,
                    Action = acao,
                    EntityId = entityId,
                    NewValues = detalhes != null ? JsonSerializer.Serialize(detalhes) : null,
                    Timestamp = DateTime.UtcNow,
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    CorrelationId = correlationId
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                // Log estruturado
                _logger.LogInformation(
                    "✅ AUDIT: Usuario={UserId} | Entidade={Entidade} | Acao={Acao} | EntityId={EntityId} | IP={IP}",
                    usuarioId, entidade, acao, entityId, ipAddress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao registrar auditoria");
                // Não propaga exception para não quebrar o fluxo da requisição
            }
        }
    }
}
