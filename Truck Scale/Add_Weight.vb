Imports System.Data.SqlClient

Public Class Add_Weight
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private con1 As New SqlConnection(conStr)
    Private con2 As New SqlConnection(conStr)
    Dim Wid As Integer
    Private firstload As Boolean

    Private Sub Form12_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Leave

    End Sub

    Private Sub Form12_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        On Error GoTo LocalError

        '        Dim sql2 As Object
        '        Dim sql1 As Object
        '        Dim sql As Object
        '        Dim sql3 As Object
        '        Dim sql4 As Object

        '        Dim rs As New ADODB.Recordset
        '        Dim rs1 As New ADODB.Recordset
        '        Dim rs2 As New ADODB.Recordset
        '        Dim rs3 As New ADODB.Recordset
        '        Dim rs4 As New ADODB.Recordset

        '        sql = "select * from [weight type] order by ID "
        '        sql1 = "select * from matrial  "
        '        'sql2 = "select * from weight "
        '        sql2 = "select * from weight order by ID"
        '        sql3 = "select * from Client order by [Client Code]"
        '        sql4 = "select * from [Client Type]"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs2.Open(sql2, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs3.Open(sql3, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs4.Open(sql4, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        ComboBox1.Items.Clear()
        '        ComboBox2.Items.Clear()
        '        ComboBox3.Items.Clear()
        '        ComboBox4.Items.Clear()
        '        ComboBox5.Items.Clear()
        '        ComboBox6.Items.Clear()
        '        ' DataCombo2.RowSource = rs
        '        'DataCombo2.ListField = "type"
        '        rs.MoveFirst()
        '        Do While Not rs.EOF

        '            ComboBox1.Items.Add(rs.Fields("type").Value)
        '            rs.MoveNext()
        '        Loop

        '        'DataCombo3.RowSource = rs1
        '        ' DataCombo3.ListField = "Matrial id"


        '        rs1.MoveFirst()
        '        Do While Not rs1.EOF
        '            ComboBox6.Items.Add(rs1.Fields("matrial name").Value)
        '            ComboBox2.Items.Add(rs1.Fields("id").Value)

        '            rs1.MoveNext()
        '        Loop
        '        ComboBox2.Sorted = True

        '        'DataCombo4.RowSource = rs3
        '        'DataCombo4.ListField = "Client Code"
        '        If CustomCode = True Then
        '            rs3.MoveFirst()
        '            Do While Not rs3.EOF

        '                ComboBox3.Items.Add(rs3.Fields("Client Code").Value)

        '                rs3.MoveNext()
        '            Loop

        '        Else
        '            rs3.MoveFirst()
        '            Do While Not rs3.EOF

        '                ComboBox3.Items.Add(rs3.Fields("ID").Value)
        '                rs3.MoveNext()
        '            Loop
        '        End If
        '        ComboBox3.Sorted = True

        '        rs3.MoveFirst()
        '        Do While Not rs3.EOF

        '            ComboBox5.Items.Add(rs3.Fields("Client Name").Value)
        '            rs3.MoveNext()
        '        Loop


        '        'DataCombo1.RowSource = rs4
        '        'DataCombo1.ListField = "type"
        '        rs4.MoveFirst()
        '        Do While Not rs4.EOF

        '            ComboBox4.Items.Add(rs4.Fields("type").Value)
        '            rs4.MoveNext()
        '        Loop
        '        Text1.Text = 0
        '        Text2.Text = ""
        '        Text3.Text = ""
        '        Text4.Text = ""
        '        Text5.Text = ""
        '        Text6.Text = ""
        '        Text7.Text = ""
        '        TextBox1.Text = "0"
        '        ComboBox1.Text = ""
        '        ComboBox2.Text = ""
        '        ComboBox3.Text = ""
        '        ComboBox4.Text = ""
        '        ComboBox5.Text = ""

        '        ComboBox6.Text = ""

        '        Label25.Text = ""


        '        Button1.Enabled = True


        '        rs2.MoveLast()
        '        Label35.Text = CStr(rs2.Fields("id").Value + 1)
        '        'UPGRADE_WARNING: Couldn't resolve default property of object Logon_Name. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
        '        Label4.Text = Logon_Name
        '        ComboBox5.Select()
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)



        ComboBox1.Items.Clear()
        ComboBox2.Items.Clear()
        ComboBox3.Items.Clear()
        ComboBox4.Items.Clear()
        ComboBox5.Items.Clear()
        ComboBox6.Items.Clear()
        TextBox1.Text = ""
        Text1.Text = ""
        Text2.Text = ""
        Text3.Text = ""
        Text4.Text = ""
        Text5.Text = ""
        Text6.Text = ""
        Text7.Text = ""
        Timer1.Enabled = True


        firstload = True
        If Home.initialised = True Then
            Label23.Text = My.MySettings.Default.StationLocation
            Label7.Text = My.MySettings.Default.StationNumber
        End If


        Try
            con.Open()
            Dim sql1 As String = "Select [Matrial Name],ID from [Matrial] ORDER BY [Matrial Name]"
            Dim cmd1 As New SqlCommand(sql1, con)
            Dim rd1 As SqlDataReader = cmd1.ExecuteReader
            ComboBox1.Items.Clear()
            ComboBox2.Items.Clear()
            While rd1.Read
                ComboBox6.Items.Add(rd1(0))
                ComboBox2.Items.Add(rd1(1))
            End While
            rd1.Close()


            Dim sql2 As String = "Select [Client Name],[Client Code] from Client"
            Dim cmd2 As New SqlCommand(sql2, con)
            Dim rd2 As SqlDataReader = cmd2.ExecuteReader
            While rd2.Read
                ComboBox5.Items.Add(rd2(0))
                ComboBox3.Items.Add(rd2(1))
            End While
            rd2.Close()

            Dim sql3 As String = "Select Type from [Client Type]"
            Dim cmd3 As New SqlCommand(sql3, con)
            Dim rd3 As SqlDataReader = cmd3.ExecuteReader
            While rd3.Read
                ComboBox4.Items.Add(rd3(0))
            End While
            rd3.Close()

            Dim sql4 As String = "Select Type from [Weight Type]"
            Dim cmd4 As New SqlCommand(sql4, con)
            Dim rd4 As SqlDataReader = cmd4.ExecuteReader
            While rd4.Read
                ComboBox1.Items.Add(rd4(0))
            End While
            rd4.Close()

            Dim sql5 As String = "Select ID from [Weight] order by ID"
            Dim cmd5 As New SqlCommand(sql5, con)
            Dim rd5 As SqlDataReader = cmd5.ExecuteReader
            While rd5.Read
                Label35.Text = rd5(0) + 1
            End While
            rd5.Close()

            con.Close()

            Text1.Text = "0"
            TextBox1.Text = "0"
            'Label3.Text = TimeOfDay
            'Label31.Text = Today.Day & "/" & Today.Month & "/" & Today.Year
            'Label25.Text = Label33.Text
            Label4.Text = Logon.ComboBox1.Text
            ComboBox5.Select()

            Exit Sub
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub ComboBox2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox2.KeyPress

        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then
            On Error GoTo LocalError
            Dim sql As String

            'Set rs = New ADODB.Recordset
            Dim rs As New ADODB.Recordset

            'center
            'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
            sql = "select * from Matrial where [ID]= '" & ComboBox2.Text & "'"

            If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
            rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ComboBox6.Text = rs.Fields("Matrial Name").Value
            Text1.Select()
        End If
        'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox2.SelectedIndexChanged
        con1.Open()
        Dim queryString As String = "select [Matrial Name] from Matrial where ID='" & ComboBox2.Text & "'"
        Dim SqlCommand As New SqlCommand(queryString, con1)
        Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
        While rdr.Read
            ComboBox6.Text = rdr(0)

        End While
        rdr.Close()
        con1.Close()


    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        ComboBox1.Text = String.Empty
        ComboBox2.Text = String.Empty
        ComboBox3.Text = String.Empty
        ComboBox4.Text = String.Empty
        ComboBox5.Text = String.Empty
        ComboBox6.Text = String.Empty
        TextBox1.Text = ""
        Text1.Text = ""
        Text2.Text = ""
        Text3.Text = ""
        Text4.Text = ""
        Text5.Text = ""
        Text6.Text = ""
        Text7.Text = ""
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        '        On Error GoTo LocalError
        '        Dim sql As String

        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset
        '        ComboBox1.BackColor = Color.White
        '        ComboBox6.BackColor = Color.White
        '        Text1.BackColor = Color.White
        '        Text3.BackColor = Color.White
        '        'center
        '        If ComboBox1.Text = "" Then
        '            MsgBox("Please Input The Weight Type", , "IAEC Soft")
        '            ComboBox1.BackColor = Color.Yellow
        '            Exit Sub
        '        End If
        '        If ComboBox2.Text = "" Then
        '            MsgBox("Please Input The Matrial Code", , "IAEC Soft")
        '            ComboBox2.BackColor = Color.Yellow
        '            Exit Sub
        '        End If

        '        If ComboBox6.Text = "" Then
        '            MsgBox("Please Input The Matrial Code, Material Name Is Empty", , "IAEC Soft")
        '            ComboBox6.BackColor = Color.Yellow
        '            Exit Sub
        '        End If

        '        If Text1.Text = "" Then
        '            MsgBox("Please Input The Quantity, Quantity is Empty", , "IAEC Soft")
        '            Text1.BackColor = Color.Yellow
        '            Exit Sub
        '        End If
        '        If Text3.Text = "" Then
        '            MsgBox("Please Input The Truck No")
        '            Text3.BackColor = Color.Yellow
        '            Exit Sub
        '        End If

        '        If MsgBox("Are You sure ", vbQuestion + vbYesNo, "IAEC Softwere") = vbNo Then

        '            Exit Sub
        '        End If


        '        'If Truck_valid(Text3.Text) = True Then



        '        sql = "select * from weight"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs.AddNew()
        '        rs.Fields("Operator Name").Value = Label4.Text
        '        rs.Fields("Driver Name").Value = Text2.Text
        '        rs.Fields("Truck No").Value = Text3.Text
        '        rs.Fields("Quantity").Value = Text1.Text
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        rs.Fields("weight Type").Value = ComboBox1.Text
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        rs.Fields("Matrial Id").Value = ComboBox2.Text
        '        rs.Fields("Matrial Name").Value = ComboBox6.Text
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        rs.Fields("client code").Value = ComboBox3.Text
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        rs.Fields("client Type").Value = ComboBox4.Text
        '        rs.Fields("client name").Value = Text4.Text
        '        rs.Fields("company").Value = Text5.Text
        '        rs.Fields("Address").Value = Text6.Text
        '        rs.Fields("Tele fax e-mail").Value = Text7.Text
        '        rs.Fields("Gross Weight Time").Value = TimeOfDay
        '        rs.Fields("Gross Weight Date").Value = Today
        '        rs.Fields("Gross Weight").Value = Val(weight)
        '        rs.Fields("Challan No").Value = TextBox1.Text
        '        rs.Update()
        '        Label31.Text = Today.Day & "/" & Today.Month & "/" & Today.Year
        '        Label3.Text = TimeOfDay
        '        Label25.Text = weight
        '        MsgBox("Save Complete", , "IAEC Soft")
        '        Button1.Enabled = False
        '        Button4.Select()
        '        'Else
        '        'MsgBox("Same Truck Number Already Recorded")


        '        'End If

        '        Home.Timer2.Enabled = True
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)







        If ComboBox1.Text = "" Then
            MsgBox("Please Input The Weight Type", , "IAEC Soft")
            ComboBox1.BackColor = Color.Yellow
            Exit Sub
        End If
        If ComboBox2.Text = "" Then
            MsgBox("Please Input The Matrial Code", , "IAEC Soft")
            ComboBox2.BackColor = Color.Yellow
            Exit Sub
        End If

        If ComboBox6.Text = "" Then
            MsgBox("Please Input The Matrial Code, Material Name Is Empty", , "IAEC Soft")
            ComboBox6.BackColor = Color.Yellow
            Exit Sub
        End If

        If Text1.Text = "" Then
            MsgBox("Please Input The Quantity, Quantity is Empty", , "IAEC Soft")
            Text1.BackColor = Color.Yellow
            Exit Sub
        End If
        If Text3.Text = "" Then
            MsgBox("Please Input The Truck No")
            Text3.BackColor = Color.Yellow
            Exit Sub
        End If


        con.Open()

        'Label31.Text = Today.Day & "/" & Today.Month & "/" & Today.Year


        Label3.Text = Now.ToLongTimeString
        Label31.Text = Today.ToShortDateString
        Label25.Text = weight

        'If CHECK_DUPLICTE_TRUCK(Text3.Text) = True Then
        '    con.Close()
        '    Exit Sub
        'End If


        Dim EXIST As Boolean = CHECK_DUPLICTE_TRUCK(Text3.Text)
        If EXIST = True Then
            con.Close()
            Exit Sub
        End If

        'If MsgBox("Are You sure to Save", vbQuestion + vbYesNo, "IAEC Soft") = vbNo Then
        '    'con.Close()
        '    Exit Sub
        'End If

        Dim queryString As String = "INSERT INTO Weight ([Weight Type],[Matrial Name],[Matrial ID],Quantity,[Challan No],[Truck No],[Driver Name],[Client Code],[Client Type],[Client Name],Company,Address,[Tele Fax E-mail],[Operator Name],[Gross Weight],[Gross Weight Date],[Gross Weight Time],[Station Number],[Station Location],[Weight Finish]) VALUES ('" & ComboBox1.Text & "','" & ComboBox6.Text & "','" & ComboBox2.Text & "','" & Text1.Text & "','" & TextBox1.Text & "','" & Text3.Text & "','" & Text2.Text & "','" & ComboBox3.Text & "','" & ComboBox4.Text & "','" & Text4.Text & "','" & Text5.Text & "','" & Text6.Text & "','" & Text7.Text & "','" & Label4.Text & "','" & Label25.Text & "','" & Label31.Text & "','" & Label3.Text & "','" & Label7.Text & "','" & Label23.Text & "',0)"
        Dim SqlCommand As New SqlCommand(queryString, con)
        SqlCommand.ExecuteNonQuery()
        con.Close()
        MsgBox("Weight Added Successful")

        ComboBox1.Text = ""
        ComboBox2.Text = ""
        ComboBox3.Text = ""
        ComboBox4.Text = ""
        ComboBox5.Text = ""
        ComboBox6.Text = ""
        TextBox1.Text = ""
        Text1.Text = ""
        Text2.Text = ""
        Text3.Text = ""
        Text4.Text = ""
        Text5.Text = ""
        Text6.Text = ""
        Text7.Text = ""

        Me.Close()
        Exit Sub

    End Sub

    Private Sub ComboBox3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            ComboBox1.Select()

            'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub ComboBox3_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)

    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        On Error GoTo LocalError
        Dim sql As String

        Dim rs As New ADODB.Recordset

        sql = "select * from Client where [Client Code]=" & ComboBox3.Text & ""

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


        'DataCombo1.BoundText = rs.Fields("Client Type").Value
        Text4.Text = rs.Fields("Client Name").Value
        Text5.Text = rs.Fields("Company Name").Value
        Text6.Text = rs.Fields("Address").Value
        Text7.Text = rs.Fields("Tele Fax E-mail").Value
        ComboBox4.Text = rs.Fields("Client Type").Value
        Exit Sub
