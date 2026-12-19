Public Class ReclamoRespuestaDto

    Public Property ReclamoID As Integer
    Public Property NumeroReclamo As String = String.Empty
    Public Property NombreSolicitante As String = String.Empty
    Public Property Documento As String = String.Empty
    Public Property Asunto As String = String.Empty
    Public Property CategoriaID As Integer
    Public Property CategoriaNombre As String
    Public Property Descripcion As String = String.Empty
    Public Property EstadoID As Integer
    Public Property EstadoNombre As String
    Public Property FechaRegistro As DateTime

End Class
