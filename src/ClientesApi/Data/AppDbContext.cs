using ClientesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientesApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Id).IsRequired();
            entity.Property(c => c.Nome).IsRequired();
            entity.Property(c => c.Email).IsRequired();

            entity.HasIndex(c => c.Email).IsUnique();
        });
    }
}
