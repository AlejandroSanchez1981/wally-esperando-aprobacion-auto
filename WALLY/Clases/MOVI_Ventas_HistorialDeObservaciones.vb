Imports System.Data.SqlClient
Public Class MOVI_Ventas_HistorialDeObservaciones
    Dim gid_historial As Integer
    Dim gid_venta As Integer
    Dim gid_subestado As Integer
    Dim gobservaciones As String
    Public Property ID_HISTORIAL()
        Get
            Return gid_historial
        End Get
        Set(ByVal value)
            gid_historial = value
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
    Public Property ID_SUBESTADO()
        Get
            Return gid_subestado
        End Get
        Set(ByVal value)
            gid_subestado = value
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
        Dim cmd As New SqlCommand("INSERT INTO [MOVI_Ventas_HistorialDeObservaciones] (gid_venta, gobservaciones, usuario) VALUES (@id_venta, @observaciones, @usuario)", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@observaciones", SqlDbType.nvarchar, 1000)
        a2.Value = OBSERVACIONES
        Dim a3 As New SqlParameter("@usuario", SqlDbType.nvarchar, 15)
        a3.Value = "LOANBOT "
        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede dar de alta la observación de administración" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en alta")
        End Try
    End Sub
    Public Sub AltaBis(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("INSERT INTO [MOVI_Ventas_HistorialDeObservaciones] (gid_venta, gobservaciones, usuario,gid_subestado) VALUES (@id_venta, @observaciones, @usuario,@id_subestado)", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@observaciones", SqlDbType.NVarChar, 1000)
        a2.Value = OBSERVACIONES
        Dim a3 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a3.Value = "LOANBOT "
        Dim a4 As New SqlParameter("@id_subestado", SqlDbType.Int)
        a4.Value = ID_SUBESTADO

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)
        cmd.Parameters.Add(a4)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede dar de alta la observación de administración" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en alta")
            cnn.Close()
        End Try
    End Sub

End Class