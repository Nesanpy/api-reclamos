Imports Microsoft.EntityFrameworkCore

Public Class AppDbContext
    Inherits DbContext

    Public Sub New(options As DbContextOptions(Of AppDbContext))
        MyBase.New(options)
    End Sub

    Public Property Categorias As DbSet(Of CategoriaReclamo)
    Public Property Estados As DbSet(Of EstadoReclamo)
    Public Property Reclamos As DbSet(Of Reclamo)

    Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
        MyBase.OnModelCreating(modelBuilder)

        modelBuilder.Entity(Of CategoriaReclamo)(
            Sub(e)
                e.ToTable("CategoriasReclamos")
                e.HasKey(Function(c) c.CategoriaID)
                e.Property(Function(c) c.Nombre).IsRequired().HasMaxLength(100)
                e.Property(Function(c) c.Descripcion).HasMaxLength(100)
                e.HasData(
                    New CategoriaReclamo With {.CategoriaID = 1, .Nombre = "Servicio al cliente", .Descripcion = "Atención y trato recibido", .Estado = True},
                    New CategoriaReclamo With {.CategoriaID = 2, .Nombre = "Facturación", .Descripcion = "Cobros y facturas", .Estado = True},
                    New CategoriaReclamo With {.CategoriaID = 3, .Nombre = "Soporte técnico", .Descripcion = "Fallas del servicio", .Estado = True},
                    New CategoriaReclamo With {.CategoriaID = 4, .Nombre = "Otros", .Descripcion = "Categoría desactivada", .Estado = False})
            End Sub)

        modelBuilder.Entity(Of EstadoReclamo)(
            Sub(e)
                e.ToTable("EstadosReclamos")
                e.HasKey(Function(s) s.EstadoID)
                e.Property(Function(s) s.Descripcion).IsRequired().HasMaxLength(100)
                e.HasData(
                    New EstadoReclamo With {.EstadoID = 1, .Descripcion = "Pendiente"},
                    New EstadoReclamo With {.EstadoID = 2, .Descripcion = "En proceso"},
                    New EstadoReclamo With {.EstadoID = 3, .Descripcion = "Resuelto"},
                    New EstadoReclamo With {.EstadoID = 4, .Descripcion = "Rechazado"})
            End Sub)

        modelBuilder.Entity(Of Reclamo)(
            Sub(e)
                e.ToTable("Reclamos")
                e.HasKey(Function(r) r.ReclamoID)
                e.Property(Function(r) r.NumeroReclamo).IsRequired().HasMaxLength(30)
                e.Property(Function(r) r.NombreSolicitante).IsRequired().HasMaxLength(150)
                e.Property(Function(r) r.Documento).IsRequired().HasMaxLength(30)
                e.Property(Function(r) r.Asunto).IsRequired().HasMaxLength(150)
                e.Property(Function(r) r.Descripcion).IsRequired()
                e.Property(Function(r) r.FechaRegistro).HasColumnType("datetime")
                e.HasIndex(Function(r) r.NumeroReclamo).IsUnique()
                e.HasOne(Function(r) r.Categoria) _
                    .WithMany(Function(c) c.Reclamos) _
                    .HasForeignKey(Function(r) r.CategoriaID) _
                    .OnDelete(DeleteBehavior.Restrict)
                e.HasOne(Function(r) r.Estado) _
                    .WithMany(Function(s) s.Reclamos) _
                    .HasForeignKey(Function(r) r.EstadoID) _
                    .OnDelete(DeleteBehavior.Restrict)
            End Sub)
    End Sub

End Class
