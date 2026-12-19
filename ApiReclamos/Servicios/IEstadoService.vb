Public Interface IEstadoService

    Function ObtenerTodosAsync() As Task(Of List(Of EstadoRespuestaDto))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of EstadoRespuestaDto)

End Interface
