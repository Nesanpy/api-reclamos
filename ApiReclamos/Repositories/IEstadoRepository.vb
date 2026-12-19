Public Interface IEstadoRepository

    Function ObtenerTodosAsync() As Task(Of List(Of EstadoReclamo))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of EstadoReclamo)
    Function ObtenerPorDescripcionAsync(descripcion As String) As Task(Of EstadoReclamo)

End Interface
