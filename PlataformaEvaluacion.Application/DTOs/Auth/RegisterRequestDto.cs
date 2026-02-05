public record RegisterRequestDto(
    string Username,
    string Email,
    string Password,
    int RoleId // Ej: 2 = Colaborador, 1 = Administrador, etc.
);