namespace PetConexaoAPI.DTOs
{
    /// <summary>
    /// Response DTO genérica para paginação
    /// </summary>
    public class PaginatedResponse<T>
    {
        public List<T>? Data { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }

    /// <summary>
    /// Response DTO padrão com mensagem e dados
    /// </summary>
    public class StandardResponse<T>
    {
        public bool Sucesso { get; set; }
        public string? Mensagem { get; set; }
        public T? Dados { get; set; }
    }

    /// <summary>
    /// Response DTO para erros
    /// </summary>
    public class ErrorResponse
    {
        public bool Sucesso { get; set; } = false;
        public string? Mensagem { get; set; }
        public Dictionary<string, string>? Erros { get; set; }
    }

    /// <summary>
    /// Request DTO para validação de email
    /// </summary>
    public class ValidarEmailDTO
    {
        public string? Email { get; set; }
        public string? Codigo { get; set; }
    }

    /// <summary>
    /// Request DTO para recuperação de senha
    /// </summary>
    public class EsqueciSenhaDTO
    {
        public string? Email { get; set; }
    }
}
