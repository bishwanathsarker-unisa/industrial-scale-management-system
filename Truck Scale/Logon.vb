Imports System.Data.SqlClient

Public Class Logon
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private Sub Form11_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'On Error GoTo LocalError

        Dim a, b As Object


        a = My.Computer.Screen.WorkingArea.Width
        b = My.Computer.Screen.WorkingArea.Height

        Label4.Location = New Point((a / 2) - Label4.Size.Width / 2, (b / 7))
        GroupBox1.Location = New Point((a / 2) - GroupBox1.Size.Width / 2, (b / 2) - GroupBox1.Size.Height / 2)

        '  Label3.Location = New Point((a / 2) - Label3.Size.Width / 2, (b / 7))
        'Dim sql As String
        'Dim rs As New ADODB.Recordset
        '' IO.File.AppendAllText("D:\Hasib.dat", "Hasib")
        'sql = "select * from [User Name] "
        'If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        'rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        ''DataCombo1.RowSource = rs
        ''DataCombo1.ListField = "Name"
        'ComboBox1.Items.Clear()
        'rs.MoveFirst()
        'Do While Not rs.EOF
        '    ComboBox1.Items.Add(rs.Fields("Name").Value)
        '    rs.MoveNext()
        'Loop
        'Exit Sub
        'LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)

        loadUser()
    End Sub
    Private Sub loadUser()

        con.Open()

        Dim sql As String = "Select UserName from [user]"
        Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            ComboBox1.Items.Clear()
            While rd.Read
                ComboBox1.Items.Add(rd(0))
            End While
            rd.Close()
            con.Close()


    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then Call PictureBox3_Click(PictureBox3, New System.EventArgs())
        e.KeyChar = Chr(KeyAscii)

    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        End
    End Sub

    Private Sub ComboBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox1.KeyPress
        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then
            TextBox1.Select()
        End If
        e.KeyChar = Chr(KeyAscii)
        Exit Sub
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Label4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label4.Click

    End Sub

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox2.Click
        Me.Close()
    End Sub

    Private Sub PictureBox2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PictureBox2.MouseLeave
        PictureBox2.Image = Truck_Scale.My.Resources.Resources.clos_bt_0
    End Sub

    Private Sub PictureBox2_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox2.MouseMove
        PictureBox2.Image = Truck_Scale.My.Resources.Resources.clos_bt_1
    End Sub

    Private Sub PictureBox3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox3.Click
        Dim checkPass As Boolean = False
        con.Open()
        Dim Password As String = " "
        Dim sql As String = "select * from [User] where Password='" & TextBox1.Text & "' and UserName='" & ComboBox1.Text & "'"
        Dim cmd As New SqlCommand(sql, con)
        Dim rd As SqlDataReader = cmd.ExecuteReader
        TextBox1.Clear()
        If rd.HasRows = True Then
            checkPass = True
        Else
            checkPass = False
        End If
        rd.Close()
        con.Close()
        If checkPass = True Then
            Home.loginpass = True
            Me.Visible = False
            Home.ShowDialog()
        Else
            MsgBox("Please Input a Valid Password")
            TextBox1.BackColor = Color.Yellow
            Home.loginpass = False
        End If

    End Sub

    Private Sub PictureBox3_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PictureBox3.MouseLeave
        PictureBox3.Image = Truck_Scale.My.Resources.Resources.Login_btn_0
    End Sub

    Private Sub PictureBox3_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox3.MouseMove
        PictureBox3.Image = Truck_Scale.My.Resources.Resources.Login_btn_1

    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub PictureBox3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles PictureBox3.KeyPress

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class