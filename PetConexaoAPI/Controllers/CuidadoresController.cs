using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetConexaoAPI.Data;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Models;
using PetConexaoAPI.Services;

namespace PetConexaoAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CuidadoresController : ControllerBase
    {
        private readonly PetConexaoContext _context;
        private readonly ILogger<CuidadoresController> _logger;
        private readonly ICacheService _cacheService;
        private const string CacheKey = "cuidadores";
        private const int CacheDurationMinutes = 60;

        public CuidadoresController(PetConexaoContext context, ILogger<CuidadoresController> logger, ICacheService cacheService)
        {
            _context = context;
            _logger = logger;
            _cacheService = cacheService;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var cacheKey = $"{CacheKey}:page:{page}:size:{pageSize}";
                
                // Tentar cache primeiro
                var cachedData = await _cacheService.GetAsync<PaginatedResponse<CuidadorResponseDTO>>(cacheKey);
                if (cachedData != null)
                {
                    _logger.LogInformation("✅ Cuidadores retornados do cache");
                    return Ok(cachedData);
                }

                var totalCount = await _context.Cuidadores.CountAsync();
                var cuidadores = await _context.Cuidadores
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => new CuidadorResponseDTO
                    {
                        Id = c.Id,
                        Nome = c.Nome,
                        Cidade = c.Cidade,
                        Preco = c.Preco,
                        Descricao = c.Descricao,
                        Avaliacao = c.Avaliacao,
                        CriadoEm = c.CriadoEm
                    })
                    .ToListAsync();

                var response = new PaginatedResponse<CuidadorResponseDTO>
                {
                    Data = cuidadores,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                };

                // Salvar em cache
                await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(CacheDurationMinutes));

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar cuidadores");
                return StatusCode(500, new { erro = "Erro ao listar cuidadores" });
            }
        }

        [HttpGet("cidade/{cidade}")]
        public async Task<IActionResult> ListarPorCidade(string cidade, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cidade))
                {
                    return BadRequest(new { mensagem = "Cidade é obrigatória" });
                }

                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var cacheKey = $"{CacheKey}:cidade:{cidade}:page:{page}:size:{pageSize}";
                
                // Tentar cache
                var cachedData = await _cacheService.GetAsync<PaginatedResponse<CuidadorResponseDTO>>(cacheKey);
                if (cachedData != null)
                {
                    return Ok(cachedData);
                }

                var totalCount = await _context.Cuidadores
                    .Where(c => c.Cidade.Contains(cidade))
                    .CountAsync();

                var cuidadores = await _context.Cuidadores
                    .Where(c => c.Cidade.Contains(cidade))
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => new CuidadorResponseDTO
                    {
                        Id = c.Id,
                        Nome = c.Nome,
                        Cidade = c.Cidade,
                        Preco = c.Preco,
                        Descricao = c.Descricao,
                        Avaliacao = c.Avaliacao,
                        CriadoEm = c.CriadoEm
                    })
                    .ToListAsync();

                var response = new PaginatedResponse<CuidadorResponseDTO>
                {
                    Data = cuidadores,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                };

                await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(CacheDurationMinutes));

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar cuidadores por cidade");
                return StatusCode(500, new { erro = "Erro ao listar cuidadores" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            try
            {
                var cacheKey = $"{CacheKey}:id:{id}";
                
                var cachedCuidador = await _cacheService.GetAsync<CuidadorResponseDTO>(cacheKey);
                if (cachedCuidador != null)
                {
                    return Ok(cachedCuidador);
                }

                var cuidador = await _context.Cuidadores.FindAsync(id);
                if (cuidador == null)
                {
                    return NotFound(new { mensagem = "Cuidador não encontrado" });
                }

                var response = new CuidadorResponseDTO
                {
                    Id = cuidador.Id,
                    Nome = cuidador.Nome,
                    Cidade = cuidador.Cidade,
                    Preco = cuidador.Preco,
                    Descricao = cuidador.Descricao,
                    Avaliacao = cuidador.Avaliacao,
                    CriadoEm = cuidador.CriadoEm
                };

                await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(CacheDurationMinutes));

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar cuidador");
                return StatusCode(500, new { erro = "Erro ao buscar cuidador" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Criar([FromBody] Cuidador cuidador)
        {
            try
            {
                if (cuidador == null || !ModelState.IsValid)
                {
                    return BadRequest(new { mensagem = "Dados inválidos", erros = ModelState.Values.SelectMany(v => v.Errors) });
                }

                cuidador.CriadoEm = DateTime.UtcNow;
                _context.Cuidadores.Add(cuidador);
                await _context.SaveChangesAsync();

                _logger.LogInformation("✅ Cuidador criado com sucesso: {NomeCuidador}", cuidador.Nome);

                // Invalidar cache
                await _cacheService.RemoveByPatternAsync($"{CacheKey}*");

                return CreatedAtAction(nameof(BuscarPorId), new { id = cuidador.Id }, cuidador);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar cuidador");
                return StatusCode(500, new { erro = "Erro ao criar cuidador" });
            }
        }
    }
}

