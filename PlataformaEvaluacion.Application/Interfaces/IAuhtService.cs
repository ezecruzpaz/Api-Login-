using PlataformaEvaluacion.Application.DTOs.Auth;

namespace PlataformaEvaluacion.Application.Interfaces;

public interface IAuthService
{
    Task<(bool Success, string Message, Usuario? User)> LoginAsync(LoginRequestDto request);
    Task<(bool Success, string Message)> RegisterAsync(RegisterRequestDto request);
}