Imports System.Data.SqlClient

Public Class Add_Client
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox5.Text = "" Then
            MsgBox("Please Input Client Code")
            TextBox5.BackColor = Color.Yellow
            Exit Sub
        End If
        If ComboBox1.Text = "" Then
            MsgBox("Please Select Client Type")
            ComboBox1.BackColor = Color.Yellow
            Exit Sub
        End If
        If TextBox1.Text = "" Then
            MsgBox("Please Input Client Name")
            TextBox1.BackColor = Color.Yellow
            Exit Sub
        End If
        If TextBox2.Text = "" Then
            MsgBox("Please Input Client Company")
            TextBox2.BackColor = Color.Yellow
            Exit Sub
        End If
        If TextBox3.Text = "" Then
            MsgBox("Please Input Client Address")
            TextBox3.BackColor = Color.Yellow
            Exit Sub
        End If

        Dim EXIST As Boolean = CHECK_DUPLICTE_CLIENT(Convert.ToInt16(TextBox5.Text), TextBox1.Text)
        If EXIST = True Then Exit Sub
        con.Open()
        Dim clientCode As String = TextBox5.Text
        If CustomCode = False Then
            Dim sq As String = "Select max([Client Code]) from Client "
            Dim cm As New SqlCommand(sq, con)
            Dim r As SqlDataReader = cm.ExecuteReader


            While r.Read
                clientCode = r(0) + 1
            End While
            r.Close()
        End If
        Dim queryString As String = "INSERT INTO Client ([Client Code],[Client Type],[Client Name],[Company Name],Address,[Tele Fax E-mail]) VALUES ('" & clientCode & "','" & ComboBox1.Text & "','" & TextBox1.Text & "','" & TextBox2.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "')"
        Dim SqlCommand As New SqlCommand(queryString, con)
        SqlCommand.ExecuteNonQuery()


        Dim sql As String = "Select [Type] from [Client Type] ORDER BY [ID] "
        Dim cmd As New SqlCommand(sql, con)
        Dim rd As SqlDataReader = cmd.ExecuteReader
        ComboBox1.Items.Clear()

        While rd.Read
            ComboBox1.Items.Add(rd(0))
        End While
        rd.Close()
        con.Close()
        MsgBox("Client Added Successfully")
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        'ComboBox1.Items.Clear()
        Exit Sub




    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Form9_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        Dim sql As String
        '        Dim sql1 As String
        '        Dim rs As New ADODB.Recordset
        '        Dim rs1 As New ADODB.Recordset
        '        sql = "select * from [Client type] "
        'If CustomCode = True Then
        '    Label5.Visible = True
        '    TextBox5.Visible = True
        '    '  sql1 = "select * from Client order by [Client Code]"
        'Else
        '    '  sql1 = "select * from Client order by ID"
        '    Label5.Visible = False
        '    TextBox5.Visible = False
        'End If
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        If rs1.RecordCount = 0 Then
        '            rs1.AddNew()
        '            rs1.Fields("Client Code").Value = 0
        '            rs.Update()
        '        End If
        '        'DataCombo1.RowSource = rs
        '        'DataCombo1.ListField = "Name"
        '        rs.Requery()
        '        'rs1.Requery()

        '        Dim s As Object
        '        s = rs1.RecordCount
        '        rs1.MoveLast()

        '        If CustomCode = True Then
        '            Label2.Text = Val(rs1.Fields("Client Code").Value) + 1
        '        Else
        '            Label2.Text = rs1.Fields("ID").Value + 1

        '        End If

        'l1:

        '        ComboBox1.Items.Clear()

        '        rs.MoveFirst()
        '        Do While Not rs.EOF

        '            ComboBox1.Items.Add(rs.Fields("Type").Value)
        '            rs.MoveNext()
        '        Loop

        '        TextBox1.Text = ""
        '        TextBox2.Text = ""
        '        TextBox3.Text = ""
        '        TextBox4.Text = ""
        '        ' TextBox5.Text = ""
        '        ComboBox1.Text = ""
        '        ' TextBox5.Select()
        '        ' Label2.Text = ""

        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)
        '        Resume Next

        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        ComboBox1.Items.Clear()
        TextBox5.Select()

        con.Open()
        Dim sql As String = "Select [Type] from [Client Type] ORDER BY [ID] "
        Dim cmd As New SqlCommand(sql, con)
        Dim rd As SqlDataReader = cmd.ExecuteReader
        ComboBox1.Items.Clear()

        While rd.Read
            ComboBox1.Items.Add(rd(0))
        End While
        rd.Close()
        con.Close()
    End Sub

    Private Sub ComboBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox1.KeyPress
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

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            TextBox2.Select()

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

    Private Sub TextBox2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox2.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            TextBox3.Select()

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

    Private Sub TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub TextBox3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox3.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            TextBox4.Select()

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

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub TextBox4_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox4.KeyPress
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

    Private Sub TextBox4_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox4.TextChanged

    End Sub

    Private Sub TextBox5_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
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

    Private Sub TextBox5_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub TextBox5_KeyPress_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox5.KeyPress

        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) = 13 Then
                ComboBox1.Select()
            ElseIf Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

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