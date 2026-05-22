using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PetConexaoAPI.DTOs
{
    /// <summary>
    /// Request para solicitar deletar conta de usuário
    /// </summary>
    public class DeleteAccountRequestDto
    {
        /// <summary>
        /// Motivo da deleção (opcional)
        /// </summary>
        [StringLength(500)]
        public string? Reason { get; set; }

        /// <summary>
        /// Confirmação explícita do usuário
        /// </summary>
        [Required]
        public bool Confirmed { get; set; }
    }

    /// <summary>
    /// Request para confirmar deletar conta via email
    /// </summary>
    public class ConfirmDeleteAccountRequestDto
    {
        /// <summary>
        /// Token de confirmação recebido por email
        /// </summary>
        [Required]
        [StringLength(500)]
        public string? ConfirmationToken { get; set; }
    }

    /// <summary>
    /// Request para aceitar múltiplos consentimentos
    /// </summary>
    public class AcceptMultipleConsentsRequestDto
    {
        /// <summary>
        /// Lista de tipos de consentimento
        /// </summary>
        [Required]
        public List<string>? Types { get; set; }
    }

    /// <summary>
    /// Request para gerenciar consentimento
    /// </summary>
    public class ManageConsentRequestDto
    {
        /// <summary>
        /// Tipo de consentimento
        /// </summary>
        [Required]
        [StringLength(50)]
        public string? Type { get; set; }

        /// <summary>
        /// Se consentimento deve ser concedido (true) ou revogado (false)
        /// </summary>
        [Required]
        public bool Granted { get; set; }
    }

    /// <summary>
    /// Response para gestão de consentimento
    /// </summary>
    public class ConsentResponseDto
    {
        public int Id { get; set; }
        public string? Type { get; set; }
        public bool Granted { get; set; }
        public DateTime GrantedAt { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// Response listando status de consentimentos do usuário
    /// </summary>
    public class UserConsentStatusDto
    {
        public int UsuarioId { get; set; }
        public string? Email { get; set; }
        public DateTime LastUpdated { get; set; }
        public List<ConsentStatusItemDto> Consents { get; set; } = new();
    }

    /// <summary>
    /// Item individual de consentimento
    /// </summary>
    public class ConsentStatusItemDto
    {
        public string? Type { get; set; }
        public bool Granted { get; set; }
        public DateTime? GrantedAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? Description { get; set; }
    }

    /// <summary>
    /// Response para solicitação de deleção de conta
    /// </summary>
    public class DeleteAccountResponseDto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string? Status { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime ScheduledForDeletion { get; set; }
        public string? Message { get; set; }
    }

    /// <summary>
    /// Response para cancelar solicitação de deleção
    /// </summary>
    public class CancelDeleteAccountRequestDto
    {
        /// <summary>
        /// Token de confirmação para cancelar deleção
        /// </summary>
        [Required]
        [StringLength(500)]
        public string? ConfirmationToken { get; set; }
    }
}
