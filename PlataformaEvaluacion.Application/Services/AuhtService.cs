using Microsoft.AspNetCore.Identity;
using PlataformaEvaluacion.Application.DTOs.Auth;
using PlataformaEvaluacion.Domain.Entities;
using PlataformaEvaluacion.Domain.Interfaces;

namespace PlataformaEvaluacion.Application.Services;

public class AuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly PasswordHasher<Usuario> _passwordHasher;
    private readonly JwtService _jwtService;

    public AuthService(IUsuarioRepository usuarioRepository, JwtService jwtService)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = new PasswordHasher<Usuario>();
        _jwtService = jwtService;
    }

    public async Task<(bool Success, string Message, Usuario? User, string? Token)> LoginAsync(LoginRequestDto request)
    {
        // Buscar por email
        var user = await _usuarioRepository.GetByEmailAsync(request.Email);

        // Si no se encuentra, intentar por username
        if (user == null)
        {
            user = await _usuarioRepository.GetByUsernameAsync(request.Email);
        }

        if (user == null || user.Status == 0)
            return (false, "Credenciales inválidas o cuenta inactiva.", null, null);

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
            return (false, "Credenciales inválidas.", null, null);

        // Generar token JWT
        var token = _jwtService.GenerateToken(user);

        return (true, "Login exitoso.", user, token);
    }

    public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequestDto request)
    {
        if (await _usuarioRepository.ExistsByUsernameAsync(request.Username))
            return (false, "El nombre de usuario ya existe.");

        if (await _usuarioRepository.ExistsByEmailAsync(request.Email))
            return (false, "El correo electrónico ya está registrado.");

        if (!new[] { 1, 2, 3, 4, 5 }.Contains(request.RoleId))
            return (false, "Rol no válido.");

        var user = new Usuario
        {
            Username = request.Username,
            Email = request.Email,
            RoleId = request.RoleId,
            Status = 1,
            CreatedAt = DateTime.UtcNow,
            PasswordHash = _passwordHasher.HashPassword(null!, request.Password)
        };

        await _usuarioRepository.AddAsync(user);
        return (true, "Usuario registrado exitosamente.");
    }
}