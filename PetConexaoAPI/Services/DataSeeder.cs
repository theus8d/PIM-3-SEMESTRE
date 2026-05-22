using PetConexaoAPI.Data;
using PetConexaoAPI.Models;

namespace PetConexaoAPI.Services
{
    public interface IDataSeeder
    {
        Task SeedAsync();
    }

    public class DataSeeder : IDataSeeder
    {
        private readonly PetConexaoContext _context;
        private readonly ILogger<DataSeeder> _logger;

        public DataSeeder(PetConexaoContext context, ILogger<DataSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                _logger.LogInformation("Iniciando seeding de dados...");

                // Verificar se já foi seedado Cuidadores
                if (!_context.Cuidadores.Any())
                {
                    _logger.LogInformation("Seeding Cuidadores...");

                    // Seed Cuidadores
                    var cuidadores = new List<Cuidador>
                    {
                        new Cuidador
                        {
                            Nome = "João Silva",
                            Cidade = "São Paulo",
                            Preco = 80.00m,
                            Descricao = "Cuidador experiente com 5 anos de prática. Especializado em cães de grande porte.",
                            Avaliacao = 4.8m,
                            CriadoEm = DateTime.UtcNow
                        },
                        new Cuidador
                        {
                            Nome = "Maria Santos",
                            Cidade = "Campinas",
                            Preco = 65.00m,
                            Descricao = "Amo cuidar de pets! Ofereço passeios diários e banho profissional.",
                            Avaliacao = 4.5m,
                            CriadoEm = DateTime.UtcNow
                        },
                        new Cuidador
                        {
                            Nome = "Carlos Oliveira",
                            Cidade = "São Paulo",
                            Preco = 90.00m,
                            Descricao = "Veterinário com experiência em cuidados especiais. Disponível 24/7 para emergências.",
                            Avaliacao = 5.0m,
                            CriadoEm = DateTime.UtcNow
                        },
                        new Cuidador
                        {
                            Nome = "Ana Costa",
                            Cidade = "Rio de Janeiro",
                            Preco = 75.00m,
                            Descricao = "Especialista em comportamento animal. Trabalho com técnicas modernas de treinamento.",
                            Avaliacao = 4.7m,
                            CriadoEm = DateTime.UtcNow
                        },
                        new Cuidador
                        {
                            Nome = "Pedro Ferreira",
                            Cidade = "Belo Horizonte",
                            Preco = 60.00m,
                            Descricao = "Cuidado dedicado e responsável. Faço atualizações diárias via fotos.",
                            Avaliacao = 4.3m,
                            CriadoEm = DateTime.UtcNow
                        }
                    };

                    await _context.Cuidadores.AddRangeAsync(cuidadores);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("✅ {Count} cuidadores adicionados", cuidadores.Count);
                }
                else
                {
                    _logger.LogInformation("Cuidadores já existem na base");
                }

                // Verificar se já foi seedado Usuários
                if (!_context.Usuarios.Any())
                {
                    _logger.LogInformation("Seeding Usuários Admin e de Teste...");

                    var usuarios = new List<Usuario>
                    {
                        // Usuário Admin - segurança máxima
                        new Usuario
                        {
                            Nome = "Admin PetConexão",
                            Email = "admin@petconexao.com.br",
                            Telefone = "+55 11 98765-4321",
                            SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123456789!"),
                            Role = "Admin",
                            FailedLoginAttempts = 0,
                            LockedUntil = null,
                            CriadoEm = DateTime.UtcNow
                        },
                        // Usuário Cuidador de Teste
                        new Usuario
                        {
                            Nome = "Cuidador Teste",
                            Email = "cuidador@example.com",
                            Telefone = "+55 11 91234-5678",
                            SenhaHash = BCrypt.Net.BCrypt.HashPassword("Cuidador@123456"),
                            Role = "Cuidador",
                            FailedLoginAttempts = 0,
                            LockedUntil = null,
                            CriadoEm = DateTime.UtcNow
                        },
                        // Usuário Regular de Teste
                        new Usuario
                        {
                            Nome = "Usuário Teste",
                            Email = "usuario@example.com",
                            Telefone = "+55 11 99999-8888",
                            SenhaHash = BCrypt.Net.BCrypt.HashPassword("Senha@123456"),
                            Role = "User",
                            FailedLoginAttempts = 0,
                            LockedUntil = null,
                            CriadoEm = DateTime.UtcNow
                        }
                    };

                    await _context.Usuarios.AddRangeAsync(usuarios);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("✅ {Count} usuários adicionados", usuarios.Count);
                    _logger.LogWarning("⚠️  Contas de teste criadas. Alterar senhas em produção!");
                    // ✅ CORREÇÃO: Não exibir senhas nos logs
                }
                else
                {
                    _logger.LogInformation("Usuários já existem na base");
                }

                _logger.LogInformation("✅ Seed concluído com sucesso!");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao fazer seed de dados");
                throw;
            }
        }
    }
}
