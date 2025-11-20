Imports System.Data.SqlClient

Public Class Add_Material
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Then
            MsgBox("Please Input The Material Name")
            TextBox1.BackColor = Color.Yellow
            Exit Sub
        End If
        If TextBox2.Text = "" Then
            MsgBox("Please Input The Material Code")
            TextBox2.BackColor = Color.Yellow
            Exit Sub
        End If


        Dim EXIST As Boolean = CHECK_DUPLICTE(TextBox1.Text, TextBox2.Text)
        If EXIST = True Then Exit Sub
        con.Open()
        Dim queryString As String = "INSERT INTO Matrial ([Matrial Name],ID) VALUES ('" & TextBox1.Text & "','" & TextBox2.Text & "')"
        Dim SqlCommand As New SqlCommand(queryString, con)
        SqlCommand.ExecuteNonQuery()
        con.Close()
        MsgBox("Matrial Added Successfully")

        TextBox1.Text = ""
        TextBox2.Text = ""
        Exit Sub
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Form16_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox1.Select()
    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If Asc(e.KeyChar) = 13 Then
            TextBox2.Select()

        End If
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub TextBox2_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox2.KeyPress

        If Asc(e.KeyChar) = 13 Then
            Button1.Select()

        End If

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