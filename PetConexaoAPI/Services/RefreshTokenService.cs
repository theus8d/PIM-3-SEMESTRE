using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PetConexaoAPI.Data;
using PetConexaoAPI.Models;

namespace PetConexaoAPI.Services
{
    /// <summary>
    /// Serviço para gerenciar Refresh Tokens com suporte a revogação
    /// Permite logout efetivo, renovação de sessão e detecção de uso não autorizado
    /// </summary>
    public interface IRefreshTokenService
    {
        /// <summary>
        /// Cria um novo refresh token para o usuário
        /// </summary>
        Task<RefreshToken> CreateRefreshTokenAsync(int usuarioId, string ipOrigem, string userAgent);

        /// <summary>
        /// Valida se um refresh token é válido (ativo, não expirado, não revogado)
        /// </summary>
        Task<bool> ValidateRefreshTokenAsync(string token, int usuarioId);

        /// <summary>
        /// Obtém um refresh token válido pelo token string
        /// </summary>
        Task<RefreshToken?> GetValidRefreshTokenAsync(string token, int usuarioId);

        /// <summary>
        /// Revoga um refresh token (logout)
        /// </summary>
        Task<bool> RevokeRefreshTokenAsync(string token, int usuarioId);

        /// <summary>
        /// Revoga todos os refresh tokens de um usuário (logout em todos os dispositivos)
        /// </summary>
        Task<int> RevokeAllUserTokensAsync(int usuarioId);

        /// <summary>
        /// Limpa tokens expirados (housekeeping)
        /// </summary>
        Task<int> DeleteExpiredTokensAsync();

        /// <summary>
        /// Obtém lista de sessões ativas do usuário
        /// </summary>
        Task<List<RefreshToken>> GetActiveSessionsAsync(int usuarioId);
    }

    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly PetConexaoContext _context;
        private readonly ILogger<RefreshTokenService> _logger;
        private const int REFRESH_TOKEN_EXPIRY_DAYS = 7; // 7 dias
        private const int TOKEN_LENGTH = 64; // Tamanho do token em bytes

        public RefreshTokenService(PetConexaoContext context, ILogger<RefreshTokenService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Cria um novo refresh token único e seguro
        /// </summary>
        public async Task<RefreshToken> CreateRefreshTokenAsync(int usuarioId, string ipOrigem, string userAgent)
        {
            try
            {
                // Gerar token seguro
                var tokenBytes = new byte[TOKEN_LENGTH];
                using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
                {
                    rng.GetBytes(tokenBytes);
                }
                var token = Convert.ToBase64String(tokenBytes);

                var refreshToken = new RefreshToken
                {
                    Token = token,
                    UsuarioId = usuarioId,
                    CriadoEm = DateTime.UtcNow,
                    ExpiraEm = DateTime.UtcNow.AddDays(REFRESH_TOKEN_EXPIRY_DAYS),
                    IpOrigem = ipOrigem,
                    UserAgent = userAgent,
                    RevogoEm = null
                };

                _context.RefreshTokens.Add(refreshToken);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Refresh token criado para usuário {usuarioId} de IP {ipOrigem}");

                return refreshToken;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao criar refresh token: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Valida se um refresh token é válido
        /// </summary>
        public async Task<bool> ValidateRefreshTokenAsync(string token, int usuarioId)
        {
            try
            {
                var refreshToken = await _context.RefreshTokens
                    .FirstOrDefaultAsync(rt => rt.Token == token && rt.UsuarioId == usuarioId);

                if (refreshToken == null)
                {
                    _logger.LogWarning($"Token não encontrado para usuário {usuarioId}");
                    return false;
                }

                // Verificar se foi revogado
                if (refreshToken.FoiRevogado)
                {
                    _logger.LogWarning($"Token revogado para usuário {usuarioId}");
                    return false;
                }

                // Verificar se expirou
                if (refreshToken.Expirou)
                {
                    _logger.LogWarning($"Token expirou para usuário {usuarioId}");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao validar refresh token: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Obtém um refresh token válido
        /// </summary>
        public async Task<RefreshToken?> GetValidRefreshTokenAsync(string token, int usuarioId)
        {
            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == token && rt.UsuarioId == usuarioId);

            if (refreshToken?.EstaAtivo == true)
            {
                return refreshToken;
            }

            return null;
        }

        /// <summary>
        /// Revoga um refresh token (logout)
        /// </summary>
        public async Task<bool> RevokeRefreshTokenAsync(string token, int usuarioId)
        {
            try
            {
                var refreshToken = await _context.RefreshTokens
                    .FirstOrDefaultAsync(rt => rt.Token == token && rt.UsuarioId == usuarioId);

                if (refreshToken == null)
                {
                    return false;
                }

                if (refreshToken.FoiRevogado)
                {
                    return true; // Já foi revogado
                }

                refreshToken.RevogoEm = DateTime.UtcNow;
                _context.RefreshTokens.Update(refreshToken);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Refresh token revogado para usuário {usuarioId}");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao revogar refresh token: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Revoga todos os tokens de um usuário (logout em todos os dispositivos)
        /// </summary>
        public async Task<int> RevokeAllUserTokensAsync(int usuarioId)
        {
            try
            {
                var agora = DateTime.UtcNow;
                var tokensRevogar = await _context.RefreshTokens
                    .Where(rt => rt.UsuarioId == usuarioId && rt.RevogoEm == null && rt.ExpiraEm > agora)
                    .ToListAsync();

                foreach (var token in tokensRevogar)
                {
                    token.RevogoEm = agora;
                }

                if (tokensRevogar.Count > 0)
                {
                    _context.RefreshTokens.UpdateRange(tokensRevogar);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation($"Revogados {tokensRevogar.Count} tokens para usuário {usuarioId}");
                }

                return tokensRevogar.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao revogar todos os tokens do usuário: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Deleta tokens expirados (housekeeping)
        /// </summary>
        public async Task<int> DeleteExpiredTokensAsync()
        {
            try
            {
                var deletar = await _context.RefreshTokens
                    .Where(rt => rt.ExpiraEm < DateTime.UtcNow)
                    .ToListAsync();

                if (deletar.Count > 0)
                {
                    _context.RefreshTokens.RemoveRange(deletar);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation($"Deletados {deletar.Count} tokens expirados");
                }

                return deletar.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao deletar tokens expirados: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Obtém lista de sessões ativas do usuário
        /// </summary>
        public async Task<List<RefreshToken>> GetActiveSessionsAsync(int usuarioId)
        {
            return await _context.RefreshTokens
                .Where(rt => rt.UsuarioId == usuarioId && rt.RevogoEm == null && rt.ExpiraEm > DateTime.UtcNow)
                .OrderByDescending(rt => rt.CriadoEm)
                .ToListAsync();
        }
    }
}
