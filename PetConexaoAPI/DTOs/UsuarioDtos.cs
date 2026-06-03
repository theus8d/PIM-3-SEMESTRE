namespace PetConexaoAPI.DTOs
{
    /// <summary>
    /// Response DTO para dados do usuário
    /// </summary>
    public class UsuarioResponseDTO
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
<<<<<<< HEAD
        public string? Role { get; set; }
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        public DateTime CriadoEm { get; set; }
    }

    /// <summary>
    /// Request DTO para cadastro de usuário
    /// </summary>
    public class UsuarioCadastroDTO
    {
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Senha { get; set; }
        public string? Tipo { get; set; } // "dono" ou "cuidador"
    }

    /// <summary>
    /// Response DTO para listagem paginada de usuários
    /// </summary>
    public class UsuarioListDTO
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Tipo { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
