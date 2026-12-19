Public Interface ICategoriaService

    Function ObtenerActivasAsync() As Task(Of List(Of CategoriaRespuestaDto))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of CategoriaRespuestaDto)

End Interface
