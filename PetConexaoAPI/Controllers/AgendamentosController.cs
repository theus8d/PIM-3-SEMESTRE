using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using PetConexaoAPI.Data;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Models;
using PetConexaoAPI.Services;
<<<<<<< HEAD
=======
using PetConexaoAPI.Services.Utils;
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
using System.Security.Claims;

namespace PetConexaoAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class AgendamentosController : ControllerBase
    {
        private readonly PetConexaoContext _context;
        private readonly ILogger<AgendamentosController> _logger;
        private readonly IAuditService _auditService;
        private readonly ICacheService _cacheService; // NOVO FASE 2: Cache Invalidation
        private readonly IValidator<Agendamento> _agendamentoValidator;

        public AgendamentosController(
            PetConexaoContext context, 
            ILogger<AgendamentosController> logger,
            IAuditService auditService,
            ICacheService cacheService, // NOVO FASE 2: Cache Invalidation
            IValidator<Agendamento> agendamentoValidator)
        {
            _context = context;
            _logger = logger;
            _auditService = auditService;
            _cacheService = cacheService; // NOVO FASE 2: Cache Invalidation
            _agendamentoValidator = agendamentoValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] Agendamento agendamento)
        {
            try
            {
                if (agendamento == null)
                {
                    return BadRequest(new { mensagem = "Dados inválidos" });
                }

                // Validar com FluentValidation
                var validationResult = await _agendamentoValidator.ValidateAsync(agendamento);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.GroupBy(x => x.PropertyName)
                        .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray());
                    return BadRequest(new { mensagem = "Validação falhou", erros = errors });
                }

                // Verificar se usuário existe
                var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == agendamento.UsuarioId);
                if (!usuarioExiste)
                {
                    return BadRequest(new { mensagem = "Usuário não encontrado" });
                }

                // Verificar se cuidador existe
                var cuidadorExiste = await _context.Cuidadores.AnyAsync(c => c.Id == agendamento.CuidadorId);
                if (!cuidadorExiste)
                {
                    return BadRequest(new { mensagem = "Cuidador não encontrado" });
                }

                // Verificar se data não é no passado
                if (agendamento.Data < DateTime.UtcNow)
                {
                    return BadRequest(new { mensagem = "Data do agendamento não pode ser no passado" });
                }

                agendamento.CriadoEm = DateTime.UtcNow;
                _context.Agendamentos.Add(agendamento);
                await _context.SaveChangesAsync();

                // NOVO FASE 2: Invalidar cache de agendamentos (estratégia centralizada)
                var cacheKeysToInvalidate = CacheKeyStrategy.InvalidarAgendamentoCompleto(agendamento.Id, agendamento.UsuarioId);
                foreach (var key in cacheKeysToInvalidate)
                {
                    await _cacheService.RemoveAsync(key);
                }
                _logger.LogInformation("✅ Cache de agendamentos invalidado");

                _logger.LogInformation("✅ Agendamento criado com sucesso: {AgendamentoId}", agendamento.Id);
                await _auditService.LogAuditAsync(agendamento.UsuarioId, "Agendamento", "CREATE", agendamento.Id.ToString(), agendamento);

