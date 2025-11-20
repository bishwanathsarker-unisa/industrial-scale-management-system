Imports System.Data.SqlClient

Public Class Daily_Report
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private dt As New DataTable
    Private ds As New WeightReport
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        '        On Error GoTo LocalError

        '        Dim rpt As New Report_Monthly
        '        Dim sql As String
        '        Dim sql1 As String
        '        Dim a As Short
        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset
        '        Dim rs1 As New ADODB.Recordset

        '        sql1 = "select * from Weight where [Tare Weight Date] = #" & (DateTimePicker1.Value).Date & "#"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        a = rs1.RecordCount
        '        If a = 0 Then
        '            MsgBox("Data Not Found")

        '            Exit Sub
        '        End If

        '        Report_.CrystalReportViewer1.ReportSource = Nothing
        '        rs1.Requery()
        '        rpt.SetDataSource(rs1)
        '        Report_.CrystalReportViewer1.ReportSource = rpt
        '        Report_.Show()
        '        'Me.Close()
        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)




        Try
            con.Open()
            Dim date1 As DateTime
            date1 = DateTimePicker1.Value.ToString("yyyy-MM-dd")
            Dim sql1 As String = "Select * from Weight where [Tare Weight Date] = '" & date1 & "'"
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
                r(9) = rd("Operator Name").ToString
                r(10) = rd("Net Weight Operator").ToString
                r(11) = rd("Station Number").ToString
                r(12) = rd("Net Station Number").ToString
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
            Dim rpt As New Report_Daily
            rpt.SetDataSource(ds.Tables(1))
            rpt.SetParameterValue("comp", compName)
            rpt.SetParameterValue("addr", address)
            rpt.SetParameterValue("mindt", DateTimePicker1.Value.ToString("dd-MM-yyyy"))
            Report_.CrystalReportViewer1.ReportSource = Nothing

            Report_.CrystalReportViewer1.ReportSource = rpt

            Report_.Show()

            Exit Sub
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub Daily_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            dt.Columns.Add(New DataColumn("Operator Name"))
            dt.Columns.Add(New DataColumn("Net Weight Operator"))
            dt.Columns.Add(New DataColumn("Station Number"))
            dt.Columns.Add(New DataColumn("Net Station Number"))

            ds.Tables.Add(dt)
        End If
    End Sub
End Class
