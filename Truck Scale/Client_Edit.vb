Imports System.Data.SqlClient

Public Class Client_Edit
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private con1 As New SqlConnection(conStr)
    Dim Cid As Integer
    Private Sub Form14_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        On Error GoTo LocalError
        '        Dim sql3 As Object
        '        Dim sql1 As Object
        '        Dim sql2 As Object

        '        Dim rs3 As New ADODB.Recordset
        '        Dim rs1 As New ADODB.Recordset
        '        Dim rs2 As New ADODB.Recordset
        '        sql3 = "select * from Client order by [Client Code]"
        '        sql2 = "select * from Client order by [Client Name]"
        '        sql1 = "select * from [Client Type]"
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs3.Open(sql3, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs2.Open(sql2, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        ComboBox1.Items.Clear()
        '        ComboBox2.Items.Clear()
        '        ComboBox3.Items.Clear()
        '        rs3.MoveFirst()
        '        Do While Not rs3.EOF
        '            ComboBox1.Items.Add(rs3.Fields("Client Code").Value)
        '            rs3.MoveNext()
        '        Loop
        '        rs1.MoveFirst()
        '        Do While Not rs1.EOF
        '            ComboBox2.Items.Add(rs1.Fields("Type").Value)
        '            rs1.MoveNext()
        '        Loop
        '        rs2.MoveFirst()
        '        Do While Not rs2.EOF
        '            ComboBox3.Items.Add(rs2.Fields("Client Name").Value)
        '            rs2.MoveNext()
        '        Loop
        '        ComboBox3.Text = ""
        '        ComboBox1.Text = ""
        '        ComboBox2.Text = ""
        '        TextBox2.Text = ""
        '        TextBox3.Text = ""
        '        TextBox4.Text = ""
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)


        ComboBox3.Items.Clear()
        ComboBox1.Items.Clear()
        ComboBox2.Items.Clear()
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""

        con.Open()
        Dim sql As String = "Select [Client Name],[Client Code] from Client"
        Dim cmd As New SqlCommand(sql, con)

        Dim rd As SqlDataReader = cmd.ExecuteReader
        While rd.Read
            ComboBox3.Items.Add(rd(0))
            ComboBox1.Items.Add(rd(1))
        End While
        rd.Close()
        Dim sql1 As String = "Select Type from [Client Type]"
        Dim cmd1 As New SqlCommand(sql1, con)
        Dim rd1 As SqlDataReader = cmd1.ExecuteReader
        While rd1.Read
            ComboBox2.Items.Add(rd1(0))
        End While
        rd1.Close()
        con.Close()


    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged

        Try
            con1.Open()
            Dim queryString As String = "select [Client Name],[Client Type],[Company Name],Address,[Tele Fax E-mail],ID from Client where [Client Code]='" & ComboBox1.Text & "'"
            Dim SqlCommand As New SqlCommand(queryString, con1)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                ComboBox3.Text = rdr(0)
                ComboBox2.Text = rdr(1)
                TextBox2.Text = rdr(2)
                TextBox3.Text = rdr(3)
                TextBox4.Text = rdr(4)
                Cid = rdr(5)
            End While
            rdr.Close()
            con1.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try



    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        '        On Error GoTo LocalError
        '        If ComboBox3.Text = "" Then

        '            MsgBox("Please Input The Party Name")
        '            ComboBox3.Select()
        '            Exit Sub

        '        ElseIf ComboBox1.Text = "" Then

        '            MsgBox("Please Input The Party Code")
        '            ComboBox3.Select()
        '            Exit Sub

        '        End If

        '        If DuplicateEditCheck("Client", "Client Name", "Client Code", ComboBox3.Text, ComboBox1.Text, "ID", Convert.ToInt32(Label1.Text)) = True Then Exit Sub

        '        Dim rs As New ADODB.Recordset
        '        Dim sql As String
        '        sql = "select * from Client where ID=" & Label1.Text
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        rs.Fields("Client Name").Value = ComboBox3.Text
        '        rs.Fields("Client Code").Value = ComboBox1.Text
        '        rs.Fields("Client Type").Value = ComboBox2.Text
        '        rs.Fields("Company Name").Value = TextBox2.Text
        '        rs.Fields("Address").Value = TextBox3.Text
        '        rs.Fields("Tele fax E-mail").Value = TextBox4.Text
        '        rs.Update()
        '        'If cnn.State = ConnectionState.Closed Then cnn.Open()
        '        'Dim sql As String = "update Client set [Client Name]=@name,[Client Code]=@code,[Client Type]=@type,[Company Name]=@comp,Address=@Address,[Tele fax E-mail]=@fax where ID=@id"
        '        'Dim cmd As New OleDb.OleDbCommand(sql, cnn)
        '        'cmd.Parameters.AddWithValue("@name", ComboBox3.Text)
        '        'cmd.Parameters.AddWithValue("@id", Convert.ToInt32(Label1.Text))
        '        'cmd.Parameters.AddWithValue("@code", ComboBox1.Text)
        '        'cmd.Parameters.AddWithValue("@type", ComboBox2.Text)
        '        'cmd.Parameters.AddWithValue("@comp", TextBox2.Text)
        '        'cmd.Parameters.AddWithValue("@Address", TextBox3.Text)
        '        'cmd.Parameters.AddWithValue("@fax", TextBox4.Text)

        '        'Dim k As Int16 = cmd.ExecuteNonQuery()
        '        'cnn.Close()
        '        MsgBox("Update Completed", , "IAEC Soft")
        '        ' Me.Close()
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")

        ComboBox1.BackColor = Color.White
        ComboBox2.BackColor = Color.White
        ComboBox3.BackColor = Color.White

        If ComboBox3.Text = "" Then
            MsgBox("Please Input Client Name", , "IAEC Soft")
            ComboBox3.BackColor = Color.Yellow

            Exit Sub
        End If
        If ComboBox1.Text = "" Then
            MsgBox("Please Input Client Code", , "IAEC Soft")
            ComboBox1.BackColor = Color.Yellow
            Exit Sub
        End If
        If ComboBox2.Text = "" Then
            MsgBox("Please Input Client Type", , "IAEC Soft")
            ComboBox2.BackColor = Color.Yellow
            Exit Sub
        End If
        If TextBox2.Text = "" Then
            MsgBox("Please Input Client Company Name", , "IAEC Soft")
            TextBox2.BackColor = Color.Yellow
            Exit Sub
        End If
        If TextBox3.Text = "" Then
            MsgBox("Please Input Client Company Addresse", , "IAEC Soft")
            TextBox3.BackColor = Color.Yellow
            Exit Sub
        End If

        Try
            con.Open()
            Dim queryString As String = "Update Client Set [Client Name]=@name, [Client Code] = @code,[Client Type]=@type,[Company Name]=@cname,Address=@addr,[Tele Fax E-mail]=@fax where ID= " & Cid
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.Parameters.AddWithValue("@name", ComboBox3.Text)
            SqlCommand.Parameters.AddWithValue("@code", ComboBox1.Text)
            SqlCommand.Parameters.AddWithValue("@type", ComboBox2.Text)
            SqlCommand.Parameters.AddWithValue("@cname", TextBox2.Text)
            SqlCommand.Parameters.AddWithValue("@addr", TextBox3.Text)
            SqlCommand.Parameters.AddWithValue("@fax", TextBox4.Text)
            SqlCommand.ExecuteNonQuery()
            con.Close()
            MsgBox("Client Update Successful")
            ComboBox1.Text = ""
            ComboBox2.Text = ""
            ComboBox3.Text = ""
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox3.SelectedIndexChanged

        Try
            con.Open()
            Dim queryString As String = "select [Client Code],[Client Type],[Company Name],Address,[Tele Fax E-mail],ID from Client where [Client Name]='" & ComboBox3.Text & "'"
            Dim SqlCommand As New SqlCommand(queryString, con)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                ComboBox1.Text = rdr(0)
                ComboBox2.Text = rdr(1)
                TextBox2.Text = rdr(2)
                TextBox3.Text = rdr(3)
                TextBox4.Text = rdr(4)
                Cid = rdr(5)
            End While
            rdr.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.Image = My.Resources.Update_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        Button1.Image = My.Resources.Update_1
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.Close_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.Close_1
    End Sub
End Class