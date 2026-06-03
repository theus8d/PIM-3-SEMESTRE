using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PetConexaoAPI.Services;
using PetConexaoAPI.DTOs;

namespace PetConexaoAPI.Controllers
{
    /// <summary>
    /// Controller para gerenciamento de analytics e dashboards
    /// Endpoints acessíveis apenas para administradores
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize(Roles = "Admin")] // Todos os endpoints requerem role Admin
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(IAnalyticsService analyticsService, ILogger<AnalyticsController> logger)
        {
            _analyticsService = analyticsService ?? throw new ArgumentNullException(nameof(analyticsService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// GET: api/analytics/dashboard
        /// Obtém um dashboard com as principais métricas do sistema
        /// Acesso: Apenas administradores (role: Admin)
        /// </summary>
        /// <returns>Dashboard com métricas agregadas</returns>
        [HttpGet("dashboard")]
        [ProducesResponseType(typeof(DashboardDTO), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<DashboardDTO>> ObterDashboard()
        {
            try
            {
                _logger.LogInformation("Dashboard analytics consultado");

                var dashboard = await _analyticsService.ObterDashboard();

                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter dashboard");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// GET: api/analytics/agendamentos-por-mes
        /// Obtém contagem de agendamentos agrupados por mês (últimos 12 meses)
        /// Acesso: Apenas administradores (role: Admin)
        /// </summary>
        /// <returns>Série temporal de agendamentos</returns>
        [HttpGet("agendamentos-por-mes")]
        [ProducesResponseType(typeof(AgendamentosPorMesDTO), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<AgendamentosPorMesDTO>> ObterAgendamentosPorMes()
        {
            try
            {
                _logger.LogInformation("Análise de agendamentos por mês consultada");

                var dados = await _analyticsService.ObterAgendamentosPorMes();

                return Ok(dados);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter agendamentos por mês");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// GET: api/analytics/cuidadores-top-avaliados
        /// Obtém ranking dos 10 cuidadores melhor avaliados
        /// Acesso: Apenas administradores (role: Admin)
        /// </summary>
        /// <returns>Ranking de cuidadores com métricas de retenção</returns>
        [HttpGet("cuidadores-top-avaliados")]
        [ProducesResponseType(typeof(CuidadorTopDTO), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<CuidadorTopDTO>> ObterCuidadoresTopAvaliados()
        {
            try
            {
                _logger.LogInformation("Análise de cuidadores top consultada");

                var cuidadores = await _analyticsService.ObterCuidadoresTopAvaliados();

                return Ok(cuidadores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter cuidadores top avaliados");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// GET: api/analytics/estatisticas-gerais
        /// Obtém estatísticas gerais do sistema: usuários ativos, crescimento, NPS, etc
        /// Acesso: Apenas administradores (role: Admin)
        /// </summary>
        /// <returns>Estatísticas agregadas do sistema</returns>
        [HttpGet("estatisticas-gerais")]
        [ProducesResponseType(typeof(EstatisticasGeraisDTO), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<EstatisticasGeraisDTO>> ObterEstatisticasGerais()
        {
            try
            {
                _logger.LogInformation("Estatísticas gerais consultadas");

                var stats = await _analyticsService.ObterEstatisticasGerais();

                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter estatísticas gerais");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// GET: api/analytics/satisfacao-media
        /// Obtém análise de satisfação dos usuários com distribuição por faixas
        /// Acesso: Apenas administradores (role: Admin)
        /// </summary>
        /// <returns>Análise de satisfação com distribuição</returns>
        [HttpGet("satisfacao-media")]
        [ProducesResponseType(typeof(SatisfacaoMediaDTO), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<SatisfacaoMediaDTO>> ObterSatisfacaoMedia()
        {
            try
            {
                _logger.LogInformation("Análise de satisfação consultada");

                var satisfacao = await _analyticsService.ObterSatisfacaoMedia();

                return Ok(satisfacao);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter satisfação média");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// GET: api/analytics/health
        /// Verifica o status do serviço de analytics
        /// Acesso: Qualquer pessoa autenticada
        /// </summary>
        /// <returns>Status do serviço</returns>
        [HttpGet("health")]
        [AllowAnonymous]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
        public IActionResult Health()
        {
            try
            {
                _logger.LogInformation("Health check de analytics realizado");
                return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no health check de analytics");
                return StatusCode(500, new { status = "unhealthy", erro = ex.Message });
            }
        }
    }
}
