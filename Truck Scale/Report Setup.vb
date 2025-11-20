Imports System.Data.SqlClient

Public Class Report_Setup
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        '        On Error GoTo LocalError
        '        My.MySettings.Default.ReportPerPage = Convert.ToInt16(ComboBox1.Text)
        '        My.MySettings.Default.Save()
        '        Dim rs As New ADODB.Recordset
        '        Dim sql As String
        '        sql = "select * from setup"
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        rs.Fields("Company Name").Value = TextBox1.Text
        '        rs.Fields("Company Address").Value = TextBox2.Text

        '        rs.Update()
        '        MsgBox("Update Completed", , "IAEC Soft")
        '        Me.Close()
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")




        Try

            My.MySettings.Default.ReportPerPage = Convert.ToInt16(ComboBox1.Text)
            My.MySettings.Default.Save()
            con.Open()
            Dim queryString As String = "Update Setup Set [Company Name]=@cnam, [Company Address]=@caddrs"
            Dim SqlCommand As New SqlCommand(queryString, con)
            SqlCommand.Parameters.AddWithValue("@cnam", TextBox1.Text)
            SqlCommand.Parameters.AddWithValue("@caddrs", TextBox2.Text)
            SqlCommand.ExecuteNonQuery()

            con.Close()
            MsgBox("Report Setup Update Successful")
            Me.Close()
            Exit Sub
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


    End Sub



    Private Sub Report_Setup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        On Error GoTo LocalError


        '        Dim rs As New ADODB.Recordset
        '        Dim sql As String
        '        sql = "select * from setup"
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        TextBox1.Text = rs.Fields("Company Name").Value
        '        TextBox2.Text = rs.Fields("Company Address").Value
        '        ComboBox1.Items.Clear()
        '        ComboBox1.Items.Add("1")
        '        ComboBox1.Items.Add("2")
        '        ComboBox1.Items.Add("3")
        '        ComboBox1.Text = My.MySettings.Default.ReportPerPage
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")




        Try
            con.Open()
            Dim sql As String = "Select [Company Name],[Company Address],ID from [Setup]"
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            TextBox1.Text = ""
            TextBox2.Text = ""
            While rd.Read
                TextBox1.Text = rd(0)
                TextBox2.Text = rd(1)
            End While
            rd.Close()
            ComboBox1.Items.Clear()
            ComboBox1.Items.Add("1")
            ComboBox1.Items.Add("2")
            ComboBox1.Items.Add("3")
            ComboBox1.Text = My.MySettings.Default.ReportPerPage
            con.Close()
            Exit Sub
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.Save_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.Save__1
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.Image = My.Resources.Close_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        Button1.Image = My.Resources.Close_1
    End Sub
End Class