Imports System.ComponentModel.DataAnnotations

Public Class ReclamoCrearDto

    <Required(ErrorMessage:="El nombre del solicitante es obligatorio.")>
    <StringLength(150, ErrorMessage:="El nombre del solicitante no puede superar los 150 caracteres.")>
    Public Property NombreSolicitante As String = String.Empty

    <Required(ErrorMessage:="El documento es obligatorio.")>
    <StringLength(30, ErrorMessage:="El documento no puede superar los 30 caracteres.")>
    Public Property Documento As String = String.Empty

    <Required(ErrorMessage:="El asunto es obligatorio.")>
    <StringLength(150, ErrorMessage:="El asunto no puede superar los 150 caracteres.")>
    Public Property Asunto As String = String.Empty

    <Range(1, Integer.MaxValue, ErrorMessage:="La categoría es obligatoria.")>
    Public Property CategoriaID As Integer

    <Required(ErrorMessage:="La descripción es obligatoria.")>
    <StringLength(2000, ErrorMessage:="La descripción no puede superar los 2000 caracteres.")>
    Public Property Descripcion As String = String.Empty

End Class
