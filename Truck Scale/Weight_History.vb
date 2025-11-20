
Imports CrystalReportsApplication1.CrystalReport1
Imports CrystalDecisions.Shared
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data.SqlClient

Public Class Weight_History
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)


    Private Sub Form10_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        On Error GoTo LocalError
        '        Dim sql As String

        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset

        '        'center
        '        sql = "select * from weight ORDER BY ID desc"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        ComboBox1.Items.Clear()
        '        rs.MoveFirst()
        '        Do While Not rs.EOF

        '            ComboBox1.Items.Add(rs.Fields("ID").Value)
        '            rs.MoveNext()
        '        Loop

        '        Label34.Text = ""
        '        Label33.Text = ""
        '        Label3.Text = ""
        '        Label4.Text = ""
        '        Label5.Text = ""
        '        Label6.Text = ""
        '        Label35.Text = ""
        '        Label7.Text = ""
        '        Label8.Text = ""
        '        Label9.Text = ""
        '        Label10.Text = ""
        '        Label23.Text = ""
        '        Label24.Text = ""
        '        Label31.Text = ""
        '        Label36.Text = ""
        '        Label32.Text = ""
        '        Label37.Text = ""
        '        Label25.Text = ""
        '        Label26.Text = ""
        '        TextBox1.Text = ""
        '        ComboBox1.Text = ""


        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)




        ComboBox1.Items.Clear()
        Label24.Text = ""
        Label33.Text = ""
        Label34.Text = ""
        Label3.Text = ""
        Label41.Text = ""
        Label4.Text = ""
        Label5.Text = ""
        TextBox1.Text = ""
        Label35.Text = ""
        Label5.Text = ""
        Label8.Text = ""
        Label9.Text = ""
        Label10.Text = ""
        Label23.Text = ""
        Label24.Text = ""
        Label25.Text = ""
        Label31.Text = ""
        Label3.Text = ""
        Label26.Text = ""
        Label32.Text = ""
        Label36.Text = ""
        Label37.Text = ""
        Label38.Text = ""
        Label4.Text = ""
        Label7.Text = ""
        Label43.Text = ""
        Label45.Text = ""
        Label47.Text = ""
        Label49.Text = ""
        Label51.Text = ""

        Try
            con.Open()
            Dim sql As String = "Select [ID] from [Weight] where [Weight Finish]=" & 1 & " ORDER BY ID DESC"
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            ComboBox1.Items.Clear()
            While rd.Read
                ComboBox1.Items.Add(rd(0))
            End While
            rd.Close()
            con.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


    End Sub

    Private Sub ComboBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox1.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then
            On Error GoTo LocalError
            Dim sql As String

            'Set rs = New ADODB.Recordset
            Dim rs As New ADODB.Recordset
            Label34.Text = ""
            Label33.Text = ""
            Label3.Text = ""
            Label4.Text = ""
            Label5.Text = ""
            Label6.Text = ""
            Label35.Text = ""
            Label7.Text = ""
            Label8.Text = ""
            Label9.Text = ""
            Label10.Text = ""
            Label23.Text = ""
            Label24.Text = ""
            Label31.Text = ""
            Label36.Text = ""
            Label32.Text = ""
            Label37.Text = ""
            Label25.Text = ""
            Label26.Text = ""
            'center
            'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
            sql = "select * from Weight where [ID]=" & ComboBox1.Text

            If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
            rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


            If rs.RecordCount = 0 Then

                Exit Sub
            End If

            Label34.Text = rs.Fields("Weight Type").Value
            Label33.Text = rs.Fields("Matrial id").Value
            Label3.Text = rs.Fields("Quantity").Value
            Label4.Text = rs.Fields("operator name").Value
            Label5.Text = rs.Fields("Driver Name").Value
            Label6.Text = rs.Fields("Truck no").Value
            Label35.Text = rs.Fields("Client code").Value
            Label7.Text = rs.Fields("Client type").Value
            Label8.Text = rs.Fields("Matrial Name").Value
            Label9.Text = rs.Fields("client Name").Value
            Label10.Text = rs.Fields("company").Value
            Label23.Text = rs.Fields("Address").Value
            Label24.Text = rs.Fields("tele fax e-mail").Value
            Label31.Text = rs.Fields("Gross Weight Date").Value
            Label36.Text = rs.Fields("Gross Weight Time").Value
            Label32.Text = rs.Fields("Tare Weight Date").Value
            Label37.Text = rs.Fields("Tare Weight Time").Value
            Label25.Text = rs.Fields("Gross Weight").Value
            Label26.Text = rs.Fields("Tare Weight").Value
            Label41.Text = rs.Fields("Challan No").Value

        End If
        'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        '        On Error GoTo LocalError
        '        Dim sql As String

        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset
        '        Label34.Text = ""
        '        Label33.Text = ""
        '        Label3.Text = ""
        '        Label4.Text = ""
        '        Label5.Text = ""
        '        Label6.Text = ""

        '        Label35.Text = ""
        '        TextBox1.Text = ""

        '        Label7.Text = ""
        '        Label8.Text = ""
        '        Label9.Text = ""
        '        Label10.Text = ""
        '        Label23.Text = ""
        '        Label24.Text = ""
        '        Label31.Text = ""
        '        Label36.Text = ""
        '        Label32.Text = ""
        '        Label37.Text = ""
        '        Label25.Text = ""
        '        Label26.Text = ""
        '        'center
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        sql = "select * from Weight where [ID]=" & ComboBox1.Text

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


        '        If rs.RecordCount = 0 Then

        '            Exit Sub
        '        End If

        '        Label34.Text = rs.Fields("Weight Type").Value
        '        Label33.Text = rs.Fields("Matrial id").Value
        '        Label3.Text = rs.Fields("Quantity").Value
        '        Label4.Text = rs.Fields("operator name").Value
        '        Label5.Text = rs.Fields("Driver Name").Value
        '        Label6.Text = rs.Fields("Truck no").Value
        '        TextBox1.Text = rs.Fields("Truck no").Value
        '        Label35.Text = rs.Fields("Client code").Value
        '        Label7.Text = rs.Fields("Client type").Value
        '        Label8.Text = rs.Fields("Matrial Name").Value
        '        Label9.Text = rs.Fields("client Name").Value
        '        Label10.Text = rs.Fields("company").Value
        '        Label23.Text = rs.Fields("Address").Value
        '        Label24.Text = rs.Fields("tele fax e-mail").Value
        '        Label31.Text = rs.Fields("Gross Weight Date").Value
        '        Label36.Text = rs.Fields("Gross Weight Time").Value
        '        Label32.Text = rs.Fields("Tare Weight Date").Value
        '        Label37.Text = rs.Fields("Tare Weight Time").Value
        '        Label25.Text = rs.Fields("Gross Weight").Value
        '        Label26.Text = rs.Fields("Tare Weight").Value
        '        Label41.Text = rs.Fields("Challan No").Value
        '        Exit Sub

        'LocalError:
        '        'MsgBox Err.Number & " - " & Err.Description
        '        Resume Next

        Try
            con.Open()
            Dim queryString As String = "select [Weight Type],[Matrial ID],Quantity,[Challan No],[Operator Name],[Driver Name],[Truck No],[Client Code],[Client Type],[Matrial Name],[Client Name],Company,Address,[Tele Fax E-mail],[Gross Weight],[Gross Weight Date],[Gross Weight Time],[Tare Weight],[Tare Weight Date],[Tare Weight Time],[Station Location],[Station Number],[Net Station Location],[Net Station Number],[Net Weight Operator] from Weight where [ID]= '" & ComboBox1.Text & "' and [Weight Finish]=" & 1 & ""
            Dim SqlCommand As New SqlCommand(queryString, con)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                Label34.Text = rdr(0)
                Label33.Text = rdr(1)
                Label3.Text = rdr(2)
                Label41.Text = rdr(3)
                Label4.Text = rdr(4)
                Label5.Text = rdr(5)
                TextBox1.Text = rdr(6)

                Label35.Text = rdr(7)
                Label7.Text = rdr(8)
                Label8.Text = rdr(9)
                Label9.Text = rdr(10)
                Label10.Text = rdr(11)
                Label23.Text = rdr(12)
                Label24.Text = rdr(13)

                Label25.Text = rdr(14)
                Label31.Text = rdr(15)
                Label36.Text = Convert.ToDateTime(rdr(16)).ToLongTimeString

                Label26.Text = rdr(17)
                Label32.Text = rdr(18)
                Label37.Text = Convert.ToDateTime(rdr(19)).ToLongTimeString
                Label45.Text = rdr(20)
                Label47.Text = rdr(21)
                Label49.Text = rdr(22)
                Label51.Text = rdr(23)
                Label43.Text = rdr(24)

            End While
            rdr.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try






    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        On Error GoTo LocalError

        If ComboBox1.Text = "" Then
            MsgBox("Please Select The ID")
            ComboBox1.BackColor = Color.Yellow

            Exit Sub
            'ElseIf Label32.Text = "" Then
            '    MsgBox("Please Second Weight")
            '    Exit Sub
        End If



        Dim rpt As New Report_one3

        'Dim sql As String
        'Dim sql1 As String
        'Dim a As Short
        ''Set rs = New ADODB.Recordset
        'Dim rs As New ADODB.Recordset
        'Dim rs1 As New ADODB.Recordset

        'sql1 = "Select * from Weight where ID = " & ComboBox1.Text

        'If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        'rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


        ' ReportCreation(rs1, 3)
        'CreateReportNew(rs1, 1)
        If My.MySettings.Default.ReportPerPage = 1 Then
            CreateReportNewOneSub(ComboBox1.Text)
        ElseIf My.MySettings.Default.ReportPerPage = 2 Then
            CreateReportTwo(ComboBox1.Text)
        ElseIf My.MySettings.Default.ReportPerPage = 3 Then
            CreateReportThree(ComboBox1.Text)
        End If
        Exit Sub


        ' a = rs1.RecordCount

        Report_.CrystalReportViewer1.ReportSource = Nothing
        'rs1.Requery()
        'rpt.SetDataSource(rs1)
        ' rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperEnvelopeDL
        Report_.CrystalReportViewer1.ReportSource = rpt

        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        Me.Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        '        On Error GoTo LocalError
        '        ' Dim rpt As New Report_one3
        '        Dim rpt As New ReportOneSubReport
        '        Dim sql As String
        '        Dim sql1 As String
        '        Dim a As Short
        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset
        '        Dim rs1 As New ADODB.Recordset

        '        sql1 = "Select * from Weight where ID = " & ComboBox1.Text

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


        '        'PrintReportNewOneSub(rs1)
        '        If My.MySettings.Default.ReportPerPage = 1 Then
        '            PrintReportNewOneSub(rs1)
        '        ElseIf My.MySettings.Default.ReportPerPage = 2 Then
        '            PrintReportTwo(rs1)
        '        ElseIf My.MySettings.Default.ReportPerPage = 3 Then
        '            PrintReportThree(rs1)
        '        End If
        '        'rs1.Requery()
        '        'rpt.SetDataSource(rs1)

        '        'rpt.PrintToPrinter(1, False, 1, 1)

        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)

        If ComboBox1.Text = "" Then
            MsgBox("Please Select The ID")
            ComboBox1.BackColor = Color.Yellow
            Exit Sub
        End If


        Try
            con.Open()
            Dim sql As String = "Select * from Weight where ID = " & ComboBox1.Text
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader

            If My.MySettings.Default.ReportPerPage = 1 Then
                PrintReportNewOneSub(ComboBox1.Text)
            ElseIf My.MySettings.Default.ReportPerPage = 2 Then
                PrintReportTwo(ComboBox1.Text)
            ElseIf My.MySettings.Default.ReportPerPage = 3 Then
                PrintReportThree(ComboBox1.Text)
            End If
            rd.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try


    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If Label25.Text = "" Then
            Label38.Text = ""
            Exit Sub
        End If

        If Label26.Text = "" Then
            Label38.Text = ""
            Exit Sub
        End If

        Dim a As Integer
        Dim b As Integer
        a = Val(Label25.Text)
        b = Val(Label26.Text)
        If a < b Then
            Label38.Text = Val(Label26.Text) - Val(Label25.Text)
        End If
        If a > b Then
            Label38.Text = Val(Label25.Text) - Val(Label26.Text)
        End If
    End Sub

    Private Sub Label41_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label41.Click

    End Sub

    Private Sub Label40_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label40.Click

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        On Error GoTo LocalError
        Dim path As String

        If ComboBox1.Text = "" Then
            MsgBox("Please Select The ID")

            Exit Sub

        End If




        Dim sql As String


        sql = "Select * from Weight where ID = " & ComboBox1.Text


        Dim rp As New Report.Report_View
        'path = Application.StartupPath & "\..\..\Report one1.rpt"
        path = Application.StartupPath & "\Report one1.rpt"
        rp.Scale_Report(sql, path)


        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Private Sub Label33_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label33.Click

    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress

        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then


            On Error GoTo LocalError
            Dim sql As String

            'Set rs = New ADODB.Recordset
            Dim rs As New ADODB.Recordset
            Label34.Text = ""
            Label33.Text = ""
            Label3.Text = ""
            Label4.Text = ""
            Label5.Text = ""
            Label6.Text = ""
            Label35.Text = ""
            Label7.Text = ""
            Label8.Text = ""
            Label9.Text = ""
            Label10.Text = ""
            Label23.Text = ""
            Label24.Text = ""
            Label31.Text = ""
            Label36.Text = ""
            Label32.Text = ""
            Label37.Text = ""
            Label25.Text = ""
            Label26.Text = ""
            'center
            'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
            sql = "Select * from Weight where [Truck no]='" & TextBox1.Text & "'"

            If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
            rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


            If rs.RecordCount = 0 Then

                Exit Sub
            End If

            Label34.Text = rs.Fields("Weight Type").Value
            Label33.Text = rs.Fields("Matrial id").Value
            Label3.Text = rs.Fields("Quantity").Value
            Label4.Text = rs.Fields("operator name").Value
            Label5.Text = rs.Fields("Driver Name").Value
            Label6.Text = rs.Fields("Truck no").Value

            Label35.Text = rs.Fields("Client code").Value
            Label7.Text = rs.Fields("Client type").Value
            Label8.Text = rs.Fields("Matrial Name").Value
            Label9.Text = rs.Fields("client Name").Value
            Label10.Text = rs.Fields("company").Value
            Label23.Text = rs.Fields("Address").Value
            Label24.Text = rs.Fields("tele fax e-mail").Value
            Label31.Text = rs.Fields("Gross Weight Date").Value
            Label36.Text = rs.Fields("Gross Weight Time").Value
            Label32.Text = rs.Fields("Tare Weight Date").Value
            Label37.Text = rs.Fields("Tare Weight Time").Value
            Label25.Text = rs.Fields("Gross Weight").Value
            Label26.Text = rs.Fields("Tare Weight").Value
            Label41.Text = rs.Fields("Challan No").Value
            ComboBox1.Text = rs.Fields("id").Value
        End If


        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
            'eventArgs.Handled = True
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next


    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim cryRpt As New ReportDocument
        Dim crtableLogoninfos As New TableLogOnInfos
        Dim crtableLogoninfo As New TableLogOnInfo
        Dim crConnectionInfo As New ConnectionInfo
        Dim CrTables As Tables
        Dim CrTable As Table
        Dim path As String

        path = Application.StartupPath

        cryRpt.Load(Application.StartupPath & "\..\..\Report one1.rpt")

        With crConnectionInfo
            .ServerName = path & "\Truck Scale.mdb"
            .DatabaseName = path & "\Truck Scale.mdb"
            .Password = "hafs1234hafsa"
        End With

        CrTables = cryRpt.Database.Tables
        For Each CrTable In CrTables
            crtableLogoninfo = CrTable.LogOnInfo
            crtableLogoninfo.ConnectionInfo = crConnectionInfo
            CrTable.ApplyLogOnInfo(crtableLogoninfo)
        Next

        Report_.CrystalReportViewer1.ReportSource = cryRpt
        Report_.CrystalReportViewer1.Refresh()
        Report_.ShowDialog()

    End Sub

    Private Sub Button5_MouseDown(sender As Object, e As MouseEventArgs) Handles Button5.MouseDown

    End Sub

    Private Sub Button3_MouseLeave(sender As Object, e As EventArgs) Handles Button3.MouseLeave
        'Button3.Image = My.Resources.Prt_0
    End Sub

    Private Sub Button3_MouseMove(sender As Object, e As MouseEventArgs) Handles Button3.MouseMove
        ' Button3.Image = My.Resources.Prt_1
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        'Button1.Image = My.Resources.Report_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        ' Button1.Image = My.Resources.Report_00
    End Sub

    Private Sub Button1_MouseHover(sender As Object, e As EventArgs) Handles Button1.MouseHover

    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        ' Button2.Image = My.Resources.Cls_1
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        'Button2.Image = My.Resources.Cls_0
    End Sub

    Private Sub Button2_KeyUp(sender As Object, e As KeyEventArgs) Handles Button2.KeyUp

    End Sub
End Class