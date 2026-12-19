Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

<ApiController>
<Route("api/[controller]")>
Public Class ReclamosController
    Inherits ControllerBase

    Private ReadOnly servicio As IReclamoService

    Public Sub New(servicio As IReclamoService)
        Me.servicio = servicio
    End Sub

    <HttpPost>
    <ProducesResponseType(GetType(ReclamoRespuestaDto), StatusCodes.Status201Created)>
    <ProducesResponseType(StatusCodes.Status400BadRequest)>
    Public Async Function Crear(<FromBody> dto As ReclamoCrearDto) As Task(Of IActionResult)
        Dim creado = Await servicio.CrearAsync(dto)
        Return CreatedAtAction(NameOf(ObtenerPorId), New With {.id = creado.ReclamoID}, creado)
    End Function

    <HttpGet>
    <ProducesResponseType(GetType(List(Of ReclamoRespuestaDto)), StatusCodes.Status200OK)>
    Public Async Function ObtenerTodos() As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerTodosAsync())
    End Function

    <HttpGet("{id:int}")>
    <ProducesResponseType(GetType(ReclamoRespuestaDto), StatusCodes.Status200OK)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    Public Async Function ObtenerPorId(id As Integer) As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerPorIdAsync(id))
    End Function

    <HttpPut("{id:int}/estado")>
    <ProducesResponseType(GetType(ReclamoRespuestaDto), StatusCodes.Status200OK)>
    <ProducesResponseType(StatusCodes.Status400BadRequest)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    Public Async Function CambiarEstado(id As Integer, <FromBody> dto As ReclamoCambiarEstadoDto) As Task(Of IActionResult)
        Return Ok(Await servicio.CambiarEstadoAsync(id, dto))
    End Function

End Class
