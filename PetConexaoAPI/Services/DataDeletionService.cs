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
    public interface IDataDeletionService
    {
        Task<DeleteAccountResponseDto> RequestAccountDeletionAsync(int usuarioId, string reason, string ipAddress);
        Task<bool> ConfirmAccountDeletionAsync(int deletionRequestId, string confirmationToken);
        Task<bool> CancelAccountDeletionAsync(int deletionRequestId, string ipAddress);
        Task ExecutePendingDeletionsAsync();
        Task AnonymizeUserDataAsync(int usuarioId);
        Task<DataDeletionRequest> GetDeletionRequestAsync(int usuarioId);
    }

    public class DataDeletionService : IDataDeletionService
    {
        private readonly PetConexaoContext _context;
        private readonly IAuditService _auditService;

        public DataDeletionService(
            PetConexaoContext context,
            IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<DeleteAccountResponseDto> RequestAccountDeletionAsync(int usuarioId, string reason, string ipAddress)
        {
            try
            {
                var usuario = await _context.Usuarios.FindAsync(usuarioId);
                if (usuario == null)
                    throw new InvalidOperationException("Usuário não encontrado");

                var existingRequest = await _context.DataDeletionRequests
                    .FirstOrDefaultAsync(x => x.UsuarioId == usuarioId && x.Status == "PENDING");

                if (existingRequest != null)
                    throw new InvalidOperationException("Já existe uma solicitação de deleção ativa");

                var deletionRequest = new DataDeletionRequest
                {
                    UsuarioId = usuarioId,
                    RequestedAt = DateTime.UtcNow,
                    ScheduledForDeletion = DateTime.UtcNow.AddDays(30),
                    Reason = reason,
                    IpAddress = ipAddress,
                    Status = "PENDING",
                    ConfirmedViaEmail = false
                };

                _context.DataDeletionRequests.Add(deletionRequest);
                await _context.SaveChangesAsync();

                await _auditService.LogAuditAsync(usuarioId, "DataDeletionRequest", "ACCOUNT_DELETION_REQUESTED", deletionRequest.Id.ToString(), new { Reason = reason });

                return new DeleteAccountResponseDto
                {
                    Id = deletionRequest.Id,
                    UsuarioId = usuarioId,
                    Status = deletionRequest.Status,
                    RequestedAt = deletionRequest.RequestedAt,
                    ScheduledForDeletion = deletionRequest.ScheduledForDeletion,
                    Message = $"Sua conta será deletada em {deletionRequest.ScheduledForDeletion:dd/MM/yyyy}. Você pode cancelar até essa data."
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao solicitar deleção: {ex.Message}", ex);
            }
        }

        public async Task<bool> ConfirmAccountDeletionAsync(int deletionRequestId, string confirmationToken)
        {
            try
            {
                var deletionRequest = await _context.DataDeletionRequests.FindAsync(deletionRequestId);
                if (deletionRequest == null)
                    return false;

                deletionRequest.ConfirmedViaEmail = true;
                deletionRequest.ConfirmationEmailSentAt = DateTime.UtcNow;
                deletionRequest.Status = "CONFIRMED";

                _context.DataDeletionRequests.Update(deletionRequest);
                await _context.SaveChangesAsync();

                await _auditService.LogAuditAsync(deletionRequest.UsuarioId, "DataDeletionRequest", "ACCOUNT_DELETION_CONFIRMED", deletionRequest.Id.ToString(), null);

                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao confirmar deleção: {ex.Message}", ex);
            }
        }

        public async Task<bool> CancelAccountDeletionAsync(int deletionRequestId, string ipAddress)
        {
            try
            {
                var deletionRequest = await _context.DataDeletionRequests.FindAsync(deletionRequestId);
                if (deletionRequest == null)
                    return false;

                if (deletionRequest.Status == "EXECUTED")
                    throw new InvalidOperationException("Não é possível cancelar uma deleção já executada");

                deletionRequest.Status = "CANCELLED";
                _context.DataDeletionRequests.Update(deletionRequest);
                await _context.SaveChangesAsync();

                await _auditService.LogAuditAsync(deletionRequest.UsuarioId, "DataDeletionRequest", "ACCOUNT_DELETION_CANCELLED", deletionRequest.Id.ToString(), null);

                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao cancelar deleção: {ex.Message}", ex);
            }
        }

        public async Task ExecutePendingDeletionsAsync()
        {
            try
            {
                var pendingDeletions = await _context.DataDeletionRequests
                    .Where(x => x.Status == "CONFIRMED" && x.ScheduledForDeletion <= DateTime.UtcNow)
                    .ToListAsync();

                foreach (var deletion in pendingDeletions)
                {
                    try
                    {
                        await AnonymizeUserDataAsync(deletion.UsuarioId);
                        deletion.Status = "EXECUTED";
                        deletion.DeletedAt = DateTime.UtcNow;

                        _context.DataDeletionRequests.Update(deletion);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Erro ao executar deleção do usuário {deletion.UsuarioId}: {ex.Message}", ex);
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao executar deleções pendentes: {ex.Message}", ex);
            }
        }

        public async Task AnonymizeUserDataAsync(int usuarioId)
        {
            try
            {
                var usuario = await _context.Usuarios.FindAsync(usuarioId);
                if (usuario == null)
                    throw new InvalidOperationException("Usuário não encontrado");

                usuario.Nome = $"DELETED_USER_{usuarioId}";
                usuario.Email = $"deleted_{usuarioId}@system.local";
                usuario.Telefone = null;
                usuario.Role = "DELETED";

                _context.Usuarios.Update(usuario);
                await _context.SaveChangesAsync();

                await _auditService.LogAuditAsync(usuarioId, "Usuario", "USER_DATA_ANONYMIZED", usuarioId.ToString(), null);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao anonimizar dados: {ex.Message}", ex);
            }
        }

        public async Task<DataDeletionRequest> GetDeletionRequestAsync(int usuarioId)
        {
            try
            {
                return await _context.DataDeletionRequests
                    .Where(x => x.UsuarioId == usuarioId && x.Status != "CANCELLED" && x.Status != "EXECUTED")
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao obter solicitação de deleção: {ex.Message}", ex);
            }
        }
    }
}
