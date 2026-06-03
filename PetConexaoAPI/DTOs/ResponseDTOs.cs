namespace PetConexaoAPI.DTOs
{
    public class LoginRequest
    {
        public string? Email { get; set; }
        public string? Senha { get; set; }
        public string? RecaptchaToken { get; set; } // NOVO FASE 2: Token do reCAPTCHA v3
    }

    public class LoginResponse
    {
        public bool Sucesso { get; set; }
        public string? Mensagem { get; set; }
        public UsuarioResponseDTO? Usuario { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public bool CaptchaRequerido { get; set; } = false; // NOVO FASE 2: Indica se CAPTCHA é necessário
    }

    public class UsuarioResponseDTO
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    public class CuidadorResponseDTO
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Cidade { get; set; }
        public decimal Preco { get; set; }
        public string? Descricao { get; set; }
        public decimal Avaliacao { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    public class AgendamentoResponseDTO
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int CuidadorId { get; set; }
        public DateTime Data { get; set; }
        public string? Status { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    // NOVO FASE 2: DTOs para Refresh Token
    public class RefreshTokenRequest
    {
        public int UsuarioId { get; set; }
        public string? RefreshToken { get; set; }
    }

    public class LogoutRequest
    {
        public string? RefreshToken { get; set; }
    }

    public class RefreshTokenResponse
    {
        public bool Sucesso { get; set; }
        public string? Mensagem { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
    }

    public class PaginatedResponse<T>
    {
        public List<T>? Data { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
}
