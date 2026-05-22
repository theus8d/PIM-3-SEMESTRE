namespace PetConexaoAPI.DTOs
{
    /// <summary>
    /// Request DTO para login de usuários
    /// </summary>
    public class LoginRequest
    {
        public string? Email { get; set; }
        public string? Senha { get; set; }
        public string? RecaptchaToken { get; set; } // Token do reCAPTCHA v3
    }

    /// <summary>
    /// Response DTO para login bem-sucedido
    /// </summary>
    public class LoginResponse
    {
        public bool Sucesso { get; set; }
        public string? Mensagem { get; set; }
        public UsuarioResponseDTO? Usuario { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public bool CaptchaRequerido { get; set; } = false;
    }

    /// <summary>
    /// Request DTO para refresh token
    /// </summary>
    public class RefreshTokenRequest
    {
        public int UsuarioId { get; set; }
        public string? RefreshToken { get; set; }
    }

    /// <summary>
    /// Response DTO para refresh token
    /// </summary>
    public class RefreshTokenResponse
    {
        public bool Sucesso { get; set; }
        public string? Mensagem { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }

    /// <summary>
    /// Request DTO para logout
    /// </summary>
    public class LogoutRequest
    {
        public string? RefreshToken { get; set; }
    }
}
