using Microsoft.EntityFrameworkCore;
using ControlTemperaturas.Domain.Entities;

namespace ControlTemperaturas.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<FormularioControl> FormulariosControl { get; set; }
    public DbSet<RegistroProducto> RegistrosProducto { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FormularioControl>(entity =>
        {
            entity.ToTable("FormularioControl");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Destino)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.FechaDescongelacion)
                .IsRequired()
                .HasColumnType("date");

            entity.Property(e => e.FechaProduccion)
                .IsRequired()
                .HasColumnType("date");

            entity.Property(e => e.RealizadoPor)
                .HasMaxLength(100);

            entity.Property(e => e.RevisadoPor)
                .HasMaxLength(100);

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("GETDATE()");

            entity.HasMany(e => e.Registros)
                .WithOne(r => r.Formulario)
                .HasForeignKey(r => r.FormularioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RegistroProducto>(entity =>
        {
            entity.ToTable("RegistroProducto");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.CodigoProducto)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.TemperaturaProducto)
                .HasPrecision(5, 2);

            entity.Property(e => e.Observaciones)
                .HasMaxLength(500);

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(e => e.FormularioId);
        });
    }
}