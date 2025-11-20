Imports System.Data.SqlClient

Public Class COM_SETUP
    Private firstload As Boolean
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private Sub COM_SETUP_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'firstload = True
        'Dim rs As New ADODB.Recordset
        'Dim sql As String

        'If Home.initialised = True Then
        '    TextBox1.Text = My.MySettings.Default.newLine
        '    TextBox3.Text = My.MySettings.Default.startIndex
        '    TextBox2.Text = My.MySettings.Default.endIndex
        '    TextBox5.Text = My.MySettings.Default.RxLength

        'End If

        'sql = "select * from Setup"

        'If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        'rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        'ComboBox1.Items.Clear()
        'ComboBox1.Items.Add("2400")
        'ComboBox1.Items.Add("4800")
        'ComboBox1.Items.Add("9600")
        'ComboBox1.Items.Add("19200")

        'ComboBox2.Items.Clear()
        'ComboBox2.Items.Add("None")
        'ComboBox2.Items.Add("Odd")
        'ComboBox2.Items.Add("Even")
        'ComboBox2.Items.Add("Space")

        'ComboBox3.Items.Clear()
        'For i As Integer = 1 To 20
        '    ComboBox3.Items.Add("COM" & i)
        '    'ComboBox3.Items.Add("COM1")
        '    'ComboBox3.Items.Add("COM2")
        '    'ComboBox3.Items.Add("COM3")
        '    'ComboBox3.Items.Add("COM4")
        '    'ComboBox3.Items.Add("COM5")
        '    'ComboBox3.Items.Add("COM6")
        '    'ComboBox3.Items.Add("COM7")
        '    'ComboBox3.Items.Add("COM8")
        '    'ComboBox3.Items.Add("COM9")
        '    'ComboBox3.Items.Add("COM10")
        'Next

        'ComboBox4.Items.Clear()
        'ComboBox4.Items.Add("7")
        'ComboBox4.Items.Add("8")

        'ComboBox5.Items.Clear()
        'ComboBox5.Items.Add("AC9100A+")
        'ComboBox5.Items.Add("P5-S+")
        'ComboBox5.Items.Add("XK3190-A9+")
        ''ComboBox5.Items.Add("D2002E")

        'ComboBox1.Text = rs.Fields("BaudRate").Value
        'ComboBox2.Text = rs.Fields("Parity").Value
        'ComboBox3.Text = rs.Fields("Port No").Value
        'ComboBox4.Text = rs.Fields("DataBit").Value
        'ComboBox5.Text = rs.Fields("Model").Value

        'ComSetupOn = True
        ''  ComboBox1.Text = Truck_Scale.My.Settings.BoudRate
        'Timer1.Interval = 500
        'Timer1.Enabled = True




        firstload = True
        If Home.initialised = True Then
            TextBox1.Text = My.MySettings.Default.newLine
            TextBox3.Text = My.MySettings.Default.startIndex
            TextBox2.Text = My.MySettings.Default.endIndex
            TextBox5.Text = My.MySettings.Default.RxLength
            TextBox7.Text = My.MySettings.Default.StationLocation
            ComboBox6.Text = My.MySettings.Default.StationNumber

        End If

        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("2400")
        ComboBox1.Items.Add("4800")
        ComboBox1.Items.Add("9600")
        ComboBox1.Items.Add("19200")
        ComboBox1.Items.Add("1200")
        ComboBox1.Items.Add("38400")
        ComboBox1.Items.Add("57600")
        ComboBox1.Items.Add("115200")

        ComboBox2.Items.Clear()
        ComboBox2.Items.Add("None")
        ComboBox2.Items.Add("Odd")
        ComboBox2.Items.Add("Even")
        ComboBox2.Items.Add("Space")

        ComboBox6.Items.Clear()
        For i As Integer = 1 To 5
            ComboBox6.Items.Add(i)
        Next



        ComboBox3.Items.Clear()
        For i As Integer = 1 To 20
            ComboBox3.Items.Add("COM" & i)
        Next

        ComboBox4.Items.Clear()
        ComboBox4.Items.Add("7")
        ComboBox4.Items.Add("8")

        ComboBox5.Items.Clear()
        ComboBox5.Items.Add("AC9100A+")
        ComboBox5.Items.Add("P5-S+")
        ComboBox5.Items.Add("XK3190-A9+")


        Try
            con.Open()
            Dim sql As String = "Select * From Setup"
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader

            While rd.Read
                ComboBox1.Text = rd("BaudRate")
                ComboBox2.Text = rd("Parity")
                ComboBox3.Text = rd("Port No")
                ComboBox4.Text = rd("DataBit")
                ComboBox5.Text = rd("Model")
                'ComboBox6.Text = rd("StationNo")
            End While
            rd.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


        ComSetupOn = True
        ''  ComboBox1.Text = Truck_Scale.My.Settings.BoudRate
        Timer1.Interval = 500
        Timer1.Enabled = True



    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'On Error Resume Next

        'Dim rs As New ADODB.Recordset
        'Dim sql As String

        'My.MySettings.Default.newLine = TextBox1.Text
        'My.MySettings.Default.startIndex = TextBox3.Text
        'My.MySettings.Default.endIndex = TextBox2.Text

        'My.MySettings.Default.RxLength = TextBox5.Text
        'My.MySettings.Default.Save()



        'sql = "select * from Setup"

        'If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        'rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        'rs.Fields("BaudRate").Value = ComboBox1.Text
        'rs.Fields("Parity").Value = ComboBox2.Text
        'rs.Fields("Port No").Value = ComboBox3.Text
        'rs.Fields("DataBit").Value = ComboBox4.Text
        'rs.Fields("Model").Value = ComboBox5.Text


        'rs.Update()


        'Home.SerialPort1.BaudRate = rs.Fields("BaudRate").Value
        'Dim ad
        'ad = rs.Fields("Parity").Value

        'Select Case ad
        '    Case "None" : Home.SerialPort1.Parity = 0
        '    Case "Odd" : Home.SerialPort1.Parity = 1
        '    Case "Even" : Home.SerialPort1.Parity = 2
        '    Case "Space" : Home.SerialPort1.Parity = 3

        'End Select

        'Home.SerialPort1.PortName = rs.Fields("Port No").Value
        'Home.Indicator_Model.Text = "Model: " & rs.Fields("Model").Value
        'Home.SerialPort1.DataBits = rs.Fields("DataBit").Value
        'Home.SerialPort1.StopBits = IO.Ports.StopBits.One

        'MsgBox("Save Complete")
        'Me.Close()



        My.MySettings.Default.newLine = TextBox1.Text
        My.MySettings.Default.startIndex = TextBox3.Text
        My.MySettings.Default.endIndex = TextBox2.Text
        My.MySettings.Default.RxLength = TextBox5.Text
        My.MySettings.Default.StationLocation = TextBox7.Text
        My.MySettings.Default.StationNumber = ComboBox6.Text
        My.MySettings.Default.Save()

        Try
            con.Open()
            Dim queryString As String = "Update Setup Set [Model]=@model,[BaudRate]=@brate,[Parity]=@p,[Port No]=@pno,[DataBit]=@dbit"
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.Parameters.AddWithValue("@model", ComboBox5.Text)
            SqlCommand.Parameters.AddWithValue("@brate", ComboBox1.Text)
            SqlCommand.Parameters.AddWithValue("@p", ComboBox2.Text)
            SqlCommand.Parameters.AddWithValue("@pno", ComboBox3.Text)
            SqlCommand.Parameters.AddWithValue("@dbit", ComboBox4.Text)
            SqlCommand.ExecuteNonQuery()
            con.Close()

            Home.SerialPort1.BaudRate = ComboBox1.Text
            Dim ad As String = ComboBox2.Text
            Select Case ad
                Case "None" : Home.SerialPort1.Parity = 0
                Case "Odd" : Home.SerialPort1.Parity = 1
                Case "Even" : Home.SerialPort1.Parity = 2
                Case "Space" : Home.SerialPort1.Parity = 3
            End Select

            If Home.SerialPort1.IsOpen Then Home.SerialPort1.Close()
            Home.SerialPort1.PortName = ComboBox3.Text
            Home.Indicator_Model.Text = ComboBox5.Text
            Home.SerialPort1.DataBits = ComboBox4.Text
            Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            MsgBox("Save Complete")

            'Try
            '    Home.SerialPort1.Open()

            '    '  AddHandler SerialPort1.DataReceived, AddressOf port_DataReceived
            '    Timer1.Enabled = True
            'Catch ex As Exception
            '    MsgBox(Err.Number & " - " & Err.Description)

            '    Home.Connection_Status.BackColor = Color.Red
            '    Home.Connection_Status.ForeColor = Color.Black
            '    Home.Connection_Status.Text = "Disconnected"
            'End Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim st, len As Integer
        st = My.MySettings.Default.startIndex
        len = My.MySettings.Default.endIndex
        Try

            Dim s As String = Home.raw '= Home.SerialPort1.ReadLine()

            If (s.Length > st + len) Then

                TextBox4.Text = s
                TextBox6.Text = s.Substring(st, len)

                If TextBox6.Text.Substring(0, 1) = "+" Then
                    TextBox6.Text = TextBox6.Text.Substring(1)
                End If
            End If
        Catch ex As Exception
            'MsgBox(ex.ToString())
            'Me.Close()
        End Try
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim st, len, rx As Integer
        st = TextBox3.Text
        len = TextBox2.Text
        rx = TextBox5.Text
        If len > rx - st Then
            MsgBox("sub string Length  overflow ")
        Else
            My.MySettings.Default.newLine = TextBox1.Text
            My.MySettings.Default.startIndex = TextBox3.Text
            My.MySettings.Default.endIndex = TextBox2.Text
            My.MySettings.Default.RxLength = TextBox5.Text
            My.MySettings.Default.Save()
        End If

    End Sub

    Private Sub COM_SETUP_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        Timer1.Enabled = False
    End Sub

    Private Sub ComboBox5_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox5.SelectedIndexChanged
        If firstload = False Then
            If ComboBox5.Text = "P5-S+" Then
                ComboBox1.Text = "9600"
                ComboBox2.Text = "Even"
                ComboBox4.Text = "7"
                TextBox1.Text = "10"
                TextBox3.Text = "6"
                TextBox5.Text = "17"
                TextBox2.Text = "8"
            ElseIf ComboBox5.Text = "XK3190-A9+" Then
                ComboBox1.Text = "9600"
                ComboBox2.Text = "None"
                ComboBox4.Text = "8"
                TextBox1.Text = "02"
                TextBox3.Text = "0"
                TextBox5.Text = "11"
                TextBox2.Text = "7"
            ElseIf ComboBox5.Text = "AC9100A+" Then
                ComboBox1.Text = "9600"
                ComboBox2.Text = "Even"
                ComboBox4.Text = "7"
                TextBox1.Text = "10"
                TextBox3.Text = "6"
                TextBox5.Text = "11"
                TextBox2.Text = "8"
            End If
        Else
            firstload = False
        End If
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.Image = My.Resources.Save_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        Button1.Image = My.Resources.Save__1
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.Close_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.Close_1
    End Sub
End Class