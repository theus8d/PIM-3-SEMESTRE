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
<<<<<<< HEAD
        
        public string? PetNome { get; set; }
        public string? PetTipo { get; set; }
        public string? PetPorte { get; set; }
        public string? Servico { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public string? Notas { get; set; }
        public decimal Total { get; set; }

        public string? ClienteNome { get; set; }
        public string? ClienteEmail { get; set; }
        public string? CuidadorNome { get; set; }
        public string? Cidade { get; set; }

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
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
