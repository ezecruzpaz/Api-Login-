using Microsoft.AspNetCore.Identity;
using PlataformaEvaluacion.Application.DTOs.Usuario;
using PlataformaEvaluacion.Domain.Entities;
using PlataformaEvaluacion.Domain.Interfaces;

namespace PlataformaEvaluacion.Application.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public UsuarioService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    public async Task<List<UsuarioResponseDto>> GetAllUsuariosAsync()
    {
        var usuarios = await _usuarioRepository.GetAllAsync();
        return usuarios.Select(MapToDto).ToList();
    }

    public async Task<UsuarioResponseDto?> GetUsuarioByIdAsync(int id)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(id);
        return usuario == null ? null : MapToDto(usuario);
    }

    public async Task<(bool Success, string Message)> UpdateUsuarioAsync(int id, UpdateUsuarioDto dto)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(id);
        if (usuario == null)
            return (false, "Usuario no encontrado.");

        // Validar username único si se está cambiando
        if (!string.IsNullOrEmpty(dto.Username) && dto.Username != usuario.Username)
        {
            if (await _usuarioRepository.ExistsByUsernameAsync(dto.Username))
                return (false, "El nombre de usuario ya existe.");
            usuario.Username = dto.Username;
        }

        // Validar email único si se está cambiando
        if (!string.IsNullOrEmpty(dto.Email) && dto.Email != usuario.Email)
        {
            if (await _usuarioRepository.ExistsByEmailAsync(dto.Email))
                return (false, "El correo electrónico ya está registrado.");
            usuario.Email = dto.Email;
        }

        // Actualizar rol si se proporciona
        if (dto.RoleId.HasValue)
        {
            if (!new[] { 1, 2, 3, 4, 5 }.Contains(dto.RoleId.Value))
                return (false, "Rol no válido.");
            usuario.RoleId = dto.RoleId.Value;
        }

        await _usuarioRepository.UpdateAsync(usuario);
        return (true, "Usuario actualizado exitosamente.");
    }

    public async Task<(bool Success, string Message)> DeleteUsuarioAsync(int id)
    {
        if (!await _usuarioRepository.ExistsByIdAsync(id))
            return (false, "Usuario no encontrado.");

        await _usuarioRepository.DeleteAsync(id);
        return (true, "Usuario eliminado exitosamente.");
    }

    public async Task<(bool Success, string Message)> UpdateRoleAsync(int id, int roleId)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(id);
        if (usuario == null)
            return (false, "Usuario no encontrado.");

        if (!new[] { 1, 2, 3, 4, 5 }.Contains(roleId))
            return (false, "Rol no válido.");

        usuario.RoleId = roleId;
        await _usuarioRepository.UpdateAsync(usuario);
        return (true, "Rol actualizado exitosamente.");
    }

    public async Task<(bool Success, string Message)> UpdateStatusAsync(int id, byte status)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(id);
        if (usuario == null)
            return (false, "Usuario no encontrado.");

        if (status != 0 && status != 1)
            return (false, "Estado no válido. Use 0 (inactivo) o 1 (activo).");

        usuario.Status = status;
        await _usuarioRepository.UpdateAsync(usuario);

        string statusText = status == 1 ? "activado" : "desactivado";
        return (true, $"Usuario {statusText} exitosamente.");
    }

    public async Task<(bool Success, string Message)> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(userId);
        if (usuario == null)
            return (false, "Usuario no encontrado.");

        // Verificar contraseña actual
        var result = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, dto.CurrentPassword);
        if (result == PasswordVerificationResult.Failed)
            return (false, "La contraseña actual es incorrecta.");

        // Hash nueva contraseña
        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.NewPassword);
        await _usuarioRepository.UpdateAsync(usuario);

        return (true, "Contraseña cambiada exitosamente.");
    }

    public async Task<List<UsuarioResponseDto>> GetUsuariosByRoleAsync(int roleId)
    {
        var usuarios = await _usuarioRepository.GetByRoleAsync(roleId);
        return usuarios.Select(MapToDto).ToList();
    }

    public async Task<List<UsuarioResponseDto>> GetActiveUsuariosAsync()
    {
        var usuarios = await _usuarioRepository.GetActiveUsersAsync();
        return usuarios.Select(MapToDto).ToList();
    }

    public async Task<List<UsuarioResponseDto>> GetInactiveUsuariosAsync()
    {
        var usuarios = await _usuarioRepository.GetInactiveUsersAsync();
        return usuarios.Select(MapToDto).ToList();
    }

    private static UsuarioResponseDto MapToDto(Usuario usuario)
    {
        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Username = usuario.Username,
            Email = usuario.Email,
            RoleId = usuario.RoleId,
            RoleName = usuario.Role?.Name ?? "Sin rol",
            Status = usuario.Status,
            CreatedAt = usuario.CreatedAt,
            UpdatedAt = usuario.UpdatedAt
        };
    }
}