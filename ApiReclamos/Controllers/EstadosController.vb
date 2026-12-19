Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

<ApiController>
<Route("api/[controller]")>
Public Class EstadosController
    Inherits ControllerBase

    Private ReadOnly servicio As IEstadoService

    Public Sub New(servicio As IEstadoService)
        Me.servicio = servicio
    End Sub

    <HttpGet>
    <ProducesResponseType(GetType(List(Of EstadoRespuestaDto)), StatusCodes.Status200OK)>
    Public Async Function ObtenerTodos() As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerTodosAsync())
    End Function

    <HttpGet("{id:int}")>
    <ProducesResponseType(GetType(EstadoRespuestaDto), StatusCodes.Status200OK)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    Public Async Function ObtenerPorId(id As Integer) As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerPorIdAsync(id))
    End Function

End Class
