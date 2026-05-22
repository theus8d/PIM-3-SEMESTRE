using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Xunit;
using FluentAssertions;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Models;
using PetConexaoAPI.Tests.Fixtures;

namespace PetConexaoAPI.Tests.Integration
{
    public class AgendamentosIntegrationTests : IAsyncLifetime
    {
        private TestFixture _fixture;
        private HttpClient _client;
        private string _authToken;

        public async Task InitializeAsync()
        {
            _fixture = new TestFixture();
            await _fixture.InitializeAsync();
            _client = _fixture.Client;
            
            // Get auth token for protected endpoints
            var loginResponse = await _client.PostAsJsonAsync("/api/v1/usuarios/login", 
                new { Email = "joao@test.com", Senha = "Senha@123" });
            var loginContent = await loginResponse.Content.ReadAsAsync<LoginResponse>();
            _authToken = loginContent.AccessToken;
            
            _client.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", _authToken);
        }

        public async Task DisposeAsync()
        {
            await _fixture.DisposeAsync();
        }

        [Fact]
        public async Task Criar_WithValidData_ShouldReturnCreated()
        {
            // Arrange
            var agendamento = new Agendamento
            {
                UsuarioId = 1,
                CuidadorId = 1,
                Data = DateTime.UtcNow.AddDays(7),
                Status = "pendente"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/agendamentos", agendamento);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        [Fact]
        public async Task Criar_WithPastDate_ShouldReturnBadRequest()
        {
            // Arrange
            var agendamento = new Agendamento
            {
                UsuarioId = 1,
                CuidadorId = 1,
                Data = DateTime.UtcNow.AddDays(-1), // Past date
                Status = "pendente"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/agendamentos", agendamento);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Criar_WithInvalidUsuario_ShouldReturnBadRequest()
        {
            // Arrange
            var agendamento = new Agendamento
            {
                UsuarioId = 999, // Invalid
                CuidadorId = 1,
                Data = DateTime.UtcNow.AddDays(7),
                Status = "pendente"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/agendamentos", agendamento);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Criar_WithInvalidCuidador_ShouldReturnBadRequest()
        {
            // Arrange
            var agendamento = new Agendamento
            {
                UsuarioId = 1,
                CuidadorId = 999, // Invalid
                Data = DateTime.UtcNow.AddDays(7),
                Status = "pendente"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/agendamentos", agendamento);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ListarPaginado_WithoutAuth_ShouldReturnUnauthorized()
        {
            // Arrange
            _client.DefaultRequestHeaders.Authorization = null;

            // Act
            var response = await _client.GetAsync("/api/v1/agendamentos");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ListarPaginado_WithAuth_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/agendamentos");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ObterPorId_WithValidId_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/agendamentos/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ObterPorId_WithInvalidId_ShouldReturnNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/agendamentos/999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Atualizar_WithValidData_ShouldReturnOk()
        {
            // Arrange
            var agendamentoAtualizado = new Agendamento
            {
                UsuarioId = 1,
                CuidadorId = 1,
                Data = DateTime.UtcNow.AddDays(7),
                Status = "confirmado"
            };

            // Act
            var response = await _client.PutAsJsonAsync("/api/v1/agendamentos/1", agendamentoAtualizado);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Deletar_WithValidId_ShouldReturnNoContent()
        {
            // Act
            var response = await _client.DeleteAsync("/api/v1/agendamentos/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Deletar_WithInvalidId_ShouldReturnNotFound()
        {
            // Act
            var response = await _client.DeleteAsync("/api/v1/agendamentos/999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
