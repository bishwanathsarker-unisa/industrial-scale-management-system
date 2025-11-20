Public Class Config

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.CheckState = CheckState.Checked Then
            ' CheckBox1.CheckState = CheckState.Unchecked
            My.Settings.Minimize = 1
            My.Settings.Save()

        Else
            'CheckBox1.CheckState = CheckState.Checked
            My.Settings.Minimize = 0
            My.Settings.Save()
        End If
    End Sub

    Private Sub CheckBox1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckBox1.Click
        
    End Sub

    Private Sub Config_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If My.Settings.Minimize = 1 Then
            CheckBox1.Checked = True
        End If

       

        Dim rs As New ADODB.Recordset
        Dim sql As String

        Sql = "Select * from setup"

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs.Open(Sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        If rs.RecordCount = 0 Then Exit Sub

        ComboBox2.Items.Clear()
        ComboBox2.Items.Add("Custom Code")
        ComboBox2.Items.Add("Auto Code")

        If rs.Fields("CustomCode").Value = 1 Then

            ComboBox2.Text = "Custom Code"
        Else

            ComboBox2.Text = "Auto Code"
        End If

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim rs As New ADODB.Recordset
        Dim sql As String

        sql = "Select * from setup"

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        If rs.RecordCount = 0 Then Exit Sub


        If ComboBox2.Text = "Custom Code" Then
            rs.Fields("CustomCode").Value = 1
            CustomCode = 1
        Else
            rs.Fields("CustomCode").Value = 0
            CustomCode = 0
        End If


        rs.Update()
       


        MsgBox("Update")

        Me.Close()
    End Sub
End Class