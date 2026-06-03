using System.Net;
using System.Net.Http.Json;
using Xunit;
using FluentAssertions;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Models;
using PetConexaoAPI.Tests.Fixtures;

namespace PetConexaoAPI.Tests.Integration
{
    public class UsuariosIntegrationTests : IAsyncLifetime
    {
        private TestFixture _fixture;
        private HttpClient _client;

        public async Task InitializeAsync()
        {
            _fixture = new TestFixture();
            await _fixture.InitializeAsync();
            _client = _fixture.Client;
        }

        public async Task DisposeAsync()
        {
            await _fixture.DisposeAsync();
        }

        [Fact]
        public async Task Cadastro_WithValidData_ShouldReturnCreated()
        {
            // Arrange
            var usuario = new Usuario
            {
                Nome = "Novo Usuario",
                Email = "novo@test.com",
                Senha = "SenhaValida@123",
                Telefone = "11987654321"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/usuarios/cadastro", usuario);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        [Fact]
        public async Task Cadastro_WithDuplicateEmail_ShouldReturnBadRequest()
        {
            // Arrange
            var usuario = new Usuario
            {
                Nome = "Duplicate",
                Email = "joao@test.com",
                Senha = "SenhaValida@123",
                Telefone = "11987654321"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/usuarios/cadastro", usuario);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnOk()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Email = "joao@test.com",
                Senha = "Senha@123"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/usuarios/login", loginRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Login_WithInvalidPassword_ShouldReturnUnauthorized()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Email = "joao@test.com",
                Senha = "WrongPassword@123"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/usuarios/login", loginRequest);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ObterPorId_WithValidId_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/usuarios/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ObterPorId_WithInvalidId_ShouldReturnNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/usuarios/999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
