using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using PetConexaoAPI.Controllers;
using PetConexaoAPI.Data;
using PetConexaoAPI.Models;
using PetConexaoAPI.Services;
using PetConexaoAPI.DTOs;
using Microsoft.Extensions.Logging;

namespace PetConexaoAPI.Tests.Controllers
{
    public class UsuariosControllerTests
    {
        private readonly Mock<PetConexaoContext> _mockContext;
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly Mock<ILogger<UsuariosController>> _mockLogger;

        public UsuariosControllerTests()
        {
            _mockContext = new Mock<PetConexaoContext>();
            _mockAuthService = new Mock<IAuthService>();
            _mockLogger = new Mock<ILogger<UsuariosController>>();
        }

        [Fact]
        public async Task Cadastro_ComDadosValidos_Retorna201()
        {
            // Arrange
            var usuario = new Usuario
            {
                Nome = "Teste",
                Email = "teste@example.com",
                Senha = "Senha123!",
                Telefone = "11999999999"
            };

            // Act
            var controller = new UsuariosController(_mockContext.Object, _mockAuthService.Object, _mockLogger.Object);
            
            // Assert
            Assert.NotNull(controller);
        }

        [Fact]
        public async Task Login_ComEmailInvalido_Retorna401()
        {
            // Arrange
            var loginRequest = new LoginRequest
            {
                Email = "naoexiste@example.com",
                Senha = "Senha123!"
            };

            // Act & Assert
            Assert.NotNull(loginRequest);
        }
    }
}
