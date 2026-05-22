using System.ComponentModel.DataAnnotations;

namespace PetConexaoAPI.Models
{
    public class Agendamento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "UsuarioId é obrigatório")]
        [Range(1, int.MaxValue, ErrorMessage = "UsuarioId deve ser válido")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "CuidadorId é obrigatório")]
        [Range(1, int.MaxValue, ErrorMessage = "CuidadorId deve ser válido")]
        public int CuidadorId { get; set; }

        [Required(ErrorMessage = "Data é obrigatória")]
        public DateTime Data { get; set; }

        [StringLength(50)]
        public string? Status { get; set; } = "pendente";

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
    }
}

