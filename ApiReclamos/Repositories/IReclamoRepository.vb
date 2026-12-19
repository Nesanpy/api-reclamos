Public Interface IReclamoRepository

    Function ObtenerTodosAsync() As Task(Of List(Of Reclamo))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of Reclamo)
    Function ExisteNumeroAsync(numero As String) As Task(Of Boolean)
    Function AgregarAsync(reclamo As Reclamo) As Task
    Function ActualizarAsync(reclamo As Reclamo) As Task

End Interface
