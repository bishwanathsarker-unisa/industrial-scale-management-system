
Imports System.Net
Imports System.IO.Ports
Imports System.Data.SqlClient

Public Class Home
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Public WithEvents Download As WebClient
    Public Event Connected()
    Public Event Disconnected()
    Dim T As New Threading.Thread(AddressOf PortScan)
    Public ReciveSTR, ReciveLEN, raw As String
    Dim connectedStatus As Boolean
    Public initialised As Boolean
    Public loginpass As Boolean = False


    Sub PortScan()


        'SÔ¬GS¬+0000005ëç


        Do Until EX <> True
            Try

                If SerialPort1.IsOpen = False Then SerialPort1.Open()
                Dim s As String = SerialPort1.ReadLine()

                ReciveLEN = s.Length
                If (s.Length = My.MySettings.Default.RxLength) Then
                    raw = s
                    ReciveSTR = s.Substring(My.MySettings.Default.startIndex, My.MySettings.Default.endIndex)
                    If ReciveSTR.Substring(0, 1) = "+" Then
                        ReciveSTR = ReciveSTR.Substring(1)
                    End If
                    ' Connection_Status.Text = "Connected"
                    ' Connection_Status.BackColor = Color.Lime
                    connectedStatus = True
                End If
                ' Exit Sub
            Catch ex As Exception
                '  MsgBox("Disconnected")
                connectedStatus = False
                ' Connection_Status.Text = "Disconnected"
                ' Connection_Status.BackColor = Color.Red
            End Try

            weight = Val(ReciveSTR)
        Loop
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If SerialPort1.IsOpen Then

            ' Label1.Text = Convert.ToInt16(ReciveSTR)

            Label1.Text = weight
            'Try
            '    SerialPort1.ReadTimeout = 1000
            '    Dim s As String = SerialPort1.ReadLine()


            '    If (s.Length > My.MySettings.Default.endIndex) Then
            '        Label1.Text = s.Substring(My.MySettings.Default.startIndex, My.MySettings.Default.endIndex)
            '        Connection_Status.Text = "Connected"
            '        Connection_Status.BackColor = Color.Lime

            '    End If
            '    Exit Sub
            'Catch ex As Exception
            '    '  MsgBox("Disconnected")

            '    Connection_Status.Text = "Disconnected"
            '    Connection_Status.BackColor = Color.Red
            'End Try



            If connectedStatus = True Then
                Connection_Status.Text = "Connected"
                Connection_Status.BackColor = Color.Lime
            Else
                Connection_Status.Text = "Disconnected"
                Connection_Status.BackColor = Color.Red

            End If


            Exit Sub


            Dim j, k As Object
            Dim Zero As String
            Dim text As New TextBox


            If RX = "" Then GoTo L2


            Dim data As String = RX ' SerialPort1.ReadExisting()

            'If data = Nothing Then
            'weight = "Data Error"
            ' End If

            ' Dim strArr() As String = Data.Split("")


            'SerialPort1.Parity = IO.Ports.Parity.Even
            'SerialPort1.DataBits = 7
            'SerialPort1.StopBits = IO.Ports.StopBits.One
            Dim strArr() As String = data.Split(Chr(3)) 'data.Split(Truck_Scale.My.Settings.Seperation)

            Dim str As String = ""
            Dim byteArray() As Byte

            byteArray = System.Text.ASCIIEncoding.ASCII.GetBytes(RX)

            Dim i As Integer = 0
            Dim uu As Integer

            'TextBox1.Text = strArr.Length

            If strArr.Length = 3 Or strArr.Length > 3 Then

                text.Text = strArr(2)
                uu = Len(text.Text)



                If Len(text.Text) < 11 Then Exit Sub
                If text.Text = "" Then
                    Exit Sub
                End If

                k = strArr(0)



                'If Len(k) = 3 Then
                '  j = Mid(strArr(0), 2, 2)
                'If j = "10" Then
                j = (Mid(text.Text, 1, 8))
                ' weight = Val(Mid(text.Text, 1, 6))

                weight = weight = XK3190_to_Weight(RX)

                Connection_Status.BackColor = Color.Lime
                Connection_Status.ForeColor = Color.Black
                Connection_Status.Text = "Connected"

                If weight = 0 Then
                    GoTo L1
