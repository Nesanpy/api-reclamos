Imports Microsoft.EntityFrameworkCore

Public Class EstadoRepository
    Implements IEstadoRepository

    Private ReadOnly contexto As AppDbContext

    Public Sub New(contexto As AppDbContext)
        Me.contexto = contexto
    End Sub

    Public Async Function ObtenerTodosAsync() As Task(Of List(Of EstadoReclamo)) Implements IEstadoRepository.ObtenerTodosAsync
        Return Await contexto.Estados.AsNoTracking().OrderBy(Function(s) s.EstadoID).ToListAsync()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of EstadoReclamo) Implements IEstadoRepository.ObtenerPorIdAsync
        Return Await contexto.Estados.FirstOrDefaultAsync(Function(s) s.EstadoID = id)
    End Function

    Public Async Function ObtenerPorDescripcionAsync(descripcion As String) As Task(Of EstadoReclamo) Implements IEstadoRepository.ObtenerPorDescripcionAsync
        Dim normalizada = descripcion.Trim().ToLower()
        Return Await contexto.Estados.FirstOrDefaultAsync(Function(s) s.Descripcion.ToLower().Equals(normalizada))
    End Function

End Class
