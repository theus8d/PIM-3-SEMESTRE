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

<<<<<<< HEAD
        [Required(ErrorMessage = "Nome do pet é obrigatório")]
        [StringLength(100)]
        public string? PetNome { get; set; }

        [Required(ErrorMessage = "Tipo do pet é obrigatório")]
        [StringLength(50)]
        public string? PetTipo { get; set; }

        [Required(ErrorMessage = "Porte do pet é obrigatório")]
        [StringLength(50)]
        public string? PetPorte { get; set; }

        [Required(ErrorMessage = "Serviço é obrigatório")]
        [StringLength(200)]
        public string? Servico { get; set; }

        [Required(ErrorMessage = "Check-in é obrigatório")]
        public DateTime CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        [StringLength(1000)]
        public string? Notas { get; set; }

        [Required(ErrorMessage = "Valor total é obrigatório")]
        public decimal Total { get; set; }

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
    }
}

