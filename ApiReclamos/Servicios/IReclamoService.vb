Public Interface IReclamoService

    Function ObtenerTodosAsync() As Task(Of List(Of ReclamoRespuestaDto))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of ReclamoRespuestaDto)
    Function CrearAsync(dto As ReclamoCrearDto) As Task(Of ReclamoRespuestaDto)
    Function CambiarEstadoAsync(id As Integer, dto As ReclamoCambiarEstadoDto) As Task(Of ReclamoRespuestaDto)

End Interface
