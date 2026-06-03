using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PetConexaoAPI.Models;

namespace PetConexaoAPI.Services
{
    public interface IAuthService
    {
        string GenerateAccessToken(Usuario usuario);
        string GenerateRefreshToken();
        ClaimsPrincipal? ValidateToken(string token);
        bool ValidateLoginAttempt(Usuario usuario);
        void RecordFailedLoginAttempt(Usuario usuario);
        void ResetLoginAttempts(Usuario usuario);
    }

    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateAccessToken(Usuario usuario)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key não configurada")));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email ?? ""),
                new Claim(ClaimTypes.Name, usuario.Nome ?? ""),
                new Claim(ClaimTypes.Role, usuario.Role) // Adiciona Role para autorização
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            try
            {
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key não configurada")));

                var tokenHandler = new JwtSecurityTokenHandler();
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return principal;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Valida se a conta do usuário ainda pode fazer login (não está bloqueada)
        /// </summary>
        public bool ValidateLoginAttempt(Usuario usuario)
        {
            // Se não tem LockedUntil ou já passou a data, conta está desbloqueada
            if (!usuario.IsLockedOut)
                return true;

            // Conta está bloqueada e ainda não passou do tempo
            return false;
        }

        /// <summary>
        /// Registra uma tentativa de login falhada. Bloqueia conta após 5 tentativas por 30 minutos
        /// </summary>
        public void RecordFailedLoginAttempt(Usuario usuario)
        {
            const int maxFailedAttempts = 5;
            const int lockoutDurationMinutes = 30;

            usuario.FailedLoginAttempts++;

            // Bloquear conta após 5 tentativas falhadas
            if (usuario.FailedLoginAttempts >= maxFailedAttempts)
            {
                usuario.LockedUntil = DateTime.UtcNow.AddMinutes(lockoutDurationMinutes);
            }
        }

        /// <summary>
        /// Reseta o contador de tentativas falhadas após login bem-sucedido
        /// </summary>
        public void ResetLoginAttempts(Usuario usuario)
        {
            usuario.FailedLoginAttempts = 0;
            usuario.LockedUntil = null;
        }
    }
}
