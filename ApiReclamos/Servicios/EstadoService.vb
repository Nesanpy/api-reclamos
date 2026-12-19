Public Class EstadoService
    Implements IEstadoService

    Private ReadOnly repository As IEstadoRepository

    Public Sub New(repository As IEstadoRepository)
        Me.repository = repository
    End Sub

    Public Async Function ObtenerTodosAsync() As Task(Of List(Of EstadoRespuestaDto)) Implements IEstadoService.ObtenerTodosAsync
        Dim estados = Await repository.ObtenerTodosAsync()
        Return estados.Select(Function(s) ADto(s)).ToList()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of EstadoRespuestaDto) Implements IEstadoService.ObtenerPorIdAsync
        Dim estado = Await repository.ObtenerPorIdAsync(id)
        If estado Is Nothing Then Throw New NotFoundException($"No existe un estado con id {id}.")
        Return ADto(estado)
    End Function

    Private Shared Function ADto(estado As EstadoReclamo) As EstadoRespuestaDto
        Return New EstadoRespuestaDto With {
            .EstadoID = estado.EstadoID,
            .Descripcion = estado.Descripcion
        }
    End Function

End Class
