namespace PetConexaoAPI.DTOs
{
    /// <summary>
    /// Response DTO para dados do cuidador
    /// </summary>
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

    /// <summary>
    /// Request DTO para cadastro/atualização de cuidador
    /// </summary>
    public class CuidadorCadastroDTO
    {
        public string? Nome { get; set; }
        public string? Cidade { get; set; }
        public string? Descricao { get; set; }
        public decimal Preco { get; set; }
        public string? Telefone { get; set; }
    }

    /// <summary>
    /// Response DTO para perfil completo do cuidador
    /// </summary>
    public class CuidadorPerfilDTO
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public string? Cidade { get; set; }
        public string? Descricao { get; set; }
        public decimal Preco { get; set; }
        public decimal Avaliacao { get; set; }
        public int TotalAvaliacoes { get; set; }
        public List<string>? Servicos { get; set; }
    }

    /// <summary>
    /// Response DTO para listagem de cuidadores com filtros
    /// </summary>
    public class CuidadorListDTO
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Cidade { get; set; }
        public decimal Preco { get; set; }
        public decimal Avaliacao { get; set; }
        public string? FotoUrl { get; set; }
    }
}
