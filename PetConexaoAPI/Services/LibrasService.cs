using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PetConexaoAPI.Data;

namespace PetConexaoAPI.Services
{
    /// <summary>
    /// Serviço de Acessibilidade LIBRAS
    /// Gerencia vídeos em LIBRAS para diferentes partes do sistema
    /// </summary>
    public interface ILibrasService
    {
        Task<List<LibrasVideoDTO>> ObterVideosParaPagina(string pagina);
        Task<LibrasVideoDTO> ObterVideoPorId(int id);
        Task<LibrasVideoDTO> AdicionarVideo(CreateLibrasVideoDTO input);
        Task<bool> AtualizarVideo(int id, UpdateLibrasVideoDTO input);
        Task<bool> DeletarVideo(int id);
        Task<AccessibilidadeConfigDTO> ObterConfiguracao();
    }

    public class LibrasService : ILibrasService
    {
        private readonly PetConexaoContext _context;
        private readonly ILogger<LibrasService> _logger;

        public LibrasService(PetConexaoContext context, ILogger<LibrasService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Obtém todos os vídeos LIBRAS de uma página específica
        /// </summary>
        public async Task<List<LibrasVideoDTO>> ObterVideosParaPagina(string pagina)
        {
            try
            {
                var videos = await _context.LibrasVideos
                    .Where(v => v.Pagina == pagina && v.Ativo)
                    .OrderBy(v => v.Ordem)
                    .Select(v => new LibrasVideoDTO
                    {
                        Id = v.Id,
                        Pagina = v.Pagina,
                        Titulo = v.Titulo,
                        UrlVideo = v.CaminhoVideo,
                        Descricao = v.Descricao,
                        Ordem = v.Ordem
                    })
                    .ToListAsync();

                _logger.LogInformation($"Retornados {videos.Count} vídeos LIBRAS para página: {pagina}");
                return videos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter vídeos LIBRAS para página: {pagina}");
                throw;
            }
        }

        /// <summary>
        /// Obtém um vídeo LIBRAS específico por ID
        /// </summary>
        public async Task<LibrasVideoDTO> ObterVideoPorId(int id)
        {
            try
            {
                var video = await _context.LibrasVideos
                    .Where(v => v.Id == id && v.Ativo)
                    .Select(v => new LibrasVideoDTO
                    {
                        Id = v.Id,
                        Pagina = v.Pagina,
                        Titulo = v.Titulo,
                        UrlVideo = v.CaminhoVideo,
                        Descricao = v.Descricao,
                        Ordem = v.Ordem
                    })
                    .FirstOrDefaultAsync();

                if (video == null)
                {
                    throw new KeyNotFoundException($"Vídeo LIBRAS com ID {id} não encontrado");
                }

                return video;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao obter vídeo LIBRAS ID: {id}");
                throw;
            }
        }

        /// <summary>
        /// Adiciona um novo vídeo LIBRAS
        /// </summary>
        public async Task<LibrasVideoDTO> AdicionarVideo(CreateLibrasVideoDTO input)
        {
            try
            {
                var proximaOrdem = await _context.LibrasVideos
                    .Where(v => v.Pagina == input.Pagina)
                    .MaxAsync(v => (int?)v.Ordem) ?? 0;

                var novoVideo = new LibrasVideo
                {
                    Pagina = input.Pagina,
                    Titulo = input.Titulo,
                    CaminhoVideo = input.UrlVideo,
                    Descricao = input.Descricao,
                    Ordem = proximaOrdem + 1,
                    Ativo = true,
                    CriadoEm = DateTime.UtcNow
                };

                _context.LibrasVideos.Add(novoVideo);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Vídeo LIBRAS adicionado: {novoVideo.Id}");

                return new LibrasVideoDTO
                {
                    Id = novoVideo.Id,
                    Pagina = novoVideo.Pagina,
                    Titulo = novoVideo.Titulo,
                    UrlVideo = novoVideo.CaminhoVideo,
                    Descricao = novoVideo.Descricao,
                    Ordem = novoVideo.Ordem
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao adicionar vídeo LIBRAS");
                throw;
            }
        }

        /// <summary>
        /// Atualiza um vídeo LIBRAS existente
        /// </summary>
        public async Task<bool> AtualizarVideo(int id, UpdateLibrasVideoDTO input)
        {
            try
            {
                var video = await _context.LibrasVideos.FindAsync(id);

                if (video == null)
                {
                    throw new KeyNotFoundException($"Vídeo LIBRAS com ID {id} não encontrado");
                }

                if (!string.IsNullOrEmpty(input.Titulo))
                    video.Titulo = input.Titulo;

                if (!string.IsNullOrEmpty(input.UrlVideo))
                    video.CaminhoVideo = input.UrlVideo;

                if (!string.IsNullOrEmpty(input.Descricao))
                    video.Descricao = input.Descricao;

                if (input.Ordem.HasValue)
                    video.Ordem = input.Ordem.Value;

                if (input.Ativo.HasValue)
                    video.Ativo = input.Ativo.Value;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Vídeo LIBRAS atualizado: {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao atualizar vídeo LIBRAS: {id}");
                throw;
            }
        }

        /// <summary>
        /// Deleta um vídeo LIBRAS (soft delete)
        /// </summary>
        public async Task<bool> DeletarVideo(int id)
        {
            try
            {
                var video = await _context.LibrasVideos.FindAsync(id);

                if (video == null)
                {
                    throw new KeyNotFoundException($"Vídeo LIBRAS com ID {id} não encontrado");
                }

                video.Ativo = false;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Vídeo LIBRAS deletado: {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao deletar vídeo LIBRAS: {id}");
                throw;
            }
        }

        /// <summary>
        /// Obtém configurações de acessibilidade do sistema
        /// </summary>
        public async Task<AccessibilidadeConfigDTO> ObterConfiguracao()
        {
            return new AccessibilidadeConfigDTO
            {
                LibrasHabilitada = true,
                ContrasteAlto = false,
                TamanhoFonteAumentado = false,
                AltasVelocidade = false,
                PaginasComLibras = await _context.LibrasVideos
                    .Where(v => v.Ativo)
                    .Select(v => v.Pagina)
                    .Distinct()
                    .ToListAsync(),
                VersionaoWCAG = "2.1 AA",
                UtimoUpdate = DateTime.UtcNow
            };
        }
    }

    // ============ Models para LIBRAS ============

    /// <summary>
    /// Modelo de banco de dados para vídeos LIBRAS
    /// </summary>
    public class LibrasVideo
    {
        public int Id { get; set; }
        public string Pagina { get; set; }              // "home", "login", "cadastro", "agendamentos"
        public string Titulo { get; set; }
        public string CaminhoVideo { get; set; }        // URL ou caminho dos vídeos
        public string Descricao { get; set; }
        public int Ordem { get; set; }                  // Ordem de exibição
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }

    // ============ DTOs para LIBRAS ============

    public class LibrasVideoDTO
    {
        public int Id { get; set; }
        public string Pagina { get; set; }
        public string Titulo { get; set; }
        public string UrlVideo { get; set; }
        public string Descricao { get; set; }
        public int Ordem { get; set; }
    }

    public class CreateLibrasVideoDTO
    {
        public string Pagina { get; set; }
        public string Titulo { get; set; }
        public string UrlVideo { get; set; }
        public string Descricao { get; set; }
    }

    public class UpdateLibrasVideoDTO
    {
        public string Titulo { get; set; }
        public string UrlVideo { get; set; }
        public string Descricao { get; set; }
        public int? Ordem { get; set; }
        public bool? Ativo { get; set; }
    }

    public class AccessibilidadeConfigDTO
    {
        public bool LibrasHabilitada { get; set; }
        public bool ContrasteAlto { get; set; }
        public bool TamanhoFonteAumentado { get; set; }
        public bool AltasVelocidade { get; set; }
        public List<string> PaginasComLibras { get; set; }
        public string VersionaoWCAG { get; set; }
        public DateTime UtimoUpdate { get; set; }
    }
}
