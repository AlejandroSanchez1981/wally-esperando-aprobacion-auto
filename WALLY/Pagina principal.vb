Imports System.Data.SqlClient
Imports System.Threading
Imports System.Runtime.InteropServices
Imports System.IO
Public Class Form1

    Dim cnn As New SqlConnection("Data Source=192.168.0.81;Initial Catalog=LOAN; User id=sa; password=M3luv12018")

    Dim obj As HtmlElementCollection
    Dim bcontinuar, bconfirmar As HtmlElement
    Dim meta, esperar, primerchequeo As Boolean

    Dim WithEvents tComenzarACargarPO As New Timers.Timer(1000)

    Dim WithEvents tt As New Timers.Timer(20000)
    Dim WithEvents t10seg As New Timers.Timer(10000)
    Dim WithEvents t20seg As New Timers.Timer(20000)
    Dim WithEvents t3seg As New Timers.Timer(1500)
    Dim WithEvents t40seg As New Timers.Timer(40000)
    Dim WithEvents t90seg As New Timers.Timer(90000)
    Dim WithEvents tiempo As New Timers.Timer(1000)
    Dim WithEvents tiempoCargarArchivos As New Timers.Timer(3000)
    Dim WithEvents tiempoCargarArchivos2 As New Timers.Timer(9000)
    Dim WithEvents tiempoDatosFacturacion As New Timers.Timer(1500)
    Dim WithEvents tiempoEnterFacturacion As New Timers.Timer(1500)
    Dim WithEvents tiempoSimcardFacturacion As New Timers.Timer(1500)

    Dim thr As Thread
    Dim a As New EventArgs
    Dim ds As New DataSet
    Dim inputsrecorridos As Integer

    Dim pepe As String = ""
    Dim URL As String
    Dim datoapasar As String = ""

    Dim w1, w2 As New WebBrowser
    Dim origen As Integer
    Dim cargo As Boolean

    Dim obser As New MOVI_Ventas_HistorialDeObservaciones
    Dim ventas As New MOVI_Ventas
    Dim devoluciones As New MOVI_Ventas_Devoluciones
    Private Declare Auto Function SetProcessWorkingSetSize Lib "kernel32.dll" (ByVal procHandle As IntPtr, ByVal min As Int32, ByVal max As Int32) As Boolean

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        CheckForIllegalCrossThreadCalls = False

        cmbEstado.Items.Add("NO CARGADO")
        cmbEstado.Items.Add("PENDIENTE")
        cmbEstado.Items.Add("PORTADO")
        cmbEstado.SelectedIndex = 0

        btnActualizar_Click(Me, a)

    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click

        Dim cmd1 As New SqlCommand
        cmd1.Connection = cnn

        cmd1.CommandText = "SELECT * FROM RVISTA_MOVI_Ventas_EsperandoAprobacion WHERE [Estado] = '" &
                              cmbEstado.Text & "' ORDER BY Nombre"

        Dim cmd2 As New SqlCommand("SELECT  UPPER(Usuario) as Usuario ,Contraseña  FROM  FVISTA_SIS_MOVI_UsuariosIris", cnn)

        Dim ada1 As New SqlDataAdapter(cmd1)
        Dim ada2 As New SqlDataAdapter(cmd2)
        Dim ada3 As New SqlDataAdapter(cmd2)
        Dim ada4 As New SqlDataAdapter(cmd2)

        ds = New DataSet

        Try
            If Not cnn.State = ConnectionState.Open Then
                cnn.Open()
            End If

            ada1.Fill(ds, "Operaciones")
            ada2.Fill(ds, "UsuariosIrisDigitalizar")
            ada3.Fill(ds, "UsuariosIrisEspAprobacion")
            ada4.Fill(ds, "UsuariosIrisAltas")
            cnn.Close()
        Catch ex As Exception
            MsgBox("No se puede cargar nada", MsgBoxStyle.Critical, "Error en carga")
            cnn.Close()
        End Try

        cmbUsuariosEspAprobacion.DataSource = ds.Tables("UsuariosIrisEspAprobacion")
        cmbUsuariosEspAprobacion.DisplayMember = "Usuario"
        cmbUsuariosEspAprobacion.ValueMember = "Contraseña"

        cmbUsuariosEspAprobacion.SelectedIndex = 0

        DGVEsperandoAprobacion.DataSource = ds.Tables("Operaciones")
        DGVEsperandoAprobacion.ClearSelection()

        If DGVEsperandoAprobacion.RowCount > 0 Then
            btnPreparar.Visible = True
            btnReciclar.Visible = False
            'btnConfirmar.Visible = False
            'btnObservar.Visible = True
            'btnDetener.Visible = True
            btnComenzar.Visible = True
            'btnImprimir.Visible = False
            'btnCambioDeEstado.Visible = True
            'btnCompletarInfo.Visible = False
            'btnOrdenar.Visible = False
            'btnEnviarCorreo.Visible = False
        Else
            btnPreparar.Visible = False
            btnReciclar.Visible = False
            'btnObservar.Visible = False
            'btnConfirmar.Visible = False
            btnComenzar.Visible = False
            'btnDetener.Visible = False
            'btnImprimir.Visible = False
            'btnCambioDeEstado.Visible = False
            'btnCompletarInfo.Visible = False
            'btnOrdenar.Visible = False
            'btnEnviarCorreo.Visible = False
        End If

        GBEsperandoAprobacion.Text = "Registros: " & DGVEsperandoAprobacion.RowCount


    End Sub

    Private Sub btnPreparar_Click(sender As Object, e As EventArgs) Handles btnPreparar.Click
        cnn.Open()

        Me.Tag = MsgBox("¿Seguro desea pasar a pendientes los " & DGVEsperandoAprobacion.SelectedRows.Count & " registros?", MsgBoxStyle.YesNo, "CONFIRMACION")

        If Me.Tag = vbYes Then
            For Each dr As DataGridViewRow In DGVEsperandoAprobacion.SelectedRows
                ventas.ID_VENTA = dr.Cells("ID de venta").Value
                ventas.ESPERANDOAPROBACION = "PENDIENTE"
                ventas.ModificarEsperandoAprobacionPorIDVenta(cnn)
            Next
        End If

        cnn.Close()

    End Sub

    Private Sub btnReciclar_Click(sender As Object, e As EventArgs) Handles btnReciclar.Click

        Dim resultado As String = MsgBox("¿Seguro desea reciclar las operaciones para revisar esperando aprobación seleccionadas?", MsgBoxStyle.YesNo, "CONFIRMACION")

        If resultado = vbYes Then
            cnn.Open()
            For Each dr As DataGridViewRow In DGVEsperandoAprobacion.SelectedRows
                ventas.ID_VENTA = dr.Cells("ID de venta").Value
                ventas.ESPERANDOAPROBACION = "NO CARGADO"
                ventas.ModificarEsperandoAprobacionPorIDVenta(cnn)
            Next
            cnn.Close()
        End If

        btnActualizar_Click(Me, a)

    End Sub

    Private Sub btnComenzar_Click(sender As Object, e As EventArgs) Handles btnComenzar.Click

        thr = New Thread(AddressOf IniciarIrisEnEsperandoAprobacion)
        thr.SetApartmentState(ApartmentState.STA)
        thr.Start()

    End Sub

    Private Sub IniciarIrisEnEsperandoAprobacion()

        Dim Visor As New TextBox
        Visor = txtEsperandoAprobacion

        Dim GB As New GroupBox
        ' GB = GBVisorEsperandoAprobacion

        Try
            w1 = New WebBrowser
            w1.ScriptErrorsSuppressed = True
            w1.Navigate("http://iris.tmoviles.com.ar/workspace/faces/jsf/workspace/workspace.xhtml")
            'w1.Navigate("http://iris.tmoviles.com.ar/workspace/faces/jsf/security/logout.xhtml")

            Visor.Text = Visor.Text & "Iniciando en IRIS."

            'REFRESCAR PAGINA
            meta = False
            GB.Tag = 0
            t40seg.Start()
            tiempo.Start()
            While w1.ReadyState <> WebBrowserReadyState.Complete
                Application.DoEvents()

                If meta = True Then
                    meta = False
                    t40seg.Stop()

                    Visor.Text = "La página de logueo de IRIS demoró mas de 40 segundos en cargar, se intentará loguear nuevamente." & vbCrLf & Visor.Text

                    IniciarIrisEnEsperandoAprobacion()
                    Exit Sub
                End If
            End While
            tiempo.Stop()
            t40seg.Stop()
            meta = False

            If w1.Document.GetElementById("loginForm:workspace_login_user_name") <> Nothing Then
                'SE USA
                w1.Document.GetElementById("loginForm:workspace_login_user_name").SetAttribute("value", cmbUsuariosEspAprobacion.SelectedItem("Usuario").ToString.ToLower.Trim)
                w1.Document.GetElementById("loginForm:workspace_login_password").SetAttribute("value", cmbUsuariosEspAprobacion.SelectedItem("Contraseña").ToString.Trim)
                w1.Document.GetElementById("loginForm:submitbutton").InvokeMember("click")

                'REFRESCAR PAGINA
                meta = False
                GB.Tag = 0
                tiempo.Start()
                t40seg.Start()
                While w1.ReadyState = WebBrowserReadyState.Complete
                    Application.DoEvents()

                    If meta = True Then
                        t40seg.Stop()
                        meta = False

                        Visor.Text = "Se cliqueo para loguearse en IRIS demoró mas de 40 segundos en cargar, se intentará loguear nuevamente." & vbCrLf & Visor.Text
                        IniciarIrisEnEsperandoAprobacion()

                        Exit Sub
                    End If

                End While
                tiempo.Stop()
                t40seg.Stop()

                meta = False

                t40seg.Start()
                GB.Tag = 0
                tiempo.Start()
                While w1.ReadyState <> WebBrowserReadyState.Complete
                    Application.DoEvents()

                    If meta = True Then
                        t40seg.Stop()
                        meta = False

                        Visor.Text = "Se cliqueo para loguearse en IRIS demoró mas de 40 segundos en cargar, se intentará loguear nuevamente." & vbCrLf & Visor.Text
                        IniciarIrisEnEsperandoAprobacion()

                        Exit Sub
                    End If

                End While

                meta = False
                tiempo.Stop()
                GB.Tag = 0
                t40seg.Stop()

                Visor.Text = "Logueo exitoso. Comenzando el proceso." & vbCrLf & Visor.Text
            End If

            w1.Document.GetElementById("portletComponentApplications_menuActionNormalModeApplications__id185_3_applicationLink").InvokeMember("click")

            bcontinuar = w1.Document.GetElementById("executionPanelApplications")

            'RECARGAR PAGINA
            meta = False
            GB.Tag = 0
            tiempo.Start()
            t40seg.Start()
            While bcontinuar.GetAttribute("src") = "http://10.167.46.191:80/workspace/htm/blank.html"

                Application.DoEvents()

                If meta = True Then
                    t40seg.Stop()
                    meta = False

                    Visor.Text = "Se intento cargar la página de búsqueda de PO pero tardo mas de 40 segundos en cargar. Se intentará nuevamente." & vbCrLf & Visor.Text
                    IniciarIrisEnEsperandoAprobacion()

                    Exit Sub
                End If

            End While
            tiempo.Stop()
            t40seg.Stop()
            meta = False

            bcontinuar = w1.Document.GetElementById("executionPanelApplications")
            w1.Navigate("http://iris.tmoviles.com.ar" & bcontinuar.GetAttribute("src"))

            'REFRESCAR PAGINA
            meta = False
            GB.Tag = 0
            tiempo.Start()
            t40seg.Start()
            While w1.ReadyState = WebBrowserReadyState.Complete
                Application.DoEvents()

                If meta = True Then
                    t40seg.Stop()
                    meta = False

                    Visor.Text = "Se intento cargar la página de búsqueda de PO pero tardo mas de 40 segundos en cargar. Se intentará nuevamente." & vbCrLf & Visor.Text
                    IniciarIrisEnEsperandoAprobacion()

                    Exit Sub
                End If

            End While
            tiempo.Stop()
            t40seg.Stop()

            meta = False

            t40seg.Start()
            GB.Tag = 0
            tiempo.Start()
            While w1.ReadyState <> WebBrowserReadyState.Complete
                Application.DoEvents()

                If meta = True Then
                    t40seg.Stop()
                    meta = False

                    Visor.Text = "Se intento cargar la página de búsqueda de PO pero tardo mas de 40 segundos en cargar. Se intentará nuevamente." & vbCrLf & Visor.Text
                    IniciarIrisEnEsperandoAprobacion()

                    Exit Sub
                End If

            End While
            meta = False
            tiempo.Stop()
            GB.Tag = 0
            t40seg.Stop()

            For Each dr As DataGridViewRow In DGVEsperandoAprobacion.Rows
                DGVEsperandoAprobacion.ClearSelection()

                If dr.Cells("Estado").Value = "PENDIENTE" Then
                    Visor.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Comienza la búsqueda" & vbCrLf & Visor.Text
                    dr.Selected = True

                    EsperandoAprobacion(dr, 0)
                End If
            Next

            Visor.Text = "Proceso finalizado" & vbCrLf & Visor.Text

        Catch ex As Exception
            IniciarIrisEnEsperandoAprobacion()
            Exit Sub
        End Try


    End Sub
    Private Sub EsperandoAprobacion(ByVal dr As DataGridViewRow, ByVal intentos As Integer)
        'If intentos > 10 Then
        '    txtVisorEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & "Se intento 10 veces buscar la operación para saber su estado. Se reiniciar el proceso." & vbCrLf & txtVisorEsperandoAprobacion.Text
        '    Exit Sub
        'End If

        Try
            If w1.Document.GetElementById("titulo_text") <> Nothing Then
                Select Case w1.Document.GetElementById("titulo_text").InnerText

                    Case "Consulta de operación listado " 'VUELVO 1 VEZ HACIA LA PAGINA DE BUSCAR PO
                        w1.Document.GetElementById("att$button0").InvokeMember("click")

                        'RECARGAR PAGINA
                        meta = False
                        ' GBVisorEsperandoAprobacion.Tag = 0
                        tiempo.Start()
                        t40seg.Start()
                        While w1.ReadyState = WebBrowserReadyState.Complete
                            Application.DoEvents()

                            If meta = True Then
                                t40seg.Stop()
                                meta = False

                                txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento volver de la pagína de listado de operaciones pero demoro mas de 40 segundos en cargar. Se intentará nuevamente" & vbCrLf & txtEsperandoAprobacion.Text
                                EsperandoAprobacion(dr, intentos + 1)

                                Exit Sub
                            End If

                        End While
                        tiempo.Stop()
                        t40seg.Stop()

                        meta = False

                        t40seg.Start()
                        ' GBVisorEsperandoAprobacion.Tag = 0
                        tiempo.Start()
                        While w1.ReadyState <> WebBrowserReadyState.Complete
                            Application.DoEvents()

                            If meta = True Then
                                t40seg.Stop()
                                meta = False

                                txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento volver de la pagína de listado de operaciones pero demoro mas de 40 segundos en cargar. Se intentará nuevamente" & vbCrLf & txtEsperandoAprobacion.Text
                                EsperandoAprobacion(dr, intentos + 1)

                                Exit Sub
                            End If

                        End While
                        meta = False
                        tiempo.Stop()
                        t40seg.Stop()

                        Threading.Thread.Sleep(3000)

                    Case "Consulta de operación Detalle " 'VUELVO DOS VECES HASTA LA PAGINA DE BUSCAR PO

                        'COMPRUEBA SI ESTOY EN LA MISMA PAGINA QUE LA PO A CHEQUEAR
                        If Replace(w1.Document.GetElementById("nroFormulario_comp").GetAttribute("innerText").ToString, " ", "") = dr.Cells("Nro PO").Value Then

                            'REALIZA LAS OPERACIONES Y TERMINA
                            txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Ingreso al detalle de PO exitoso." & vbCrLf & txtEsperandoAprobacion.Text

                            If w1.Document.GetElementById("att$fechaVCABD") <> Nothing Then

                                If w1.Document.GetElementById("att$fechaVCABD").GetAttribute("value") <> "" Then

                                    If IsDate(CStr(Replace(w1.Document.GetElementById("att$fechaVCABD").GetAttribute("value"), "NON_EDITABLE$", "")).Substring(0, 10)) Then
                                        dr.Cells("Fecha de portabilidad").Value = Format(CDate(CStr(Replace(w1.Document.GetElementById("att$fechaVCABD").GetAttribute("value"), "NON_EDITABLE$", "")).Substring(0, 10)), "dd/MM/yyyy")
                                        dr.Cells("Estado").Value = "PORTADO"

                                        cnn.Open()
                                        '-----------
                                        ventas.ID_VENTA = dr.Cells("ID de venta").Value
                                        ventas.FECHAPORTABILIDAD = dr.Cells("Fecha de portabilidad").Value
                                        ventas.ID_ESTADO = 7
                                        ventas.CargarFechaDePortabilidadPorIDVenta(cnn)

                                        ventas.ESPERANDOAPROBACION = "PORTADO"
                                        ventas.ModificarEsperandoAprobacionPorIDVenta(cnn)

                                        obser.ID_VENTA = dr.Cells("ID de venta").Value
                                        obser.OBSERVACIONES = dr.Cells("Estado").Value & "- " & Today() & " - OPERACION CERRADA"
                                        obser.ID_SUBESTADO = 1034
                                        obser.AltaBis(cnn)

                                        cnn.Close()
                                    End If

                                Else

                                    If w1.Document.GetElementById("lineasRechazoABDT_text").Style = "DISPLAY: none" Then 'COMPRUEBA QUE NO ESTE RECHAZADA
                                        If w1.Document.GetElementById("solucionT_text").Style = "DISPLAY: none" Then 'ESTA CONTROLADA
                                            If w1.Document.GetElementById("descReclamo_comp") = Nothing Then 'NO ESTA RECHAZADA
                                                dr.Cells("Resultado").Value = CStr(w1.Document.GetElementById("estado_comp").GetAttribute("innerText")).ToUpper
                                            Else
                                                dr.Cells("Resultado").Value = CStr(w1.Document.GetElementById("estado_comp").GetAttribute("innerText") & "- " & w1.Document.GetElementById("descReclamo_comp").GetAttribute("innerText") & "- " & w1.Document.GetElementById("comReclamo_comp").GetAttribute("innerText")).ToUpper
                                            End If

                                        Else 'NO TIENE LOS DOCUMENTOS ADJUNTOS
                                            dr.Cells("Resultado").Value = CStr(w1.Document.GetElementById("estado_comp").GetAttribute("innerText")).ToUpper
                                        End If

                                    Else
                                        dr.Cells("Resultado").Value = CStr(w1.Document.GetElementById("estado_comp").GetAttribute("innerText") & "- " & w1.Document.GetElementById("text6_comp").GetAttribute("innerText") & "- " & w1.Document.GetElementById("text7_comp").GetAttribute("innerText")).ToUpper
                                    End If

                                    dr.Cells("Estado").Value = "CONTROLADO"

                                    cnn.Open()

                                    obser.ID_VENTA = dr.Cells("ID de venta").Value
                                    obser.OBSERVACIONES = dr.Cells("Resultado").Value
                                    obser.Alta(cnn)

                                    ventas.ID_VENTA = dr.Cells("ID de venta").Value
                                    ventas.ESPERANDOAPROBACION = "NO CARGADO"
                                    ventas.ModificarEsperandoAprobacionPorIDVenta(cnn)

                                    cnn.Close()

                                End If
                            End If

                            Exit Sub

                        Else

                            w1.Document.GetElementById("att$button0").InvokeMember("click")

                            'RECARGAR PAGINA
                            meta = False
                            '  GBVisorEsperandoAprobacion.Tag = 0
                            tiempo.Start()
                            t40seg.Start()
                            While w1.ReadyState = WebBrowserReadyState.Complete
                                Application.DoEvents()

                                If meta = True Then
                                    t40seg.Stop()
                                    meta = False

                                    txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento volver de la pagína de listado de operaciones pero demoro mas de 40 segundos en cargar. Se intentará nuevamente" & vbCrLf & txtEsperandoAprobacion.Text
                                    EsperandoAprobacion(dr, intentos + 1)

                                    Exit Sub
                                End If

                            End While
                            tiempo.Stop()
                            t40seg.Stop()

                            meta = False

                            t40seg.Start()
                            '  GBVisorEsperandoAprobacion.Tag = 0
                            tiempo.Start()
                            While w1.ReadyState <> WebBrowserReadyState.Complete
                                Application.DoEvents()

                                If meta = True Then
                                    t40seg.Stop()
                                    meta = False

                                    txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento volver de la pagína de listado de operaciones pero demoro mas de 40 segundos en cargar. Se intentará nuevamente" & vbCrLf & txtEsperandoAprobacion.Text
                                    EsperandoAprobacion(dr, intentos + 1)

                                    Exit Sub
                                End If

                            End While
                            meta = False
                            tiempo.Stop()
                            t40seg.Stop()

                            Threading.Thread.Sleep(3000)

                            w1.Document.GetElementById("att$button0").InvokeMember("click")

                            'RECARGAR PAGINA
                            meta = False
                            ' GBVisorEsperandoAprobacion.Tag = 0
                            tiempo.Start()
                            t40seg.Start()
                            While w1.ReadyState = WebBrowserReadyState.Complete
                                Application.DoEvents()

                                If meta = True Then
                                    t40seg.Stop()
                                    meta = False

                                    txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento volver de la pagína de listado de operaciones pero demoro mas de 40 segundos en cargar. Se intentará nuevamente" & vbCrLf & txtEsperandoAprobacion.Text
                                    EsperandoAprobacion(dr, intentos + 1)

                                    Exit Sub
                                End If

                            End While
                            tiempo.Stop()
                            t40seg.Stop()

                            meta = False

                            t40seg.Start()
                            ' GBVisorEsperandoAprobacion.Tag = 0
                            tiempo.Start()
                            While w1.ReadyState <> WebBrowserReadyState.Complete
                                Application.DoEvents()

                                If meta = True Then
                                    t40seg.Stop()
                                    meta = False

                                    txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento volver de la pagína de listado de operaciones pero demoro mas de 40 segundos en cargar. Se intentará nuevamente" & vbCrLf & txtEsperandoAprobacion.Text
                                    EsperandoAprobacion(dr, intentos + 1)

                                    Exit Sub
                                End If

                            End While
                            meta = False
                            tiempo.Stop()
                            t40seg.Stop()

                            Threading.Thread.Sleep(3000)

                        End If
                End Select
            End If


            txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Buscando PO." & vbCrLf & txtEsperandoAprobacion.Text

            w1.Document.GetElementById("att$tipoFormulario").SetAttribute("value", 25)
            w1.Document.GetElementById("att$tipoFormulario").RaiseEvent("onfocus")
            w1.Document.GetElementById("att$tipoFormulario").RaiseEvent("onchange")

            w1.Document.GetElementById("att$nroFormulario").SetAttribute("value", dr.Cells("Nro PO").Value)
            w1.Document.GetElementById("att$nroFormulario").RaiseEvent("onkeypress")
            w1.Document.GetElementById("att$nroFormulario").RaiseEvent("onselect")
            w1.Document.GetElementById("att$nroFormulario").RaiseEvent("onfocus")
            w1.Document.GetElementById("att$nroFormulario").RaiseEvent("onchange")

            w1.Document.GetElementById("att$button6").InvokeMember("click")

            'RECARGAR PAGINA
            meta = False
            ' GBVisorEsperandoAprobacion.Tag = 0
            tiempo.Start()
            t40seg.Start()
            While w1.ReadyState = WebBrowserReadyState.Complete
                Application.DoEvents()

                If meta = True Then
                    t40seg.Stop()
                    meta = False

                    txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento cargar la pagína de búsqueda de PO pero demoro mas de 40 segundos en cargar. Se intentará nuevamente" & vbCrLf & txtEsperandoAprobacion.Text
                    EsperandoAprobacion(dr, intentos + 1)

                    Exit Sub
                End If

            End While
            tiempo.Stop()
            t40seg.Stop()

            meta = False

            t40seg.Start()
            '  GBVisorEsperandoAprobacion.Tag = 0
            tiempo.Start()
            While w1.ReadyState <> WebBrowserReadyState.Complete
                Application.DoEvents()

                If meta = True Then
                    t40seg.Stop()
                    meta = False

                    txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento cargar la pagína de búsqueda de PO pero demoro mas de 40 segundos en cargar. Se intentará nuevamente" & vbCrLf & txtEsperandoAprobacion.Text
                    EsperandoAprobacion(dr, intentos + 1)

                    Exit Sub
                End If

            End While
            meta = False
            tiempo.Stop()
            t40seg.Stop()

            Threading.Thread.Sleep(3000)

            txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Ingresando al detalle de PO." & vbCrLf & txtEsperandoAprobacion.Text

            If w1.Document.GetElementById("text6_comp") <> Nothing Then
                w1.Document.GetElementById("grp$array1$detalle$0").InvokeMember("click")

                'RECARGAR PAGINA
                meta = False
                ' GBVisorEsperandoAprobacion.Tag = 0
                tiempo.Start()
                t40seg.Start()
                While w1.ReadyState = WebBrowserReadyState.Complete
                    Application.DoEvents()

                    If meta = True Then
                        t40seg.Stop()
                        meta = False

                        txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento cargar la pagína del detalle de PO pero demoro mas de 40 segundos en cargar. Se intentará nuevamente." & vbCrLf & txtEsperandoAprobacion.Text
                        EsperandoAprobacion(dr, intentos + 1)

                        Exit Sub
                    End If

                End While
                tiempo.Stop()
                t40seg.Stop()

                meta = False

                t40seg.Start()
                '  GBVisorEsperandoAprobacion.Tag = 0
                tiempo.Start()
                While w1.ReadyState <> WebBrowserReadyState.Complete
                    Application.DoEvents()

                    If meta = True Then
                        t40seg.Stop()
                        meta = False

                        txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Se intento cargar la pagína del detalle de PO pero demoro mas de 40 segundos en cargar. Se intentará nuevamente." & vbCrLf & txtEsperandoAprobacion.Text
                        EsperandoAprobacion(dr, intentos + 1)

                        Exit Sub
                    End If

                End While
                meta = False
                tiempo.Stop()
                t40seg.Stop()

                txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Ingreso al detalle de PO exitoso." & vbCrLf & txtEsperandoAprobacion.Text

                If w1.Document.GetElementById("att$fechaVCABD") <> Nothing Then

                    If w1.Document.GetElementById("att$fechaVCABD").GetAttribute("value") <> "" Then

                        If IsDate(CStr(Replace(w1.Document.GetElementById("att$fechaVCABD").GetAttribute("value"), "NON_EDITABLE$", "")).Substring(0, 10)) Then
                            dr.Cells("Fecha de portabilidad").Value = Format(CDate(CStr(Replace(w1.Document.GetElementById("att$fechaVCABD").GetAttribute("value"), "NON_EDITABLE$", "")).Substring(0, 10)), "dd/MM/yyyy")
                            dr.Cells("Estado").Value = "PORTADO"

                            cnn.Open()
                            '------------------------
                            ventas.ID_VENTA = dr.Cells("ID de venta").Value
                            ventas.FECHAPORTABILIDAD = dr.Cells("Fecha de portabilidad").Value
                            ventas.ID_ESTADO = 7
                            ventas.CargarFechaDePortabilidadPorIDVenta(cnn)

                            ventas.ESPERANDOAPROBACION = "PORTADO"
                            ventas.ModificarEsperandoAprobacionPorIDVenta(cnn)

                            obser.ID_VENTA = dr.Cells("ID de venta").Value
                            obser.OBSERVACIONES = dr.Cells("Estado").Value & "- " & Today() & " - OPERACION CERRADA"
                            obser.ID_SUBESTADO = 1034
                            obser.AltaBis(cnn)

                            cnn.Close()
                        End If

                    Else

                        If w1.Document.GetElementById("lineasRechazoABDT_text").Style = "DISPLAY: none" Then 'COMPRUEBA QUE NO ESTE RECHAZADA
                            If w1.Document.GetElementById("solucionT_text").Style = "DISPLAY: none" Then 'ESTA CONTROLADA
                                If w1.Document.GetElementById("descReclamo_comp") = Nothing Then 'NO ESTA RECHAZADA
                                    dr.Cells("Resultado").Value = CStr(w1.Document.GetElementById("estado_comp").GetAttribute("innerText")).ToUpper
                                Else
                                    dr.Cells("Resultado").Value = CStr(w1.Document.GetElementById("estado_comp").GetAttribute("innerText") & "- " & w1.Document.GetElementById("descReclamo_comp").GetAttribute("innerText") & "- " & w1.Document.GetElementById("comReclamo_comp").GetAttribute("innerText")).ToUpper
                                End If

                            Else 'NO TIENE LOS DOCUMENTOS ADJUNTOS
                                dr.Cells("Resultado").Value = CStr(w1.Document.GetElementById("estado_comp").GetAttribute("innerText")).ToUpper
                            End If

                        Else
                            dr.Cells("Resultado").Value = CStr(w1.Document.GetElementById("estado_comp").GetAttribute("innerText") & "- " & w1.Document.GetElementById("text6_comp").GetAttribute("innerText") & "- " & w1.Document.GetElementById("text7_comp").GetAttribute("innerText")).ToUpper
                        End If

                        dr.Cells("Estado").Value = "CONTROLADO"

                        cnn.Open()

                        If dr.Cells("Resultado").Value.ToString.Contains("RECHAZO DEL ABD") Then

                            obser.ID_VENTA = dr.Cells("ID de venta").Value
                            obser.OBSERVACIONES = dr.Cells("Resultado").Value
                            obser.ID_SUBESTADO = 1049
                            obser.AltaBis(cnn)

                        Else

                            obser.ID_VENTA = dr.Cells("ID de venta").Value
                            obser.OBSERVACIONES = dr.Cells("Resultado").Value
                            obser.Alta(cnn)

                        End If

                        ventas.ID_VENTA = dr.Cells("ID de venta").Value
                        ventas.ESPERANDOAPROBACION = "NO CARGADO"
                        ventas.ModificarEsperandoAprobacionPorIDVenta(cnn)

                        cnn.Close()

                    End If

                End If

            Else
                dr.Cells("Resultado").Value = dr.Cells("Resultado").Value & " - NO SE ENCONTRO EL CAMPO VENTANA DE CAMBIO"

                EsperandoAprobacion(dr, intentos + 1)
                Exit Sub
            End If

            txtEsperandoAprobacion.Text = "ID de venta: " & dr.Cells("ID de venta").Value & " - Gestión de PO exitoso." & vbCrLf & txtEsperandoAprobacion.Text

            Threading.Thread.Sleep(3000)

        Catch ex As Exception
            IniciarIrisEnEsperandoAprobacion()
            Exit Sub
        End Try

    End Sub

End Class
