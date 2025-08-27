Imports System.Data.SqlClient
Imports System.IO
Public Class InsertarArchivo

    Private memoria As MemoryStream      'Carga/descarga de archivos SQL
    Private archivo As FileStream        'Manejo archivos en memoria
    Private arreglo() As Byte = Nothing  'Array de intercambio

    Public Sub Insertar(ByVal cnn As SqlConnection, ByVal origen As String, ByVal dedonde As String, ByVal id As Integer, ByVal nombre As String, ByVal descripcion As String, ByVal usuario As String)

        Try
            archivo = New FileStream(origen, FileMode.Open, FileAccess.Read)

            ReDim arreglo(archivo.Length)

            archivo.Read(arreglo, 0, archivo.Length)


            Dim cmd As New SqlCommand("INSERT INTO [SIS_ArchivosBBDD_ModelosExcel] (gorigen, gid, gnombre, gdocumento, gdescripcion, usuario, fecha)" & _
            "VALUES (@origen, @id, @nombre, @documento, @descripcion, @usuario, getDate())", cnn)

            Dim aa As New SqlParameter("@origen", SqlDbType.NVarChar, 250)
            aa.Value = dedonde
            Dim bb As New SqlParameter("@id", SqlDbType.Int)
            bb.Value = id
            Dim cc As New SqlParameter("@nombre", SqlDbType.NVarChar, 100)
            cc.Value = nombre
            Dim dd As New SqlParameter("@documento", SqlDbType.Image)
            dd.Value = arreglo
            Dim ee As New SqlParameter("@descripcion", SqlDbType.NVarChar, 100)
            ee.Value = descripcion
            Dim usu As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
            usu.Value = usuario

            cmd.Parameters.Add(aa)
            cmd.Parameters.Add(bb)
            cmd.Parameters.Add(cc)
            cmd.Parameters.Add(dd)
            cmd.Parameters.Add(ee)
            cmd.Parameters.Add(usu)

            Try
                cnn.Open()
                cmd.ExecuteNonQuery()
                cnn.Close()
            Catch ex As Exception
                MsgBox("Error al cargar archivo" & Chr(13) & ex.Message)
            End Try


            archivo.Close()               'cerrar el fstrm
            archivo.Dispose()             'Liberarlo
            MsgBox("El archivo ha sido ingresado correctamente", MsgBoxStyle.OkOnly, "Información")

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try



    End Sub

    Public Sub InsertarAutomatico(ByVal cnn As SqlConnection, ByVal origen As String, ByVal dedonde As String, ByVal id As Integer, ByVal nombre As String, ByVal descripcion As String, ByVal usuario As String)

        Try
            archivo = New FileStream(origen, FileMode.Open, FileAccess.Read)

            ReDim arreglo(archivo.Length)

            archivo.Read(arreglo, 0, archivo.Length)


            Dim cmd As New SqlCommand("INSERT INTO [SIS_ArchivosBBDD_ModelosExcel] (gorigen, gid, gnombre, gdocumento, gdescripcion, usuario, fecha)" & _
            "VALUES (@origen, @id, @nombre, @documento, @descripcion, @usuario, getDate())", cnn)

            Dim aa As New SqlParameter("@origen", SqlDbType.NVarChar, 250)
            aa.Value = dedonde
            Dim bb As New SqlParameter("@id", SqlDbType.Int)
            bb.Value = id
            Dim cc As New SqlParameter("@nombre", SqlDbType.NVarChar, 100)
            cc.Value = nombre
            Dim dd As New SqlParameter("@documento", SqlDbType.Image)
            dd.Value = arreglo
            Dim ee As New SqlParameter("@descripcion", SqlDbType.NVarChar, 100)
            ee.Value = descripcion
            Dim usu As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
            usu.Value = usuario

            cmd.Parameters.Add(aa)
            cmd.Parameters.Add(bb)
            cmd.Parameters.Add(cc)
            cmd.Parameters.Add(dd)
            cmd.Parameters.Add(ee)
            cmd.Parameters.Add(usu)

            Try
                cnn.Open()
                cmd.ExecuteNonQuery()
                cnn.Close()
            Catch ex As Exception
                MsgBox("Error al cargar archivo" & Chr(13) & ex.Message)
            End Try


            archivo.Close()               'cerrar el fstrm
            archivo.Dispose()             'Liberarlo

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try



    End Sub

    Public Function Recuperar(ByVal cnn As SqlConnection, ByVal directorio As String, ByVal id As Integer) As String

        Dim dato As String = ""

        If directorio.Length > 0 Then

            Dim cmd As New SqlCommand("SELECT  gnombre, gdocumento FROM SIS_ArchivosBBDD_ModelosExcel WHERE gid_documento = " & id, cnn)
            Dim ada As New SqlDataAdapter(cmd)
            Dim ds As New DataSet

            Dim nombre As String

            Try
                cnn.Open()
                ada.Fill(ds, "Documento")
                cnn.Close()
            Catch ex As Exception
                MsgBox("No se puede traer el documento" & Chr(13) & ex.Message)
            End Try

            Dim buffer() As Byte

            Try
                buffer = ds.Tables("Documento").Rows(0).Item("gdocumento")
                nombre = ds.Tables("Documento").Rows(0).Item("gnombre")

                archivo = New FileStream(directorio & "\" & nombre, FileMode.Create, FileAccess.Write)
                dato = nombre
                archivo.Write(buffer, 0, buffer.Length)

                archivo.Close()
                archivo.Dispose()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        End If

        Return dato
    End Function

    Public Sub Baja(ByVal cnn As SqlConnection, ByVal actual As Integer, ByVal usuario As String)

        Dim cmd As New SqlCommand("UPDATE [SIS_ArchivosBBDD_ModelosExcel] SET activo = 0, fecha = getDate(), usuario = @usuario WHERE gid_documento = @documento", cnn)

        Dim aa As New SqlParameter("@documento", SqlDbType.Int)
        aa.Value = actual
        Dim usu As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        usu.Value = usuario

        cmd.Parameters.Add(aa)
        cmd.Parameters.Add(usu)

        Try
            cnn.Open()
            cmd.ExecuteNonQuery()
            cnn.Close()
        Catch ex As Exception
            MsgBox("No se puede eliminar el documento del chofer", MsgBoxStyle.Critical, "Error en baja")
        End Try

    End Sub

    Public Sub BajaPorID(ByVal cnn As SqlConnection, ByVal actual As Integer, ByVal origen As String, ByVal usuario As String)

        Dim cmd As New SqlCommand("UPDATE [SIS_ArchivosBBDD_ModelosExcel] SET activo = 0, fecha = getDate(), usuario = @usuario WHERE gid = @id AND gorigen = @origen", cnn)

        Dim aa As New SqlParameter("@id", SqlDbType.Int)
        aa.Value = actual
        Dim bb As New SqlParameter("@origen", SqlDbType.NVarChar)
        bb.Value = origen
        Dim usu As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        usu.Value = usuario

        cmd.Parameters.Add(aa)
        cmd.Parameters.Add(bb)
        cmd.Parameters.Add(usu)

        Try
            cnn.Open()
            cmd.ExecuteNonQuery()
            cnn.Close()
        Catch ex As Exception
            MsgBox("No se puede eliminar los documentos", MsgBoxStyle.Critical, "Error en baja")
        End Try

    End Sub

End Class
