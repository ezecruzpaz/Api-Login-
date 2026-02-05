namespace PlataformaEvaluacion.Application.DTOs.Usuario;

public class UsuarioResponseDto
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int RoleId { get; set; }
    public string RoleName { get; set; } = null!;
    public byte Status { get; set; }
    public string StatusText => Status == 1 ? "Activo" : "Inactivo";
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}