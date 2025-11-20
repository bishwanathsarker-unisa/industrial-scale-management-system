Public Class Customize_Report

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        On Error GoTo LocalError

        Dim rpt As New Date_to_Date_Report 'Date_to_Date_Report
        Dim rpt1 As New Date_to_Date_Report ' Date_to_Date_Report_Client
        Dim rpt2 As New Date_to_Date_Report ' Date_to_Date_Report_Material
        Dim rpt3 As New Date_to_Date_Report 'Date_to_Date_Report_Client_Material
        Dim sql As String
        Dim sql1 As String = ""
        Dim a As Short

         Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset

        Dim date1, date2 As Object

        date1 = (DateTimePicker1.Value).Date
        date2 = (DateTimePicker2.Value).Date

        Dim coden As Integer = 0
        If CheckBox1.Checked = True And CheckBox2.Checked = True Then

            coden = 1
        End If
        If CheckBox1.Checked = False And CheckBox2.Checked = True Then

            coden = 2
        End If
        If CheckBox1.Checked = True And CheckBox2.Checked = False Then

            coden = 3
        End If
        If CheckBox1.Checked = False And CheckBox2.Checked = False Then

            coden = 4
        End If

        Select Case coden
            Case 1 : sql1 = "select * from Weight where [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"
            Case 3 : sql1 = "select * from Weight where [matrial Name]='" & ComboBox2.Text & "' and [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"
            Case 2 : sql1 = "select * from Weight where [Client Name]='" & ComboBox1.Text & "' and [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"
            Case 4 : sql1 = "select * from Weight where [Client Name]='" & ComboBox1.Text & "' and  [matrial Name]='" & ComboBox2.Text & "' and [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"

        End Select



        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        a = rs1.RecordCount

        Select Case coden
            Case 1
                Report_.CrystalReportViewer1.ReportSource = Nothing
                rs1.Requery()
                rpt.SetDataSource(rs1)

                Report_.CrystalReportViewer1.ReportSource = rpt
                Report_.Show()
                Exit Sub

            Case 2
                Report_.CrystalReportViewer1.ReportSource = Nothing
                rs1.Requery()
                rpt.SetDataSource(rs1)
                Report_.CrystalReportViewer1.ReportSource = rpt1
                Report_.Show()
                Exit Sub

            Case 3
                Report_.CrystalReportViewer1.ReportSource = Nothing
                rs1.Requery()
                rpt.SetDataSource(rs1)
                rpt.SetDatabaseLogon("", "hafsa1234hafsa")
                Report_.CrystalReportViewer1.ReportSource = rpt2
                Report_.Show()
                Exit Sub

            Case 4
                Report_.CrystalReportViewer1.ReportSource = Nothing
                rs1.Requery()
                rpt.SetDataSource(rs1)
                Report_.CrystalReportViewer1.ReportSource = rpt3
                Report_.Show()
                Exit Sub

        End Select


        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")
    End Sub

    Private Sub Customize_Report_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        On Error GoTo LocalError

        Dim sql2 As Object
        Dim sql1 As Object
        Dim sql As Object
        Dim sql3 As Object
        Dim sql4 As Object

        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset
        Dim rs2 As New ADODB.Recordset
        Dim rs3 As New ADODB.Recordset
        Dim rs4 As New ADODB.Recordset

        sql = "select * from [weight type] order by ID "
        sql1 = "select * from matrial "
        sql2 = "select * from weight order by ID"
        sql3 = "select * from Client order by [Client Code]"
        sql4 = "select * from [Client Type]"

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        rs2.Open(sql2, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        rs3.Open(sql3, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        rs4.Open(sql4, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        ComboBox1.Items.Clear()
        ComboBox2.Items.Clear()
        ComboBox3.Items.Clear()

        rs3.MoveFirst()
        Do While Not rs3.EOF

            ComboBox1.Items.Add(rs3.Fields("Client Name").Value)
            rs3.MoveNext()
        Loop



        rs1.MoveFirst()
        Do While Not rs1.EOF

            ComboBox2.Items.Add(rs1.Fields("Matrial Name").Value)
            rs1.MoveNext()
        Loop

        ComboBox3.Items.Add("IN WEIGHT")
        ComboBox3.Items.Add("OUT WEIGHT")












        DateTimePicker1.Value = Today.Date
        DateTimePicker2.Value = Today.Date

        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)

    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If ComboBox1.Enabled = True Then
            ComboBox1.Enabled = False
        Else
            ComboBox1.Enabled = True
        End If
    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If ComboBox2.Enabled = True Then
            ComboBox2.Enabled = False
        Else
            ComboBox2.Enabled = True
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        On Error GoTo LocalError

        Dim rpt As New C 'Date_to_Date_Report
        Dim sql As String
        Dim sql1 As String
        Dim a As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset
        If ComboBox2.Text = "" Then
            MsgBox("Please Select Material Name")
            ComboBox2.Select()
            Exit Sub
        End If
        If ComboBox3.Text = "" Then
            MsgBox("Please Select Weight Type")
            ComboBox3.Select()
            Exit Sub
        End If

        Dim date1, date2 As Object

        date1 = (DateTimePicker1.Value).Date
        date2 = (DateTimePicker2.Value).Date

        sql1 = "select * from Weight where  [Matrial Name]='" & ComboBox2.Text & "' and [Weight Type]='" & ComboBox3.Text & "' and [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        a = rs1.RecordCount
        If a = 0 Then
            MsgBox("Data Not Found")
            Exit Sub
        End If
        Report_.CrystalReportViewer1.ReportSource = Nothing
        rs1.Requery()
        rpt.SetDataSource(rs1)
        Report_.CrystalReportViewer1.ReportSource = rpt
        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        On Error GoTo LocalError

        Dim rpt As New B 'Date_to_Date_Report
        Dim sql As String
        Dim sql1 As String
        Dim a As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset
        If ComboBox1.Text = "" Then
            MsgBox("Please Select Client Name")
            ComboBox1.Select()
            Exit Sub
        End If

        If ComboBox3.Text = "" Then
            MsgBox("Please Select Weight Type")
            ComboBox3.Select()
            Exit Sub
        End If
        Dim date1, date2 As Object

        date1 = (DateTimePicker1.Value).Date
        date2 = (DateTimePicker2.Value).Date

        sql1 = "select * from Weight where  [Client Name]='" & ComboBox1.Text & "' and [Weight Type]='" & ComboBox3.Text & "' and [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        a = rs1.RecordCount

        If a = 0 Then
            MsgBox("Data Not Found")
            Exit Sub
        End If

        Report_.CrystalReportViewer1.ReportSource = Nothing
        rs1.Requery()
        rpt.SetDataSource(rs1)
        Report_.CrystalReportViewer1.ReportSource = rpt
        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        On Error GoTo LocalError

        Dim rpt As New A 'Date_to_Date_Report
        Dim sql As String
        Dim sql1 As String
        Dim a As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset

        If ComboBox3.Text = "" Then
            MsgBox("Please Select Weight Type")
            ComboBox3.Select()
            Exit Sub
        End If

        Dim date1, date2 As Object

        date1 = (DateTimePicker1.Value).Date
        date2 = (DateTimePicker2.Value).Date

        sql1 = "select * from Weight where    [Weight Type]='" & ComboBox3.Text & "' and [Tare Weight Date] between #" & date1 & "#" & " And #" & date2 & "#"

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        a = rs1.RecordCount

        If a = 0 Then
            MsgBox("Data Not Found")
            Exit Sub
        End If

        Report_.CrystalReportViewer1.ReportSource = Nothing
        rs1.Requery()
        rpt.SetDataSource(rs1)
        Report_.CrystalReportViewer1.ReportSource = rpt
        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")
    End Sub
End Class