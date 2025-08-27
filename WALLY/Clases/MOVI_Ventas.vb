Imports System.Data.SqlClient
Public Class MOVI_Ventas
    Dim gid_venta As Integer
    Dim gid_estado As Integer
    Dim gdocumento As String
    Dim gsds As String
    Dim gpo As String
    Dim gimei As String
    Dim gsimcard As String
    Dim gfechaportabilidad As String
    Dim gfechacarga As String
    Dim gfactura As String
    Dim gnumerocuenta As String
    Dim gnumerocliente As String
    Dim gcontrolcredito As String
    Dim genviopin As String
    Dim gcargapo As String
    Dim gclienteencaddis As String
    Dim gfacturacionsimcard As String
    Dim gplanilladealta As String
    Dim gcargacaddis As String
    Dim gordencarga As Integer
    Dim gbusquedadealtaam As String
    Dim gdigitalizareniris As String
    Dim gesperandoaprobacion As String
    Dim gultimocontrolesperandoaprobacion As String
    Dim gsdseliminada As Boolean

    Public Property CONTROLCREDITO()
        Get
            Return gcontrolcredito
        End Get
        Set(ByVal value)
            gcontrolcredito = value
        End Set
    End Property
    Public Property ENVIOPIN()
        Get
            Return genviopin
        End Get
        Set(ByVal value)
            genviopin = value
        End Set
    End Property
    Public Property FACTURACIONSIMCARD()
        Get
            Return gfacturacionsimcard
        End Get
        Set(ByVal value)
            gfacturacionsimcard = value
        End Set
    End Property
    Public Property CLIENTEENCADDIS()
        Get
            Return gclienteencaddis
        End Get
        Set(ByVal value)
            gclienteencaddis = value
        End Set
    End Property

    Public Property ORDENCARGA()
        Get
            Return gordencarga
        End Get
        Set(ByVal value)
            gordencarga = value
        End Set
    End Property
    Public Property PLANILLADEALTA()
        Get
            Return gplanilladealta
        End Get
        Set(ByVal value)
            gplanilladealta = value
        End Set
    End Property

    Public Property BUSQUEDADEALTAAM()
        Get
            Return gbusquedadealtaam
        End Get
        Set(ByVal value)
            gbusquedadealtaam = value
        End Set
    End Property

    Public Property CARGACADDIS()
        Get
            Return gcargacaddis
        End Get
        Set(ByVal value)
            gcargacaddis = value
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
    Public Property ID_ESTADO()
        Get
            Return gid_estado
        End Get
        Set(ByVal value)
            gid_estado = value
        End Set
    End Property
    Public Property DOCUMENTO()
        Get
            Return gdocumento
        End Get
        Set(ByVal value)
            gdocumento = value
        End Set
    End Property
    Public Property SDS()
        Get
            Return gsds
        End Get
        Set(ByVal value)
            gsds = value
        End Set
    End Property
    Public Property PO()
        Get
            Return gpo
        End Get
        Set(ByVal value)
            gpo = value
        End Set
    End Property
    Public Property IMEI()
        Get
            Return gimei
        End Get
        Set(ByVal value)
            gimei = value
        End Set
    End Property
    Public Property SIMCARD()
        Get
            Return gsimcard
        End Get
        Set(ByVal value)
            gsimcard = value
        End Set
    End Property
    Public Property FECHAPORTABILIDAD()
        Get
            Return gfechaportabilidad
        End Get
        Set(ByVal value)
            gfechaportabilidad = value
        End Set
    End Property
    Public Property FECHACARGA()
        Get
            Return gfechacarga
        End Get
        Set(ByVal value)
            gfechacarga = value
        End Set
    End Property
    Public Property FACTURA()
        Get
            Return gfactura
        End Get
        Set(ByVal value)
            gfactura = value
        End Set
    End Property
    Public Property NUMEROCUENTA()
        Get
            Return gnumerocuenta
        End Get
        Set(ByVal value)
            gnumerocuenta = value
        End Set
    End Property
    Public Property NUMEROCLIENTE()
        Get
            Return gnumerocliente
        End Get
        Set(ByVal value)
            gnumerocliente = value
        End Set
    End Property
    Public Property CARGAPO()
        Get
            Return gcargapo
        End Get
        Set(ByVal value)
            gcargapo = value
        End Set
    End Property
    Public Property DIGITALIZARENIRIS()
        Get
            Return gdigitalizareniris
        End Get
        Set(ByVal value)
            gdigitalizareniris = value
        End Set
    End Property
    Public Property ESPERANDOAPROBACION()
        Get
            Return gesperandoaprobacion
        End Get
        Set(ByVal value)
            gesperandoaprobacion = value
        End Set
    End Property
    Public Property ULTIMOCONTROLESPERANDOAPROBACION()
        Get
            Return gultimocontrolesperandoaprobacion
        End Get
        Set(ByVal value)
            gultimocontrolesperandoaprobacion = value
        End Set
    End Property
    Public Property SDSELIMINADA()
        Get
            Return gsdseliminada
        End Get
        Set(ByVal value)
            gsdseliminada = value
        End Set
    End Property
    Public Sub CambiarEstadoPorID(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gid_estado = @id_estado, fecha = getDate(), usuario = @usuario WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a2.Value = "LOANBOT"
        Dim a3 As New SqlParameter("@id_estado", SqlDbType.Int)
        a3.Value = ID_ESTADO

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede cambiar de estado la venta Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en cambio de estado")
        End Try
    End Sub

    Public Sub Modificar(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gcontrolcredito = @controlcredito, genviopin = @enviopin, gcargapo = @cargapo, gfacturacionsimcard = @facturacionsimcard, gcargacaddis = @cargacaddis, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.int)
        a1.Value = ID_VENTA
        Dim a54 As New SqlParameter("@controlcredito", SqlDbType.NVarChar, 10)
        a54.Value = CONTROLCREDITO
        Dim a55 As New SqlParameter("@enviopin", SqlDbType.nvarchar, 50)
        a55.Value = ENVIOPIN
        Dim a56 As New SqlParameter("@cargapo", SqlDbType.nvarchar, 50)
        a56.Value = CARGAPO
        Dim a57 As New SqlParameter("@facturacionsimcard", SqlDbType.nvarchar, 50)
        a57.Value = FACTURACIONSIMCARD
        Dim a58 As New SqlParameter("@cargacaddis", SqlDbType.nvarchar, 50)
        a58.Value = CARGACADDIS
        Dim a59 As New SqlParameter("@usuario", SqlDbType.nvarchar, 15)
        a59.Value = ""

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a54)
        cmd.Parameters.Add(a55)
        cmd.Parameters.Add(a56)
        cmd.Parameters.Add(a57)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cnn.Open()
            cmd.ExecuteNonQuery()
            cnn.Close()
        Catch ex As Exception
            MsgBox("No se puede modificar la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
            cnn.Close()
        End Try
    End Sub

    Public Sub CargarPOPorID(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET  gpo = @po, gcargapo = @cargapo, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a41 As New SqlParameter("@po", SqlDbType.NVarChar, 50)
        a41.Value = PO
        Dim a56 As New SqlParameter("@cargapo", SqlDbType.NVarChar, 50)
        a56.Value = CARGAPO
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOANBOT"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a41)
        cmd.Parameters.Add(a56)
        cmd.Parameters.Add(a59)

        Try
            cnn.Open()
            cmd.ExecuteNonQuery()
            cnn.Close()
        Catch ex As Exception
            MsgBox("No se puede modificar LA VENTa" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
            cnn.Close()
        End Try
    End Sub
    Public Sub CargarNroFacturaPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gfactura = @factura, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@factura", SqlDbType.NVarChar, 50)
        a2.Value = FACTURA
        Dim a3 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a3.Value = "LOANBOT"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el nro de factura de la venta Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub CargarSDSPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gsds = @sds, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@sds", SqlDbType.NVarChar, 50)
        a2.Value = SDS
        Dim a3 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a3.Value = "LOANBOT"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el nro de factura de la venta Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub CargarNumeroDeCuentaYNumeroDeClientePorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gnumerocuenta = @numerocuenta, gnumerocliente = @numerocliente, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@numerocuenta", SqlDbType.NVarChar, 50)
        a2.Value = NUMEROCUENTA
        Dim a3 As New SqlParameter("@numerocliente", SqlDbType.NVarChar, 50)
        a3.Value = NUMEROCLIENTE
        Dim a4 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a4.Value = "LOANBOT"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)
        cmd.Parameters.Add(a4)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el nro de factura de la venta Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub CargarFechaDePortabilidadPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gfechaportabilidad = @fechaportabilidad, gid_estado = @id_estado, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@fechaportabilidad", SqlDbType.Date)
        a2.Value = FECHAPORTABILIDAD
        Dim a3 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a3.Value = "LOANBOT"
        Dim a4 As New SqlParameter("@id_estado", SqlDbType.Int)
        a4.Value = ID_ESTADO

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)
        cmd.Parameters.Add(a4)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el nro de factura de la venta Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub

    Public Sub ModificarControlCreditoPorDocumento(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gcontrolcredito = @controlcredito, usuario = @usuario, fecha = getDate() WHERE gdocumento = @documento", cnn)

        Dim a1 As New SqlParameter("@controlcredito", SqlDbType.NVarChar, 50)
        a1.Value = CONTROLCREDITO
        Dim a58 As New SqlParameter("@documento", SqlDbType.NVarChar, 50)
        a58.Value = DOCUMENTO
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el control de credito de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarCargaDePOPorIDDeVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gcargapo = @cargapo, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@cargapo", SqlDbType.NVarChar, 50)
        a58.Value = CARGAPO
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar la carga de po de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarClienteEnCaddisPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gclienteencaddis = @clienteencaddis, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@clienteencaddis", SqlDbType.NVarChar, 50)
        a58.Value = CLIENTEENCADDIS
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar la carga del cliente en Caddis de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarFacturacionDeSimcardPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gfacturacionsimcard = @facturacionsimcard, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@facturacionsimcard", SqlDbType.NVarChar, 50)
        a58.Value = FACTURACIONSIMCARD
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar la carga de po de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarPlanillaDeAltaPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gplanilladealta = @planilladealta, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@planilladealta", SqlDbType.NVarChar, 50)
        a58.Value = PLANILLADEALTA
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar la planilla de alta de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarBusquedaDeAltaAMPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gbusquedadealtaam = @busquedadealtaam, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@busquedadealtaam", SqlDbType.NVarChar, 50)
        a58.Value = busquedadealtaam
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el estado de la búsqueda de alta AM de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarDigitalizarEnIrisPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gdigitalizareniris = @digitalizareniris, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@digitalizareniris", SqlDbType.NVarChar, 50)
        a58.Value = DIGITALIZARENIRIS
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el estado de la búsqueda de alta AM de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarEsperandoAprobacionPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gesperandoaprobacion = @esperandoaprobacion, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@esperandoaprobacion", SqlDbType.NVarChar, 50)
        a58.Value = ESPERANDOAPROBACION
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el estado de esperando aprobación de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarCargaEnCaddisPorIDVEnta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gcargacaddis = @cargacaddis, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@cargacaddis", SqlDbType.NVarChar, 50)
        a58.Value = CARGACADDIS
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub

    Public Sub ModificarOrdenCargaPorIDVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gordencarga = @ordencarga, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a58 As New SqlParameter("@ordencarga", SqlDbType.Int)
        a58.Value = ORDENCARGA
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar la planilla de alta de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub
    Public Sub ModificarNumeroDePOPorIDDeVenta(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gpo = @po, gfechacarga = @fechacarga, usuario = @usuario, fecha = getDate() WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a57 As New SqlParameter("@fechacarga", SqlDbType.Date)
        a57.Value = FECHACARGA
        Dim a58 As New SqlParameter("@po", SqlDbType.NVarChar, 50)
        a58.Value = PO
        Dim a59 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a59.Value = "LOAN"

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a57)
        cmd.Parameters.Add(a58)
        cmd.Parameters.Add(a59)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede modificar el número de po de la venta de Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en modificación")
        End Try
    End Sub

    Public Sub CambiarEstadoSdsEliminadaPorID(ByVal cnn As SqlConnection)
        Dim cmd As New SqlCommand("UPDATE [MOVI_Ventas] SET gsdseliminada = @sdseliminada, fecha = getDate(), usuario = @usuario WHERE gid_venta = @id_venta", cnn)

        Dim a1 As New SqlParameter("@id_venta", SqlDbType.Int)
        a1.Value = ID_VENTA
        Dim a2 As New SqlParameter("@usuario", SqlDbType.NVarChar, 15)
        a2.Value = "LOANBOT"
        Dim a3 As New SqlParameter("@sdseliminada", SqlDbType.Bit)
        a3.Value = SDSELIMINADA

        cmd.Parameters.Add(a1)
        cmd.Parameters.Add(a2)
        cmd.Parameters.Add(a3)

        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox("No se puede cambiar de estado del alta la venta Movistar" & Chr(13) & ex.Message, MsgBoxStyle.Exclamation, "Error en cambio de estado")
        End Try
    End Sub
End Class