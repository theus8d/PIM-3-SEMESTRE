using System.Text.Json.Serialization;

namespace PetConexaoAPI.DTOs
{
    /// <summary>
    /// Response genérico padrão para todas as APIs
    /// NOVO FASE 2: Problema 6 - Consistent API Responses
    /// 
    /// Uso:
    /// return Ok(new ApiResponse<UsuarioDTO> { 
    ///     Data = usuario, 
    ///     Message = "Usuário obtido com sucesso" 
    /// });
    /// </summary>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indica sucesso ou falha da operação
        /// </summary>
        [JsonPropertyName("sucesso")]
        public bool Sucesso { get; set; } = true;

        /// <summary>
        /// Mensagem descritiva da resposta
        /// </summary>
        [JsonPropertyName("mensagem")]
        public string? Mensagem { get; set; }

        /// <summary>
        /// Dados retornados (genérico, pode ser objeto, array, etc)
        /// </summary>
        [JsonPropertyName("dados")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Dados { get; set; }

        /// <summary>
        /// Erros de validação (para respostas 400)
        /// </summary>
        [JsonPropertyName("erros")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ValidationErrorResponse? Erros { get; set; }

        /// <summary>
        /// Detalhes do erro (para respostas 5xx)
        /// </summary>
        [JsonPropertyName("detalhe")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Detalhe { get; set; }

        /// <summary>
        /// ID de rastreamento (correlation ID) para debugging
        /// </summary>
        [JsonPropertyName("correlacaoId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? CorrelacaoId { get; set; }

        /// <summary>
        /// Timestamp da resposta (ISO 8601)
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Response genérico sem tipo específico (quando dados não aplicável)
    /// </summary>
    public class ApiResponse
    {
        /// <summary>
        /// Indica sucesso ou falha da operação
        /// </summary>
        [JsonPropertyName("sucesso")]
        public bool Sucesso { get; set; } = true;

        /// <summary>
        /// Mensagem descritiva da resposta
        /// </summary>
        [JsonPropertyName("mensagem")]
        public string? Mensagem { get; set; }

        /// <summary>
        /// Dados retornados (dinâmico)
        /// </summary>
        [JsonPropertyName("dados")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? Dados { get; set; }

        /// <summary>
        /// Erros de validação (para respostas 400)
        /// </summary>
        [JsonPropertyName("erros")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ValidationErrorResponse? Erros { get; set; }

        /// <summary>
        /// Detalhes do erro (para respostas 5xx)
        /// </summary>
        [JsonPropertyName("detalhe")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Detalhe { get; set; }

        /// <summary>
        /// ID de rastreamento para debugging
        /// </summary>
        [JsonPropertyName("correlacaoId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? CorrelacaoId { get; set; }

        /// <summary>
        /// Timestamp da resposta (ISO 8601)
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Resposta paginada genérica para listas
    /// NOVO FASE 2: Problema 6
    /// </summary>
    public class ApiPagedResponse<T>
    {
        /// <summary>
        /// Indica sucesso ou falha
        /// </summary>
        [JsonPropertyName("sucesso")]
        public bool Sucesso { get; set; } = true;

        /// <summary>
        /// Mensagem descritiva
        /// </summary>
        [JsonPropertyName("mensagem")]
        public string? Mensagem { get; set; }

        /// <summary>
        /// Lista de dados
        /// </summary>
        [JsonPropertyName("dados")]
        public List<T>? Dados { get; set; }

        /// <summary>
        /// Número da página atual (1-indexed)
        /// </summary>
        [JsonPropertyName("pagina")]
        public int Pagina { get; set; } = 1;

        /// <summary>
        /// Número de itens por página
        /// </summary>
        [JsonPropertyName("porPagina")]
        public int PorPagina { get; set; } = 10;

        /// <summary>
        /// Total de itens (todas as páginas)
        /// </summary>
        [JsonPropertyName("total")]
        public int Total { get; set; }

        /// <summary>
        /// Total de páginas
        /// </summary>
        [JsonPropertyName("totalPaginas")]
        public int TotalPaginas => (int)Math.Ceiling(Total / (double)PorPagina);

        /// <summary>
        /// Se existe próxima página
        /// </summary>
        [JsonPropertyName("temProxima")]
        public bool TemProxima => Pagina < TotalPaginas;

        /// <summary>
        /// Se existe página anterior
        /// </summary>
        [JsonPropertyName("temAnterior")]
        public bool TemAnterior => Pagina > 1;

        /// <summary>
        /// ID de rastreamento
        /// </summary>
        [JsonPropertyName("correlacaoId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? CorrelacaoId { get; set; }

        /// <summary>
        /// Timestamp da resposta
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Agregador de erros de validação
    /// Formato: { "campo": [ "erro1", "erro2" ] }
    /// NOVO FASE 2: Problema 6
    /// </summary>
    public class ValidationErrorResponse
    {
        /// <summary>
        /// Dicionário de erros por campo
        /// Chave: nome do campo, Valor: lista de mensagens de erro
        /// </summary>
        [JsonExtensionData]
        public Dictionary<string, List<string>> ErrosPorCampo { get; set; } = new();

        /// <summary>
        /// Adiciona erro a um campo
        /// </summary>
        public void AdicionarErro(string campo, string mensagem)
        {
            if (!ErrosPorCampo.ContainsKey(campo))
            {
                ErrosPorCampo[campo] = new List<string>();
            }

            ErrosPorCampo[campo].Add(mensagem);
        }

        /// <summary>
        /// Converte ValidationResult do FluentValidation
        /// </summary>
        public static ValidationErrorResponse DaValidationResult(
            FluentValidation.Results.ValidationResult validationResult)
        {
            var response = new ValidationErrorResponse();

            foreach (var error in validationResult.Errors)
            {
                response.AdicionarErro(error.PropertyName, error.ErrorMessage);
            }

            return response;
        }
    }

    /// <summary>
    /// Helper para criar respostas ApiResponse padrão
    /// NOVO FASE 2: Problema 6
    /// </summary>
    public static class ApiResponseHelper
    {
        /// <summary>
        /// Sucesso com dados
        /// </summary>
        public static ApiResponse<T> Sucesso<T>(T dados, string mensagem = "Operação realizada com sucesso")
        {
            return new ApiResponse<T>
            {
                Sucesso = true,
                Mensagem = mensagem,
                Dados = dados
            };
        }

        /// <summary>
        /// Sucesso sem dados
        /// </summary>
        public static ApiResponse Sucesso(string mensagem = "Operação realizada com sucesso")
        {
            return new ApiResponse
            {
                Sucesso = true,
                Mensagem = mensagem
            };
        }

        /// <summary>
        /// Erro de validação (400)
        /// </summary>
        public static ApiResponse ErroValidacao(
            ValidationErrorResponse erros, 
            string mensagem = "Validação falhou")
        {
            return new ApiResponse
            {
                Sucesso = false,
                Mensagem = mensagem,
                Erros = erros
            };
        }

        /// <summary>
        /// Erro de validação (400) a partir de FluentValidation
        /// </summary>
        public static ApiResponse ErroValidacao(
            FluentValidation.Results.ValidationResult validationResult,
            string mensagem = "Validação falhou")
        {
            return ErroValidacao(
                ValidationErrorResponse.DaValidationResult(validationResult),
                mensagem
            );
        }

        /// <summary>
        /// Erro genérico (500)
        /// </summary>
        public static ApiResponse ErroInterno(
            string mensagem = "Erro interno do servidor",
            string? detalhe = null,
            string? correlacaoId = null)
        {
            return new ApiResponse
            {
                Sucesso = false,
                Mensagem = mensagem,
                Detalhe = detalhe,
                CorrelacaoId = correlacaoId
            };
        }

        /// <summary>
        /// Erro não encontrado (404)
        /// </summary>
        public static ApiResponse NaoEncontrado(
            string mensagem = "Recurso não encontrado")
        {
            return new ApiResponse
            {
                Sucesso = false,
                Mensagem = mensagem
            };
        }

        /// <summary>
        /// Resposta paginada
        /// </summary>
        public static ApiPagedResponse<T> Paginado<T>(
            List<T> dados,
            int pagina,
            int porPagina,
            int total,
            string mensagem = "Dados obtidos com sucesso")
        {
            return new ApiPagedResponse<T>
            {
                Sucesso = true,
                Mensagem = mensagem,
                Dados = dados,
                Pagina = pagina,
                PorPagina = porPagina,
                Total = total
            };
        }
    }
}
