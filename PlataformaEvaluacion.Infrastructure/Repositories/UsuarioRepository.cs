using Microsoft.EntityFrameworkCore;
using PlataformaEvaluacion.Domain.Entities;
using PlataformaEvaluacion.Domain.Interfaces;
using PlataformaEvaluacion.Infrastructure.Data;

namespace PlataformaEvaluacion.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> GetByIdAsync(int id)
    {
        return await _context.Usuarios
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<Usuario>> GetAllAsync()
    {
        return await _context.Usuarios
            .Include(u => u.Role)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task UpdateAsync(Usuario usuario)
    {
        usuario.UpdatedAt = DateTime.UtcNow;
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task<Usuario?> GetByUsernameAsync(string username)
    {
        return await _context.Usuarios
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _context.Usuarios
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddAsync(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _context.Usuarios
            .AnyAsync(u => u.Username == username);
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Usuarios
            .AnyAsync(u => u.Email == email);
    }

    // Nuevos métodos implementados
    public async Task DeleteAsync(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario != null)
        {
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _context.Usuarios.AnyAsync(u => u.Id == id);
    }

    public async Task<List<Usuario>> GetByRoleAsync(int roleId)
    {
        return await _context.Usuarios
            .Include(u => u.Role)
            .Where(u => u.RoleId == roleId)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Usuario>> GetActiveUsersAsync()
    {
        return await _context.Usuarios
            .Include(u => u.Role)
            .Where(u => u.Status == 1)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Usuario>> GetInactiveUsersAsync()
    {
        return await _context.Usuarios
            .Include(u => u.Role)
            .Where(u => u.Status == 0)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }
}