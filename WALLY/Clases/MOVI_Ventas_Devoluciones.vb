Imports System.Data.SqlClient
Public Class MOVI_Ventas_Devoluciones
    Dim gid_devolucion As Integer
    Dim gid_venta As Integer
    Dim gid_motivo As Integer
    Dim gobservaciones As String
    Public Property ID_DEVOLUCION()
        Get
            Return gid_devolucion
        End Get
        Set(ByVal value)
            gid_devolucion = value
        End Set
    End Property
    Public Property ID_VENTA()
        Get
            Return gid_venta
        End Get
        Set(ByVal value)
            gid_venta = value
        End Set
    End Property
    Public Property ID_MOTIVO()
        Get
            Return gid_motivo
        End Get
        Set(ByVal value)
            gid_motivo = value
        End Set
    End Property
    Public Property OBSERVACIONES()
        Get
            Return gobservaciones
        End Get
        Set(ByVal value)
            gobservaciones = value
        End Set
    End Property

    Public Sub Alta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("INSERT INTO [MOVI_Ventas_Devoluciones] (gid_venta, gid_motivo, gobservaciones, usuario) VALUES (@id_venta, @id_motivo, @observaciones, @usuario)", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@id_motivo", SqlDbType.int)
        a2.Value = ID_MOTIVO
        Dim a3 As New SqlParameter("@observaciones", SqlDbType.nvarchar, 250)
        a3.Value = OBSERVACIONES
        Dim a4 As New SqlParameter("@usuario", SqlDbType.nvarchar, 15)
        a4.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)
        cmd.Parameters.Add(a4)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede dar de alta la devolución de la venta Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en alta")
        End Try
    End Sub
End Class