using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlataformaEvaluacion.Application.DTOs.Usuario;
using PlataformaEvaluacion.Application.Services;
using System.Security.Claims;

namespace PlataformaEvaluacion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly UsuarioService _usuarioService;

    public UsersController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    // Helper method para obtener el role del usuario actual
    private string? GetCurrentUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("role")?.Value;
    }

    // Helper method para obtener el userId del usuario actual
    private string? GetCurrentUserId()
    {
        return User.FindFirst("userId")?.Value;
    }

    // Helper method para verificar si el usuario es administrador
    private bool IsAdministrador()
    {
        var role = GetCurrentUserRole();
        return role?.Equals("Administrador", StringComparison.OrdinalIgnoreCase) == true;
    }

   
   
    /// <summary>
    /// Obtener todos los usuarios (solo Administrador)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if (!IsAdministrador())
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Este recurso requiere privilegios de Administrador.",
                requiredRole = "Administrador",
                yourRole = GetCurrentUserRole()
            });
        }

        var usuarios = await _usuarioService.GetAllUsuariosAsync();

        if (usuarios.Count == 0)
        {
            return Ok(new
            {
                message = "No hay usuarios registrados en el sistema.",
                count = 0,
                usuarios = new List<object>()
            });
        }

        return Ok(new
        {
            message = $"Se encontraron {usuarios.Count} usuario(s) registrado(s).",
            count = usuarios.Count,
            usuarios
        });
    }

    /// <summary>
    /// Obtener usuario por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var currentUserId = GetCurrentUserId();
        var currentUserRole = GetCurrentUserRole();

        // Verificar permisos
        bool isOwnProfile = currentUserId == id.ToString();
        bool isAdmin = IsAdministrador();

        if (!isAdmin && !isOwnProfile)
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Solo puedes ver tu propio perfil o necesitas privilegios de Administrador.",
                yourRole = currentUserRole
            });
        }

        var usuario = await _usuarioService.GetUsuarioByIdAsync(id);
        if (usuario == null)
            return NotFound(new { message = "Usuario no encontrado." });

        return Ok(new
        {
            message = "Usuario encontrado exitosamente.",
            usuario
        });
    }

    /// <summary>
    /// Actualizar usuario (solo Administrador o el mismo usuario)
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUsuarioDto dto)
    {
        var currentUserId = GetCurrentUserId();
        var currentUserRole = GetCurrentUserRole();

        // Solo admin o el mismo usuario puede actualizar
        bool isOwnProfile = currentUserId == id.ToString();
        bool isAdmin = IsAdministrador();

        if (!isAdmin && !isOwnProfile)
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Solo puedes actualizar tu propio perfil o necesitas privilegios de Administrador.",
                yourRole = currentUserRole
            });
        }

        // Si no es admin, no puede cambiar su propio rol
        if (!isAdmin && dto.RoleId.HasValue)
        {
            return BadRequest(new
            {
                message = "Acceso denegado. No tienes privilegios para cambiar roles de usuario.",
                requiredRole = "Administrador",
                yourRole = currentUserRole
            });
        }

        var (success, message) = await _usuarioService.UpdateUsuarioAsync(id, dto);
        if (!success)
            return BadRequest(new { message });

        return Ok(new { message });
    }

    /// <summary>
    /// Eliminar usuario (solo Administrador)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!IsAdministrador())
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Este recurso requiere privilegios de Administrador.",
                requiredRole = "Administrador",
                yourRole = GetCurrentUserRole()
            });
        }

        var currentUserId = GetCurrentUserId();

        // No puede eliminarse a sí mismo
        if (currentUserId == id.ToString())
        {
            return BadRequest(new { message = "No puedes eliminar tu propia cuenta." });
        }

        var (success, message) = await _usuarioService.DeleteUsuarioAsync(id);
        if (!success)
            return NotFound(new { message });

        return Ok(new { message });
    }

    /// <summary>
    /// Cambiar rol de usuario (solo Administrador)
    /// </summary>
    [HttpPatch("{id}/role")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] UpdateRoleDto dto)
    {
        if (!IsAdministrador())
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Solo usuarios con privilegios de Administrador pueden cambiar roles.",
                requiredRole = "Administrador",
                yourRole = GetCurrentUserRole()
            });
        }

        var (success, message) = await _usuarioService.UpdateRoleAsync(id, dto.RoleId);
        if (!success)
            return BadRequest(new { message });

        return Ok(new { message });
    }

    /// <summary>
    /// Activar o desactivar usuario (solo Administrador)
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        if (!IsAdministrador())
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Solo usuarios con privilegios de Administrador pueden activar/desactivar usuarios.",
                requiredRole = "Administrador",
                yourRole = GetCurrentUserRole()
            });
        }

        var currentUserId = GetCurrentUserId();

        // No puede desactivarse a sí mismo
        if (currentUserId == id.ToString() && dto.Status == 0)
        {
            return BadRequest(new { message = "No puedes desactivar tu propia cuenta." });
        }

        var (success, message) = await _usuarioService.UpdateStatusAsync(id, dto.Status);
        if (!success)
            return BadRequest(new { message });

        return Ok(new { message });
    }

    /// <summary>
    /// Cambiar contraseña (usuario autenticado puede cambiar la suya)
    /// </summary>
    [HttpPost("{id}/change-password")]
    public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordDto dto)
    {
        var currentUserId = GetCurrentUserId();

        // Solo puede cambiar su propia contraseña
        if (currentUserId != id.ToString())
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Solo puedes cambiar tu propia contraseña.",
                yourUserId = currentUserId,
                requestedUserId = id.ToString()
            });
        }

        var (success, message) = await _usuarioService.ChangePasswordAsync(id, dto);
        if (!success)
            return BadRequest(new { message });

        return Ok(new { message });
    }

    /// <summary>
    /// Obtener usuarios por rol (solo Administrador)
    /// </summary>
    [HttpGet("role/{roleId}")]
    public async Task<IActionResult> GetByRole(int roleId)
    {
        if (!IsAdministrador())
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Este recurso requiere privilegios de Administrador.",
                requiredRole = "Administrador",
                yourRole = GetCurrentUserRole()
            });
        }

        var usuarios = await _usuarioService.GetUsuariosByRoleAsync(roleId);

        if (usuarios.Count == 0)
        {
            return Ok(new
            {
                message = $"No se encontraron usuarios con el rol ID {roleId}.",
                count = 0,
                usuarios = new List<object>()
            });
        }

        return Ok(new
        {
            message = $"Se encontraron {usuarios.Count} usuario(s) con el rol ID {roleId}.",
            count = usuarios.Count,
            usuarios
        });
    }

    /// <summary>
    /// Obtener usuarios activos (solo Administrador)
    /// </summary>
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        if (!IsAdministrador())
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Este recurso requiere privilegios de Administrador.",
                requiredRole = "Administrador",
                yourRole = GetCurrentUserRole()
            });
        }

        var usuarios = await _usuarioService.GetActiveUsuariosAsync();

        if (usuarios.Count == 0)
        {
            return Ok(new
            {
                message = "No hay usuarios activos en el sistema.",
                count = 0,
                usuarios = new List<object>()
            });
        }

        return Ok(new
        {
            message = $"Hay {usuarios.Count} usuario(s) activo(s).",
            count = usuarios.Count,
            usuarios
        });
    }

    /// <summary>
    /// Obtener usuarios inactivos (solo Administrador)
    /// </summary>
    [HttpGet("inactive")]
    public async Task<IActionResult> GetInactive()
    {
        if (!IsAdministrador())
        {
            return StatusCode(403, new
            {
                message = "Acceso denegado. Este recurso requiere privilegios de Administrador.",
                requiredRole = "Administrador",
                yourRole = GetCurrentUserRole()
            });
        }

        var usuarios = await _usuarioService.GetInactiveUsuariosAsync();

        if (usuarios.Count == 0)
        {
            return Ok(new
            {
                message = "No hay usuarios inactivos en el sistema.",
                count = 0,
                usuarios = new List<object>()
            });
        }

        return Ok(new
        {
            message = $"Hay {usuarios.Count} usuario(s) inactivo(s).",
            count = usuarios.Count,
            usuarios
        });
    }
}