L1:
                End If



                'ElseIf j = "13" Then
                'weight = 0
                ' End If123
            Else
L2:

                Connection_Status.BackColor = Color.Red
                Connection_Status.ForeColor = Color.Black
                Connection_Status.Text = "Disconnected"

                Exit Sub
            End If
        End If
        'End If
        Label1.Text = weight

        RX = ""

    End Sub

    Private Sub Update() 'Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        On Error Resume Next

        Dim j, k As Object
        Dim Zero As String
        Dim text As String
        If SerialPort1.IsOpen Then

            If RX = "" Then GoTo L2
            Dim data As String = RX ' SerialPort1.ReadExisting()           
            Dim strArr() As String = data.Split(",") 'data.Split(Truck_Scale.My.Settings.Seperation)
            Dim str As String = ""
            Dim byteArray() As Byte
            byteArray = System.Text.ASCIIEncoding.ASCII.GetBytes(str)
            Dim i As Integer = 0
            Dim uu As Integer
            If Len(data) >= 11 Then
                text = data ' strArr(2)
                uu = Len(text)
                If Len(text) < 11 Then Exit Sub
                If text = "" Then
                    Exit Sub
                End If
                k = strArr(0)
                j = (Mid(text, 1, 7))
                weight = Val(j)
                RaiseEvent Connected()
                If weight = 0 Then
                    GoTo L1
L1:
                End If

            Else
