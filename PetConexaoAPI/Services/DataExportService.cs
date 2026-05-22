using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PetConexaoAPI.Data;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Models;

namespace PetConexaoAPI.Services
{
    public interface IDataExportService
    {
        Task<DataExportDto> ExportUserDataAsync(int usuarioId);
        Task<string> ExportUserDataAsCsvAsync(int usuarioId);
        Task LogExportRequestAsync(int usuarioId, string format, string ipAddress);
    }

    public class DataExportService : IDataExportService
    {
        private readonly PetConexaoContext _context;
        private readonly IAuditService _auditService;

        public DataExportService(
            PetConexaoContext context,
            IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<DataExportDto> ExportUserDataAsync(int usuarioId)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == usuarioId);

                if (usuario == null)
                    throw new InvalidOperationException("Usuário não encontrado");

                var agendamentos = await _context.Agendamentos
                    .AsNoTracking()
                    .Where(x => x.UsuarioId == usuarioId || x.CuidadorId == usuarioId)
                    .ToListAsync();

                var consents = await _context.UserConsents
                    .AsNoTracking()
                    .Where(x => x.UsuarioId == usuarioId && x.IsActive)
                    .ToListAsync();

                var userExport = new UserExportDto
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    Telefone = usuario.Telefone,
                    Role = usuario.Role,
                    CriadoEm = usuario.CriadoEm,
                    AtualizadoEm = usuario.AtualizadoEm
                };

                var agendamentosExport = agendamentos.Select(a => new AgendamentoExportDto
                {
                    Id = a.Id,
                    UsuarioId = a.UsuarioId,
                    CuidadorId = a.CuidadorId,
                    Data = a.Data,
                    Status = a.Status,
                    CriadoEm = a.CriadoEm,
                    AtualizadoEm = a.AtualizadoEm
                }).ToList();

                var consentsExport = consents.Select(c => new ConsentExportDto
                {
                    Type = c.Type,
                    Granted = c.Granted,
                    GrantedAt = c.GrantedAt,
                    IpAddress = c.IpAddress
                }).ToList();

                return new DataExportDto
                {
                    ExportedAt = DateTime.UtcNow,
                    User = userExport,
                    Agendamentos = agendamentosExport,
                    Consents = consentsExport
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao exportar dados: {ex.Message}", ex);
            }
        }

        public async Task<string> ExportUserDataAsCsvAsync(int usuarioId)
        {
            try
            {
                var data = await ExportUserDataAsync(usuarioId);
                var csv = new StringBuilder();

                // Header do usuário
                csv.AppendLine("DADOS DO USUÁRIO");
                csv.AppendLine($"ID,{data.User.Id}");
                csv.AppendLine($"Nome,{data.User.Nome}");
                csv.AppendLine($"Email,{data.User.Email}");
                csv.AppendLine($"Telefone,{data.User.Telefone}");
                csv.AppendLine($"Role,{data.User.Role}");
                csv.AppendLine($"Data de Criação,{data.User.CriadoEm:dd/MM/yyyy}");

                csv.AppendLine();
                csv.AppendLine("AGENDAMENTOS");
                csv.AppendLine("ID,UsuarioId,CuidadorId,Data,Status");
                foreach (var agendamento in data.Agendamentos)
                {
                    csv.AppendLine($"{agendamento.Id},{agendamento.UsuarioId},{agendamento.CuidadorId},{agendamento.Data:dd/MM/yyyy HH:mm},{agendamento.Status}");
                }

                csv.AppendLine();
                csv.AppendLine("CONSENTIMENTOS");
                csv.AppendLine("Tipo,Concedido,DataConcessão,EndereçoIP");
                foreach (var consent in data.Consents)
                {
                    csv.AppendLine($"{consent.Type},{(consent.Granted ? "Sim" : "Não")},{consent.GrantedAt:dd/MM/yyyy HH:mm},{consent.IpAddress}");
                }

                return csv.ToString();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao exportar dados como CSV: {ex.Message}", ex);
            }
        }

        public async Task LogExportRequestAsync(int usuarioId, string format, string ipAddress)
        {
            try
            {
                await _auditService.LogAuditAsync(usuarioId, "DataExport", "EXPORT_REQUESTED", null, new { Format = format });
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Erro ao registrar exportação: {ex.Message}", ex);
            }
        }
    }
}
