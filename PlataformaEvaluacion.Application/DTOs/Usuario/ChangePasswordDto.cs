namespace PlataformaEvaluacion.Application.DTOs.Usuario;

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}