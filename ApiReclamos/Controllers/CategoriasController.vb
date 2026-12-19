Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

<ApiController>
<Route("api/[controller]")>
Public Class CategoriasController
    Inherits ControllerBase

    Private ReadOnly servicio As ICategoriaService

    Public Sub New(servicio As ICategoriaService)
        Me.servicio = servicio
    End Sub

    <HttpGet>
    <ProducesResponseType(GetType(List(Of CategoriaRespuestaDto)), StatusCodes.Status200OK)>
    Public Async Function ObtenerActivas() As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerActivasAsync())
    End Function

    <HttpGet("{id:int}")>
    <ProducesResponseType(GetType(CategoriaRespuestaDto), StatusCodes.Status200OK)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    Public Async Function ObtenerPorId(id As Integer) As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerPorIdAsync(id))
    End Function

End Class
