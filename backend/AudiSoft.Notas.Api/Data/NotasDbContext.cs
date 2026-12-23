using AudiSoft.Notas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AudiSoft.Notas.Api.Data;

public class NotasDbContext(DbContextOptions<NotasDbContext> options) : DbContext(options)
{
    // Permite que «maria» encuentre «María»: no distingue mayúsculas ni tildes.
    // La ñ sigue siendo una letra distinta de la n, como en el alfabeto español.
    private const string IntercalacionBusqueda = "Modern_Spanish_CI_AI";

    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Profesor> Profesores => Set<Profesor>();
    public DbSet<Nota> Notas => Set<Nota>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estudiante>(entidad =>
        {
            entidad.ToTable("Estudiante");
            entidad.Property(e => e.Id).HasColumnName("id");
            entidad.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(100);
        });

        modelBuilder.Entity<Profesor>(entidad =>
        {
            entidad.ToTable("Profesor");
            entidad.Property(p => p.Id).HasColumnName("id");
            entidad.Property(p => p.Nombre).HasColumnName("nombre").HasMaxLength(100);
        });

        modelBuilder.Entity<Nota>(entidad =>
        {
            entidad.ToTable("Nota");
            entidad.Property(n => n.Id).HasColumnName("id");
            entidad.Property(n => n.Nombre).HasColumnName("nombre").HasMaxLength(100);
            entidad.Property(n => n.IdProfesor).HasColumnName("idProfesor");
            entidad.Property(n => n.IdEstudiante).HasColumnName("idEstudiante");
            entidad.Property(n => n.Valor).HasColumnName("valor").HasPrecision(3, 2);

            // Restrict: no se borran notas en cascada al eliminar una persona.
            entidad.HasOne(n => n.Profesor)
                .WithMany(p => p.Notas)
                .HasForeignKey(n => n.IdProfesor)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Nota_Profesor");

            entidad.HasOne(n => n.Estudiante)
                .WithMany(e => e.Notas)
                .HasForeignKey(n => n.IdEstudiante)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Nota_Estudiante");
        });

        // Configuración propia de SQL Server; las pruebas usan SQLite en memoria.
        if (Database.IsSqlServer())
        {
            modelBuilder.Entity<Estudiante>().Property(e => e.Nombre).UseCollation(IntercalacionBusqueda);
            modelBuilder.Entity<Profesor>().Property(p => p.Nombre).UseCollation(IntercalacionBusqueda);
            modelBuilder.Entity<Nota>().Property(n => n.Nombre).UseCollation(IntercalacionBusqueda);
            modelBuilder.Entity<Nota>().ToTable(tabla =>
                tabla.HasCheckConstraint("CK_Nota_Valor", "[valor] BETWEEN 0 AND 5"));
        }
    }
}
