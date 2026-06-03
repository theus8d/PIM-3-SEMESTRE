using System.ComponentModel.DataAnnotations;

namespace PetConexaoAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 e 100 caracteres")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        [StringLength(100, ErrorMessage = "Email não pode exceder 100 caracteres")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Senha é obrigatória")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Senha deve ter no mínimo 8 caracteres")]
        public string? Senha { get; set; }

        // Hash da senha armazenada no banco
        public string? SenhaHash { get; set; }

        [Phone(ErrorMessage = "Telefone inválido")]
        [StringLength(20)]
        public string? Telefone { get; set; }

        // Role-based access control: "Admin", "Cuidador", "User" (default: "User")
        [StringLength(50, ErrorMessage = "Role não pode exceder 50 caracteres")]
        public string Role { get; set; } = "User";

        // Account lockout protection
        public int FailedLoginAttempts { get; set; } = 0;
        public DateTime? LockedUntil { get; set; }

        // Check if account is currently locked
        public bool IsLockedOut => LockedUntil.HasValue && LockedUntil > DateTime.UtcNow;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
    }
}

