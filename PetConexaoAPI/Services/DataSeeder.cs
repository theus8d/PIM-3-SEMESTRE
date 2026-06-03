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

<<<<<<< HEAD
                // 1. Verificar e semear Usuários de Teste individualmente
                _logger.LogInformation("Seeding Usuários de Teste individualmente...");

                var adminUser = _context.Usuarios.FirstOrDefault(u => u.Email == "admin@petconexao.com.br");
                if (adminUser == null)
                {
                    adminUser = new Usuario
                    {
                        Nome = "Admin PetConexão",
                        Email = "admin@petconexao.com.br",
                        Telefone = "+55 11 98765-4321",
                        SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123456789!"),
                        Role = "Admin",
                        FailedLoginAttempts = 0,
                        LockedUntil = null,
                        CriadoEm = DateTime.UtcNow
                    };
                    await _context.Usuarios.AddAsync(adminUser);
                    _logger.LogInformation("✅ Usuário Admin adicionado");
                }

                var cuidadorUser = _context.Usuarios.FirstOrDefault(u => u.Email == "cuidador@example.com");
                if (cuidadorUser == null)
                {
                    cuidadorUser = new Usuario
                    {
                        Nome = "Cuidador Teste",
                        Email = "cuidador@example.com",
                        Telefone = "+55 11 91234-5678",
                        SenhaHash = BCrypt.Net.BCrypt.HashPassword("Cuidador@123456"),
                        Role = "Cuidador",
                        FailedLoginAttempts = 0,
                        LockedUntil = null,
                        CriadoEm = DateTime.UtcNow
                    };
                    await _context.Usuarios.AddAsync(cuidadorUser);
                    _logger.LogInformation("✅ Usuário Cuidador Teste adicionado");
                }

                var regularUser = _context.Usuarios.FirstOrDefault(u => u.Email == "usuario@example.com");
                if (regularUser == null)
                {
                    regularUser = new Usuario
                    {
                        Nome = "Usuário Teste",
                        Email = "usuario@example.com",
                        Telefone = "+55 11 99999-8888",
                        SenhaHash = BCrypt.Net.BCrypt.HashPassword("Senha@123456"),
                        Role = "User",
                        FailedLoginAttempts = 0,
                        LockedUntil = null,
                        CriadoEm = DateTime.UtcNow
                    };
                    await _context.Usuarios.AddAsync(regularUser);
                    _logger.LogInformation("✅ Usuário Regular Teste adicionado");
                }

                await _context.SaveChangesAsync();

                // 2. Verificar se já foi seedado Cuidadores
=======
                // Verificar se já foi seedado Cuidadores
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                if (!_context.Cuidadores.Any())
                {
                    _logger.LogInformation("Seeding Cuidadores...");

<<<<<<< HEAD
                    int? usuarioCuidadorId = cuidadorUser?.Id;

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                    // Seed Cuidadores
                    var cuidadores = new List<Cuidador>
                    {
                        new Cuidador
                        {
                            Nome = "João Silva",
                            Cidade = "São Paulo",
<<<<<<< HEAD
                            Cep = "03572-180",
                            Preco = 80.00m,
                            Descricao = "Cuidador experiente com 5 anos de prática. Especializado em cães de grande porte.",
                            Avaliacao = 4.8m,
                            UsuarioId = usuarioCuidadorId,
=======
                            Preco = 80.00m,
                            Descricao = "Cuidador experiente com 5 anos de prática. Especializado em cães de grande porte.",
                            Avaliacao = 4.8m,
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                            CriadoEm = DateTime.UtcNow
                        },
                        new Cuidador
                        {
                            Nome = "Maria Santos",
                            Cidade = "Campinas",
<<<<<<< HEAD
                            Cep = "13010-000",
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                            Preco = 65.00m,
                            Descricao = "Amo cuidar de pets! Ofereço passeios diários e banho profissional.",
                            Avaliacao = 4.5m,
                            CriadoEm = DateTime.UtcNow
                        },
                        new Cuidador
                        {
                            Nome = "Carlos Oliveira",
                            Cidade = "São Paulo",
<<<<<<< HEAD
                            Cep = "01001-000",
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                            Preco = 90.00m,
                            Descricao = "Veterinário com experiência em cuidados especiais. Disponível 24/7 para emergências.",
                            Avaliacao = 5.0m,
                            CriadoEm = DateTime.UtcNow
                        },
                        new Cuidador
                        {
                            Nome = "Ana Costa",
                            Cidade = "Rio de Janeiro",
<<<<<<< HEAD
                            Cep = "20040-020",
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                            Preco = 75.00m,
                            Descricao = "Especialista em comportamento animal. Trabalho com técnicas modernas de treinamento.",
                            Avaliacao = 4.7m,
                            CriadoEm = DateTime.UtcNow
                        },
                        new Cuidador
                        {
                            Nome = "Pedro Ferreira",
                            Cidade = "Belo Horizonte",
<<<<<<< HEAD
                            Cep = "30130-100",
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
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
<<<<<<< HEAD
                    _logger.LogInformation("Cuidadores já existem na base. Vinculando login de teste...");
                    // Se já existem cuidadores (ex: do setup-db.sql), vincular cuidador@example.com a Bruno Meneguella
                    var bruno = _context.Cuidadores.FirstOrDefault(c => c.Nome == "Bruno Meneguella");
                    if (bruno != null && bruno.UsuarioId == null && cuidadorUser != null)
                    {
                        bruno.UsuarioId = cuidadorUser.Id;
                        await _context.SaveChangesAsync();
                        _logger.LogInformation("✅ Vinculado login cuidador@example.com ao perfil de Bruno Meneguella");
                    }
=======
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
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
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
