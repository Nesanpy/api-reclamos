Public Class CategoriaService
    Implements ICategoriaService

    Private ReadOnly repository As ICategoriaRepository

    Public Sub New(repository As ICategoriaRepository)
        Me.repository = repository
    End Sub

    Public Async Function ObtenerActivasAsync() As Task(Of List(Of CategoriaRespuestaDto)) Implements ICategoriaService.ObtenerActivasAsync
        Dim categorias = Await repository.ObtenerActivasAsync()
        Return categorias.Select(Function(c) ADto(c)).ToList()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of CategoriaRespuestaDto) Implements ICategoriaService.ObtenerPorIdAsync
        Dim categoria = Await repository.ObtenerPorIdAsync(id)
        If categoria Is Nothing Then Throw New NotFoundException($"No existe una categoría con id {id}.")
        Return ADto(categoria)
    End Function

    Private Shared Function ADto(categoria As CategoriaReclamo) As CategoriaRespuestaDto
        Return New CategoriaRespuestaDto With {
            .CategoriaID = categoria.CategoriaID,
            .Nombre = categoria.Nombre,
            .Descripcion = categoria.Descripcion,
            .Estado = categoria.Estado
        }
    End Function

End Class
