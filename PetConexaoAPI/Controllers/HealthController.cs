using Microsoft.AspNetCore.Mvc;
using PetConexaoAPI.Data;
using StackExchange.Redis;

namespace PetConexaoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly PetConexaoContext _context;
        private readonly IConnectionMultiplexer _redis;
        private readonly ILogger<HealthController> _logger;

        public HealthController(PetConexaoContext context, IConnectionMultiplexer redis, ILogger<HealthController> logger)
        {
            _context = context;
            _redis = redis;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetHealth()
        {
            try
            {
                var checks = new Dictionary<string, object>();

                // Verificar Database
                var dbOk = await CheckDatabaseAsync();
                checks.Add("database", new { status = dbOk ? "healthy" : "unhealthy" });

                // Verificar Redis
                var redisOk = await CheckRedisAsync();
                checks.Add("redis", new { status = redisOk ? "healthy" : "unhealthy" });

                var overallStatus = dbOk && redisOk ? "healthy" : "degraded";
                var statusCode = dbOk && redisOk ? 200 : 503;

                return StatusCode(statusCode, new
                {
                    status = overallStatus,
                    timestamp = DateTime.UtcNow,
                    uptime = GC.GetTotalMemory(false),
                    checks = checks
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar saúde");
                return StatusCode(503, new { status = "unhealthy", error = ex.Message });
            }
        }

        [HttpGet("live")]
        public IActionResult GetLive()
        {
            return Ok(new { status = "alive", timestamp = DateTime.UtcNow });
        }

        [HttpGet("ready")]
        public async Task<IActionResult> GetReady()
        {
            try
            {
                // Testar conexão com BD
                await _context.Database.CanConnectAsync();
                
                // Testar connection com Redis
                await _redis.GetDatabase().PingAsync();

                return Ok(new { ready = true, timestamp = DateTime.UtcNow });
            }
            catch
            {
                return StatusCode(503, new { ready = false, timestamp = DateTime.UtcNow });
            }
        }

        private async Task<bool> CheckDatabaseAsync()
        {
            try
            {
                return await _context.Database.CanConnectAsync();
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> CheckRedisAsync()
        {
            try
            {
                var pong = await _redis.GetDatabase().PingAsync();
                return pong != TimeSpan.Zero;
            }
            catch
            {
                return false;
            }
        }
    }
}