LocalError:
        'MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Label33.Text = weight

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Add_Material.ShowDialog()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Add_Client.ShowDialog()
    End Sub

    Private Sub ComboBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox1.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            ComboBox2.Select()

            'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Text1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Text1.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            TextBox1.Select()

            'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub Text1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Text1.TextChanged

    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            Text3.Select()

            'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Text3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Text3.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            Text2.Select()

            'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub Text3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Text3.TextChanged

    End Sub

    Private Sub Text2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Text2.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            Button1.Select()

            'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub Text2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Text2.TextChanged

    End Sub

    Private Sub ComboBox3_KeyPress1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox3.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            ComboBox1.Select()

            ' Call ComboBox3_SelectedIndexChanged_1(ComboBox3, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox3.SelectedIndexChanged
        Try
            con1.Open()
            Dim queryString As String = "select [Client Name],[Client Type],[Client Name],[Company Name],Address,[Tele Fax E-mail] from Client where [Client Code]='" & ComboBox3.Text & "'"
            Dim SqlCommand As New SqlCommand(queryString, con1)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                ComboBox5.Text = rdr(0)
                ComboBox4.Text = rdr(1)
                Text4.Text = rdr(2)
                Text5.Text = rdr(3)
                Text6.Text = rdr(4)
                Text7.Text = rdr(5)
            End While
            rdr.Close()
            con1.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ComboBox5_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)

    End Sub

    Private Sub ComboBox5_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub ComboBox5_KeyPress1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox5.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            ComboBox3.Select()

            ' Call ComboBox5_SelectedIndexChanged(ComboBox5, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub ComboBox5_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox5.SelectedIndexChanged
        '        On Error GoTo LocalError
        '        Dim sql As String

        '        Dim rs As New ADODB.Recordset


        '        sql = "select * from Client where [Client Name]='" & ComboBox5.Text & "'"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


        '        'DataCombo1.BoundText = rs.Fields("Client Type").Value
        '        ComboBox3.Text = rs.Fields("Client Code").Value
        '        Text4.Text = rs.Fields("Client Name").Value

        '        Text5.Text = rs.Fields("Company Name").Value
        '        Text6.Text = rs.Fields("Address").Value
        '        Text7.Text = rs.Fields("Tele Fax E-mail").Value
        '        ComboBox4.Text = rs.Fields("Client Type").Value
        'LocalError:



        Try
            con.Open()
            Dim queryString As String = "select [Client Code],[Client Type],[Client Name],[Company Name],Address,[Tele Fax E-mail] from Client where [Client Name]='" & ComboBox5.Text & "'"
            Dim SqlCommand As New SqlCommand(queryString, con)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                ComboBox3.Text = rdr(0)
                ComboBox4.Text = rdr(1)
                Text4.Text = rdr(2)
                Text5.Text = rdr(3)
                Text6.Text = rdr(4)
                Text7.Text = rdr(5)
            End While
            rdr.Close()
            con.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub ComboBox6_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox6.SelectedIndexChanged
        con.Open()
        Dim queryString As String = "select ID from Matrial where [Matrial Name]='" & ComboBox6.Text & "'"
        Dim SqlCommand As New SqlCommand(queryString, con)
        Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
        While rdr.Read
            ComboBox2.Text = rdr(0)

        End While
        rdr.Close()
        con.Close()
    End Sub

    Private Sub Label31_Click(sender As Object, e As EventArgs) Handles Label31.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Timer1_Tick_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer1_Tick_2(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label33.Text = weight
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.Image = My.Resources.sw_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        Button1.Image = My.Resources.sw_1
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.am_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.am_1
    End Sub

    Private Sub Button3_MouseLeave(sender As Object, e As EventArgs) Handles Button3.MouseLeave
        Button3.Image = My.Resources.ac_0
    End Sub

    Private Sub Button3_MouseMove(sender As Object, e As MouseEventArgs) Handles Button3.MouseMove
        Button3.Image = My.Resources.ac_1
    End Sub

    Private Sub Button4_MouseLeave(sender As Object, e As EventArgs) Handles Button4.MouseLeave
        Button4.Image = My.Resources.c_0
    End Sub

    Private Sub Button4_MouseMove(sender As Object, e As MouseEventArgs) Handles Button4.MouseMove
        Button4.Image = My.Resources.c_1
    End Sub
End Class