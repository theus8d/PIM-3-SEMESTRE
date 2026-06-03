using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PetConexaoAPI.Services
{
    /// <summary>
    /// Serviço para integração com reCAPTCHA v3
    /// Protege contra força bruta, bots e automação
    /// </summary>
    public interface ICaptchaService
    {
        /// <summary>
        /// Valida um token reCAPTCHA v3
        /// Retorna score (0.0 a 1.0) - quanto maior, mais confiança que é humano
        /// </summary>
        Task<(bool IsValid, double Score, string? ErrorMessage)> ValidateRecaptchaTokenAsync(string token, string action);

        /// <summary>
        /// Registra tentativa falha de login
        /// Após N tentativas, requer CAPTCHA
        /// </summary>
        void RecordFailedAttempt(string email);

        /// <summary>
        /// Verifica se email necessita validação de CAPTCHA
        /// </summary>
        bool RequiresCaptcha(string email);

        /// <summary>
        /// Reseta contador de tentativas após login bem-sucedido
        /// </summary>
        void ResetAttempts(string email);
    }

    public class CaptchaService : ICaptchaService
    {
        private readonly string _recaptchaSecretKey;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<CaptchaService> _logger;
        private readonly IConfiguration _configuration;
        private const string RECAPTCHA_VERIFY_URL = "https://www.google.com/recaptcha/api/siteverify";
        private const double RECAPTCHA_THRESHOLD = 0.5; // Score mínimo aceitável (0.0 a 1.0)
        private const int MAX_FAILED_ATTEMPTS = 3; // Quantidade de tentativas antes de requer CAPTCHA
        private const int ATTEMPT_WINDOW_MINUTES = 15; // Janela de tempo para contar tentativas

        // Armazenamento simples em memória (idealmente usar Redis para ambientes maiores)
        private readonly Dictionary<string, (int Count, DateTime LastAttempt)> _failedAttempts 
            = new Dictionary<string, (int, DateTime)>();

        public CaptchaService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<CaptchaService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;

            _recaptchaSecretKey = Environment.GetEnvironmentVariable("RECAPTCHA_SECRET_KEY")
                ?? configuration["Recaptcha:SecretKey"]
                ?? throw new InvalidOperationException(
                    "RECAPTCHA_SECRET_KEY não está configurada. " +
                    "Configure a variável de ambiente ou appsettings.json");
        }

        /// <summary>
        /// Valida um token reCAPTCHA v3
        /// </summary>
        public async Task<(bool IsValid, double Score, string? ErrorMessage)> ValidateRecaptchaTokenAsync(string token, string action)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                {
                    return (false, 0, "Token reCAPTCHA não fornecido");
                }

                using (var client = _httpClientFactory.CreateClient())
                {
                    var request = new Dictionary<string, string>
                    {
                        { "secret", _recaptchaSecretKey },
                        { "response", token }
                    };

                    var content = new FormUrlEncodedContent(request);
                    var response = await client.PostAsync(RECAPTCHA_VERIFY_URL, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("❌ Erro ao validar reCAPTCHA: HTTP {StatusCode}", response.StatusCode);
                        return (false, 0, "Erro ao validar reCAPTCHA");
                    }

                    var json = await response.Content.ReadAsStringAsync();
                    using (var doc = JsonDocument.Parse(json))
                    {
                        var root = doc.RootElement;

                        // Verificar resposta
                        if (!root.TryGetProperty("success", out var successProp) || !successProp.GetBoolean())
                        {
                            var errorCodes = root.TryGetProperty("error-codes", out var errors)
                                ? string.Join(", ", errors.EnumerateArray().Select(e => e.GetString()))
                                : "Erro desconhecido";

                            _logger.LogWarning("⚠️  reCAPTCHA validação falhou: {Errors}", errorCodes);
                            return (false, 0, errorCodes);
                        }

                        // Obter score
                        if (!root.TryGetProperty("score", out var scoreProp))
                        {
                            return (false, 0, "Score não retornado");
                        }

                        var score = scoreProp.GetDouble();

                        // Verificar action
                        if (root.TryGetProperty("action", out var actionProp))
                        {
                            var returnedAction = actionProp.GetString();
                            if (returnedAction != action)
                            {
                                _logger.LogWarning("⚠️  Action mismatch: esperado {Expected}, recebido {Returned}", action, returnedAction);
                                return (false, 0, "Action mismatch");
                            }
                        }

                        // Verificar score mínimo
                        var isValid = score >= RECAPTCHA_THRESHOLD;

                        _logger.LogInformation(
                            isValid ? "✅ reCAPTCHA validado com sucesso (score: {Score})" : "⚠️  reCAPTCHA score baixo (score: {Score})",
                            score);

                        return (isValid, score, null);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao validar reCAPTCHA");
                return (false, 0, ex.Message);
            }
        }

        /// <summary>
        /// Registra uma tentativa falha de login
        /// </summary>
        public void RecordFailedAttempt(string email)
        {
            if (string.IsNullOrEmpty(email))
                return;

            lock (_failedAttempts)
            {
                var now = DateTime.UtcNow;

                if (_failedAttempts.TryGetValue(email, out var existing))
                {
                    var timeSinceLastAttempt = now - existing.LastAttempt;

                    // Se passou da janela de tempo, resetar contador
                    if (timeSinceLastAttempt.TotalMinutes > ATTEMPT_WINDOW_MINUTES)
                    {
                        _failedAttempts[email] = (1, now);
                    }
                    else
                    {
                        // Incrementar contador
                        _failedAttempts[email] = (existing.Count + 1, now);
                    }
                }
                else
                {
                    _failedAttempts[email] = (1, now);
                }

                _logger.LogInformation("⚠️  Tentativa falha registrada para {Email}: {Count}/{Max}",
                    email, _failedAttempts[email].Count, MAX_FAILED_ATTEMPTS);
            }
        }

        /// <summary>
        /// Verifica se um email necessita validação de CAPTCHA
        /// </summary>
        public bool RequiresCaptcha(string email)
        {
            if (string.IsNullOrEmpty(email))
                return false;

            lock (_failedAttempts)
            {
                if (_failedAttempts.TryGetValue(email, out var data))
                {
                    var now = DateTime.UtcNow;
                    var timeSinceLastAttempt = now - data.LastAttempt;

                    // Limpar se passou da janela
                    if (timeSinceLastAttempt.TotalMinutes > ATTEMPT_WINDOW_MINUTES)
                    {
                        _failedAttempts.Remove(email);
                        return false;
                    }

                    // Requer CAPTCHA se excedeu limite
                    var requires = data.Count >= MAX_FAILED_ATTEMPTS;
                    
                    if (requires)
                    {
                        _logger.LogWarning("🔒 CAPTCHA requerido para {Email} (tentativas: {Count})", 
                            email, data.Count);
                    }

                    return requires;
                }

                return false;
            }
        }

        /// <summary>
        /// Reseta contador de tentativas após login bem-sucedido
        /// </summary>
        public void ResetAttempts(string email)
        {
            if (string.IsNullOrEmpty(email))
                return;

            lock (_failedAttempts)
            {
                if (_failedAttempts.ContainsKey(email))
                {
                    _failedAttempts.Remove(email);
                    _logger.LogInformation("✅ Contador de tentativas resetado para {Email}", email);
                }
            }
        }
    }
}
