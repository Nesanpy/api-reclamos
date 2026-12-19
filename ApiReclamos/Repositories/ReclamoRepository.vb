Imports Microsoft.EntityFrameworkCore

Public Class ReclamoRepository
    Implements IReclamoRepository

    Private ReadOnly contexto As AppDbContext

    Public Sub New(contexto As AppDbContext)
        Me.contexto = contexto
    End Sub

    Public Async Function ObtenerTodosAsync() As Task(Of List(Of Reclamo)) Implements IReclamoRepository.ObtenerTodosAsync
        Return Await contexto.Reclamos.AsNoTracking() _
            .Include(Function(r) r.Categoria) _
            .Include(Function(r) r.Estado) _
            .OrderBy(Function(r) r.ReclamoID) _
            .ToListAsync()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of Reclamo) Implements IReclamoRepository.ObtenerPorIdAsync
        Return Await contexto.Reclamos _
            .Include(Function(r) r.Categoria) _
            .Include(Function(r) r.Estado) _
            .FirstOrDefaultAsync(Function(r) r.ReclamoID = id)
    End Function

    Public Async Function ExisteNumeroAsync(numero As String) As Task(Of Boolean) Implements IReclamoRepository.ExisteNumeroAsync
        Return Await contexto.Reclamos.AnyAsync(Function(r) r.NumeroReclamo = numero)
    End Function

    Public Async Function AgregarAsync(reclamo As Reclamo) As Task Implements IReclamoRepository.AgregarAsync
        contexto.Reclamos.Add(reclamo)
        Await contexto.SaveChangesAsync()
    End Function

    Public Async Function ActualizarAsync(reclamo As Reclamo) As Task Implements IReclamoRepository.ActualizarAsync
        contexto.Reclamos.Update(reclamo)
        Await contexto.SaveChangesAsync()
    End Function

End Class
