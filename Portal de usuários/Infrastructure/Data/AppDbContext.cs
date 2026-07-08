using Microsoft.EntityFrameworkCore;
using Portal_de_Usuarios.Models;

namespace Portal_de_Usuarios.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Nome).IsRequired();
            entity.Property(u => u.CPF).IsRequired().HasMaxLength(14);
            entity.Property(u => u.Email).IsRequired();
            entity.Property(u => u.Admin).IsRequired().HasDefaultValue(false);
        });
    }
}
