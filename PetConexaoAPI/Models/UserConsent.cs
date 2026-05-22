using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetConexaoAPI.Models
{
    /// <summary>
    /// Modelo para gestão de consentimento do usuário conforme LGPD/GDPR
    /// Rastreia quais consentimentos foram concedidos e quando
    /// </summary>
    [Table("UserConsents")]
    public class UserConsent
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// ID do usuário que concedeu/revogou consentimento
        /// </summary>
        [Required]
        [ForeignKey(nameof(Usuario))]
        public int UsuarioId { get; set; }

        /// <summary>
        /// Referência ao usuário
        /// </summary>
        public Usuario? Usuario { get; set; }

        /// <summary>
        /// Tipo de consentimento
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty;
        // Valores padrão: MARKETING, ANALYTICS, COOKIES, PROFILING, THIRD_PARTY

        /// <summary>
        /// Se o consentimento foi concedido (true) ou revogado (false)
        /// </summary>
        [Required]
        public bool Granted { get; set; }

        /// <summary>
        /// Data e hora em que consentimento foi concedido/revogado
        /// </summary>
        [Required]
        public DateTime GrantedAt { get; set; }

        /// <summary>
        /// Endereço IP de onde consentimento foi concedido/revogado
        /// Para auditoria e verificação de anomalias
        /// </summary>
        [StringLength(45)]
        public string? IpAddress { get; set; }

        /// <summary>
        /// User-Agent do navegador/cliente
        /// </summary>
        [StringLength(500)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// Descrição ou versão da política aceita
        /// </summary>
        [StringLength(255)]
        public string? PolicyVersion { get; set; }

        /// <summary>
        /// Se este é o consentimento ativo (para permitir histórico)
        /// </summary>
        [Required]
        public bool IsActive { get; set; } = true;
    }
}
