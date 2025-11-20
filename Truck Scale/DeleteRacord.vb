Imports System.Data.SqlClient

Public Class DeleteRacord
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        '        On Error GoTo LocalError

        '        Dim rpt As New Date_to_Date_Report
        '        Dim sql As String
        '        Dim sql1 As String
        '        Dim a As Short
        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset
        '        Dim rs1 As New ADODB.Recordset
        '        If MsgBox("Are You sure to Delete", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "IAEC Soft") = MsgBoxResult.No Then

        '            Exit Sub
        '        End If



        '        Dim date1, date2 As Object

        '        date1 = (DateTimePicker1.Value).Date
        '        date2 = (DateTimePicker2.Value).Date

        '        sql1 = "select * from Weight where [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        If rs1.RecordCount = 0 Then
        '            MsgBox("There Is No Data To Delete !!")
        '            Exit Sub
        '        End If
        '        rs1.Close()

        '        'Dim pass As String
        '        'pass = InputBox("Please Input The Master Password", "Master Password")

        '        Dim p As New Password
        '        p.ShowDialog()
        '        'If pass = My.MySettings.Default.pass Then
        '        If p.passok = True Then
        '            If cnn.State = ConnectionState.Closed Then cnn.Open()
        '            sql = "delete from Weight where [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"
        '            Dim cmd As New OleDb.OleDbCommand(sql, cnn)
        '            Dim count As Integer = cmd.ExecuteNonQuery()
        '            MsgBox(count & " Data Deleted")
        '            cnn.Close()



        '            'Do While Not rs1.EOF

        '            '    rs1.Delete(ADODB.AffectEnum.adAffectCurrent)
        '            '    rs1.MoveNext()
        '            'Loop
        '            'MsgBox("Delete Completed")

        '        Else
        '            MsgBox("Wrong Password")
        '        End If

        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)






        ' Dim rpt As New Date_to_Date_Report
        'Dim a As Short
        Dim date1, date2 As DateTime
        date1 = DateTimePicker1.Value.ToString("yyyy-MM-dd")
        date2 = DateTimePicker2.Value.ToString("yyyy-MM-dd")
        If MsgBox("Are You sure to Delete", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "IAEC Soft") = MsgBoxResult.No Then

            Exit Sub
        End If

        'con.Open()
        'Dim sql As String = "select * from Weight where [Tare Weight Date] between '" & date1 & "' and '" + date2 & "'"
        'Dim cmd As New SqlCommand(sql, con)
        'Dim rd As SqlDataReader = cmd.ExecuteReader
        'rd.Close()
        'con.Close()


        Dim p As New Password
        p.ShowDialog()
        If p.passok = True Then
            con.Open()
            Dim sql1 As String = "delete from Weight where [Tare Weight Date] between '" & date1 & "' and '" + date2 & "'"
            Dim cmd1 As New SqlCommand(sql1, con)
            'Dim rd1 As SqlDataReader = cmd1.ExecuteReader
            Dim count As Integer = cmd1.ExecuteNonQuery()
            MsgBox(count & " Data Deleted")
            'rd1.Close()
            con.Close()
        Else
            MsgBox("Wrong Password")
        End If
        Exit Sub


    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub DeleteRacord_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_MouseLeave(sender As Object, e As EventArgs) Handles Button3.MouseLeave
        Button3.Image = My.Resources.Delete_0
    End Sub

    Private Sub Button3_MouseMove(sender As Object, e As MouseEventArgs) Handles Button3.MouseMove
        Button3.Image = My.Resources.Delete_1
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.Close_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.Close_1
    End Sub
End Class