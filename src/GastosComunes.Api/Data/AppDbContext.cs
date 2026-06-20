using GastosComunes.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GastosComunes.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<GastoComun> GastosComunes => Set<GastoComun>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Unidad> Unidades => Set<Unidad>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GastoComun>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Monto).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Descripcion).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.Categoria)
                  .WithMany(c => c.GastosComunes)
                  .HasForeignKey(e => e.CategoriaId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Unidad)
                  .WithMany(u => u.GastosComunes)
                  .HasForeignKey(e => e.UnidadId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Unidad>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Numero).IsRequired().HasMaxLength(20);
            entity.Property(e => e.PropietarioNombre).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Numero).IsUnique();
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Mantención",       Descripcion = "Gastos de mantenimiento general",        Color = "#3B82F6" },
            new Categoria { Id = 2, Nombre = "Limpieza",         Descripcion = "Servicios de aseo y limpieza",           Color = "#10B981" },
            new Categoria { Id = 3, Nombre = "Seguridad",        Descripcion = "Servicios de seguridad y vigilancia",    Color = "#F59E0B" },
            new Categoria { Id = 4, Nombre = "Servicios Básicos",Descripcion = "Agua, luz y gas de áreas comunes",       Color = "#8B5CF6" },
            new Categoria { Id = 5, Nombre = "Administración",   Descripcion = "Gastos administrativos del edificio",    Color = "#EC4899" }
        );
    }
}
