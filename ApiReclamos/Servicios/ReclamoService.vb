Public Class ReclamoService
    Implements IReclamoService

    Private Const EstadoInicial As String = "Pendiente"

    Private ReadOnly reclamos As IReclamoRepository
    Private ReadOnly categorias As ICategoriaRepository
    Private ReadOnly estados As IEstadoRepository

    Public Sub New(reclamos As IReclamoRepository, categorias As ICategoriaRepository, estados As IEstadoRepository)
        Me.reclamos = reclamos
        Me.categorias = categorias
        Me.estados = estados
    End Sub

    Public Async Function ObtenerTodosAsync() As Task(Of List(Of ReclamoRespuestaDto)) Implements IReclamoService.ObtenerTodosAsync
        Dim lista = Await reclamos.ObtenerTodosAsync()
        Return lista.Select(Function(r) ADto(r)).ToList()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of ReclamoRespuestaDto) Implements IReclamoService.ObtenerPorIdAsync
        Dim reclamo = Await reclamos.ObtenerPorIdAsync(id)
        If reclamo Is Nothing Then Throw ReclamoNoEncontrado(id)
        Return ADto(reclamo)
    End Function

    Public Async Function CrearAsync(dto As ReclamoCrearDto) As Task(Of ReclamoRespuestaDto) Implements IReclamoService.CrearAsync
        Dim categoria = Await categorias.ObtenerPorIdAsync(dto.CategoriaID)
        If categoria Is Nothing Then
            Throw New BadRequestException($"La categoría {dto.CategoriaID} no existe.")
        End If
        If Not categoria.Estado Then
            Throw New BadRequestException($"La categoría '{categoria.Nombre}' no está activa.")
        End If

        Dim estado = Await estados.ObtenerPorDescripcionAsync(EstadoInicial)
        If estado Is Nothing Then
            Throw New InvalidOperationException($"No está configurado el estado inicial '{EstadoInicial}'.")
        End If

        Dim numero = Await GenerarNumeroAsync()

        Dim reclamo As New Reclamo With {
            .NumeroReclamo = numero,
            .NombreSolicitante = dto.NombreSolicitante.Trim(),
            .Documento = dto.Documento.Trim(),
            .Asunto = dto.Asunto.Trim(),
            .Descripcion = dto.Descripcion.Trim(),
            .CategoriaID = categoria.CategoriaID,
            .EstadoID = estado.EstadoID,
            .FechaRegistro = DateTime.Now
        }

        Await reclamos.AgregarAsync(reclamo)

        Dim creado = Await reclamos.ObtenerPorIdAsync(reclamo.ReclamoID)
        Return ADto(creado)
    End Function

    Public Async Function CambiarEstadoAsync(id As Integer, dto As ReclamoCambiarEstadoDto) As Task(Of ReclamoRespuestaDto) Implements IReclamoService.CambiarEstadoAsync
        Dim reclamo = Await reclamos.ObtenerPorIdAsync(id)
        If reclamo Is Nothing Then Throw ReclamoNoEncontrado(id)

        Dim estado = Await estados.ObtenerPorIdAsync(dto.EstadoID)
        If estado Is Nothing Then
            Throw New BadRequestException($"El estado {dto.EstadoID} no existe.")
        End If

        reclamo.EstadoID = estado.EstadoID
        reclamo.Estado = estado

        Await reclamos.ActualizarAsync(reclamo)
        Return ADto(reclamo)
    End Function

    Private Async Function GenerarNumeroAsync() As Task(Of String)
        Dim numero As String
        Do
            Dim sufijo = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()
            numero = $"REC-{DateTime.Now:yyyyMMdd}-{sufijo}"
        Loop While Await reclamos.ExisteNumeroAsync(numero)
        Return numero
    End Function

    Private Shared Function ADto(reclamo As Reclamo) As ReclamoRespuestaDto
        Return New ReclamoRespuestaDto With {
            .ReclamoID = reclamo.ReclamoID,
            .NumeroReclamo = reclamo.NumeroReclamo,
            .NombreSolicitante = reclamo.NombreSolicitante,
            .Documento = reclamo.Documento,
            .Asunto = reclamo.Asunto,
            .CategoriaID = reclamo.CategoriaID,
            .CategoriaNombre = If(reclamo.Categoria Is Nothing, Nothing, reclamo.Categoria.Nombre),
            .Descripcion = reclamo.Descripcion,
            .EstadoID = reclamo.EstadoID,
            .EstadoNombre = If(reclamo.Estado Is Nothing, Nothing, reclamo.Estado.Descripcion),
            .FechaRegistro = reclamo.FechaRegistro
        }
    End Function

    Private Shared Function ReclamoNoEncontrado(id As Integer) As NotFoundException
        Return New NotFoundException($"No existe un reclamo con id {id}.")
    End Function

End Class
