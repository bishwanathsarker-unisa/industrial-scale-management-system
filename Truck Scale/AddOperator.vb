Imports System.Data.SqlClient

Public Class AddOperator
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        '        On Error GoTo LocalError
        '        Dim sql As Object
        '        Dim rs As New ADODB.Recordset
        '        Dim pass As Object
        '        TextBox3.BackColor = Color.White
        '        TextBox1.BackColor = Color.White
        '        'UPGRADE_WARNING: Couldn't resolve default property of object sql. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
        '        If TextBox3.Text = "" Then
        '            MsgBox("Please Input The Operator Name", , "IAEC Soft")
        '            TextBox3.BackColor = Color.Yellow
        '            Exit Sub
        '        End If
        '        If TextBox1.Text = "" Then
        '            MsgBox("Please Input The Password", , "IAEC Soft")
        '            TextBox1.BackColor = Color.Yellow
        '            Exit Sub
        '        End If
        '        'pass = InputBox("Please Input The Master Password", "Master Password")
        '        'If pass = My.MySettings.Default.pass Then

        '        Dim p As New Password
        '        p.ShowDialog()
        '        If p.passok = True Then

        '            sql = "select * from [user Name]"

        '            If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '            rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '            rs.AddNew()
        '            rs.Fields("Name").Value = TextBox3.Text
        '            rs.Fields("Password").Value = TextBox1.Text
        '            rs.Update()
        '            MsgBox("Save Completed", , "IAEC Soft")
        '            TextBox3.Clear()
        '            TextBox1.Clear()
        '            Me.Close()

        '        Else
        '            MsgBox("Worng Password", , "IAEC Soft")
        '        End If


        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")



        If TextBox3.Text = "" Then
            MsgBox("Please Input Operator Name")
            TextBox3.BackColor = Color.Yellow
            Exit Sub
        End If
        If TextBox1.Text = "" Then
            MsgBox("Please Input Password")
            TextBox1.BackColor = Color.Yellow
            Exit Sub
        End If
        Dim p As New Password
        p.ShowDialog()
        If p.passok = True Then

            Dim EXIST As Boolean = CHECK_DUPLICTE_OPERATOR(TextBox3.Text)
            If EXIST = True Then Exit Sub


            con.Open()
            Dim queryString As String = "INSERT INTO [user] ([UserName],Password) VALUES ('" & TextBox3.Text & "','" & TextBox1.Text & "')"
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.ExecuteNonQuery()
            con.Close()
            MsgBox("Operator Added Successfully")

            TextBox3.Text = ""
            TextBox1.Text = ""
            Me.Close()
            Exit Sub
        End If
    End Sub

    Private Sub Form7_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox3.Select()
    End Sub

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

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