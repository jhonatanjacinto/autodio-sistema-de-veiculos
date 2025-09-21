using AutoDio.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoDio.Api.DatabaseContext;

public class AutoDioDbContext(DbContextOptions<AutoDioDbContext> options) : DbContext(options)
{
    public DbSet<Veiculo> Veiculos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Veiculo>().HasIndex(v => v.Modelo);
        modelBuilder.Entity<Veiculo>().HasIndex(v => v.Marca);
        modelBuilder.Entity<Veiculo>().HasIndex(v => v.Descricao);
        modelBuilder.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
    }
}