Imports System.Data.SqlClient

Public Class Edit_Operator
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)

    Dim Uid As Integer
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub Form8_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Dim sql As Object
        'Dim sql1 As Object
        'On Error GoTo LocalError
        'Dim rs As New ADODB.Recordset
        'Dim rs1 As New ADODB.Recordset

        '  sql = "select * from Company "
        ' sql1 = "select * from [user Name] where Name = '" & Logon_Name & "'"

        ' If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '  rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        ' rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '  Label4.Text = rs.Fields("Company Name").Value
        'ComboBox1.Text = Logon_Name ' rs1.Fields("Name").Value

        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)



        Try
            con.Open()
            Dim sql As String = "Select UserName ,ID from [user] ORDER BY ID "
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            ComboBox1.Items.Clear()
            While rd.Read
                ComboBox1.Items.Add(rd(0))
                Uid = rd(1)
            End While
            rd.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub



    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub TabPage2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub GroupBox1_Enter_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Me.Close()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If ComboBox1.Text = "" Then
            MsgBox("Please Input Operator Name", , "IAEC Soft")
            ComboBox1.BackColor = Color.Yellow

            Exit Sub
        End If
        If Text11.Text = "" Then
            MsgBox("Please Input Password", , "IAEC Soft")
            Text11.BackColor = Color.Yellow
            Exit Sub
        End If

        Try
            con.Open()
            Dim queryString As String = "Update [user] Set [UserName]=@name, [Password] = @pass  where ID= " & Uid
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.Parameters.AddWithValue("@name", ComboBox1.Text)
            SqlCommand.Parameters.AddWithValue("@pass", Text11.Text)
            SqlCommand.ExecuteNonQuery()
            con.Close()
            MsgBox("Operator Update Successful")
            ComboBox1.Text = ""
            Text11.Text = ""
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            Text11.UseSystemPasswordChar = False
            CheckBox1.Text = "Hide"
        Else
            Text11.UseSystemPasswordChar = True
            CheckBox1.Text = "Show"
        End If
    End Sub

    Private Sub Button5_MouseLeave(sender As Object, e As EventArgs) Handles Button5.MouseLeave
        Button5.Image = My.Resources.Update_0
    End Sub

    Private Sub Button5_MouseMove(sender As Object, e As MouseEventArgs) Handles Button5.MouseMove
        Button5.Image = My.Resources.Update_1
    End Sub

    Private Sub Button6_MouseLeave(sender As Object, e As EventArgs) Handles Button6.MouseLeave
        Button6.Image = My.Resources.Close_0
    End Sub

    Private Sub Button6_MouseMove(sender As Object, e As MouseEventArgs) Handles Button6.MouseMove
        Button6.Image = My.Resources.Close_1
    End Sub
End Class