L2:
                RaiseEvent Disconnected()
                Exit Sub
            End If
        End If
        RX = ""

    End Sub

    Private Sub Recive()
        RX = SerialPort1.ReadLine
        Update()
    End Sub

    Private Sub Connected_Status()
        Connection_Status.BackColor = Color.Lime
        Connection_Status.ForeColor = Color.Black
        Connection_Status.Text = "Connected"
    End Sub
    Private Sub Disconnected_Status()
        Connection_Status.BackColor = Color.Red
        Connection_Status.ForeColor = Color.Black
        Connection_Status.Text = "Disconnected"
    End Sub

    Private Sub port_DataReceived(ByVal sender As Object, ByVal e As SerialDataReceivedEventArgs)
        'If Not comport.IsOpen Then
        '    Return
        'End If

        'If CurrentDataMode = DataMode.Text Then
        '    Dim data As String = comport.ReadExisting()

        '    LogIncoming(LogMsgType.Incoming, data & Convert.ToString(vbLf))
        'Else
        Dim bytes As Integer = SerialPort1.BytesToRead

        Dim buffer As Byte() = New Byte(bytes - 1) {}

        SerialPort1.Read(buffer, 0, bytes)

        Dim we As String = System.Text.ASCIIEncoding.ASCII.GetString(buffer)

        If bytes < 12 Then Exit Sub



        Dim rxd(12) As Byte
        Dim dt(10) As Byte
        Dim i As Integer


        Do Until i = bytes
            If buffer(i) = 2 Then
                For i = 0 To 11
                    rxd(i) = buffer(i)

                Next
                Exit Do
            End If


            i += 1

        Loop


        If rxd.Length > 10 Then
            For i = 1 To 10
                dt(i - 1) = rxd(i)
            Next
        Else
            Exit Sub

        End If





        Dim value As String = System.Text.ASCIIEncoding.ASCII.GetString(dt)

        weight = XK3190_to_Weight(value)
        weightNew = XK3190_to_Weight(value)


    End Sub


    Public Function XK3190_to_Weight(ByVal Str As String) As Integer

        If Len(Str) < 5 Then Exit Function

        Dim s, t As String


        s = (Mid(Str, 2, 8))
        t = (Mid(Str, 2, 7))

        Try
            Return CInt(t)

        Catch ex As Exception

        End Try

    End Function

    Private Sub Form6_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        raw = ""
        'Dim LIC_DATE As Date = Convert.ToDateTime("2021/10/30")

        'If Today.Date >= LIC_DATE Then
        '    MsgBox("Your LICENCE Is Expired !!! Please Contact To IAEC")
        '    EX = False
        '    Application.Exit()
        '    Application.ExitThread()
        '    SerialPort1.Dispose()
        '    Me.Close()
        'End If

        If My.MySettings.Default.newLine = "" Then My.MySettings.Default.newLine = "2"
        If My.MySettings.Default.endIndex = "" Then My.MySettings.Default.endIndex = "5"
        If My.MySettings.Default.startIndex = "" Then My.MySettings.Default.startIndex = "0"
        If My.MySettings.Default.ReportPerPage = 0 Then My.MySettings.Default.ReportPerPage = 1
        If My.MySettings.Default.pass = "" Then My.MySettings.Default.pass = "txy1122"
        My.MySettings.Default.Save()
        initialised = True
        'On Error GoTo LocalError
        'For i As Integer = 0 To _
        'My.Computer.Ports.SerialPortNames.Count(-1)
        '    cbbCOMPorts.Items.Add(
        '       My.Computer.Ports.SerialPortNames(i))
        'Next
        'btnDisconnect.Enabled = False
        'Exit Sub
        'On Error GoTo LocalError



        'Dim sql As Object
        'Dim rs As New ADODB.Recordset

        'sql = "select * from Setup"

        'If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        'rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


        'SerialPort1.BaudRate = rs.Fields("BaudRate").Value
        'Dim ad
        'ad = rs.Fields("Parity").Value

        'Select Case ad
        '    Case "None" : SerialPort1.Parity = 0
        '    Case "Odd" : SerialPort1.Parity = 1
        '    Case "Even" : SerialPort1.Parity = 2
        '    Case "Space" : SerialPort1.Parity = 3
        'End Select

        Dim ad As String
        con.Open()
        Dim sql As String = "Select * From Setup"
        Dim cmd As New SqlCommand(sql, con)
        Dim rd As SqlDataReader = cmd.ExecuteReader
        While rd.Read
            SerialPort1.BaudRate = rd("BaudRate")
            ad = rd("Parity")




            Select Case ad
            Case "None" : SerialPort1.Parity = 0
            Case "Odd" : SerialPort1.Parity = 1
            Case "Even" : SerialPort1.Parity = 2
            Case "Space" : SerialPort1.Parity = 3
        End Select


        Try
            Dim newLine As Char
            Dim newLineInt As Integer = Convert.ToInt16(My.MySettings.Default.newLine)
            'newLine = Chr(Convert.ToInt16(My.MySettings.Default.newLine)).ToString()
            newLine = Chr(newLineInt)
            SerialPort1.NewLine = newLine
        Catch EX As Exception
            SerialPort1.NewLine = My.MySettings.Default.newLine
        End Try

        'SerialPort1.Parity = 2
        'Truck_Scale.My.Settings.BoudRate

        SerialPort1.PortName = rd("Port No")
        Indicator_Model.Text = "Model: " & rd("Model")
        SerialPort1.DataBits = rd("DataBit")
        SerialPort1.ReadTimeout = 1000

        CustomCode = rd("CustomCode")
        End While
        con.Close()

        If SerialPort1.IsOpen Then SerialPort1.Close()
        Try
            SerialPort1.Open()

            '  AddHandler SerialPort1.DataReceived, AddressOf port_DataReceived
            Timer1.Enabled = True
        Catch ex As Exception
            MsgBox(Err.Number & " - " & Err.Description)

            Connection_Status.BackColor = Color.Red
            Connection_Status.ForeColor = Color.Black
            Connection_Status.Text = "Disconnected"
        End Try

        ComSetupOn = False
        Dim a, b As Object



        a = My.Computer.Screen.WorkingArea.Width
        b = My.Computer.Screen.WorkingArea.Height

        Label1.Location = New Point(a / 2 - Label1.Size.Width / 2, b / 8)

        GroupBox4.Location = New Point(a / 2, Label1.Location.Y + Label1.Size.Height + GroupBox4.Size.Height / 2)
        GroupBox1.Location = New Point(Label1.Location.X - GroupBox1.Size.Width / 2, GroupBox4.Location.Y)
        Panel1.Location = New Point(0, b - Panel1.Size.Height + 10)

        'PictureBox1.Location = New Point(a - (PictureBox1.Size.Width) - Label8.Size.Width, b - PictureBox1.Size.Height)
        'PictureBox2.Location = New Point(PictureBox1.Location.X - (PictureBox2.Size.Width), b - PictureBox2.Size.Height)
        'Label8.Location = New Point(a - (Label8.Size.Width), b - Label8.Size.Height / 2 - PictureBox1.Size.Height / 3)
        'Label10.Location = New Point(a - (Label8.Size.Width), b - Label8.Size.Height * 3 / 2 - PictureBox1.Size.Height / 3)
        Timer2.Enabled = True

        If My.Settings.Minimize = 1 Then
            Button1.Location = New Point(a - Button1.Size.Width, 0)
            Button1.Visible = True

        End If
        '
        EX = True
        T.Start()
        Exit Sub
