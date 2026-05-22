using System.Net;
using System.Net.Http.Json;
using Xunit;
using FluentAssertions;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Models;
using PetConexaoAPI.Tests.Fixtures;

namespace PetConexaoAPI.Tests.Integration
{
    public class CuidadoresIntegrationTests : IAsyncLifetime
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
        public async Task ListarPaginado_WithoutFilters_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/cuidadores?pagina=1&tamanho=10");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ListarPaginado_WithPagination_ShouldReturnPaginatedResults()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/cuidadores?pagina=1&tamanho=5");
            var content = await response.Content.ReadAsAsync<dynamic>();

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task PesquisarPorCidade_WithValidCity_ShouldReturnResults()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/cuidadores/cidade/São Paulo");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ObterPorId_WithValidId_ShouldReturnOk()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/cuidadores/1");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ObterPorId_WithInvalidId_ShouldReturnNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/cuidadores/999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Criar_WithValidData_ShouldReturnCreated()
        {
            // Arrange
            var cuidador = new Cuidador
            {
                Nome = "Novo Cuidador",
                Cidade = "Rio de Janeiro",
                Preco = 175.00m,
                Descricao = "Cuidador experiente",
                Avaliacao = 4.5m
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/cuidadores", cuidador);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        [Fact]
        public async Task Criar_WithInvalidPrice_ShouldReturnBadRequest()
        {
            // Arrange
            var cuidador = new Cuidador
            {
                Nome = "Invalid Price",
                Cidade = "São Paulo",
                Preco = -100m, // Invalid
                Descricao = "Test",
                Avaliacao = 4.5m
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/cuidadores", cuidador);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Criar_WithInvalidRating_ShouldReturnBadRequest()
        {
            // Arrange
            var cuidador = new Cuidador
            {
                Nome = "Invalid Rating",
                Cidade = "São Paulo",
                Preco = 150.00m,
                Descricao = "Test",
                Avaliacao = 6.0m // Invalid (max is 5)
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/cuidadores", cuidador);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
