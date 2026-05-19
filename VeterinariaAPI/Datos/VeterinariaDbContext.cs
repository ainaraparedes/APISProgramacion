using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Entidades;

namespace VeterinariaAPI.Datos;

public class VeterinariaDbContext : DbContext
{
    public VeterinariaDbContext(DbContextOptions<VeterinariaDbContext> options) : base(options) { }

    public DbSet<Animal> Animales => Set<Animal>();
    public DbSet<Dueno> Duenos => Set<Dueno>();
    public DbSet<Consulta> Consultas => Set<Consulta>();
    public DbSet<Tratamiento> Tratamientos => Set<Tratamiento>();
    public DbSet<TipoAnimal> TipoAnimales => Set<TipoAnimal>();
    public DbSet<Raza> Razas => Set<Raza>();
    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Nombre).IsRequired().HasMaxLength(100);
            e.Property(a => a.TipoAnimal).IsRequired().HasMaxLength(50);
            e.Property(a => a.Raza).HasMaxLength(100);
            e.Property(a => a.Sexo).HasMaxLength(1);
            e.HasOne(a => a.Dueno)
             .WithMany()
             .HasForeignKey(a => a.DuenoDni)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Dueno>(e =>
        {
            e.HasKey(d => d.Dni);
            e.Property(d => d.Dni).HasMaxLength(20);
            e.Property(d => d.Nombre).IsRequired().HasMaxLength(100);
            e.Property(d => d.Apellido).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Consulta>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Motivo).IsRequired().HasMaxLength(300);
            e.Property(c => c.Tratamiento).HasMaxLength(500);
            e.Property(c => c.Medicamentos).HasMaxLength(500);
            e.HasOne(c => c.Animal)
             .WithMany()
             .HasForeignKey(c => c.AnimalId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Tratamiento>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Nombre).IsRequired().HasMaxLength(200);
            e.Property(t => t.Observacion).HasMaxLength(500);
            e.Property(t => t.Indicaciones).HasMaxLength(500);
            e.Property(t => t.Medicamentos).HasMaxLength(500);
            e.HasOne(t => t.Animal)
             .WithMany()
             .HasForeignKey(t => t.AnimalId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TipoAnimal>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Nombre).IsRequired().HasMaxLength(100);
            e.Property(t => t.TipoEspecie).HasMaxLength(100);
        });

        modelBuilder.Entity<Raza>(e =>
        {
            e.HasKey(r => r.Nombre);
            e.Property(r => r.Nombre).HasMaxLength(100);
            e.Property(r => r.Pelaje).HasMaxLength(100);
            e.Property(r => r.PesoPromedio).HasMaxLength(50);
            e.Property(r => r.Contextura).HasMaxLength(100);
        });

        modelBuilder.Entity<Medicamento>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Nombre).IsRequired().HasMaxLength(200);
            e.Property(m => m.Tipo).HasMaxLength(100);
            e.Property(m => m.Dosis).HasMaxLength(100);
        });
    }
}
