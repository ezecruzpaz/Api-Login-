using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlataformaEvaluacion.Application.DTOs.Auth;
using PlataformaEvaluacion.Application.Services;
using System.Security.Claims;

namespace PlataformaEvaluacion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly UsuarioService _usuarioService;

    public AuthController(AuthService authService, UsuarioService usuarioService)
    {
        _authService = authService;
        _usuarioService = usuarioService;
    }

    // Helper method para obtener el userId del usuario actual
    private string? GetCurrentUserId()
    {
        return User.FindFirst("userId")?.Value;
    }

    /// <summary>
    /// Iniciar sesión
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var (success, message, user, token) = await _authService.LoginAsync(request);

        if (!success)
            return Unauthorized(new { message });

        return Ok(new
        {
            message,
            token
        });
    }

    /// <summary>
    /// Registrar nuevo usuario
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        var (success, message) = await _authService.RegisterAsync(request);

        if (!success)
            return BadRequest(new { message });

        return Ok(new { message });
    }     
}