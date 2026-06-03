using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Services;
using System.Collections.Generic;
using System.Linq;

namespace PetConexaoAPI.Controllers
{
    /// <summary>
    /// Endpoints para conformidade com LGPD/GDPR
    /// Implementa direitos do usuário conforme lei de proteção de dados
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class LgpdController : ControllerBase
    {
        private readonly IDataDeletionService _dataDeletionService;
        private readonly IDataExportService _dataExportService;
        private readonly IConsentManagementService _consentService;

        public LgpdController(
            IDataDeletionService dataDeletionService,
            IDataExportService dataExportService,
            IConsentManagementService consentService)
        {
            _dataDeletionService = dataDeletionService;
            _dataExportService = dataExportService;
            _consentService = consentService;
        }

        /// <summary>
        /// Solicitar deletar conta de usuário (30 dias de período de graça)
        /// </summary>
        [HttpPost("deletar-conta")]
        [ProducesResponseType(typeof(DeleteAccountResponseDto), 200)]
        [ProducesResponseType(typeof(ApiResponse), 400)]
        public async Task<IActionResult> RequestDeleteAccount([FromBody] DeleteAccountRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid || !request.Confirmed)
                    return BadRequest(new ApiResponse { Sucesso = false, Mensagem = "Confirmação obrigatória" });

                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (usuarioId == 0)
                    return Unauthorized(new ApiResponse { Sucesso = false, Mensagem = "Usuário não identificado" });

                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var result = await _dataDeletionService.RequestAccountDeletionAsync(usuarioId, request.Reason, ipAddress);

                return Ok(new ApiResponse { Sucesso = true, Mensagem = result.Message, Dados = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Confirmar deletar conta via email
        /// </summary>
        [HttpPost("confirmar-delecao")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        public async Task<IActionResult> ConfirmDeleteAccount([FromBody] ConfirmDeleteAccountRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid || string.IsNullOrEmpty(request.ConfirmationToken))
                    return BadRequest(new ApiResponse { Sucesso = false, Mensagem = "Token inválido" });

                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var success = await _dataDeletionService.ConfirmAccountDeletionAsync(usuarioId, request.ConfirmationToken);

                if (!success)
                    return BadRequest(new ApiResponse { Sucesso = false, Mensagem = "Falha ao confirmar deleção" });

                return Ok(new ApiResponse { Sucesso = true, Mensagem = "Deleção confirmada" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Cancelar solicitação de deleção durante período de graça
        /// </summary>
        [HttpPost("cancelar-delecao/{deletionRequestId}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        public async Task<IActionResult> CancelDeleteAccount(int deletionRequestId)
        {
            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var result = await _dataDeletionService.CancelAccountDeletionAsync(deletionRequestId, ipAddress);

                if (!result)
                    return NotFound(new ApiResponse { Sucesso = false, Mensagem = "Solicitação não encontrada" });

                return Ok(new ApiResponse { Sucesso = true, Mensagem = "Deleção cancelada" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Verificar status de solicitação de deleção
        /// </summary>
        [HttpGet("status-delecao")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        public async Task<IActionResult> GetDeletionStatus()
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var deletionRequest = await _dataDeletionService.GetDeletionRequestAsync(usuarioId);

                return Ok(new ApiResponse
                {
                    Sucesso = true,
                    Mensagem = deletionRequest == null ? "Nenhuma solicitação ativa" : $"Status: {deletionRequest.Status}",
                    Dados = deletionRequest
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Exportar todos os dados do usuário em JSON (Data Portability)
        /// </summary>
        [HttpGet("exportar-dados")]
        [ProducesResponseType(typeof(DataExportDto), 200)]
        public async Task<IActionResult> ExportData()
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                await _dataExportService.LogExportRequestAsync(usuarioId, "JSON", ipAddress);
                var data = await _dataExportService.ExportUserDataAsync(usuarioId);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Exportar dados em formato CSV
        /// </summary>
        [HttpGet("exportar-csv")]
        [ProducesResponseType(typeof(string), 200)]
        [Produces("text/csv")]
        public async Task<IActionResult> ExportDataAsCsv()
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                await _dataExportService.LogExportRequestAsync(usuarioId, "CSV", ipAddress);
                var csvData = await _dataExportService.ExportUserDataAsCsvAsync(usuarioId);

                return File(System.Text.Encoding.UTF8.GetBytes(csvData), "text/csv", $"dados-{DateTime.UtcNow:yyyyMMdd-HHmmss}.csv");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Obter status de todos os consentimentos do usuário
        /// </summary>
        [HttpGet("consentimentos")]
        [ProducesResponseType(typeof(UserConsentStatusDto), 200)]
        public async Task<IActionResult> GetConsents()
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var consents = await _consentService.GetUserConsentsAsync(usuarioId);
                return Ok(consents);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Aceitar ou revogar consentimento específico
        /// </summary>
        [HttpPost("consentimentos")]
        [ProducesResponseType(typeof(ConsentResponseDto), 200)]
        public async Task<IActionResult> ManageConsent([FromBody] ManageConsentRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid || string.IsNullOrEmpty(request.Type))
                    return BadRequest(new ApiResponse { Sucesso = false, Mensagem = "Tipo inválido" });

                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = Request.Headers["User-Agent"].ToString();

                var result = await _consentService.UpsertConsentAsync(usuarioId, request.Type, request.Granted, ipAddress, userAgent);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Aceitar múltiplos consentimentos (cookie banner)
        /// </summary>
        [HttpPost("consentimentos/multiplos")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(List<ConsentResponseDto>), 200)]
        public async Task<IActionResult> AcceptMultipleConsents([FromBody] AcceptMultipleConsentsRequestDto request)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (usuarioId == 0)
                    return Unauthorized(new ApiResponse { Sucesso = false, Mensagem = "Usuário não identificado" });

                if (request?.Types == null || request.Types.Count == 0)
                    return BadRequest(new ApiResponse { Sucesso = false, Mensagem = "Lista de consentimentos vazia" });

                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = Request.Headers["User-Agent"].ToString();

                var results = await _consentService.AcceptMultipleConsentsAsync(usuarioId, request.Types, ipAddress, userAgent);
                return Ok(results);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Revogar consentimento específico
        /// </summary>
        [HttpDelete("consentimentos/{type}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        public async Task<IActionResult> RevokeConsent(string type)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                var result = await _consentService.RevokeConsentAsync(usuarioId, type, ipAddress);
                return Ok(new ApiResponse { Sucesso = true, Mensagem = $"Consentimento '{type}' revogado", Dados = result });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse { Sucesso = false, Mensagem = ex.Message });
            }
        }
    }
}
