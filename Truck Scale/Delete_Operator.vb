Imports System.Data.SqlClient

Public Class Delete_Operator
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Dim opid As Integer
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        '        On Error GoTo LocalError
        '        Dim sql As Object
        '        Dim rs As New ADODB.Recordset
        '        Dim pass As Object
        '        'UPGRADE_WARNING: Couldn't resolve default property of object sql. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'

        '        sql = "select * from [user Name] where Name= '" & ComboBox2.Text & "'"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        If rs.RecordCount = 0 Then
        '            MsgBox("There Is No Data To Delete !!", , "IAEC Soft")
        '            Exit Sub
        '        End If
        '        'pass = InputBox("Please Input The Master Password", "Master Password")

        '        'If pass = My.MySettings.Default.pass Then
        '        '    rs.Delete()
        '        '    rs.Update()
        '        '    ComboBox2.Text = ""
        '        '    MsgBox("Delete Completed", , "IAEC Soft")
        '        '    Call Form5_Load(Me, New System.EventArgs())
        '        'Else
        '        '    MsgBox("Wrong Password", , "IAEC Soft")
        '        'End If
        '        Dim p As New Password

        '        p.ShowDialog()

        '        If p.passok = True Then
        '            rs.Delete()
        '            rs.Update()
        '            ComboBox2.Text = ""
        '            MsgBox("Delete Completed", , "IAEC Soft")
        '            Call Form5_Load(Me, New System.EventArgs())
        '            Me.Close()
        '        End If

        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)


        Dim p As New Password
        p.ShowDialog()
        If p.passok = True Then

            con.Open()
            Dim queryString As String = "Delete From [user] Where ID= " & opid
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.ExecuteNonQuery()
            con.Close()
            ComboBox2.Items.Clear()
            MsgBox("Operator Deleted")
            Me.Close()
        End If



    End Sub

    Private Sub Form5_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        Dim sql As Object
        '        Dim sql1 As Object
        '        On Error GoTo LocalError
        '        Dim rs As New ADODB.Recordset
        '        Dim rs1 As New ADODB.Recordset

        '        '  sql = "select * from Company "
        '        sql = "select * from [user Name] " 'where Name = '" & Logon_Name & "'"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        ' rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        'Label4.Text = rs.Fields("Company Name").Value
        '        'TextBox1.Text = rs1.Fields("Name").Value
        '        ComboBox2.Items.Clear()
        '        If rs.RecordCount = 0 Then Exit Sub
        '        rs.MoveFirst()
        '        Do While Not rs.EOF
        '            ComboBox2.Items.Add(rs.Fields("Name").Value)
        '            rs.MoveNext()
        '        Loop
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)


        ComboBox2.Items.Clear()

        Try
            con.Open()
            Dim sql As String = " SELECT [UserName],ID FROM [user]"
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            While rd.Read
                ComboBox2.Items.Add(rd(0))
                opid = rd(1)

            End While
            rd.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try



    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged

    End Sub

    Private Sub Button3_MouseLeave(sender As Object, e As EventArgs) Handles Button3.MouseLeave
        Button3.Image = My.Resources.Delete_0
    End Sub

    Private Sub Button3_MouseMove(sender As Object, e As MouseEventArgs) Handles Button3.MouseMove
        Button3.Image = My.Resources.Delete_1
    End Sub

    Private Sub Button4_MouseLeave(sender As Object, e As EventArgs) Handles Button4.MouseLeave
        Button4.Image = My.Resources.Close_0
    End Sub

    Private Sub Button4_MouseMove(sender As Object, e As MouseEventArgs) Handles Button4.MouseMove
        Button4.Image = My.Resources.Close_1
    End Sub
End Class