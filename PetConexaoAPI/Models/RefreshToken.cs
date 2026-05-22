using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetConexaoAPI.Models
{
    /// <summary>
    /// Modelo para armazenar Refresh Tokens com suporte a revogação
    /// Permite logout efetivo e gerenciamento de sessões
    /// </summary>
    [Table("RefreshTokens")]
    public class RefreshToken
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Token único para renovação de sessão
        /// </summary>
        [Required]
        [StringLength(500)]
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// ID do usuário que possui este token
        /// </summary>
        [Required]
        [ForeignKey(nameof(Usuario))]
        public int UsuarioId { get; set; }

        /// <summary>
        /// Referência ao usuário
        /// </summary>
        public Usuario? Usuario { get; set; }

        /// <summary>
        /// Data e hora de criação do token
        /// </summary>
        [Required]
        public DateTime CriadoEm { get; set; }

        /// <summary>
        /// Data e hora de expiração do token (padrão: 7 dias)
        /// </summary>
        [Required]
        public DateTime ExpiraEm { get; set; }

        /// <summary>
        /// Data e hora de revogação (quando o usuário fez logout)
        /// NULL se não foi revogado
        /// </summary>
        public DateTime? RevogoEm { get; set; }

        /// <summary>
        /// IP do cliente que criou este token
        /// Ajuda a detectar uso não autorizado
        /// </summary>
        [StringLength(45)] // IPv6 tem até 45 caracteres
        public string? IpOrigem { get; set; }

        /// <summary>
        /// User Agent do cliente (navegador/aplicativo)
        /// </summary>
        [StringLength(500)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// Indica se o token está ativo (não expirou e não foi revogado)
        /// </summary>
        [NotMapped]
        public bool EstaAtivo
        {
            get
            {
                return RevogoEm == null && DateTime.UtcNow < ExpiraEm;
            }
        }

        /// <summary>
        /// Indica se o token expirou
        /// </summary>
        [NotMapped]
        public bool Expirou
        {
            get
            {
                return DateTime.UtcNow >= ExpiraEm;
            }
        }

        /// <summary>
        /// Indica se o token foi revogado
        /// </summary>
        [NotMapped]
        public bool FoiRevogado
        {
            get
            {
                return RevogoEm != null;
            }
        }
    }
}
