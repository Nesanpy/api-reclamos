Imports System.ComponentModel.DataAnnotations

Public Class ReclamoCambiarEstadoDto

    <Range(1, Integer.MaxValue, ErrorMessage:="El estado es obligatorio.")>
    Public Property EstadoID As Integer

End Class
