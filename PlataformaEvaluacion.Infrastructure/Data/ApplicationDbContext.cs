using Microsoft.EntityFrameworkCore;
using PlataformaEvaluacion.Domain.Entities;

namespace PlataformaEvaluacion.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("users"); 
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).HasColumnName("id_user");
            entity.Property(u => u.Username).HasColumnName("username").IsRequired().HasMaxLength(50);
            entity.Property(u => u.Email).HasColumnName("email").IsRequired().HasMaxLength(100);
            entity.Property(u => u.PasswordHash).HasColumnName("password_hash").IsRequired();
            entity.Property(u => u.RoleId).HasColumnName("id_role");
            entity.Property(u => u.Status).HasColumnName("status");
            entity.Property(u => u.CreatedAt).HasColumnName("created_at");
            entity.Property(u => u.UpdatedAt).HasColumnName("updated_at");

            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasOne(u => u.Role)
                  .WithMany()
                  .HasForeignKey(u => u.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Mapeo de la tabla 'roles'
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Id).HasColumnName("id_role");
            entity.Property(r => r.Name).HasColumnName("name").IsRequired().HasMaxLength(30);
        });

        base.OnModelCreating(modelBuilder);
    }
}