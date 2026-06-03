using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetConexaoAPI;
using PetConexaoAPI.Data;
using PetConexaoAPI.Models;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace PetConexaoAPI.Tests.Fixtures
{
    public class TestFixture : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly string _databaseName = $"test_db_{Guid.NewGuid()}";

        public HttpClient Client { get; private set; }
        public PetConexaoContext DbContext { get; private set; }

        public async Task InitializeAsync()
        {
            Client = CreateClient();
            
            using (var scope = Services.CreateScope())
            {
                DbContext = scope.ServiceProvider.GetRequiredService<PetConexaoContext>();
                await DbContext.Database.EnsureCreatedAsync();
                await SeedTestData();
            }
        }

        public async Task DisposeAsync()
        {
            if (DbContext != null)
            {
                await DbContext.Database.EnsureDeletedAsync();
                DbContext.Dispose();
            }
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing DbContext
                var descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(DbContextOptions<PetConexaoContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                // Add in-memory database
                services.AddDbContext<PetConexaoContext>(options =>
                {
                    options.UseInMemoryDatabase(_databaseName);
                });
            });
        }

        private async Task SeedTestData()
        {
            // Add test usuarios
            var usuario1 = new Usuario
            {
                Id = 1,
                Nome = "João Silva",
                Email = "joao@test.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Senha@123"),
                Telefone = "11999999999",
                CriadoEm = DateTime.UtcNow
            };

            var usuario2 = new Usuario
            {
                Id = 2,
                Nome = "Maria Santos",
                Email = "maria@test.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Senha@456"),
                Telefone = "11988888888",
                CriadoEm = DateTime.UtcNow
            };

            DbContext.Usuarios.AddRange(usuario1, usuario2);

            // Add test cuidadores
            var cuidador1 = new Cuidador
            {
                Id = 1,
                Nome = "Pedro Cuidador",
                Cidade = "São Paulo",
                Preco = 150.00m,
                Descricao = "Cuidador experiente com 5 anos",
                Avaliacao = 4.8m,
                CriadoEm = DateTime.UtcNow
            };

            var cuidador2 = new Cuidador
            {
                Id = 2,
                Nome = "Ana Veterinária",
                Cidade = "São Paulo",
                Preco = 200.00m,
                Descricao = "Veterinária com especialidade em pets",
                Avaliacao = 4.9m,
                CriadoEm = DateTime.UtcNow
            };

            DbContext.Cuidadores.AddRange(cuidador1, cuidador2);

            // Add test agendamentos
            var agendamento1 = new Agendamento
            {
                Id = 1,
                UsuarioId = 1,
                CuidadorId = 1,
                Data = DateTime.UtcNow.AddDays(5),
                Status = "pendente",
                CriadoEm = DateTime.UtcNow
            };

            DbContext.Agendamentos.Add(agendamento1);
            await DbContext.SaveChangesAsync();
        }
    }
}
