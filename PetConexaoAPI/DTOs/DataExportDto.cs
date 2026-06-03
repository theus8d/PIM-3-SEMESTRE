using System;
using System.Collections.Generic;
using PetConexaoAPI.Models;

namespace PetConexaoAPI.DTOs
{
    /// <summary>
    /// DTO para exportação completa de dados do usuário
    /// Conforme direito de portabilidade de dados (LGPD/GDPR)
    /// </summary>
    public class DataExportDto
    {
        /// <summary>
        /// Data e hora de geração do export
        /// </summary>
        public DateTime ExportedAt { get; set; }

        /// <summary>
        /// Dados do perfil do usuário
        /// </summary>
        public UserExportDto? User { get; set; }

        /// <summary>
        /// Lista de todos agendamentos do usuário
        /// </summary>
        public List<AgendamentoExportDto> Agendamentos { get; set; } = new();

        /// <summary>
        /// Lista de logs de auditoria relacionados ao usuário
        /// </summary>
        public List<AuditLogExportDto> AuditLogs { get; set; } = new();

        /// <summary>
        /// Lista de consentimentos dados pelo usuário
        /// </summary>
        public List<ConsentExportDto> Consents { get; set; } = new();

        /// <summary>
        /// Logs de refresh tokens/sessões
        /// </summary>
        public List<SessionExportDto> Sessions { get; set; } = new();

        /// <summary>
        /// Preferências de notificação e privacidade
        /// </summary>
        public NotificationPreferencesExportDto? Preferences { get; set; }
    }

    /// <summary>
    /// Dados de usuário para exportação
    /// </summary>
    public class UserExportDto
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public string? Role { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }

    /// <summary>
    /// Dados de agendamento para exportação
    /// </summary>
    public class AgendamentoExportDto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int CuidadorId { get; set; }
        public DateTime Data { get; set; }
        public string? Status { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }

    /// <summary>
    /// Dados de auditoria para exportação
    /// </summary>
    public class AuditLogExportDto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string? EntityName { get; set; }
        public string? Action { get; set; }
        public string? EntityId { get; set; }
        public DateTime Timestamp { get; set; }
        public string? IpAddress { get; set; }
        public string? Details { get; set; }
    }

    /// <summary>
    /// Dados de consentimento para exportação
    /// </summary>
    public class ConsentExportDto
    {
        public int Id { get; set; }
        public string? Type { get; set; }
        public bool Granted { get; set; }
        public DateTime GrantedAt { get; set; }
        public string? IpAddress { get; set; }
        public string? PolicyVersion { get; set; }
    }

    /// <summary>
    /// Dados de sessão para exportação
    /// </summary>
    public class SessionExportDto
    {
        public int Id { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime ExpiraEm { get; set; }
        public DateTime? RevogoEm { get; set; }
        public string? IpOrigem { get; set; }
        public string? UserAgent { get; set; }
    }

    /// <summary>
    /// Preferências de notificação e privacidade
    /// </summary>
    public class NotificationPreferencesExportDto
    {
        public bool EmailNotifications { get; set; }
        public bool SmsNotifications { get; set; }
        public bool PushNotifications { get; set; }
        public bool MarketingEmails { get; set; }
    }
}
