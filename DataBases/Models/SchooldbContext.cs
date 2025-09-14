using Microsoft.EntityFrameworkCore;

namespace DataBases.Models;

public partial class SchooldbContext(DbContextOptions<SchooldbContext> options) : DbContext(options)
{
    public virtual DbSet<TblEstudiantesmateria> TblEstudiantesmaterias { get; set; }

    public virtual DbSet<TblMateria> TblMateria { get; set; }

    public virtual DbSet<TblRol> TblRols { get; set; }

    public virtual DbSet<TblUsuario> TblUsuarios { get; set; }

    public virtual DbSet<TblUsuariorol> TblUsuariorols { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<TblEstudiantesmateria>(entity =>
        {
            entity.HasKey(e => new { e.IdEstudiante, e.IdMateria })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("tbl_estudiantesmaterias");

            entity.HasIndex(e => e.IdMateria, "IdMateria");

            entity.HasOne(d => d.IdEstudianteNavigation).WithMany(p => p.TblEstudiantesmateria)
                .HasForeignKey(d => d.IdEstudiante)
                .HasConstraintName("tbl_estudiantesmaterias_ibfk_1");

            entity.HasOne(d => d.IdMateriaNavigation).WithMany(p => p.TblEstudiantesmateria)
                .HasForeignKey(d => d.IdMateria)
                .HasConstraintName("tbl_estudiantesmaterias_ibfk_2");
        });

        modelBuilder.Entity<TblMateria>(entity =>
        {
            entity.HasKey(e => e.IdMateria).HasName("PRIMARY");

            entity.ToTable("tbl_materia");

            entity.HasIndex(e => e.IdProfesor, "IdProfesor");

            entity.Property(e => e.Nombre).HasMaxLength(25);

            entity.HasOne(d => d.IdProfesorNavigation).WithMany(p => p.TblMateria)
                .HasForeignKey(d => d.IdProfesor)
                .HasConstraintName("tbl_materia_ibfk_1");
        });

        modelBuilder.Entity<TblRol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PRIMARY");

            entity.ToTable("tbl_rol");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<TblUsuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("tbl_usuario");

            entity.Property(e => e.Contrasena)
                .HasMaxLength(100)
                .HasColumnName("contrasena");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<TblUsuariorol>(entity =>
        {
            entity.HasKey(e => new { e.IdUsuario, e.IdRol })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("tbl_usuariorol");

            entity.HasIndex(e => e.IdRol, "IdRol");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.TblUsuariorols)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("tbl_usuariorol_ibfk_2");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.TblUsuariorols)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("tbl_usuariorol_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
