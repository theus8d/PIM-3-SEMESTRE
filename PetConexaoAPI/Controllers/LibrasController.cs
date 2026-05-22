using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PetConexaoAPI.Services;
using PetConexaoAPI.DTOs;

namespace PetConexaoAPI.Controllers
{
    /// <summary>
    /// Controller para gerenciamento de conteúdo LIBRAS
    /// Endpoints acessíveis a usuários autenticados
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class LibrasController : ControllerBase
    {
        private readonly ILibrasService _librasService;
        private readonly ILogger<LibrasController> _logger;
        private const int MAX_TITULO_LENGTH = 200;
        private const int MAX_DESCRICAO_LENGTH = 1000;
        private const int MAX_URL_LENGTH = 500;

        public LibrasController(ILibrasService librasService, ILogger<LibrasController> logger)
        {
            _librasService = librasService ?? throw new ArgumentNullException(nameof(librasService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// GET: api/libras/pagina/{pagina}
        /// Obtém todos os vídeos LIBRAS de uma página específica
        /// Acesso: Público (qualquer pessoa autenticada)
        /// </summary>
        /// <param name="pagina">Nome da página (home, login, cadastro, agendamentos, etc)</param>
        /// <returns>Lista de vídeos LIBRAS disponíveis</returns>
        [HttpGet("pagina/{pagina}")]
        [Authorize]
        [ProducesResponseType(typeof(List<LibrasVideoDTO>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<List<LibrasVideoDTO>>> ObterVideosPorPagina(string pagina)
        {
            try
            {
                // Validação de entrada
                if (string.IsNullOrWhiteSpace(pagina))
                {
                    _logger.LogWarning("Tentativa de acesso a vídeos LIBRAS com página vazia");
                    return BadRequest(new { mensagem = "Página é obrigatória" });
                }

                if (pagina.Length > 100)
                {
                    _logger.LogWarning($"Tentativa de acesso com página muito longa: {pagina.Length} chars");
                    return BadRequest(new { mensagem = "Página excede comprimento máximo" });
                }

                // Sanitização básica
                pagina = pagina.Trim().ToLower();

                var videos = await _librasService.ObterVideosParaPagina(pagina);

                _logger.LogInformation($"Vídeos LIBRAS consultados para página: {pagina} | Total: {videos.Count}");

                return Ok(videos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter vídeos LIBRAS da página: {pagina}");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// GET: api/libras/{id}
        /// Obtém um vídeo LIBRAS específico por ID
        /// Acesso: Público (qualquer pessoa autenticada)
        /// </summary>
        /// <param name="id">ID do vídeo LIBRAS</param>
        /// <returns>Dados do vídeo LIBRAS</returns>
        [HttpGet("{id:int}")]
        [Authorize]
        [ProducesResponseType(typeof(LibrasVideoDTO), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<LibrasVideoDTO>> ObterVideoPorId(int id)
        {
            try
            {
                // Validação de entrada
                if (id <= 0)
                {
                    _logger.LogWarning($"Tentativa de acesso com ID inválido: {id}");
                    return BadRequest(new { mensagem = "ID deve ser um número positivo" });
                }

                var video = await _librasService.ObterVideoPorId(id);

                _logger.LogInformation($"Vídeo LIBRAS consultado: ID {id}");

                return Ok(video);
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning($"Vídeo LIBRAS não encontrado: ID {id}");
                return NotFound(new { mensagem = "Vídeo não encontrado" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter vídeo LIBRAS ID: {id}");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// GET: api/libras/config
        /// Obtém configurações de acessibilidade do sistema
        /// Acesso: Público (qualquer pessoa autenticada)
        /// </summary>
        /// <returns>Configurações de acessibilidade</returns>
        [HttpGet("config")]
        [Authorize]
        [ProducesResponseType(typeof(AccessibilidadeConfigDTO), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<AccessibilidadeConfigDTO>> ObterConfiguracao()
        {
            try
            {
                var config = await _librasService.ObterConfiguracao();

                _logger.LogInformation("Configurações de acessibilidade consultadas");

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter configurações de acessibilidade");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// POST: api/libras
        /// Adiciona um novo vídeo LIBRAS
        /// Acesso: Apenas administradores (role: Admin)
        /// </summary>
        /// <param name="input">Dados do novo vídeo LIBRAS</param>
        /// <returns>Vídeo LIBRAS criado</returns>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(LibrasVideoDTO), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<LibrasVideoDTO>> AdicionarVideo([FromBody] CreateLibrasVideoDTO input)
        {
            try
            {
                // Validação de entrada
                if (input == null)
                {
                    _logger.LogWarning("Tentativa de criar vídeo LIBRAS com input nulo");
                    return BadRequest(new { mensagem = "Dados do vídeo são obrigatórios" });
                }

                // Validar Página
                if (string.IsNullOrWhiteSpace(input.Pagina))
                {
                    _logger.LogWarning("Tentativa de criar vídeo LIBRAS sem página");
                    return BadRequest(new { mensagem = "Página é obrigatória" });
                }

                if (input.Pagina.Length > 100)
                {
                    return BadRequest(new { mensagem = "Página excede comprimento máximo (100 caracteres)" });
                }

                // Validar Título
                if (string.IsNullOrWhiteSpace(input.Titulo))
                {
                    _logger.LogWarning("Tentativa de criar vídeo LIBRAS sem título");
                    return BadRequest(new { mensagem = "Título é obrigatório" });
                }

                if (input.Titulo.Length > MAX_TITULO_LENGTH)
                {
                    return BadRequest(new { mensagem = $"Título excede comprimento máximo ({MAX_TITULO_LENGTH} caracteres)" });
                }

                // Validar URL do vídeo
                if (string.IsNullOrWhiteSpace(input.UrlVideo))
                {
                    _logger.LogWarning("Tentativa de criar vídeo LIBRAS sem URL");
                    return BadRequest(new { mensagem = "URL do vídeo é obrigatória" });
                }

                if (input.UrlVideo.Length > MAX_URL_LENGTH)
                {
                    return BadRequest(new { mensagem = $"URL excede comprimento máximo ({MAX_URL_LENGTH} caracteres)" });
                }

                // Validar URL format (básico)
                if (!IsValidUrl(input.UrlVideo))
                {
                    _logger.LogWarning($"Tentativa de criar vídeo com URL inválida: {input.UrlVideo}");
                    return BadRequest(new { mensagem = "URL do vídeo inválida" });
                }

                // Validar Descrição (opcional)
                if (!string.IsNullOrWhiteSpace(input.Descricao) && input.Descricao.Length > MAX_DESCRICAO_LENGTH)
                {
                    return BadRequest(new { mensagem = $"Descrição excede comprimento máximo ({MAX_DESCRICAO_LENGTH} caracteres)" });
                }

                // Sanitizar entrada
                input.Pagina = input.Pagina.Trim().ToLower();
                input.Titulo = input.Titulo.Trim();
                input.UrlVideo = input.UrlVideo.Trim();
                if (!string.IsNullOrWhiteSpace(input.Descricao))
                {
                    input.Descricao = input.Descricao.Trim();
                }

                var videoAdicionado = await _librasService.AdicionarVideo(input);

                _logger.LogInformation($"Novo vídeo LIBRAS criado: ID {videoAdicionado.Id} | Página: {input.Pagina}");

                return CreatedAtAction(nameof(ObterVideoPorId), new { id = videoAdicionado.Id }, videoAdicionado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao adicionar vídeo LIBRAS");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// PUT: api/libras/{id}
        /// Atualiza um vídeo LIBRAS existente
        /// Acesso: Apenas administradores (role: Admin)
        /// </summary>
        /// <param name="id">ID do vídeo LIBRAS</param>
        /// <param name="input">Dados atualizados</param>
        /// <returns>Indicador de sucesso</returns>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> AtualizarVideo(int id, [FromBody] UpdateLibrasVideoDTO input)
        {
            try
            {
                // Validação de entrada
                if (id <= 0)
                {
                    _logger.LogWarning($"Tentativa de atualizar vídeo com ID inválido: {id}");
                    return BadRequest(new { mensagem = "ID deve ser um número positivo" });
                }

                if (input == null)
                {
                    return BadRequest(new { mensagem = "Dados para atualização são obrigatórios" });
                }

                // Validar Título (se fornecido)
                if (!string.IsNullOrWhiteSpace(input.Titulo) && input.Titulo.Length > MAX_TITULO_LENGTH)
                {
                    return BadRequest(new { mensagem = $"Título excede comprimento máximo ({MAX_TITULO_LENGTH} caracteres)" });
                }

                // Validar URL (se fornecida)
                if (!string.IsNullOrWhiteSpace(input.UrlVideo))
                {
                    if (input.UrlVideo.Length > MAX_URL_LENGTH)
                    {
                        return BadRequest(new { mensagem = $"URL excede comprimento máximo ({MAX_URL_LENGTH} caracteres)" });
                    }

                    if (!IsValidUrl(input.UrlVideo))
                    {
                        _logger.LogWarning($"Tentativa de atualizar vídeo com URL inválida: {input.UrlVideo}");
                        return BadRequest(new { mensagem = "URL do vídeo inválida" });
                    }
                }

                // Validar Descrição (se fornecida)
                if (!string.IsNullOrWhiteSpace(input.Descricao) && input.Descricao.Length > MAX_DESCRICAO_LENGTH)
                {
                    return BadRequest(new { mensagem = $"Descrição excede comprimento máximo ({MAX_DESCRICAO_LENGTH} caracteres)" });
                }

                // Validar Ordem (se fornecida)
                if (input.Ordem.HasValue && input.Ordem.Value < 0)
                {
                    return BadRequest(new { mensagem = "Ordem não pode ser negativa" });
                }

                // Sanitizar entrada
                if (!string.IsNullOrWhiteSpace(input.Titulo))
                    input.Titulo = input.Titulo.Trim();

                if (!string.IsNullOrWhiteSpace(input.UrlVideo))
                    input.UrlVideo = input.UrlVideo.Trim();

                if (!string.IsNullOrWhiteSpace(input.Descricao))
                    input.Descricao = input.Descricao.Trim();

                var sucesso = await _librasService.AtualizarVideo(id, input);

                if (!sucesso)
                {
                    _logger.LogWarning($"Falha ao atualizar vídeo LIBRAS: ID {id}");
                    return NotFound(new { mensagem = "Vídeo não encontrado" });
                }

                _logger.LogInformation($"Vídeo LIBRAS atualizado: ID {id}");

                return Ok(new { mensagem = "Vídeo atualizado com sucesso" });
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning($"Vídeo LIBRAS não encontrado para atualização: ID {id}");
                return NotFound(new { mensagem = "Vídeo não encontrado" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar vídeo LIBRAS ID: {id}");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// DELETE: api/libras/{id}
        /// Deleta um vídeo LIBRAS (soft delete)
        /// Acesso: Apenas administradores (role: Admin)
        /// </summary>
        /// <param name="id">ID do vídeo LIBRAS</param>
        /// <returns>Indicador de sucesso</returns>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeletarVideo(int id)
        {
            try
            {
                // Validação de entrada
                if (id <= 0)
                {
                    _logger.LogWarning($"Tentativa de deletar vídeo com ID inválido: {id}");
                    return BadRequest(new { mensagem = "ID deve ser um número positivo" });
                }

                var sucesso = await _librasService.DeletarVideo(id);

                if (!sucesso)
                {
                    _logger.LogWarning($"Falha ao deletar vídeo LIBRAS: ID {id}");
                    return NotFound(new { mensagem = "Vídeo não encontrado" });
                }

                _logger.LogInformation($"Vídeo LIBRAS deletado (soft delete): ID {id}");

                return Ok(new { mensagem = "Vídeo removido com sucesso" });
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning($"Vídeo LIBRAS não encontrado para exclusão: ID {id}");
                return NotFound(new { mensagem = "Vídeo não encontrado" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao deletar vídeo LIBRAS ID: {id}");
                return StatusCode(500, new { mensagem = "Erro ao processar solicitação" });
            }
        }

        /// <summary>
        /// Valida se uma URL é válida (formato básico)
        /// </summary>
        private bool IsValidUrl(string url)
        {
            try
            {
                var uri = new Uri(url, UriKind.Absolute);
                return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
            }
            catch
            {
                return false;
            }
        }
    }
}
