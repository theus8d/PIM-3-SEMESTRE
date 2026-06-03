using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PetConexaoAPI.Data;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Models;

namespace PetConexaoAPI.Services
{
    public interface IConsentManagementService
    {
        Task<ConsentResponseDto> UpsertConsentAsync(int usuarioId, string type, bool granted, string ipAddress, string userAgent);
        Task<UserConsentStatusDto> GetUserConsentsAsync(int usuarioId);
        Task<UserConsent> GetConsentAsync(int usuarioId, string type);
        Task<ConsentResponseDto> RevokeConsentAsync(int usuarioId, string type, string ipAddress);
        Task<List<ConsentResponseDto>> AcceptMultipleConsentsAsync(int usuarioId, List<string> types, string ipAddress, string userAgent);
        Task<bool> HasConsentAsync(int usuarioId, string type);
        Task ClearConsentsAsync(int usuarioId);
    }

    public class ConsentManagementService : IConsentManagementService
    {
        private readonly PetConexaoContext _context;
        private readonly IAuditService _auditService;

        private static readonly List<string> VALID_CONSENT_TYPES = new()
        {
            "MARKETING_EMAILS",
            "ANALYTICS",
            "COOKIES",
            "PROFILING",
            "THIRD_PARTY_SHARING",
            "SMS_NOTIFICATIONS",
            "PUSH_NOTIFICATIONS",
            "DATA_PROCESSING"
        };

        public ConsentManagementService(
            PetConexaoContext context,
            IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<ConsentResponseDto> UpsertConsentAsync(int usuarioId, string type, bool granted, string ipAddress, string userAgent)
        {
            try
            {
                if (!VALID_CONSENT_TYPES.Contains(type))
                    throw new InvalidOperationException($"Tipo de consentimento inválido: {type}");

                var usuario = await _context.Usuarios.FindAsync(usuarioId);
                if (usuario == null)
                    throw new InvalidOperationException("Usuário não encontrado");

                // Desativar consentimentos anteriores do mesmo tipo
                var oldConsents = await _context.UserConsents
                    .Where(x => x.UsuarioId == usuarioId && x.Type == type && x.IsActive)
                    .ToListAsync();

                foreach (var oldConsent in oldConsents)
                {
                    oldConsent.IsActive = false;
                    _context.UserConsents.Update(oldConsent);
                }

                var newConsent = new UserConsent
                {
                    UsuarioId = usuarioId,
                    Type = type,
                    Granted = granted,
                    GrantedAt = DateTime.UtcNow,
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    PolicyVersion = "1.0",
                    IsActive = true
                };

                _context.UserConsents.Add(newConsent);
                await _context.SaveChangesAsync();

                await _auditService.LogAuditAsync(usuarioId, "UserConsent", "CONSENT_UPDATED", newConsent.Id.ToString(), new { Type = type, Granted = granted });

                return new ConsentResponseDto
                {
                    Type = newConsent.Type,
                    Granted = newConsent.Granted,
                    GrantedAt = newConsent.GrantedAt
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao gerenciar consentimento: {ex.Message}", ex);
            }
        }

        public async Task<UserConsentStatusDto> GetUserConsentsAsync(int usuarioId)
        {
            try
            {
                var usuario = await _context.Usuarios.FindAsync(usuarioId);
                if (usuario == null)
                    throw new InvalidOperationException("Usuário não encontrado");

                var consents = await _context.UserConsents
                    .Where(x => x.UsuarioId == usuarioId && x.IsActive)
                    .ToListAsync();

                var consentItems = consents.Select(c => new ConsentStatusItemDto
                {
                    Type = c.Type,
                    Granted = c.Granted,
                    GrantedAt = c.GrantedAt
                }).ToList();

                return new UserConsentStatusDto
                {
                    UsuarioId = usuarioId,
                    Email = usuario.Email,
                    Consents = consentItems,
                    LastUpdated = consents.Max(c => c.GrantedAt)
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao obter consentimentos: {ex.Message}", ex);
            }
        }

        public async Task<UserConsent> GetConsentAsync(int usuarioId, string type)
        {
            try
            {
                return await _context.UserConsents
                    .FirstOrDefaultAsync(x => x.UsuarioId == usuarioId && x.Type == type && x.IsActive);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao obter consentimento: {ex.Message}", ex);
            }
        }

        public async Task<ConsentResponseDto> RevokeConsentAsync(int usuarioId, string type, string ipAddress)
        {
            try
            {
                var consent = await GetConsentAsync(usuarioId, type);
                if (consent == null)
                    throw new InvalidOperationException($"Consentimento {type} não encontrado");

                consent.IsActive = false;
                _context.UserConsents.Update(consent);
                await _context.SaveChangesAsync();

                await _auditService.LogAuditAsync(usuarioId, "UserConsent", "CONSENT_REVOKED", consent.Id.ToString(), new { Type = type });

                return new ConsentResponseDto
                {
                    Type = consent.Type,
                    Granted = false,
                    GrantedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao revogar consentimento: {ex.Message}", ex);
            }
        }

        public async Task<List<ConsentResponseDto>> AcceptMultipleConsentsAsync(int usuarioId, List<string> types, string ipAddress, string userAgent)
        {
            try
            {
                var results = new List<ConsentResponseDto>();

                foreach (var type in types)
                {
                    if (VALID_CONSENT_TYPES.Contains(type))
                    {
                        var result = await UpsertConsentAsync(usuarioId, type, true, ipAddress, userAgent);
                        results.Add(result);
                    }
                }

                return results;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao aceitar múltiplos consentimentos: {ex.Message}", ex);
            }
        }

        public async Task<bool> HasConsentAsync(int usuarioId, string type)
        {
            try
            {
                var consent = await GetConsentAsync(usuarioId, type);
                return consent?.Granted ?? false;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao verificar consentimento: {ex.Message}", ex);
            }
        }

        public async Task ClearConsentsAsync(int usuarioId)
        {
            try
            {
                var consents = await _context.UserConsents
                    .Where(x => x.UsuarioId == usuarioId)
                    .ToListAsync();

                foreach (var consent in consents)
                {
                    consent.IsActive = false;
                    _context.UserConsents.Update(consent);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao limpar consentimentos: {ex.Message}", ex);
            }
        }
    }
}
