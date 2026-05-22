namespace PetConexaoAPI.DTOs
{
    /// <summary>
    /// Response DTO para agendamento
    /// </summary>
    public class AgendamentoResponseDTO
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int CuidadorId { get; set; }
        public DateTime Data { get; set; }
        public string? Status { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    /// <summary>
    /// Request DTO para criação de agendamento
    /// </summary>
    public class AgendamentoCriacaoDTO
    {
        public int CuidadorId { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public string? TipoServico { get; set; } // "hospedagem", "creche", "passeio"
        public string? Observacoes { get; set; }
    }

    /// <summary>
    /// Response DTO para listagem de agendamentos
    /// </summary>
    public class AgendamentoListDTO
    {
        public int Id { get; set; }
        public string? CuidadorNome { get; set; }
        public DateTime Data { get; set; }
        public string? Status { get; set; }
        public decimal Preco { get; set; }
    }

    /// <summary>
    /// Request DTO para atualizar status de agendamento
    /// </summary>
    public class AgendamentoStatusDTO
    {
        public string? NovoStatus { get; set; } // "confirmado", "cancelado", "completado"
        public string? Motivo { get; set; }
    }
}