<<<<<<< HEAD
                var cliente = await _context.Usuarios.FindAsync(agendamento.UsuarioId);
                var cuidador = await _context.Cuidadores.FindAsync(agendamento.CuidadorId);

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                var response = new AgendamentoResponseDTO
                {
                    Id = agendamento.Id,
                    UsuarioId = agendamento.UsuarioId,
                    CuidadorId = agendamento.CuidadorId,
                    Data = agendamento.Data,
                    Status = agendamento.Status,
<<<<<<< HEAD
                    PetNome = agendamento.PetNome,
                    PetTipo = agendamento.PetTipo,
                    PetPorte = agendamento.PetPorte,
                    Servico = agendamento.Servico,
                    CheckIn = agendamento.CheckIn,
                    CheckOut = agendamento.CheckOut,
                    Notas = agendamento.Notas,
                    Total = agendamento.Total,
                    ClienteNome = cliente?.Nome,
                    ClienteEmail = cliente?.Email,
                    CuidadorNome = cuidador?.Nome,
                    Cidade = cuidador?.Cidade,
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                    CriadoEm = agendamento.CriadoEm
                };

                return CreatedAtAction(nameof(ObterPorId), new { id = agendamento.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao criar agendamento");
                return StatusCode(500, new { erro = "Erro ao criar agendamento" });
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> ListarPorUsuario(int usuarioId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                // ✅ CORREÇÃO: Validar que o usuário autenticado == usuarioId solicitado
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

                // Impedir acesso a agendamentos de outro usuário (a menos que seja Admin)
                if (usuarioLogadoId != usuarioId && !User.IsInRole("Admin"))
                {
                    _logger.LogWarning("⚠️  Tentativa de acesso não autorizado aos agendamentos do usuário {TargetUserId} por usuário {LoggedUserId}", usuarioId, usuarioLogadoId);
                    return Forbid();
                }

                // Verificar se usuário existe
                var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == usuarioId);
                if (!usuarioExiste)
                {
                    return NotFound(new { mensagem = "Usuário não encontrado" });
                }

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var totalCount = await _context.Agendamentos
                    .Where(a => a.UsuarioId == usuarioId)
                    .CountAsync();

<<<<<<< HEAD
                var agendamentosRaw = await _context.Agendamentos
                    .Where(a => a.UsuarioId == usuarioId)
                    .OrderByDescending(a => a.CheckIn)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var agendamentos = new List<AgendamentoResponseDTO>();
                foreach (var a in agendamentosRaw)
                {
                    var cliente = await _context.Usuarios.FindAsync(a.UsuarioId);
                    var cuidador = await _context.Cuidadores.FindAsync(a.CuidadorId);

                    agendamentos.Add(new AgendamentoResponseDTO
=======
                var agendamentos = await _context.Agendamentos
                    .Where(a => a.UsuarioId == usuarioId)
                    .OrderByDescending(a => a.Data)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(a => new AgendamentoResponseDTO
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                    {
                        Id = a.Id,
                        UsuarioId = a.UsuarioId,
                        CuidadorId = a.CuidadorId,
                        Data = a.Data,
                        Status = a.Status,
<<<<<<< HEAD
                        PetNome = a.PetNome,
                        PetTipo = a.PetTipo,
                        PetPorte = a.PetPorte,
                        Servico = a.Servico,
                        CheckIn = a.CheckIn,
                        CheckOut = a.CheckOut,
                        Notas = a.Notas,
                        Total = a.Total,
                        ClienteNome = cliente?.Nome,
                        ClienteEmail = cliente?.Email,
                        CuidadorNome = cuidador?.Nome,
                        Cidade = cuidador?.Cidade,
                        CriadoEm = a.CriadoEm
                    });
                }
=======
                        CriadoEm = a.CriadoEm
                    })
                    .ToListAsync();
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab

                var response = new PaginatedResponse<AgendamentoResponseDTO>
                {
                    Data = agendamentos,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar agendamentos do usuário");
                return StatusCode(500, new { erro = "Erro ao listar agendamentos" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            try
            {
                var agendamento = await _context.Agendamentos.FindAsync(id);
                if (agendamento == null)
                {
                    return NotFound(new { mensagem = "Agendamento não encontrado" });
                }

                // ✅ CORREÇÃO: Validar autorização
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

<<<<<<< HEAD
                var caregiver = await _context.Cuidadores.FirstOrDefaultAsync(c => c.UsuarioId == usuarioLogadoId);
                var isCaregiverResponsavel = caregiver != null && caregiver.Id == agendamento.CuidadorId;

                // Impedir que usuário acesse agendamento de outro (a menos que seja o Cuidador do agendamento ou Admin)
                if (usuarioLogadoId != agendamento.UsuarioId && !isCaregiverResponsavel && !User.IsInRole("Admin"))
=======
                // Impedir que usuário acesse agendamento de outro (a menos que seja Admin)
                if (usuarioLogadoId != agendamento.UsuarioId && !User.IsInRole("Admin"))
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                {
                    _logger.LogWarning("⚠️  Tentativa de acesso não autorizado ao agendamento {AgendamentoId} por usuário {UserId}", id, usuarioLogadoId);
                    return Forbid();
                }

<<<<<<< HEAD
                var cliente = await _context.Usuarios.FindAsync(agendamento.UsuarioId);
                var cuidador = await _context.Cuidadores.FindAsync(agendamento.CuidadorId);

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                var response = new AgendamentoResponseDTO
                {
                    Id = agendamento.Id,
                    UsuarioId = agendamento.UsuarioId,
                    CuidadorId = agendamento.CuidadorId,
                    Data = agendamento.Data,
                    Status = agendamento.Status,
<<<<<<< HEAD
                    PetNome = agendamento.PetNome,
                    PetTipo = agendamento.PetTipo,
                    PetPorte = agendamento.PetPorte,
                    Servico = agendamento.Servico,
                    CheckIn = agendamento.CheckIn,
                    CheckOut = agendamento.CheckOut,
                    Notas = agendamento.Notas,
                    Total = agendamento.Total,
                    ClienteNome = cliente?.Nome,
                    ClienteEmail = cliente?.Email,
                    CuidadorNome = cuidador?.Nome,
                    Cidade = cuidador?.Cidade,
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                    CriadoEm = agendamento.CriadoEm
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter agendamento");
                return StatusCode(500, new { erro = "Erro ao obter agendamento" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] Agendamento agendamentoAtualizado)
        {
            try
            {
                if (agendamentoAtualizado == null)
                {
                    return BadRequest(new { mensagem = "Dados inválidos" });
                }

                // Buscar agendamento do banco primeiro
                var agendamento = await _context.Agendamentos.FindAsync(id);
                if (agendamento == null)
                {
                    return NotFound(new { mensagem = "Agendamento não encontrado" });
                }

                // ✅ CORREÇÃO: Validar autorização
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

<<<<<<< HEAD
                var caregiver = await _context.Cuidadores.FirstOrDefaultAsync(c => c.UsuarioId == usuarioLogadoId);
                var isCaregiverResponsavel = caregiver != null && caregiver.Id == agendamento.CuidadorId;

                // Impedir que usuário atualize agendamento de outro (a menos que seja o Cuidador do agendamento ou Admin)
                if (usuarioLogadoId != agendamento.UsuarioId && !isCaregiverResponsavel && !User.IsInRole("Admin"))
=======
                // Impedir que usuário atualize agendamento de outro (a menos que seja Admin)
                if (usuarioLogadoId != agendamento.UsuarioId && !User.IsInRole("Admin"))
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                {
                    _logger.LogWarning("⚠️  Tentativa de atualizar agendamento não autorizada {AgendamentoId} por usuário {UserId}", id, usuarioLogadoId);
                    return Forbid();
                }

                // Validar com FluentValidation
                var validationResult = await _agendamentoValidator.ValidateAsync(agendamentoAtualizado);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.GroupBy(x => x.PropertyName)
                        .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray());
                    return BadRequest(new { mensagem = "Validação falhou", erros = errors });
                }

                agendamento.Status = agendamentoAtualizado.Status;
                agendamento.AtualizadoEm = DateTime.UtcNow;

                _context.Agendamentos.Update(agendamento);
                await _context.SaveChangesAsync();

                // NOVO FASE 2: Invalidar cache de agendamentos (estratégia centralizada)
                var cacheKeysToInvalidate = CacheKeyStrategy.InvalidarAgendamentoCompleto(agendamento.Id, agendamento.UsuarioId);
                foreach (var key in cacheKeysToInvalidate)
                {
                    await _cacheService.RemoveAsync(key);
                }
                _logger.LogInformation("✅ Cache de agendamentos invalidado");

                _logger.LogInformation("✅ Agendamento atualizado com sucesso: {AgendamentoId}", id);
                await _auditService.LogAuditAsync(agendamento.UsuarioId, "Agendamento", "UPDATE", id.ToString(), agendamento);

<<<<<<< HEAD
                var cliente = await _context.Usuarios.FindAsync(agendamento.UsuarioId);
                var cuidador = await _context.Cuidadores.FindAsync(agendamento.CuidadorId);

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                var response = new AgendamentoResponseDTO
                {
                    Id = agendamento.Id,
                    UsuarioId = agendamento.UsuarioId,
                    CuidadorId = agendamento.CuidadorId,
                    Data = agendamento.Data,
                    Status = agendamento.Status,
<<<<<<< HEAD
                    PetNome = agendamento.PetNome,
                    PetTipo = agendamento.PetTipo,
                    PetPorte = agendamento.PetPorte,
                    Servico = agendamento.Servico,
                    CheckIn = agendamento.CheckIn,
                    CheckOut = agendamento.CheckOut,
                    Notas = agendamento.Notas,
                    Total = agendamento.Total,
                    ClienteNome = cliente?.Nome,
                    ClienteEmail = cliente?.Email,
                    CuidadorNome = cuidador?.Nome,
                    Cidade = cuidador?.Cidade,
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                    CriadoEm = agendamento.CriadoEm
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao atualizar agendamento");
                return StatusCode(500, new { erro = "Erro ao atualizar agendamento" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancelar(int id)
        {
            try
            {
                var agendamento = await _context.Agendamentos.FindAsync(id);
                if (agendamento == null)
                {
                    return NotFound(new { mensagem = "Agendamento não encontrado" });
                }

                // ✅ CORREÇÃO: Validar autorização
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

                // Impedir que usuário delete agendamento de outro (a menos que seja Admin)
                if (usuarioLogadoId != agendamento.UsuarioId && !User.IsInRole("Admin"))
                {
                    _logger.LogWarning("⚠️  Tentativa de deletar agendamento não autorizada {AgendamentoId} por usuário {UserId}", id, usuarioLogadoId);
                    return Forbid();
                }

                _context.Agendamentos.Remove(agendamento);
                await _context.SaveChangesAsync();

                // NOVO FASE 2: Invalidar cache de agendamentos (estratégia centralizada)
                var cacheKeysToInvalidate = CacheKeyStrategy.InvalidarAgendamentoCompleto(agendamento.Id, agendamento.UsuarioId);
                foreach (var key in cacheKeysToInvalidate)
                {
                    await _cacheService.RemoveAsync(key);
                }
                _logger.LogInformation("✅ Cache de agendamentos invalidado");

                _logger.LogInformation("✅ Agendamento cancelado com sucesso: {AgendamentoId}", id);
                await _auditService.LogAuditAsync(agendamento.UsuarioId, "Agendamento", "DELETE", id.ToString(), null);

                return Ok(new { mensagem = "Agendamento cancelado com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao cancelar agendamento");
                return StatusCode(500, new { erro = "Erro ao cancelar agendamento" });
            }
        }
<<<<<<< HEAD

        [HttpGet("cuidador/meus-agendamentos")]
        public async Task<IActionResult> ListarAgendamentosCuidador()
        {
            try
            {
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

                // Buscar o perfil de Cuidador do usuário logado
                var cuidador = await _context.Cuidadores.FirstOrDefaultAsync(c => c.UsuarioId == usuarioLogadoId);
                if (cuidador == null)
                {
                    return NotFound(new { mensagem = "Perfil de cuidador não encontrado para este usuário" });
                }

                var agendamentosRaw = await _context.Agendamentos
                    .Where(a => a.CuidadorId == cuidador.Id)
                    .OrderByDescending(a => a.CheckIn)
                    .ToListAsync();

                var responseList = new List<AgendamentoResponseDTO>();
                foreach (var a in agendamentosRaw)
                {
                    var cliente = await _context.Usuarios.FindAsync(a.UsuarioId);

                    responseList.Add(new AgendamentoResponseDTO
                    {
                        Id = a.Id,
                        UsuarioId = a.UsuarioId,
                        CuidadorId = a.CuidadorId,
                        Data = a.Data,
                        Status = a.Status,
                        PetNome = a.PetNome,
                        PetTipo = a.PetTipo,
                        PetPorte = a.PetPorte,
                        Servico = a.Servico,
                        CheckIn = a.CheckIn,
                        CheckOut = a.CheckOut,
                        Notas = a.Notas,
                        Total = a.Total,
                        ClienteNome = cliente?.Nome,
                        ClienteEmail = cliente?.Email,
                        CuidadorNome = cuidador.Nome,
                        Cidade = cuidador.Cidade,
                        CriadoEm = a.CriadoEm
                    });
                }

                return Ok(responseList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao listar agendamentos do cuidador");
                return StatusCode(500, new { erro = "Erro ao listar agendamentos do cuidador" });
            }
        }
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    }
}