LocalError:
        '
        MsgBox(Err.Number & " - " & Err.Description)
        'Resume Next
    End Sub

    Private Sub Label9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Net_Weight.ShowDialog()
    End Sub

    Private Sub Label6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Weight_History.ShowDialog()
    End Sub

    Private Sub Label6_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs)
        ''Label6.Image = Truck_Scale.My.Resources.Resources.button_0
    End Sub

    Private Sub Label6_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        'Label6.Image = Truck_Scale.My.Resources.Resources.button_1
    End Sub

    Private Sub Label7_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs)
        'Label7.Image = Truck_Scale.My.Resources.Resources.button_01
    End Sub

    Private Sub Label7_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        'Label7.Image = Truck_Scale.My.Resources.Resources.button_11
    End Sub

    Private Sub Label9_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs)
        'Label9.Image = Truck_Scale.My.Resources.Resources.button_02
    End Sub

    Private Sub Label9_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        'Label9.Image = Truck_Scale.My.Resources.Resources.button_12
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        End
    End Sub

    Private Sub Label7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Add_Weight.ShowDialog()
        Add_Weight.Refresh()

    End Sub

    Private Sub DailyReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DailyReportToolStripMenuItem.Click
        Daily_Report.ShowDialog()
    End Sub

    Private Sub MonthlyReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MonthlyReportToolStripMenuItem.Click
        DateToDate.ShowDialog()
    End Sub

    Private Sub AddOperatorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddOperatorToolStripMenuItem.Click
        AddOperator.ShowDialog()
    End Sub

    Private Sub EditOperatorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditOperatorToolStripMenuItem.Click
        Edit_Operator.ShowDialog()
    End Sub

    Private Sub DeleteOperatorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteOperatorToolStripMenuItem.Click
        Delete_Operator.ShowDialog()


    End Sub

    Private Sub DeleteClaintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteClaintToolStripMenuItem.Click
        Delete_Client.ShowDialog()
    End Sub

    Private Sub DeleteRecordToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteRecordToolStripMenuItem.Click
        DeleteRacord.ShowDialog()
    End Sub

    Private Sub AddClaintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddClaintToolStripMenuItem.Click
        Add_Client.ShowDialog()
    End Sub

    Private Sub EditClaintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditClaintToolStripMenuItem.Click
        Client_Edit.ShowDialog()
    End Sub

    Private Sub AddMatrialToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddMatrialToolStripMenuItem.Click
        Add_Material.ShowDialog()
    End Sub

    Private Sub EditMatrialToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditMatrialToolStripMenuItem.Click
        Edit_Material.ShowDialog()
    End Sub

    Private Sub DeleteMatrialToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteMatrialToolStripMenuItem.Click
        Delete_Material.ShowDialog()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
        Add_Weight.ShowDialog()
    End Sub

    Private Sub ExitToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem1.Click

    End Sub

    Private Sub NetWeightToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NetWeightToolStripMenuItem.Click
        Net_Weight.ShowDialog()
    End Sub

    Private Sub WeightReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WeightReportToolStripMenuItem.Click
        Weight_History.ShowDialog()
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        '        On Error GoTo LocalError

        '        Dim sql2 As Object
        '        Dim rs2 As New ADODB.Recordset
        '        sql2 = "select * from weight order by ID"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs2.Open(sql2, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs2.MoveLast()
        '        'Label4.Text = rs2.RecordCount
        '        Label4.Text = rs2.Fields("id").Value
        '        Label5.Text = rs2.Fields("Gross Weight").Value
        '        ' Label8.Text = rs2.Fields("Tare Weight").Value
        '        Label5.Visible = True
        '        'Label6.Visible = True
        '        'UPGRADE_WARNING: Couldn't resolve default property of object Logon_Name. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
        '        Timer2.Enabled = False
        '        Exit Sub
        'LocalError:
        '        'MsgBox(Err.Number & " - " & Err.Description)
        '        Resume Next
        Try
            con.Open()
            Dim sql As String = "select * from weight order by ID"
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            While rd.Read
                Label4.Text = rd("id")
                Label5.Text = rd("Gross Weight")
            End While
            Label5.Visible = True
            Timer2.Enabled = True
            rd.Close()
            con.Close()
            Exit Sub
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


    End Sub

    Private Sub SetupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SetupToolStripMenuItem.Click
        Report_Setup.ShowDialog()
    End Sub

    Private Sub COMSetupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles COMSetupToolStripMenuItem.Click
        'Dim pass As String
        'pass = InputBox("Please Input The Master Password", "Master Password")

        'If pass = My.MySettings.Default.pass Then
        '    COM_SETUP.ShowDialog()

        'Else
        '    MsgBox("Worng Password")
        'End If
        ' Password.ShowDialog()

        Dim p As New Password

        p.ShowDialog()

        If p.passok = True Then
            COM_SETUP.ShowDialog()
        End If

    End Sub

    Private Sub ExitToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem2.Click


        'If Connection_Status.Text = "Connected" Then

        'Else
        '    T.Abort()
        '    While T.IsAlive = True

        '    End While
        '    'Me.Dispose()
        'End If
        EX = False
        Application.Exit()
        Application.ExitThread()

        SerialPort1.Dispose()
        Me.Close()


    End Sub

    Private Sub HelpToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HelpToolStripMenuItem.Click
        Help.ShowDialog()
    End Sub

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        AboutBox1.ShowDialog()
    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub ConfigToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub AutoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AutoToolStripMenuItem.Click

        'Dim pass As String
        'pass = InputBox("Please Input The Master Password", "Master Password")
        'If pass = My.MySettings.Default.pass Then
        '    Auto_Serial_Port_Configer.ShowDialog()

        'Else
        '    MsgBox("Worng Password")
        'End If

        Dim p As New Password

        p.ShowDialog()

        If p.passok = True Then
            Auto_Serial_Port_Configer.ShowDialog()

        End If



    End Sub

    Private Sub CustomReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Customize_Report.ShowDialog()
    End Sub

    'Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    Dim sql3 As Object
    '    Dim sql1 As Object

    '    Dim rs3 As New ADODB.Recordset
    '    Dim rs1 As New ADODB.Recordset


    '    sql3 = "select * from Client order by ID"
    '    sql1 = "select * from Clien"

    '    If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()

    '    rs3.Open(sql3, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
    '    rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

    '    Dim aa As Integer

    '    aa = rs3.RecordCount

    '    Do While Not rs3.EOF
    '        rs1.AddNew()
    '        rs1.Fields("Client Name").Value = rs3.Fields("Client Name").Value
    '        rs1.Fields("Client Code").Value = rs3.Fields("Client Code").Value
    '        rs1.Fields("Client Type").Value = rs3.Fields("Client Type").Value
    '        rs1.Fields("Company Name").Value = rs3.Fields("Company Name").Value
    '        rs1.Fields("Address").Value = rs3.Fields("Address").Value
    '        rs1.Fields("Tele fax E-mail").Value = rs3.Fields("Tele fax E-mail").Value
    '        rs3.MoveNext()
    '    Loop

    '    rs1.Update()

    '    MsgBox("Update OK")

    'End Sub

    Private Sub UpdateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateToolStripMenuItem.Click
        ' On Error GoTo ERR


        'Process.Start("C:\path_to\myapp.exe")
        Process.Start(Application.StartupPath & "\Update.exe")

        Application.Exit()

        Application.ExitThread()
        Exit Sub

        Dim url_txt As String
        Dim url_file As String
        Dim filesavepath As String
        filesavepath = Application.StartupPath
        url_txt = "http://www.automationbd.com/TruckScale/update.txt"
        url_file = "http://www.automationbd.com/TruckScale/Truck Scale.exe"

        Dim request As System.Net.HttpWebRequest = System.Net.HttpWebRequest.Create(url_txt)
        Dim response As System.Net.HttpWebResponse = request.GetResponse

        Dim sr As System.IO.StreamReader = New System.IO.StreamReader(response.GetResponseStream)

        Dim newverson As String = sr.ReadToEnd
        Dim currentverson As String = Application.ProductVersion

        If newverson.Contains(currentverson) Then
            MessageBox.Show("Software is uptodate")
        Else

            MessageBox.Show("New verson Software is avaible, Verson: " & newverson)


            If MsgBox("Are You Want to Update", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "IAEC Soft") = MsgBoxResult.No Then

                Exit Sub
            End If


            Try
                Download = New WebClient
                Download.DownloadFileAsync(New Uri(url_file), filesavepath & "\Truck Scale_.exe")
            Catch ex As Exception
                MsgBox("Error:" & ex.Message)
            End Try

            DownPrograss.ShowDialog()
        End If





    End Sub

    Private Sub Download_DownloadFileCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.AsyncCompletedEventArgs) Handles Download.DownloadFileCompleted


        DownPrograss.Close()
        Application.Restart()
    End Sub

    Private Sub download_prograss(ByVal sender As Object, ByVal e As DownloadProgressChangedEventArgs) Handles Download.DownloadProgressChanged
        Try

            DownPrograss.Label2.Text = "Download :" & e.BytesReceived / 1000 & "KB /" & e.TotalBytesToReceive / 1000 & "KB"
            DownPrograss.ProgressBar1.Value = e.ProgressPercentage

        Catch ex As Exception

        End Try


    End Sub

    Private Sub Connection_Status_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Connection_Status.Click

    End Sub

    Private Sub Home_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        'T.Abort()
        'Me.Dispose()
    End Sub

    Private Sub Home_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        'T.Abort()
        'Me.Dispose()
        'Application.Exit()
    End Sub

    Private Sub CustomReportToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomReportToolStripMenuItem1.Click
        Customize_ReportNew.ShowDialog()
    End Sub

    Private Sub PictureBox3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox3.Click
        Add_Weight.ShowDialog()
        Add_Weight.Refresh()
    End Sub

    Private Sub PictureBox3_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PictureBox3.MouseLeave
        PictureBox3.Image = Truck_Scale.My.Resources.Resources.add_weight_00
    End Sub

    Private Sub PictureBox3_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox3.MouseMove
        PictureBox3.Image = Truck_Scale.My.Resources.Resources.add_weight_11
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Net_Weight.ShowDialog()
    End Sub

    Private Sub PictureBox4_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PictureBox4.MouseLeave
        PictureBox4.Image = Truck_Scale.My.Resources.Resources.net_weight_00
    End Sub

    Private Sub PictureBox4_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox4.MouseMove
        PictureBox4.Image = Truck_Scale.My.Resources.Resources.net_weight_11
    End Sub

    Private Sub PictureBox5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox5.Click
        Weight_History.ShowDialog()
    End Sub

    Private Sub PictureBox5_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PictureBox5.MouseLeave
        PictureBox5.Image = Truck_Scale.My.Resources.Resources.weight_report_00
    End Sub

    Private Sub PictureBox5_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox5.MouseMove
        PictureBox5.Image = Truck_Scale.My.Resources.Resources.weight_report_11
    End Sub

    Private Sub Timer3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer3.Tick
        Datetime.Text = Now.ToString
    End Sub

    Private Sub Datetime_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Datetime.Click

    End Sub

    Private Sub MatrialToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MatrialToolStripMenuItem.Click

    End Sub

    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub

    Private Sub Indicator_Model_Click(sender As Object, e As EventArgs) Handles Indicator_Model.Click

    End Sub

    Private Sub GroupBox4_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox4.Enter

    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub
End Class