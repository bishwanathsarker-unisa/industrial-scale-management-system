Imports System.Data.SqlClient

Public Class Edit_Material
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private con1 As New SqlConnection(conStr)
    Dim matid As Integer



    Private Sub Form17_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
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

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        ComboBox1.BackColor = Color.White
        ComboBox2.BackColor = Color.White

        If ComboBox1.Text = "" Then
            MsgBox("Please Input The Material Name", , "IAEC Soft")
            ComboBox1.BackColor = Color.Yellow

            Exit Sub
        End If
        If ComboBox2.Text = "" Then
            MsgBox("Please Input The Material Code", , "IAEC Soft")
            ComboBox2.BackColor = Color.Yellow
            Exit Sub
        End If


        'Dim EXIST As Boolean = CHECK_DUPLICTE_MATNAME(ComboBox1.Text)
        'If EXIST = True Then Exit Sub
        'Dim EXIST1 As Boolean = CHECK_DUPLICTE_CODE(ComboBox2.Text)
        'If EXIST1 = True Then Exit Sub

        Try
            con.Open()
            Dim queryString As String = "Update Matrial Set [Matrial Name]=@name, ID = @id  where [Matrial ID]= " & matid
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.Parameters.AddWithValue("@name", ComboBox1.Text)
            SqlCommand.Parameters.AddWithValue("@id", ComboBox2.Text)
            SqlCommand.ExecuteNonQuery()
            con.Close()
            MsgBox("Matrial Update Successful")
            ComboBox1.Text = ""
            ComboBox2.Text = ""
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try




    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.Image = My.Resources.Update_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        Button1.Image = My.Resources.Update_2
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.Close_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.Close_1
    End Sub

    'Private Sub loadMatrial()

    '    con.Open()

    '    Dim sql As String = "Select [Matrial Name],ID from [Matrial] ORDER BY [Matrial Name]"
    '    Dim cmd As New SqlCommand(sql, con)
    '    Dim rd As SqlDataReader = cmd.ExecuteReader
    '    ComboBox1.Items.Clear()
    '    ComboBox2.Items.Clear()
    '    While rd.Read
    '        ComboBox1.Items.Add(rd(0))
    '        ComboBox2.Items.Add(rd(1))
    '    End While
    '    rd.Close()
    '    con.Close()


    'End Sub

End Class