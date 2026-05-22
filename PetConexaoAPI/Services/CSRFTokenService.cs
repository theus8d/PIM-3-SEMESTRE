using System.Security.Cryptography;
using System.Collections.Concurrent;

namespace PetConexaoAPI.Services
{
    /// <summary>
    /// Interface para geração e validação de tokens CSRF
    /// NOVO FASE 2: Problema 4 - CSRF Protection
    /// </summary>
    public interface ICSRFTokenService
    {
        /// <summary>
        /// Gera um novo token CSRF único
        /// </summary>
        Task<string> GenerateTokenAsync(int usuarioId);

        /// <summary>
        /// Valida um token CSRF fornecido pelo cliente
        /// </summary>
        Task<bool> ValidateTokenAsync(string token, int usuarioId);

        /// <summary>
        /// Remove token da memória (após validação bem-sucedida)
        /// </summary>
        Task InvalidateTokenAsync(string token, int usuarioId);
    }

    /// <summary>
    /// Serviço de CSRF Protection com tokens únicos por sessão
    /// Tokens expiram em 1 hora ou após primeira validação bem-sucedida
    /// NOVO FASE 2: Problema 4 - CSRF Protection
    /// </summary>
    public class CSRFTokenService : ICSRFTokenService
    {
        private readonly ILogger<CSRFTokenService> _logger;
        
        // Estrutura: chave = "usuario:{usuarioId}", valor = (token, data_criacao, foi_usado)
        private readonly ConcurrentDictionary<string, (string token, DateTime criadoEm, bool foiUsado)> _tokens;
        
        private const int TOKEN_SIZE_BYTES = 32; // 256 bits
        private const int TOKEN_EXPIRY_MINUTES = 60; // 1 hora

        public CSRFTokenService(ILogger<CSRFTokenService> logger)
        {
            _logger = logger;
            _tokens = new ConcurrentDictionary<string, (string, DateTime, bool)>();
        }

        /// <summary>
        /// Gera um novo token CSRF aleatório de 256 bits (32 bytes)
        /// Converte para Base64 para fácil transmissão em headers
        /// </summary>
        public async Task<string> GenerateTokenAsync(int usuarioId)
        {
            try
            {
                // Gerar 32 bytes aleatórios
                using (var rng = RandomNumberGenerator.Create())
                {
                    var tokenBytes = new byte[TOKEN_SIZE_BYTES];
                    rng.GetBytes(tokenBytes);
                    
                    // Converter para Base64 URL-safe
                    var token = Convert.ToBase64String(tokenBytes)
                        .Replace("+", "-")
                        .Replace("/", "_")
                        .TrimEnd('=');

                    var key = $"csrf:usuario:{usuarioId}";

                    // Armazenar token em memória
                    _tokens[key] = (token, DateTime.UtcNow, false);

                    _logger.LogInformation("✅ Token CSRF gerado para usuário {UserId}", usuarioId);

                    return await Task.FromResult(token);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao gerar token CSRF para usuário {UserId}", usuarioId);
                throw;
            }
        }

        /// <summary>
        /// Valida um token CSRF fornecido pelo cliente
        /// Verifica:
        /// - Token existe para o usuário
        /// - Token ainda não expirou (1 hora)
        /// - Token ainda não foi usado
        /// </summary>
        public async Task<bool> ValidateTokenAsync(string token, int usuarioId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    _logger.LogWarning("⚠️  Token CSRF vazio fornecido para usuário {UserId}", usuarioId);
                    return false;
                }

                var key = $"csrf:usuario:{usuarioId}";

                if (!_tokens.TryGetValue(key, out var stored))
                {
                    _logger.LogWarning("⚠️  Nenhum token CSRF encontrado para usuário {UserId}", usuarioId);
                    return false;
                }

                var (storedToken, criadoEm, foiUsado) = stored;

                // Verificar se token foi usado
                if (foiUsado)
                {
                    _logger.LogWarning("⚠️  Tentativa de reutilizar token CSRF para usuário {UserId}", usuarioId);
                    return false;
                }

                // Verificar se token expirou
                var idade = DateTime.UtcNow - criadoEm;
                if (idade.TotalMinutes > TOKEN_EXPIRY_MINUTES)
                {
                    _tokens.TryRemove(key, out _);
                    _logger.LogWarning("⚠️  Token CSRF expirado para usuário {UserId}", usuarioId);
                    return false;
                }

                // Validar usando comparação timing-safe (previne timing attacks)
                bool isValid = TimingSafeComparison(token, storedToken);

                if (isValid)
                {
                    // Marcar como usado após validação bem-sucedida
                    _tokens[key] = (storedToken, criadoEm, true);
                    _logger.LogInformation("✅ Token CSRF validado com sucesso para usuário {UserId}", usuarioId);
                }
                else
                {
                    _logger.LogWarning("⚠️  Token CSRF inválido fornecido para usuário {UserId}", usuarioId);
                }

                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao validar token CSRF para usuário {UserId}", usuarioId);
                return false;
            }
        }

        /// <summary>
        /// Remove token da memória (invalidação manual)
        /// Usado para logout ou revogação explícita
        /// </summary>
        public async Task InvalidateTokenAsync(string token, int usuarioId)
        {
            try
            {
                var key = $"csrf:usuario:{usuarioId}";
                _tokens.TryRemove(key, out _);
                
                _logger.LogInformation("✅ Token CSRF invalidado para usuário {UserId}", usuarioId);
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao invalidar token CSRF para usuário {UserId}", usuarioId);
            }
        }

        /// <summary>
        /// Comparação timing-safe para prevenir timing attacks
        /// Evita revelar comprimento do token correto através de tempo de execução
        /// </summary>
        private bool TimingSafeComparison(string provided, string expected)
        {
            if (provided == null || expected == null)
                return false;

            int result = 0;

            // Sempre comparar todos os caracteres, mesmo se diferente tamanho
            int minLength = Math.Min(provided.Length, expected.Length);
            for (int i = 0; i < minLength; i++)
            {
                result |= provided[i] ^ expected[i];
            }

            // Comparar tamanho também
            result |= provided.Length ^ expected.Length;

            return result == 0;
        }
    }
}
