using Microsoft.EntityFrameworkCore;
using PlantaCheck.Api.Models;

namespace PlantaCheck.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Maquina> Maquinas => Set<Maquina>();
    public DbSet<Incidencia> Incidencias => Set<Incidencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Maquina>().Property(m => m.Codigo).HasMaxLength(20);
        modelBuilder.Entity<Maquina>().HasIndex(m => m.Codigo).IsUnique();
        modelBuilder.Entity<Incidencia>().Property(i => i.Estado).HasConversion<string>();
    }
}