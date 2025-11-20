Imports System.Data.SqlClient

Public Class Auto_Serial_Port_Configer
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Timer1.Enabled = True

        Button1.Enabled = False
        ProgressBar1.Visible = True
        Label1.Visible = True
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        On Error Resume Next

        'If Home.Connection_Status.Text = "Connected" Then

        '    Timer1.Enabled = False

        '    Dim rs As New ADODB.Recordset
        '    Dim sql As String
        '    sql = "select * from Setup"

        '    If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '    rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '    rs.Fields("BaudRate").Value = Home.SerialPort1.BaudRate
        '    rs.Fields("Parity").Value = Home.SerialPort1.Parity
        '    rs.Fields("DataBit").Value = Home.SerialPort1.DataBits
        '    rs.Update()
        '    MsgBox("Auto Configer Complete")
        '    Button1.Enabled = True
        '    ProgressBar1.Visible = False
        '    Label1.Visible = False
        '    Try_No = 0

        '    Exit Sub

        'End If


        If Home.Connection_Status.Text = "Connected" Then

            Timer1.Enabled = False

            con.Open()
            Dim queryString As String = "Update Setup Set [BaudRate]=@brate,[Parity]=@p,[DataBit]=@dbit"
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.Parameters.AddWithValue("@brate", Home.SerialPort1.BaudRate)
            SqlCommand.Parameters.AddWithValue("@p", Home.SerialPort1.Parity)
            SqlCommand.Parameters.AddWithValue("@dbit", Home.SerialPort1.DataBits)
            SqlCommand.ExecuteNonQuery()
            con.Close()
            MsgBox("Auto Configure Complete")
            Button1.Enabled = True
            ProgressBar1.Visible = False
            Label1.Visible = False
            Try_No = 0
            Exit Sub

        End If


        Label1.Text = "Please Wait......" & Try_No
        ProgressBar1.Value = Try_No

        Select Case Try_No


            Case 1
                Home.SerialPort1.BaudRate = 1200
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 2

                Home.SerialPort1.BaudRate = 1200
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 3
                Home.SerialPort1.BaudRate = 1200
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 4
                Home.SerialPort1.BaudRate = 1200
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One





            Case 5
                Home.SerialPort1.BaudRate = 2400
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 6

                Home.SerialPort1.BaudRate = 2400
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 7
                Home.SerialPort1.BaudRate = 2400
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 8
                Home.SerialPort1.BaudRate = 2400
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One


            Case 9
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 10

                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 11
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 12
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One



            Case 13
                Home.SerialPort1.BaudRate = 9600
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 14

                Home.SerialPort1.BaudRate = 9600
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 15
                Home.SerialPort1.BaudRate = 9600
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 16
                Home.SerialPort1.BaudRate = 9600
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 8
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One



            Case 17
                Home.SerialPort1.BaudRate = 1200
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 18

                Home.SerialPort1.BaudRate = 1200
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 19
                Home.SerialPort1.BaudRate = 1200
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 20
                Home.SerialPort1.BaudRate = 1200
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One



            Case 21
                Home.SerialPort1.BaudRate = 2400
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 22

                Home.SerialPort1.BaudRate = 2400
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 23
                Home.SerialPort1.BaudRate = 2400
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 24
                Home.SerialPort1.BaudRate = 2400
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One


            Case 25
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 26

                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 27
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 28
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One


            Case 29
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 30

                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 31
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 32
                Home.SerialPort1.BaudRate = 4800
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One



            Case 33
                Home.SerialPort1.BaudRate = 9600
                Home.SerialPort1.Parity = 0 'Case "None" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 34

                Home.SerialPort1.BaudRate = 9600
                Home.SerialPort1.Parity = 1 'Case "Odd" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One
            Case 35
                Home.SerialPort1.BaudRate = 9600
                Home.SerialPort1.Parity = 2 'Case "Even" :
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One

            Case 36
                Home.SerialPort1.BaudRate = 9600
                Home.SerialPort1.Parity = 3 'Case "Space"
                Home.SerialPort1.DataBits = 7
                Home.SerialPort1.StopBits = IO.Ports.StopBits.One


        End Select








        Try_No = Try_No + 1

        If Try_No = 37 Then
            Timer1.Enabled = False
            MsgBox("Not Found, Please Check Communication Cable ")
            Exit Sub
        End If





    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Auto_Serial_Port_Configer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.Close_btn_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.Close_btn_1
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.Image = My.Resources.Start_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        Button1.Image = My.Resources.Start_1
    End Sub
End Class