Public Interface ICategoriaRepository

    Function ObtenerActivasAsync() As Task(Of List(Of CategoriaReclamo))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of CategoriaReclamo)

End Interface
