using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PlataformaEvaluacion.Domain.Entities;

namespace PlataformaEvaluacion.Domain.Interfaces;

public interface IUsuarioRepository
{
    // Métodos existentes
    Task<Usuario?> GetByIdAsync(int id);
    Task<List<Usuario>> GetAllAsync();
    Task UpdateAsync(Usuario usuario);
    Task<Usuario?> GetByUsernameAsync(string username);
    Task<Usuario?> GetByEmailAsync(string email);
    Task AddAsync(Usuario usuario);
    Task<bool> ExistsByUsernameAsync(string username);
    Task<bool> ExistsByEmailAsync(string email);

    // Nuevos métodos
    Task DeleteAsync(int id);
    Task<bool> ExistsByIdAsync(int id);
    Task<List<Usuario>> GetByRoleAsync(int roleId);
    Task<List<Usuario>> GetActiveUsersAsync();
    Task<List<Usuario>> GetInactiveUsersAsync();
}