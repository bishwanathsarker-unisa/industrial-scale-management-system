Imports System.Data.SqlClient

Public Class Delete_Client
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private con1 As New SqlConnection(conStr)
    Dim Cid As Integer
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Form15_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        On Error GoTo LocalError


        '        Dim rs As New ADODB.Recordset
        '        Dim sql As String
        '        sql = "select * from Client order by ID"
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        ' ComboBox1.Items.Clear()
        '        ComboBox2.Items.Clear()
        '        ComboBox3.Items.Clear()
        '        rs.MoveFirst()
        '        Do While Not rs.EOF

        '            '   ComboBox1.Items.Add(rs.Fields("ID").Value)
        '            ComboBox2.Items.Add(rs.Fields("Client Name").Value)
        '            ComboBox3.Items.Add(rs.Fields("Client Code").Value)
        '            rs.MoveNext()
        '        Loop

        '        'rs.MoveFirst()
        '        'Do While Not rs.EOF

        '        '    ComboBox2.Items.Add(rs.Fields("Client Name").Value)
        '        '    rs.MoveNext()
        '        'Loop


        '        'rs.MoveFirst()
        '        'Do While Not rs.EOF

        '        '    ComboBox3.Items.Add(rs.Fields("Client Code").Value)
        '        '    rs.MoveNext()
        '        'Loop

        '        'ComboBox1.Text = ""
        '        'ComboBox2.Text = ""
        '        'ComboBox3.Text = ""


        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)

        ComboBox2.Items.Clear()
        ComboBox3.Items.Clear()

        Try
            con.Open()
            Dim sql As String = "Select [Client Name],[Client Code] from Client"
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            While rd.Read
                ComboBox2.Items.Add(rd(0))
                ComboBox3.Items.Add(rd(1))
            End While
            rd.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        '        On Error GoTo LocalError

        '        If MsgBox("Are You sure to Delete", vbQuestion + vbYesNo, "IAEC Soft") = vbNo Then

        '            Exit Sub
        '        End If
        '        Dim rs As New ADODB.Recordset
        '        Dim sql As String
        '        sql = "select * from Client where ID = " & Label1.Text & ""
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs.Delete()

        '        MsgBox("Delete Completed", , "IAEC Soft")
        '        Me.Dispose()
        '        Me.Close()
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)

        Try
            Dim UD As MsgBoxResult = MsgBox("Do You Want To Delete This Client ?", MsgBoxStyle.YesNo)
            If UD = MsgBoxResult.Yes Then
                con.Open()
                Dim queryString As String = "Delete From Client Where ID= " & Cid
                Dim SqlCommand As New SqlCommand(queryString, con)
                SqlCommand.ExecuteNonQuery()
                con.Close()
                MsgBox("Client Deleted")
                ComboBox2.Text = " "
                ComboBox3.Text = ""
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '        On Error GoTo LocalError
        '        Dim sql As String


        '        Dim rs As New ADODB.Recordset

        '            sql = "select * from Client where ID= " & ComboBox1.Text & ""

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        ComboBox2.Text = rs.Fields("Client Code").Value
        '        ComboBox3.Text = rs.Fields("Client Name").Value


        '        If rs.RecordCount = 0 Then

        '            Exit Sub
        '        End If




        '        Exit Sub

        'LocalError:
        '        'MsgBox Err.Number & " - " & Err.Description
        '        Resume Next
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox2.SelectedIndexChanged
        Try
            con.Open()
            Dim queryString As String = "select [Client Code],ID from Client where [Client Name]='" & ComboBox2.Text & "'"
            Dim SqlCommand As New SqlCommand(queryString, con)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                ComboBox3.Text = rdr(0)
                Cid = rdr(1)
            End While
            rdr.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox3.SelectedIndexChanged
        'If cnn.State = ConnectionState.Closed Then cnn.Open()

        'Dim Sql As String = "select [Client Name],ID from Client where [Client Code]= " & ComboBox3.Text
        'Dim cmd As OleDb.OleDbCommand = New OleDb.OleDbCommand(Sql, cnn)
        'Dim rd As OleDb.OleDbDataReader = cmd.ExecuteReader()
        'While rd.Read
        '    ComboBox2.Text = rd("Client Name").ToString()
        '    Label1.Text = rd("ID").ToString()

        'End While
        'rd.Close()
        'cnn.Close()

        Try
            con1.Open()
            Dim queryString As String = "select [Client Name],ID from Client where [Client Code]='" & ComboBox3.Text & "'"
            Dim SqlCommand As New SqlCommand(queryString, con1)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                ComboBox2.Text = rdr(0)
                Cid = rdr(1)
            End While
            rdr.Close()
            con1.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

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