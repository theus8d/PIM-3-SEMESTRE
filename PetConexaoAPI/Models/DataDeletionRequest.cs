using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetConexaoAPI.Models
{
    /// <summary>
    /// Modelo para rastreamento de solicitações de exclusão de dados do usuário
    /// Implementa direito ao esquecimento conforme LGPD/GDPR
    /// Possui período de graça de 30 dias para recuperação
    /// </summary>
    [Table("DataDeletionRequests")]
    public class DataDeletionRequest
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// ID do usuário cuja deleção foi solicitada
        /// </summary>
        [Required]
        [ForeignKey(nameof(Usuario))]
        public int UsuarioId { get; set; }

        /// <summary>
        /// Referência ao usuário
        /// </summary>
        public Usuario? Usuario { get; set; }

        /// <summary>
        /// Data/hora em que deleção foi solicitada
        /// </summary>
        [Required]
        public DateTime RequestedAt { get; set; }

        /// <summary>
        /// Data/hora prevista para executar a deleção
        /// (30 dias após a solicitação - período de graça para recuperação)
        /// </summary>
        [Required]
        public DateTime ScheduledForDeletion { get; set; }

        /// <summary>
        /// Data/hora em que deleção foi efetivamente executada (se aplicável)
        /// NULL se ainda não foi executada
        /// </summary>
        public DateTime? DeletedAt { get; set; }

        /// <summary>
        /// Motivo da solicitação de deleção informado pelo usuário
        /// </summary>
        [StringLength(500)]
        public string? Reason { get; set; }

        /// <summary>
        /// Endereço IP de onde a solicitação foi feita
        /// </summary>
        [StringLength(45)]
        public string? IpAddress { get; set; }

        /// <summary>
        /// Status atual da solicitação
        /// PENDING, CONFIRMED, EXECUTED, CANCELLED
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "PENDING";

        /// <summary>
        /// Se a solicitação foi confirmada via email
        /// </summary>
        [Required]
        public bool ConfirmedViaEmail { get; set; } = false;

        /// <summary>
        /// Data em que confirmação por email foi enviada
        /// </summary>
        public DateTime? ConfirmationEmailSentAt { get; set; }
    }
}
