namespace PlataformaEvaluacion.Application.DTOs;

public class UsuarioDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }
}