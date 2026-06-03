using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using System.Security.Claims;
using PetConexaoAPI.Data;
using PetConexaoAPI.DTOs;
using PetConexaoAPI.Models;
using PetConexaoAPI.Services;
<<<<<<< HEAD
=======
using PetConexaoAPI.Services.Utils;
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab

namespace PetConexaoAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly PetConexaoContext _context;
        private readonly IAuthService _authService;
        private readonly IRefreshTokenService _refreshTokenService; // NOVO FASE 2
        private readonly ICaptchaService _captchaService; // NOVO FASE 2
        private readonly ICacheService _cacheService; // NOVO FASE 2: Cache Invalidation
        private readonly ICSRFTokenService _csrfTokenService; // NOVO FASE 2: CSRF protection
        private readonly ILogger<UsuariosController> _logger;
        private readonly IAuditService _auditService;
        private readonly IValidator<Usuario> _usuarioValidator;
        private readonly IValidator<LoginRequest> _loginValidator;

        public UsuariosController(
            PetConexaoContext context, 
            IAuthService authService,
            IRefreshTokenService refreshTokenService, // NOVO FASE 2
            ICaptchaService captchaService, // NOVO FASE 2
            ICacheService cacheService, // NOVO FASE 2: Cache Invalidation
            ICSRFTokenService csrfTokenService, // NOVO FASE 2: CSRF protection
            ILogger<UsuariosController> logger,
            IAuditService auditService,
            IValidator<Usuario> usuarioValidator,
            IValidator<LoginRequest> loginValidator)
        {
            _context = context;
            _authService = authService;
            _refreshTokenService = refreshTokenService; // NOVO FASE 2
            _captchaService = captchaService; // NOVO FASE 2
            _cacheService = cacheService; // NOVO FASE 2: Cache Invalidation
            _csrfTokenService = csrfTokenService; // NOVO FASE 2: CSRF protection
            _logger = logger;
            _auditService = auditService;
            _usuarioValidator = usuarioValidator;
            _loginValidator = loginValidator;
        }

        [HttpPost("cadastro")]
        public async Task<IActionResult> Cadastro([FromBody] Usuario usuario)
        {
            try
            {
                if (usuario == null)
                    return BadRequest(new { mensagem = "Dados inválidos" });

                // Validar com FluentValidation
                var validationResult = await _usuarioValidator.ValidateAsync(usuario);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.GroupBy(x => x.PropertyName)
                        .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray());
                    return BadRequest(new { mensagem = "Validação falhou", erros = errors });
                }

                // Verificar se email já existe
                var usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == usuario.Email);
                if (usuarioExistente != null)
                {
                    return BadRequest(new { mensagem = "Email já cadastrado" });
                }

                // Hash da senha
                string senhaHash = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);

                var novoUsuario = new Usuario
                {
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    SenhaHash = senhaHash,
                    Telefone = usuario.Telefone,
                    CriadoEm = DateTime.UtcNow
                };

                _context.Usuarios.Add(novoUsuario);
                await _context.SaveChangesAsync();

                // NOVO FASE 2: Invalidar cache de usuários (estratégia centralizada)
                await _cacheService.RemoveByPatternAsync(CacheKeyStrategy.UsuarioPattern);
                _logger.LogInformation("✅ Cache de usuários invalidado");

                _logger.LogInformation("✅ Usuário cadastrado com sucesso: {Email}", usuario.Email);

                return CreatedAtAction(nameof(Cadastro), new { mensagem = "Usuário cadastrado com sucesso", usuarioId = novoUsuario.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao cadastrar usuário");
                return StatusCode(500, new { erro = "Erro ao cadastrar usuário" });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                if (loginRequest == null)
                    return BadRequest(new { mensagem = "Dados inválidos" });

                // Validar com FluentValidation
                var validationResult = await _loginValidator.ValidateAsync(loginRequest);
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                    _logger.LogWarning("❌ Login falhou (validação): {Email}", loginRequest.Email);
                    return Unauthorized(new { mensagem = "Email ou senha inválidos" });
                }

                var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == loginRequest.Email);
                
                // NOVO FASE 2: Verificar se CAPTCHA é necessário
                if (_captchaService.RequiresCaptcha(loginRequest.Email))
                {
                    // Se CAPTCHA foi fornecido, validar
                    if (!string.IsNullOrEmpty(loginRequest.RecaptchaToken))
                    {
                        var (isValid, score, error) = await _captchaService.ValidateRecaptchaTokenAsync(
                            loginRequest.RecaptchaToken, "login");

                        if (!isValid)
                        {
                            _logger.LogWarning("❌ CAPTCHA falhou para {Email}: {Error}", loginRequest.Email, error);
                            _captchaService.RecordFailedAttempt(loginRequest.Email);
                            return BadRequest(new
                            {
                                sucesso = false,
                                mensagem = "CAPTCHA inválido",
                                captchaRequerido = true
                            });
                        }

                        _logger.LogInformation("✅ CAPTCHA validado para {Email} (score: {Score})", loginRequest.Email, score);
                    }
                    else
                    {
                        // CAPTCHA necessário mas não foi fornecido
                        _logger.LogInformation("⚠️  CAPTCHA requerido para {Email}", loginRequest.Email);
                        return BadRequest(new
                        {
                            sucesso = false,
                            mensagem = "CAPTCHA requerido após múltiplas tentativas",
                            captchaRequerido = true
                        });
                    }
                }

                // Verificar se conta está bloqueada por tentativas falhas
                if (usuario != null && !_authService.ValidateLoginAttempt(usuario))
                {
                    _logger.LogWarning("⚠️  Tentativa de login em conta bloqueada: {Email}, bloqueada até {LockedUntil}", loginRequest.Email, usuario.LockedUntil);
                    return StatusCode(429, new { mensagem = "Conta bloqueada por múltiplas tentativas. Tente novamente mais tarde." });
                }

                if (usuario == null || string.IsNullOrEmpty(usuario.SenhaHash) || !BCrypt.Net.BCrypt.Verify(loginRequest.Senha, usuario.SenhaHash))
                {
                    // NOVO FASE 2: Registrar tentativa falha para CAPTCHA
                    _captchaService.RecordFailedAttempt(loginRequest.Email);

                    // Registrar tentativa falha se usuário existe
                    if (usuario != null)
                    {
                        _authService.RecordFailedLoginAttempt(usuario);
                        await _context.SaveChangesAsync();
                        
                        if (usuario.IsLockedOut)
                        {
                            _logger.LogWarning("🔒 Conta bloqueada após múltiplas tentativas: {Email}", loginRequest.Email);
                        }
                    }

                    _logger.LogWarning("❌ Tentativa de login falhou para email: {Email}", loginRequest.Email);
                    await _auditService.LogAuditAsync(usuario?.Id ?? 0, "Usuario", "LOGIN_FALHO", loginRequest.Email, null);
                    return Unauthorized(new { mensagem = "Email ou senha inválidos" });
                }

                // Login bem-sucedido - reseta contador de tentativas
                _authService.ResetLoginAttempts(usuario);
                _captchaService.ResetAttempts(usuario.Email); // NOVO FASE 2: Resetar CAPTCHA counter
                await _context.SaveChangesAsync();

                // Gerar tokens
                string accessToken = _authService.GenerateAccessToken(usuario);
                string simpleRefreshToken = _authService.GenerateRefreshToken(); // Token simples para compatibilidade

                // NOVO FASE 2: Salvar refresh token no banco com revogação
                var ipOrigem = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Desconhecido";
                var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
                var savedRefreshToken = await _refreshTokenService.CreateRefreshTokenAsync(usuario.Id, ipOrigem, userAgent);

                var response = new LoginResponse
                {
                    Sucesso = true,
                    Mensagem = "Login realizado com sucesso",
                    Usuario = new UsuarioResponseDTO
                    {
                        Id = usuario.Id,
                        Nome = usuario.Nome,
                        Email = usuario.Email,
                        Telefone = usuario.Telefone,
<<<<<<< HEAD
                        Role = usuario.Role,
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                        CriadoEm = usuario.CriadoEm
                    },
                    AccessToken = accessToken,
                    RefreshToken = savedRefreshToken.Token // Usar token salvo no banco
                };

                _logger.LogInformation("✅ Login bem-sucedido para usuário: {Email}", usuario.Email);
                
                // NOVO FASE 2: Invalidar cache de usuário (estratégia centralizada)
                await _cacheService.RemoveAsync(CacheKeyStrategy.UsuarioKey(usuario.Id));
                await _cacheService.RemoveAsync(CacheKeyStrategy.AnalyticsKey(usuario.Id));
                
                await _auditService.LogAuditAsync(usuario.Id, "Usuario", "LOGIN_SUCESSO", usuario.Email, null);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao fazer login");
                return StatusCode(500, new { erro = "Erro ao fazer login" });
            }
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ObterPorId(int id)
        {
            try
            {
                // ✅ CORREÇÃO: Validar autorização
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

                // Impedir que usuário visualize perfil de outro (a menos que seja Admin)
                if (usuarioLogadoId != id && !User.IsInRole("Admin"))
                {
                    _logger.LogWarning("⚠️  Tentativa de acesso ao perfil do usuário {TargetUserId} por usuário {LoggedUserId}", id, usuarioLogadoId);
                    return Forbid();
                }

                var usuario = await _context.Usuarios.FindAsync(id);
                if (usuario == null)
                {
                    return NotFound(new { mensagem = "Usuário não encontrado" });
                }

                var response = new UsuarioResponseDTO
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    Telefone = usuario.Telefone,
<<<<<<< HEAD
                    Role = usuario.Role,
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                    CriadoEm = usuario.CriadoEm
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao obter usuário");
                return StatusCode(500, new { erro = "Erro ao obter usuário" });
            }
        }

        /// <summary>
        /// NOVO FASE 2: Renovar access token usando refresh token
        /// POST /api/v1/usuarios/refresh
        /// </summary>
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.RefreshToken))
                {
                    return BadRequest(new { mensagem = "Refresh token é obrigatório" });
                }

                // Obter usuário do refresh token
                var refreshToken = await _refreshTokenService.GetValidRefreshTokenAsync(request.RefreshToken, request.UsuarioId);
                
                if (refreshToken == null)
                {
                    _logger.LogWarning("⚠️  Tentativa de refresh com token inválido para usuário {UsuarioId}", request.UsuarioId);
                    return Unauthorized(new { mensagem = "Refresh token inválido ou expirado" });
                }

                var usuario = await _context.Usuarios.FindAsync(request.UsuarioId);
                if (usuario == null)
                {
                    return Unauthorized(new { mensagem = "Usuário não encontrado" });
                }

                // Gerar novo access token
                string newAccessToken = _authService.GenerateAccessToken(usuario);

                var response = new RefreshTokenResponse
                {
                    Sucesso = true,
                    Mensagem = "Token renovado com sucesso",
                    AccessToken = newAccessToken,
                    RefreshToken = refreshToken.Token // Refresh token continua válido
                };

                _logger.LogInformation("✅ Token renovado para usuário: {UserId}", usuario.Id);
                await _auditService.LogAuditAsync(usuario.Id, "Usuario", "TOKEN_REFRESH", usuario.Email, null);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao renovar token");
                return StatusCode(500, new { erro = "Erro ao renovar token" });
            }
        }

        /// <summary>
        /// NOVO FASE 2: Fazer logout e revogar refresh token
        /// POST /api/v1/usuarios/logout
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
        {
            try
            {
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

                if (request == null || string.IsNullOrEmpty(request.RefreshToken))
                {
                    return BadRequest(new { mensagem = "Refresh token é obrigatório" });
                }

                // Revogar o refresh token
                var revogado = await _refreshTokenService.RevokeRefreshTokenAsync(request.RefreshToken, usuarioLogadoId);

                if (!revogado)
                {
                    _logger.LogWarning("⚠️  Token já expirado ou não encontrado para logout do usuário {UserId}", usuarioLogadoId);
                    return BadRequest(new { mensagem = "Token não encontrado ou já expirado" });
                }

                _logger.LogInformation("✅ Logout bem-sucedido para usuário: {UserId}", usuarioLogadoId);
                await _auditService.LogAuditAsync(usuarioLogadoId, "Usuario", "LOGOUT", "", null);

                return Ok(new { sucesso = true, mensagem = "Logout realizado com sucesso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao fazer logout");
                return StatusCode(500, new { erro = "Erro ao fazer logout" });
            }
        }

        /// <summary>
        /// NOVO FASE 2: Listar sessões ativas do usuário
        /// GET /api/v1/usuarios/sessoes
        /// </summary>
        [HttpGet("sessoes")]
        [Authorize]
        public async Task<IActionResult> ListarSessoes()
        {
            try
            {
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

                var sessoes = await _refreshTokenService.GetActiveSessionsAsync(usuarioLogadoId);

                var sessOesResponse = sessoes.Select(s => new
                {
                    s.Id,
                    s.IpOrigem,
                    s.UserAgent,
                    s.CriadoEm,
                    s.ExpiraEm,
                    Ativa = s.EstaAtivo
                }).ToList();

                return Ok(new
                {
                    sucesso = true,
                    sessoes = sessOesResponse,
                    total = sessOesResponse.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao listar sessões");
                return StatusCode(500, new { erro = "Erro ao listar sessões" });
            }
        }

        /// <summary>
        /// NOVO FASE 2: Fazer logout em todos os dispositivos
        /// POST /api/v1/usuarios/logout-todos
        /// </summary>
        [HttpPost("logout-todos")]
        [Authorize]
        public async Task<IActionResult> LogoutTodos()
        {
            try
            {
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

                var revogados = await _refreshTokenService.RevokeAllUserTokensAsync(usuarioLogadoId);

                _logger.LogInformation("✅ Logout em todos os dispositivos para usuário: {UserId} ({Count} tokens)", usuarioLogadoId, revogados);
                await _auditService.LogAuditAsync(usuarioLogadoId, "Usuario", "LOGOUT_TODOS", "", null);

                return Ok(new
                {
                    sucesso = true,
                    mensagem = $"Logout realizado em {revogados} dispositivo(s)",
                    revogados = revogados
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao fazer logout em todos os dispositivos");
                return StatusCode(500, new { erro = "Erro ao fazer logout em todos os dispositivos" });
            }
        }

        /// <summary>
        /// NOVO FASE 2: Obter novo token CSRF para fazer requisições seguras
        /// GET /api/v1/usuarios/csrf-token
        /// </summary>
        [HttpGet("csrf-token")]
        [Authorize]
        public async Task<IActionResult> ObterCSRFToken()
        {
            try
            {
                var usuarioLogadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                if (usuarioLogadoId == 0)
                {
                    return Unauthorized(new { mensagem = "Usuário não autenticado" });
                }

                var token = await _csrfTokenService.GenerateTokenAsync(usuarioLogadoId);

                _logger.LogInformation("✅ Token CSRF gerado para usuário: {UserId}", usuarioLogadoId);

                return Ok(new
                {
                    sucesso = true,
                    mensagem = "Token CSRF gerado com sucesso",
                    csrfToken = token,
                    expiresIn = 3600  // 1 hora em segundos
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao gerar token CSRF");
                return StatusCode(500, new { erro = "Erro ao gerar token CSRF" });
            }
        }
<<<<<<< HEAD

        [HttpPost("cadastro-cuidador")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CadastroCuidador(
            [FromForm] string nome,
            [FromForm] string email,
            [FromForm] string senha,
            [FromForm] string? cep,
            [FromForm] string? endereco,
            [FromForm] string? cidade,
            [FromForm] string? uf)
        {
            try
            {
                if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
                {
                    return BadRequest(new { mensagem = "Dados obrigatórios ausentes" });
                }

                // Verificar se email já existe
                var usuarioExistente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
                if (usuarioExistente != null)
                {
                    return BadRequest(new { mensagem = "Email já cadastrado" });
                }

                // Hash da senha
                string senhaHash = BCrypt.Net.BCrypt.HashPassword(senha);

                var novoUsuario = new Usuario
                {
                    Nome = nome,
                    Email = email,
                    SenhaHash = senhaHash,
                    Role = "Cuidador",
                    CriadoEm = DateTime.UtcNow
                };

                _context.Usuarios.Add(novoUsuario);
                await _context.SaveChangesAsync();

                // Concatenar cidade e UF para a propriedade Cidade do Cuidador
                string cidadeFormatada = string.IsNullOrEmpty(uf) ? (cidade ?? "") : $"{cidade}, {uf}";
                if (string.IsNullOrEmpty(cidadeFormatada)) cidadeFormatada = "Não informada";

                // Criar o perfil de Cuidador associado
                var novoCuidador = new Cuidador
                {
                    Nome = nome,
                    Cidade = cidadeFormatada,
                    Cep = cep,
                    Preco = 50.00m, // Preço padrão para novos cadastros
                    Descricao = $"Olá! Sou {nome} e acabo de me cadastrar no PetConexão como cuidador. Entre em contato para saber mais!",
                    Avaliacao = 5.0m, // Começa com avaliação cheia
                    UsuarioId = novoUsuario.Id,
                    CriadoEm = DateTime.UtcNow
                };

                _context.Cuidadores.Add(novoCuidador);
                await _context.SaveChangesAsync();

                // Invalidar caches
                await _cacheService.RemoveByPatternAsync(CacheKeyStrategy.UsuarioPattern);
                
                _logger.LogInformation("✅ Cuidador cadastrado com sucesso: {Email} (CuidadorId: {CuidadorId})", email, novoCuidador.Id);
                await _auditService.LogAuditAsync(novoUsuario.Id, "Cuidador", "CREATE_PORTAL", novoCuidador.Id.ToString(), novoCuidador);

                return CreatedAtAction(nameof(Cadastro), new { mensagem = "Cadastro de cuidador realizado com sucesso", usuarioId = novoUsuario.Id, cuidadorId = novoCuidador.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erro ao cadastrar cuidador");
                return StatusCode(500, new { erro = "Erro ao cadastrar cuidador" });
            }
        }
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    }
}


