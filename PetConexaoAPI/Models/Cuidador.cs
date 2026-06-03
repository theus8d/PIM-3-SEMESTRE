using System.ComponentModel.DataAnnotations;

namespace PetConexaoAPI.Models
{
    public class Cuidador
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 e 100 caracteres")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "Cidade é obrigatória")]
        [StringLength(100, ErrorMessage = "Cidade não pode exceder 100 caracteres")]
        public string? Cidade { get; set; }

        [Range(0.01, 10000, ErrorMessage = "Preço deve estar entre 0.01 e 10000")]
        public decimal Preco { get; set; }

        [StringLength(1000)]
        public string? Descricao { get; set; }

        [Range(0, 5, ErrorMessage = "Avaliação deve estar entre 0 e 5")]
        public decimal Avaliacao { get; set; } = 0;

<<<<<<< HEAD
        [StringLength(10)]
        public string? Cep { get; set; }

        public int? UsuarioId { get; set; }

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
    }
}

