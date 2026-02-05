using PlataformaEvaluacion.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

public class Usuario
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public int RoleId { get; set; }
    public byte Status { get; set; } // 1 = activo, 0 = inactivo
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    [NotMapped] // Importante: EF Core no lo mapeará a la DB
    public bool IsActive => Status == 1;

    public Role? Role { get; set; }
}