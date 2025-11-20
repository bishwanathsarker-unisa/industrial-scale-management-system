Imports System.Data.SqlClient

Public Class Delete_Material
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private con1 As New SqlConnection(conStr)
    Dim matid As Integer
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Form18_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        Dim rs As New ADODB.Recordset
        '        Dim sql As String
        '        sql = "select * from Matrial"
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        ComboBox1.Items.Clear()
        '        ComboBox2.Items.Clear()
        '        rs.MoveFirst()
        '        Do While Not rs.EOF

        '            ComboBox1.Items.Add(rs.Fields("Matrial Name").Value)
        '            rs.MoveNext()
        '        Loop

        '        rs.MoveFirst()
        '        Do While Not rs.EOF

        '            ComboBox2.Items.Add(rs.Fields("ID").Value)
        '            rs.MoveNext()
        '        Loop
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)


        con.Open()

        Dim sql As String = "Select [Matrial Name],ID from [Matrial] ORDER BY [Matrial Name]"
        Dim cmd As New SqlCommand(sql, con)
        Dim rd As SqlDataReader = cmd.ExecuteReader
        ComboBox1.Items.Clear()
        ComboBox2.Items.Clear()
        While rd.Read
            ComboBox1.Items.Add(rd(0))
            ComboBox2.Items.Add(rd(1))

        End While
        rd.Close()
        con.Close()



    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        '        On Error GoTo LocalError

        '        If MsgBox("Are You sure to Delete", vbQuestion + vbYesNo, "IAEC Soft") = vbNo Then

        '            Exit Sub
        '        End If

        '        Dim rs As New ADODB.Recordset
        '        Dim sql As String
        '        sql = "select * from Matrial where [Matrial Name] = '" & TextBox1.Text & "'"
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        rs.Delete()

        '        MsgBox("Delete Complete")
        '        Me.Close()
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")


        Dim UD As MsgBoxResult = MsgBox("Do You Want To Delete This Material ?", MsgBoxStyle.YesNo)
        If UD = MsgBoxResult.Yes Then
            con.Open()
            Dim queryString As String = "Delete From Matrial Where [Matrial ID]= " & matid
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.ExecuteNonQuery()
            con.Close()
            MsgBox("Material Deleted")

            ComboBox1.Items.Clear()
            ComboBox2.Items.Clear()

        Else
            Exit Sub
        End If

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        con.Open()
        Dim queryString As String = "select [ID],[Matrial ID] from Matrial where [Matrial Name]='" & ComboBox1.Text & "'"
        Dim SqlCommand As New SqlCommand(queryString, con)
        Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
        While rdr.Read
            ComboBox2.Text = rdr(0)
            matid = rdr(1)
        End While
        rdr.Close()
        con.Close()
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox2.SelectedIndexChanged
        con1.Open()
        Dim queryString As String = "select [Matrial Name],[Matrial ID] from Matrial where [ID]='" & ComboBox2.Text & "'"
        Dim SqlCommand As New SqlCommand(queryString, con1)
        Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
        While rdr.Read
            ComboBox1.Text = rdr(0)
            matid = rdr(1)
        End While
        rdr.Close()
        con1.Close()
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.Image = My.Resources.Delete_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        Button1.Image = My.Resources.Delete_1
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.Close_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.Close_1
    End Sub
End Class