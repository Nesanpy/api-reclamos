Imports Microsoft.EntityFrameworkCore

Public Class CategoriaRepository
    Implements ICategoriaRepository

    Private ReadOnly contexto As AppDbContext

    Public Sub New(contexto As AppDbContext)
        Me.contexto = contexto
    End Sub

    Public Async Function ObtenerActivasAsync() As Task(Of List(Of CategoriaReclamo)) Implements ICategoriaRepository.ObtenerActivasAsync
        Return Await contexto.Categorias.AsNoTracking() _
            .Where(Function(c) c.Estado) _
            .OrderBy(Function(c) c.CategoriaID) _
            .ToListAsync()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of CategoriaReclamo) Implements ICategoriaRepository.ObtenerPorIdAsync
        Return Await contexto.Categorias.AsNoTracking().FirstOrDefaultAsync(Function(c) c.CategoriaID = id)
    End Function

End Class
