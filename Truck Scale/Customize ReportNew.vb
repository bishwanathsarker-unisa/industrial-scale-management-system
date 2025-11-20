Imports System.Data.SqlClient
Public Class Customize_ReportNew

    Private dt As New DataTable
    Private ds As New WeightReport
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private Sub Customize_Report_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'On Error GoTo LocalError
        If ds.Tables.Count < 2 Then
            dt.Columns.Clear()
            dt.Columns.Add(New DataColumn("ID"))
            dt.Columns.Add(New DataColumn("Matrial Name"))
            dt.Columns.Add(New DataColumn("Quantity"))
            dt.Columns.Add(New DataColumn("Truck No"))
            dt.Columns.Add(New DataColumn("Client Name"))
            dt.Columns.Add(New DataColumn("Gross Weight"))
            dt.Columns.Add(New DataColumn("Tare Weight"))
            dt.Columns.Add(New DataColumn("Tare Weight Date"))
            dt.Columns.Add(New DataColumn("Challan No"))

            ds.Tables.Add(dt)
        End If

        'Dim sql1 As Object
        'Dim sql3 As Object
        'Dim sql4 As Object

        'Dim rs1 As New ADODB.Recordset
        'Dim rs3 As New ADODB.Recordset
        'Dim rs4 As New ADODB.Recordset

        'sql1 = "select * from matrial "
        'sql3 = "select * from Client order by [Client Code]"
        'sql4 = "select DISTINCT [Truck No] from Weight"

        'If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        'rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'rs3.Open(sql3, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        'rs4.Open(sql4, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        'ComboBox1.Items.Clear()
        'ComboBox2.Items.Clear()
        'ComboBox6.Items.Clear()
        'ComboBox4.Items.Clear()
        'ComboBox5.Items.Clear()
        'ComboBox7.Items.Clear()
        'rs3.MoveFirst()
        'Do While Not rs3.EOF

        '    ComboBox1.Items.Add(rs3.Fields("Client Name").Value)
        '    rs3.MoveNext()
        'Loop

        'rs1.MoveFirst()
        'Do While Not rs1.EOF

        '    ComboBox2.Items.Add(rs1.Fields("Matrial Name").Value)
        '    rs1.MoveNext()
        'Loop

        'Do While Not rs4.EOF

        '    ComboBox7.Items.Add(rs4.Fields("Truck No").Value)
        '    rs4.MoveNext()
        'Loop

        'ComboBox4.Items.Add("IN WEIGHT")
        'ComboBox4.Items.Add("OUT WEIGHT")
        'ComboBox5.Items.Add("IN WEIGHT")
        'ComboBox5.Items.Add("OUT WEIGHT")
        'ComboBox6.Items.Add("IN WEIGHT")
        'ComboBox6.Items.Add("OUT WEIGHT")

        'DateTimePicker1.Value = Today.Date
        'DateTimePicker2.Value = Today.Date
        'DateTimePicker3.Value = Today.Date
        'DateTimePicker4.Value = Today.Date
        'DateTimePicker5.Value = Today.Date
        'DateTimePicker6.Value = Today.Date
        'DateTimePicker7.Value = Today.Date
        'DateTimePicker8.Value = Today.Date





        ComboBox1.Items.Clear()
        ComboBox2.Items.Clear()
        ComboBox6.Items.Clear()
        ComboBox4.Items.Clear()
        ComboBox5.Items.Clear()
        ComboBox7.Items.Clear()

        Try
            con.Open()
            Dim sql As String = "select [Matrial Name] from Matrial"
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader

            While rd.Read
                ComboBox2.Items.Add(rd(0))
            End While
            rd.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


        Try
            con.Open()
            Dim sql1 As String = "select [Client Name] from Client"
            Dim cmd1 As New SqlCommand(sql1, con)
            Dim rd1 As SqlDataReader = cmd1.ExecuteReader
            While rd1.Read
                ComboBox1.Items.Add(rd1(0))
            End While
            rd1.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


        Try
            con.Open()
            Dim sql2 As String = "select [Truck No] from Weight"
            Dim cmd2 As New SqlCommand(sql2, con)
            Dim rd2 As SqlDataReader = cmd2.ExecuteReader
            While rd2.Read
                ComboBox7.Items.Add(rd2(0))
            End While
            rd2.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


        ComboBox4.Items.Add("IN WEIGHT")
        ComboBox4.Items.Add("OUT WEIGHT")
        ComboBox5.Items.Add("IN WEIGHT")
        ComboBox5.Items.Add("OUT WEIGHT")
        ComboBox6.Items.Add("IN WEIGHT")
        ComboBox6.Items.Add("OUT WEIGHT")

        DateTimePicker1.Value.ToString("yyyy-MM-dd")
        DateTimePicker2.Value.ToString("yyyy-MM-dd")
        DateTimePicker3.Value.ToString("yyyy-MM-dd")
        DateTimePicker4.Value.ToString("yyyy-MM-dd")
        DateTimePicker5.Value.ToString("yyyy-MM-dd")
        DateTimePicker6.Value.ToString("yyyy-MM-dd")
        DateTimePicker7.Value.ToString("yyyy-MM-dd")
        DateTimePicker8.Value.ToString("yyyy-MM-dd")


        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)

    End Sub


    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        On Error GoTo LocalError

        Dim rpt As New CustomAll 'Date_to_Date_Report
        ' Dim sql As String
        Dim sql1 As String = ""
        Dim a As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset

        If CheckBox1.Checked = False And ComboBox4.Text = "" Then
            MsgBox("Please Select Weight Type")
            ComboBox4.Select()
            Exit Sub
        End If

        Dim date1, date2 As DateTime

        date1 = DateTimePicker4.Value.ToString("yyyy-MM-dd")
        date2 = DateTimePicker3.Value.ToString("yyyy-MM-dd")
        If CheckBox1.Checked = False Then
            sql1 = "select * from Weight where    [Weight Type]='" & ComboBox4.Text & "' and [Tare Weight Date] between '" & date1 & "'" & " And '" & date2 & "'"
        Else
            sql1 = "select * from Weight where    [Tare Weight Date] between '" & date1 & "'" & " And '" & date2 & "'"

        End If

        con.Open()

        Dim cmd1 As New SqlCommand(sql1, con)
        Dim rd As SqlDataReader = cmd1.ExecuteReader
        ' Dim count As Integer = cmd1.ExecuteNonQuery()
        'MsgBox(" Data Deleted")
        'rd1.Close()
        dt.Rows.Clear()
        Dim TOT1, TOT2 As Integer
        While rd.Read
            Dim q, GW, TW As Int16
            Dim tdt As String
            If rd("Quantity") Is DBNull.Value Then
                q = 0
            Else
                q = rd("Quantity")
            End If
            If rd("Gross Weight") Is DBNull.Value Then
                GW = 0
            Else
                GW = rd("Gross Weight")
            End If
            If rd("Tare Weight") Is DBNull.Value Then
                TW = 0
            Else
                TW = rd("Tare Weight")
            End If
            If rd("Tare Weight Date") Is DBNull.Value Then
                tdt = ""
            Else
                Dim td As Date = rd("Tare Weight Date")
                tdt = Format(td, "dd/MM/yyyy")
            End If
            Dim r As DataRow = dt.NewRow()

            r.BeginEdit()
            r(0) = rd("ID").ToString()
            r(1) = rd("Matrial Name").ToString()
            r(2) = q
            r(3) = rd("Truck No").ToString()
            r(4) = rd("Client Name").ToString()
            r(5) = GW
            r(6) = TW
            r(7) = tdt
            r(8) = rd("Challan No").ToString()
            TOT1 += GW
            TOT2 += TW
            r.EndEdit()
            dt.Rows.Add(r)
        End While
        rd.Close()
        Dim compName, address As String
        Dim sql As String = "Select * from Setup"
        Dim cmd As New SqlCommand(sql, con)
        Dim rr As SqlDataReader = cmd.ExecuteReader
        While rr.Read
            compName = rr(1)
            address = rr(2)
        End While
        rr.Close()
        con.Close()
        ' Dim rpt As New Report_Daily
        rpt.SetDataSource(ds.Tables(1))
        rpt.SetParameterValue("comp", compName)
        rpt.SetParameterValue("addr", address)
        rpt.SetParameterValue("wtype", ComboBox4.Text)
        Report_.CrystalReportViewer1.ReportSource = Nothing

        Report_.CrystalReportViewer1.ReportSource = rpt

        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Me.Close()
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        Me.Close()
    End Sub

    Private Sub Button11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button11.Click
        Me.Close()
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        On Error GoTo LocalError

        Dim rpt As New ClientWise 'Date_to_Date_Report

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

        If CheckBox2.Checked = False And ComboBox5.Text = "" Then
            MsgBox("Please Select Weight Type")
            ComboBox5.Select()
            Exit Sub
        End If
        Dim date1, date2 As DateTime

        date1 = DateTimePicker6.Value.ToString("yyyy-MM-dd")
        date2 = DateTimePicker5.Value.ToString("yyyy-MM-dd")
        If CheckBox2.Checked = False Then
            sql1 = "select * from Weight where  [Client Name]='" & ComboBox1.Text & "' and [Weight Type]='" & ComboBox5.Text & "' and [Tare Weight Date] between '" & date1 & "'" & " And '" & date2 & "'"
        Else
            sql1 = "select * from Weight where  [Client Name]='" & ComboBox1.Text & "'  and [Tare Weight Date] between '" & date1 & "'" & " And '" & date2 & "'"

        End If
        con.Open()

        Dim cmd1 As New SqlCommand(sql1, con)
        Dim rd As SqlDataReader = cmd1.ExecuteReader
        ' Dim count As Integer = cmd1.ExecuteNonQuery()
        'MsgBox(" Data Deleted")
        'rd1.Close()
        dt.Rows.Clear()
        Dim TOT1, TOT2 As Integer
        While rd.Read
            Dim q, GW, TW As Int16
            Dim tdt As String
            If rd("Quantity") Is DBNull.Value Then
                q = 0
            Else
                q = rd("Quantity")
            End If
            If rd("Gross Weight") Is DBNull.Value Then
                GW = 0
            Else
                GW = rd("Gross Weight")
            End If
            If rd("Tare Weight") Is DBNull.Value Then
                TW = 0
            Else
                TW = rd("Tare Weight")
            End If
            If rd("Tare Weight Date") Is DBNull.Value Then
                tdt = ""
            Else
                Dim td As Date = rd("Tare Weight Date")
                tdt = Format(td, "dd/MM/yyyy")
            End If
            Dim r As DataRow = dt.NewRow()

            r.BeginEdit()
            r(0) = rd("ID").ToString()
            r(1) = rd("Matrial Name").ToString()
            r(2) = q
            r(3) = rd("Truck No").ToString()
            r(4) = rd("Client Name").ToString()
            r(5) = GW
            r(6) = TW
            r(7) = tdt
            r(8) = rd("Challan No").ToString()
            TOT1 += GW
            TOT2 += TW
            r.EndEdit()
            dt.Rows.Add(r)
        End While
        rd.Close()
        Dim compName, address As String
        Dim sql As String = "Select * from Setup"
        Dim cmd As New SqlCommand(sql, con)
        Dim rr As SqlDataReader = cmd.ExecuteReader
        While rr.Read
            compName = rr(1)
            address = rr(2)
        End While
        rr.Close()
        con.Close()
        ' Dim rpt As New Report_Daily
        rpt.SetDataSource(ds.Tables(1))
        rpt.SetParameterValue("comp", compName)
        rpt.SetParameterValue("addr", address)
        rpt.SetParameterValue("wtype", ComboBox5.Text)
        rpt.SetParameterValue("client", ComboBox1.Text)
        Report_.CrystalReportViewer1.ReportSource = Nothing

        Report_.CrystalReportViewer1.ReportSource = rpt

        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        On Error GoTo LocalError

        Dim rpt As New MatWise 'Date_to_Date_Report
        ' Dim sql As String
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
        If CheckBox3.Checked = False And ComboBox6.Text = "" Then
            MsgBox("Please Select Weight Type")
            ComboBox6.Select()
            Exit Sub
        End If

        Dim date1, date2 As DateTime

        date1 = DateTimePicker8.Value.ToString("yyyy-MM-dd")
        date2 = DateTimePicker7.Value.ToString("yyyy-MM-dd")
        If CheckBox3.Checked = False Then
            sql1 = "select * from Weight where  [Matrial Name]='" & ComboBox2.Text & "' and [Weight Type]='" & ComboBox6.Text & "' and [Tare Weight Date] between '" & date1 & "'" & " And '" & date2 & "'"
        Else
            sql1 = "select * from Weight where  [Matrial Name]='" & ComboBox2.Text & "' and [Tare Weight Date] between '" & date1 & "'" & " And '" & date2 & "'"

        End If
        con.Open()

        Dim cmd1 As New SqlCommand(sql1, con)
        Dim rd As SqlDataReader = cmd1.ExecuteReader
        ' Dim count As Integer = cmd1.ExecuteNonQuery()
        'MsgBox(" Data Deleted")
        'rd1.Close()
        dt.Rows.Clear()
        Dim TOT1, TOT2 As Integer
        While rd.Read
            Dim q, GW, TW As Int16
            Dim tdt As String
            If rd("Quantity") Is DBNull.Value Then
                q = 0
            Else
                q = rd("Quantity")
            End If
            If rd("Gross Weight") Is DBNull.Value Then
                GW = 0
            Else
                GW = rd("Gross Weight")
            End If
            If rd("Tare Weight") Is DBNull.Value Then
                TW = 0
            Else
                TW = rd("Tare Weight")
            End If
            If rd("Tare Weight Date") Is DBNull.Value Then
                tdt = ""
            Else
                Dim td As Date = rd("Tare Weight Date")
                tdt = Format(td, "dd/MM/yyyy")
            End If
            Dim r As DataRow = dt.NewRow()

            r.BeginEdit()
            r(0) = rd("ID").ToString()
            r(1) = rd("Matrial Name").ToString()
            r(2) = q
            r(3) = rd("Truck No").ToString()
            r(4) = rd("Client Name").ToString()
            r(5) = GW
            r(6) = TW
            r(7) = tdt
            r(8) = rd("Challan No").ToString()
            TOT1 += GW
            TOT2 += TW
            r.EndEdit()
            dt.Rows.Add(r)
        End While
        rd.Close()
        Dim compName, address As String
        Dim sql As String = "Select * from Setup"
        Dim cmd As New SqlCommand(sql, con)
        Dim rr As SqlDataReader = cmd.ExecuteReader
        While rr.Read
            compName = rr(1)
            address = rr(2)
        End While
        rr.Close()
        con.Close()
        ' Dim rpt As New Report_Daily
        rpt.SetDataSource(ds.Tables(1))
        rpt.SetParameterValue("comp", compName)
        rpt.SetParameterValue("addr", address)
        rpt.SetParameterValue("wtype", ComboBox6.Text)
        rpt.SetParameterValue("client", ComboBox2.Text)
        Report_.CrystalReportViewer1.ReportSource = Nothing

        Report_.CrystalReportViewer1.ReportSource = rpt

        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            ComboBox4.Enabled = False
        Else
            ComboBox4.Enabled = True
        End If


    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked Then
            ComboBox5.Enabled = False
        Else
            ComboBox5.Enabled = True
        End If
    End Sub

    Private Sub CheckBox3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox3.CheckedChanged
        If CheckBox3.Checked Then
            ComboBox6.Enabled = False
        Else
            ComboBox6.Enabled = True
        End If
    End Sub

    Private Sub TabPage4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabPage4.Click

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        On Error GoTo LocalError

        Dim rpt As New truckWise 'Date_to_Date_Report
        'Dim sql As String
        Dim sql1 As String
        Dim a As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset
        If ComboBox7.Text = "" Then
            MsgBox("Please Select Truck No")
            ComboBox2.Select()
            Exit Sub
        End If


        Dim date1, date2 As DateTime

        date1 = DateTimePicker2.Value.ToString("yyyy-MM-dd")
        date2 = DateTimePicker1.Value.ToString("yyyy-MM-dd")

        sql1 = "select * from Weight where  [Truck No]='" & ComboBox7.Text & "' and [Tare Weight Date] between '" & date1 & "'" & " And '" & date2 & "'"

        con.Open()

        Dim cmd1 As New SqlCommand(sql1, con)
        Dim rd As SqlDataReader = cmd1.ExecuteReader
        ' Dim count As Integer = cmd1.ExecuteNonQuery()
        'MsgBox(" Data Deleted")
        'rd1.Close()
        dt.Rows.Clear()
        Dim TOT1, TOT2 As Integer
        While rd.Read
            Dim q, GW, TW As Int16
            Dim tdt As String
            If rd("Quantity") Is DBNull.Value Then
                q = 0
            Else
                q = rd("Quantity")
            End If
            If rd("Gross Weight") Is DBNull.Value Then
                GW = 0
            Else
                GW = rd("Gross Weight")
            End If
            If rd("Tare Weight") Is DBNull.Value Then
                TW = 0
            Else
                TW = rd("Tare Weight")
            End If
            If rd("Tare Weight Date") Is DBNull.Value Then
                tdt = ""
            Else
                Dim td As Date = rd("Tare Weight Date")
                tdt = Format(td, "dd/MM/yyyy")
            End If
            Dim r As DataRow = dt.NewRow()

            r.BeginEdit()
            r(0) = rd("ID").ToString()
            r(1) = rd("Matrial Name").ToString()
            r(2) = q
            r(3) = rd("Truck No").ToString()
            r(4) = rd("Client Name").ToString()
            r(5) = GW
            r(6) = TW
            r(7) = tdt
            r(8) = rd("Challan No").ToString()
            TOT1 += GW
            TOT2 += TW
            r.EndEdit()
            dt.Rows.Add(r)
        End While
        rd.Close()
        Dim compName, address As String
        Dim sql As String = "Select * from Setup"
        Dim cmd As New SqlCommand(sql, con)
        Dim rr As SqlDataReader = cmd.ExecuteReader
        While rr.Read
            compName = rr(1)
            address = rr(2)
        End While
        rr.Close()
        con.Close()
        ' Dim rpt As New Report_Daily
        rpt.SetDataSource(ds.Tables(1))
        rpt.SetParameterValue("comp", compName)
        rpt.SetParameterValue("addr", address)
        'rpt.SetParameterValue("wtype", ComboBox5.Text)
        rpt.SetParameterValue("client", ComboBox7.Text)
        Report_.CrystalReportViewer1.ReportSource = Nothing

        Report_.CrystalReportViewer1.ReportSource = rpt

        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description, , "IAEC Soft")
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub TabPage2_Click(sender As Object, e As EventArgs) Handles TabPage2.Click

    End Sub

    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub
End Class