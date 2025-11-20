Imports System.Data.SqlClient
Public Class Net_Weight
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Private con1 As New SqlConnection(conStr)
    Private con2 As New SqlConnection(conStr)
    Private con3 As New SqlConnection(conStr)
    Private con4 As New SqlConnection(conStr)
    Private con5 As New SqlConnection(conStr)
    Private Firstload As Boolean

    Private Sub Form13_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '        On Error GoTo LocalError
        '        Dim sql As String
        '        ' Dim sql1 As String
        '        'Dim sql2 As String
        '        Dim sql3 As String
        '        ' Dim sql4 As String
        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset
        '        'Dim rs1 As New ADODB.Recordset
        '        'Dim rs2 As New ADODB.Recordset
        '        Dim rs3 As New ADODB.Recordset
        '        'Dim rs4 As New ADODB.Recordset
        '        'center
        '        sql = "select * from weight where [Weight Finish]=" & 0 & " ORDER BY ID desc"
        '        ' sql1 = "select * from Client"
        '        'sql2 = "select * from [Client Type]"
        '        sql3 = "select * from Matrial"
        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        '  rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        ' rs2.Open(sql2, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        rs3.Open(sql3, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        ' DataCombo4.RowSource = rs1
        '        'DataCombo4.ListField = "Client Code"
        '        ComboBox1.Items.Clear()
        '        ComboBox3.Items.Clear()
        '        Button2.Enabled = True

        '        rs.MoveFirst()
        '        Do While Not rs.EOF

        '            ComboBox1.Items.Add(rs.Fields("ID").Value)
        '            ComboBox3.Items.Add(rs.Fields("Truck no").Value)
        '            rs.MoveNext()

        '        Loop

        '        ComboBox2.Items.Clear()


        '        rs3.MoveFirst()
        '        Do While Not rs3.EOF

        '            ComboBox2.Items.Add(rs3.Fields("ID").Value)
        '            rs3.MoveNext()
        '        Loop
        '        ComboBox1.Text = ""
        '        ComboBox2.Text = ""
        '        ComboBox3.Text = ""

        '        Label8.Text = ""
        '        TextBox2.Text = ""
        '        TextBox3.Text = ""
        '        TextBox6.Text = ""
        '        Text1.Text = ""
        '        TextBox1.Text = ""
        '        Text2.Text = ""
        '        Text3.Text = ""
        '        TextBox4.Text = ""
        '        TextBox5.Text = ""
        '        Label8.Text = ""
        '        Text4.Text = ""
        '        Text5.Text = ""
        '        Text6.Text = ""
        '        Text7.Text = ""
        '        Label31.Text = ""
        '        Label3.Text = ""
        '        Label32.Text = ""
        '        Label4.Text = ""
        '        Label25.Text = ""
        '        Label26.Text = ""
        '        Label7.Text = ""
        '        Label10.Text = ""

        '        ComboBox2.Visible = False
        '        ComboBox1.Select()

        '        Timer2.Enabled = True
        '        ID_Select = False
        '        TruckNo_Select = False

        '        Exit Sub
        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)





        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        Text1.Text = ""
        Text2.Text = ""
        Text4.Text = ""
        Text5.Text = ""
        Text6.Text = ""
        Text7.Text = ""
        Label3.Text = ""
        Label4.Text = ""
        Label7.Text = ""
        Label8.Text = ""
        Label10.Text = ""
        Label25.Text = ""
        Label26.Text = ""
        Label31.Text = ""
        Label32.Text = ""
        Label41.Text = ""
        Label43.Text = ""
        ComboBox1.Items.Clear()
        ComboBox2.Items.Clear()
        ComboBox3.Items.Clear()
        ComboBox2.Visible = False
        ComboBox1.Select()
        Timer2.Enabled = True
        Label40.Text = Logon.ComboBox1.Text

        Firstload = True
        If Home.initialised = True Then
            Label45.Text = My.MySettings.Default.StationLocation
            Label46.Text = My.MySettings.Default.StationNumber
        End If

        Try
            con.Open()
            Dim sql As String = "Select [ID],[Truck No] from [Weight] Where [Weight Finish]=0 ORDER BY ID DESC"
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            ComboBox1.Items.Clear()
            ComboBox2.Items.Clear()
            ComboBox3.Items.Clear()
            While rd.Read
                ComboBox1.Items.Add(rd(0))
                ComboBox3.Items.Add(rd(1))
            End While
            rd.Close()
            con.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try



        Try
            con4.Open()
            Dim sql As String = "Select ID from [Matrial] ORDER BY [Matrial Name]"
            Dim cmd As New SqlCommand(sql, con4)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            ComboBox2.Items.Clear()
            While rd.Read
                ComboBox2.Items.Add(rd(0))
            End While
            rd.Close()
            con4.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con4.Close()
        End Try

    End Sub

    Private Sub ComboBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox1.KeyPress

        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then
            Dim sql As String

            'Set rs = New ADODB.Recordset
            Dim rs As New ADODB.Recordset

            sql = "select * from Weight where [ID]=" & ComboBox1.Text & " and [Weight Finish]=" & 0 & ""

            If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
            rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            If rs.RecordCount = 0 Then
                ComboBox1.Text = ""
                ComboBox2.Text = ""
                ComboBox3.Text = ""
                Label8.Text = ""
                TextBox2.Text = ""
                TextBox3.Text = ""
                TextBox6.Text = ""
                Text1.Text = ""
                TextBox1.Text = ""
                Text2.Text = ""
                Text3.Text = ""
                TextBox4.Text = ""
                TextBox5.Text = ""
                Label8.Text = ""
                Text4.Text = ""
                Text5.Text = ""
                Text6.Text = ""
                Text7.Text = ""
                Label31.Text = ""
                Label3.Text = ""
                Label32.Text = ""
                Label4.Text = ""
                Label25.Text = ""
                Label26.Text = ""
                Label7.Text = ""


                Exit Sub
            End If

            ID_Select = True

            Label8.Text = rs.Fields("Matrial Name").Value



            TextBox2.Text = rs.Fields("Weight Type").Value
            TextBox3.Text = rs.Fields("Matrial id").Value
            Text1.Text = rs.Fields("Quantity").Value
            TextBox1.Text = rs.Fields("operator name").Value
            Text2.Text = rs.Fields("Driver Name").Value
            Text3.Text = rs.Fields("Truck no").Value
            ComboBox3.Text = rs.Fields("Truck no").Value

            TextBox4.Text = rs.Fields("Client code").Value
            TextBox5.Text = rs.Fields("Client type").Value
            Label8.Text = rs.Fields("Matrial Name").Value
            Text4.Text = rs.Fields("client Name").Value
            Text5.Text = rs.Fields("company").Value
            Text6.Text = rs.Fields("Address").Value
            Text7.Text = rs.Fields("tele fax e-mail").Value
            Label31.Text = rs.Fields("Gross Weight Date").Value
            Label3.Text = rs.Fields("Gross Weight Time").Value
            Label32.Text = rs.Fields("Tare Weight Date").Value
            Label4.Text = rs.Fields("Tare Weight Time").Value
            Label25.Text = rs.Fields("Gross Weight").Value
            Label26.Text = rs.Fields("Tear Weight").Value
            TextBox6.Text = rs.Fields("Challan No").Value
            Text1.Select()
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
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
        '        If TruckNo_Select = True Then Exit Sub

        '        'center
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        sql = "select * from Weight where [ID]=" & ComboBox1.Text & " and [Weight Finish]=" & 0 & ""

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        If rs.RecordCount = 0 Then

        '            ' MsgBox("Not Found")


        '            Exit Sub
        '        End If


        '        Label8.Text = rs.Fields("Matrial Name").Value



        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox2.Text = rs.Fields("Weight Type").Value
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox3.Text = rs.Fields("Matrial id").Value
        '        Text1.Text = rs.Fields("Quantity").Value
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox1.Text = rs.Fields("operator name").Value
        '        Text2.Text = rs.Fields("Driver Name").Value
        '        Text3.Text = rs.Fields("Truck no").Value
        '        ComboBox3.Text = rs.Fields("Truck no").Value
        '        'AxDataCombo1.CtlText = rs.Fields("Truck no").Value
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox4.Text = rs.Fields("Client code").Value
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox5.Text = rs.Fields("Client type").Value
        '        Label8.Text = rs.Fields("Matrial Name").Value
        '        Text4.Text = rs.Fields("client Name").Value
        '        Text5.Text = rs.Fields("company").Value
        '        Text6.Text = rs.Fields("Address").Value
        '        Text7.Text = rs.Fields("tele fax e-mail").Value


        '        Dim d As Date
        '        d = rs.Fields("Gross Weight Date").Value

        '        Label31.Text = d.Day & "/" & d.Month & "/" & d.Year ' rs.Fields("Gross Weight Date").Value
        '        Label3.Text = rs.Fields("Gross Weight Time").Value
        '        Label32.Text = rs.Fields("Tare Weight Date").Value
        '        Label4.Text = rs.Fields("Tare Weight Time").Value
        '        Label25.Text = rs.Fields("Gross Weight").Value
        '        'Label26.Text = Val(rs.Fields("Tear Weight").Value)
        '        TextBox6.Text = rs.Fields("Challan No").Value
        '        Exit Sub

        'LocalError:
        '        ' MsgBox(Err.Number & " - " & Err.Description)
        '        Resume Next




        Dim A As String
        Try
            con1.Open()
            Dim queryString As String = "select [Weight Type],[Matrial ID],Quantity,[Challan No],[Driver Name],[Truck No],[Operator Name],[Client Code],[Client Type],[Matrial Name],[Client Name],Company,Address,[Tele Fax E-mail],[Gross Weight],[Gross Weight Date],[Gross Weight Time],[Station Number],[Station Location] from Weight where [ID]= '" & ComboBox1.Text & "' and [Weight Finish]=" & 0 & ""
            Dim SqlCommand As New SqlCommand(queryString, con1)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                TextBox2.Text = rdr(0)
                TextBox3.Text = rdr(1)
                Text1.Text = rdr(2)
                TextBox6.Text = rdr(3)
                Text2.Text = rdr(4)
                A = rdr(5)
                TextBox1.Text = rdr(6)
                TextBox4.Text = rdr(7)
                TextBox5.Text = rdr(8)
                Label8.Text = rdr(9)
                Text4.Text = rdr(10)
                Text5.Text = rdr(11)
                Text6.Text = rdr(12)
                Text7.Text = rdr(13)
                Label25.Text = rdr(14)
                Label31.Text = rdr(15)
                Label3.Text = Convert.ToDateTime(rdr(16)).ToLongTimeString
                Label43.Text = rdr(17)
                Label41.Text = rdr(18)
                Label26.Text = weight
                Label4.Text = Now.ToLongTimeString
                Label32.Text = Today.ToShortDateString
            End While
            rdr.Close()
            con1.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con1.Close()
        End Try
        ComboBox3.Text = A

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Update()
        Me.Close()

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        '        On Error GoTo LocalError
        '        Dim sql As String
        '        Dim sql1 As String

        '        Dim a As Object
        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset
        '        Dim rs1 As New ADODB.Recordset

        '        If MsgBox("Are You sure to Save", vbQuestion + vbYesNo, "IAEC Soft") = vbNo Then

        '            Exit Sub
        '        End If
        '        'If weight = "" Then
        '        'MsgBox("Please Chack Scale Power")
        '        'Exit Sub
        '        'End If
        '        'center
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        sql = "select * from weight where id=" & ComboBox1.Text & " and [Weight Finish]=" & 0 & ""
        '        sql1 = "select * from setup "

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        '        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)


        '        a = rs.RecordCount
        '        If a = 0 Then
        '            MsgBox("Item Not Found")
        '            Exit Sub
        '        End If
        '        'rs.Fields("Operator Name") = Label4.Caption
        '        rs.Fields("Driver Name").Value = Text2.Text
        '        rs.Fields("Truck No").Value = Text3.Text
        '        rs.Fields("Quantity").Value = Text1.Text
        '        rs.Fields("weight Type").Value = TextBox2.Text
        '        rs.Fields("Matrial Id").Value = TextBox3.Text
        '        rs.Fields("Matrial Name").Value = Label8.Text
        '        rs.Fields("client code").Value = TextBox4.Text
        '        rs.Fields("client Type").Value = TextBox5.Text
        '        rs.Fields("client name").Value = Text4.Text
        '        rs.Fields("company").Value = Text5.Text
        '        rs.Fields("Address").Value = Text6.Text
        '        rs.Fields("Tele fax e-mail").Value = Text7.Text
        '        rs.Fields("Tare Weight Time").Value = TimeOfDay
        '        rs.Fields("Tare Weight Date").Value = Today
        '        rs.Fields("Tare Weight").Value = weight
        '        rs.Fields("Challan No").Value = TextBox6.Text
        '        rs.Fields("Weight Finish").Value = 1


        '        rs.Fields("Company Name").Value = rs1.Fields("Company NaME").Value
        '        rs.Fields("Company Address").Value = rs1.Fields("Company Address").Value


        '        rs.Update()
        '        Label26.Text = rs.Fields("Tare Weight").Value




        '        Label32.Text = Today.Day & "/" & Today.Month & "/" & Today.Year

        '        Label4.Text = TimeOfDay
        '        MsgBox("Net Weight Save Complete", , "IAEC Soft")

        '        Button2.Enabled = False
        '        Call ComboBox1_SelectedIndexChanged(ComboBox1, New System.EventArgs())


        '        Timer2.Enabled = False


        '        If MsgBox("Do You Want to Print Now", vbQuestion + vbYesNo, "IAEC Soft") = vbNo Then

        '            Exit Sub
        '        End If
        '        Dim rpt As New Report_one3

        '        Dim sql2 As String
        '        'Dim sql3 As String
        '        'Dim a As Short
        '        'Set rs = New ADODB.Recordset
        '        Dim rs2 As New ADODB.Recordset
        '        ' Dim rs3 As New ADODB.Recordset

        '        sql2 = "select * from Weight where ID = " & ComboBox1.Text

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs2.Open(sql2, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        If My.MySettings.Default.ReportPerPage = 1 Then
        '            PrintReportNewOneSub(rs2)
        '        ElseIf My.MySettings.Default.ReportPerPage = 2 Then
        '            PrintReportTwo(rs2)
        '        ElseIf My.MySettings.Default.ReportPerPage = 3 Then
        '            PrintReportThree(rs2)
        '        End If
        '        'rs2.Requery()
        '        'rpt.SetDataSource(rs2)

        '        'rpt.PrintToPrinter(1, False, 1, 1)

        '        Exit Sub
        'LocalError:
        '        ' MsgBox(Err.Number & " - " & Err.Description)
        '        Resume Next



        If ComboBox1.Text = "" Then
            MsgBox("Please Select Weight ID")
            ComboBox1.Select()
            ComboBox1.BackColor = Color.Yellow
            Exit Sub
        End If

        Try
            con3.Open()
            Label4.Text = Now.ToLongTimeString
            Label32.Text = Today.ToShortDateString
            Label26.Text = weight
            If MsgBox("Are You sure to Save", vbQuestion + vbYesNo, "IAEC Soft") = vbNo Then
                con3.Close()
                Exit Sub
            End If

            'If weight = "" Then
            '    MsgBox("Please Chack Scale Power")
            '    Exit Sub
            'End If

            Dim queryString As String = "Update Weight Set [Weight Type]=@wtype, [Matrial ID]=@matid, Quantity = @chalanweight,[Challan No]=@chlanno,[Driver Name]=@dname,[Truck No]=@truckno,[Operator Name]=@username,[Client Code]=@ccode,[Client Type]=@ctype,[Matrial Name]=@mname,[Client Name]=@cname,Company=@compny,Address=@addrs,[Tele Fax E-mail]=@fax,[Tare Weight]=@tweight,[Tare Weight Date]=@tdate,[Tare Weight Time]=@ttime,[Weight Finish]=@wfinish,[Net Station Location]=@netstnloc,[Net Station Number]=@netstnno,[Net Weight Operator]=@netoperator where ID= " & ComboBox1.Text
            Dim SqlCommand As New SqlCommand(queryString, con3)
            SqlCommand.Parameters.AddWithValue("@wtype", TextBox2.Text)
            SqlCommand.Parameters.AddWithValue("@matid", TextBox3.Text)
            SqlCommand.Parameters.AddWithValue("@chalanweight", Text1.Text)
            SqlCommand.Parameters.AddWithValue("@chlanno", TextBox6.Text)
            SqlCommand.Parameters.AddWithValue("@dname", Text2.Text)
            SqlCommand.Parameters.AddWithValue("@truckno", ComboBox3.Text)
            SqlCommand.Parameters.AddWithValue("@username", TextBox1.Text)

            SqlCommand.Parameters.AddWithValue("@ccode", TextBox4.Text)
            SqlCommand.Parameters.AddWithValue("@ctype", TextBox5.Text)
            SqlCommand.Parameters.AddWithValue("@mname", Label8.Text)
            SqlCommand.Parameters.AddWithValue("@cname", Text4.Text)
            SqlCommand.Parameters.AddWithValue("@compny", Text5.Text)
            SqlCommand.Parameters.AddWithValue("@addrs", Text6.Text)
            SqlCommand.Parameters.AddWithValue("@fax", Text7.Text)

            SqlCommand.Parameters.AddWithValue("@tweight", Label26.Text)
            SqlCommand.Parameters.AddWithValue("@tdate", Label32.Text)
            SqlCommand.Parameters.AddWithValue("@ttime", Label4.Text)
            SqlCommand.Parameters.AddWithValue("@wfinish", 1)

            SqlCommand.Parameters.AddWithValue("@netstnloc", Label45.Text)
            SqlCommand.Parameters.AddWithValue("@netstnno", Label46.Text)
            SqlCommand.Parameters.AddWithValue("@netoperator", Label40.Text)
            SqlCommand.ExecuteNonQuery()
            MsgBox("Net Weight Save Complete")
            Timer2.Enabled = False

            If MsgBox("Do You Want to Print Now", vbQuestion + vbYesNo, "IAEC Soft") = vbNo Then
                con3.Close()
                Exit Sub
            End If
            Dim rpt As New Report_one3
            Dim sql As String = "Select * from Weight where ID = " & ComboBox1.Text
            Dim cmd As New SqlCommand(sql, con3)
            Dim rd As SqlDataReader = cmd.ExecuteReader

            If My.MySettings.Default.ReportPerPage = 1 Then
                PrintReportNewOneSub(ComboBox1.Text)
            ElseIf My.MySettings.Default.ReportPerPage = 2 Then
                PrintReportTwo(ComboBox1.Text)
            ElseIf My.MySettings.Default.ReportPerPage = 3 Then
                PrintReportThree(ComboBox1.Text)
            End If
            con3.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
            con3.Close()
        End Try


    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        On Error GoTo LocalError
        If ComboBox1.Text = "" Then
            MsgBox("Please Select The ID")
            ComboBox1.Select()
            ComboBox1.BackColor = Color.Yellow
            Exit Sub
        End If
        Dim rpt As New Report_one3
        Dim sql As String
        Dim sql1 As String
        Dim a As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset

        sql1 = "select * from Weight where ID = " & ComboBox1.Text

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        'ReportCreation(rs1, 3)

        If My.MySettings.Default.ReportPerPage = 1 Then
            CreateReportNewOneSub(ComboBox1.Text)
        ElseIf My.MySettings.Default.ReportPerPage = 2 Then
            CreateReportTwo(ComboBox1.Text)
        ElseIf My.MySettings.Default.ReportPerPage = 3 Then
            CreateReportThree(ComboBox1.Text)
        End If
        Exit Sub


        Report_.CrystalReportViewer1.ReportSource = Nothing
        rs1.Requery()
        rpt.SetDataSource(rs1)
        Report_.CrystalReportViewer1.ReportSource = rpt
        Report_.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label33.Text = weight

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        On Error GoTo LocalError

        Dim rpt As New Report_one1
        Dim sql As String
        Dim sql1 As String
        Dim a As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset

        sql1 = "select * from Weight where ID = " & ComboBox1.Text

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)



        'Form4.CrystalReportViewer1.ReportSource = Nothing
        rs1.Requery()
        rpt.SetDataSource(rs1)
        'Form4.CrystalReportViewer1.ReportSource = rpt
        rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperEnvelopeDL


        rpt.PrintToPrinter(1, 0, 1, 1)
        'Form4.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        On Error GoTo LocalError
        Dim rpt As New Report_one3

        Dim sql As String
        Dim sql1 As String
        Dim a As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset
        Dim rs1 As New ADODB.Recordset

        sql1 = "select * from Weight where ID = " & ComboBox1.Text

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs1.Open(sql1, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)



        'Form4.CrystalReportViewer1.ReportSource = Nothing
        rs1.Requery()
        rpt.SetDataSource(rs1)
        'Form4.CrystalReportViewer1.ReportSource = rpt
        rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperEnvelopeDL
        Dim doctoprint As New System.Drawing.Printing.PrintDocument
        Dim rawKind As Integer
        doctoprint.PrinterSettings.PrinterName = "EPSON LQ-300+II ESC/P2"
        For i = 0 To doctoprint.PrinterSettings.PaperSizes.Count - 1
            If doctoprint.PrinterSettings.PaperSizes(i).PaperName = "5x2" Then
                rawKind = CInt(doctoprint.PrinterSettings.PaperSizes(i).GetType().GetField("kind", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic).GetValue(doctoprint.PrinterSettings.PaperSizes(i)))
                Exit For
            End If
        Next
        rpt.PrintOptions.PaperSize = CType(rawKind, CrystalDecisions.Shared.PaperSize)
        'FrmReportViewer.CrystalReportViewer1.ReportSource = rpt
        rpt.PrintToPrinter(1, False, 1, 1)
        'rpt.PrintToPrinter(1, 0, 1, 1)
        'Form4.Show()
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox2.SelectedIndexChanged
        '        On Error GoTo LocalError
        '        Dim sql As String

        '        'Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset

        '        'center
        '        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        sql = "select * from Matrial where [ID]= '" & ComboBox2.Text & "'"

        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        Label8.Text = rs.Fields("Matrial Name").Value

        '        If rs.RecordCount = 0 Then

        '            Exit Sub
        '        End If

        '        Exit Sub

        'LocalError:
        '        'MsgBox Err.Number & " - " & Err.Description
        '        Resume Next


        Try
            con5.Open()
            Dim queryString As String = "select [Matrial Name] from Matrial where [ID]='" & ComboBox2.Text & "'"
            Dim SqlCommand As New SqlCommand(queryString, con5)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                Label8.Text = rdr(0)
            End While
            rdr.Close()
            con5.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con5.Close()
        End Try

    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        ComboBox2.Visible = True
        Text1.Enabled = True
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        If Label25.Text = "" Then
            Label7.Text = ""
            Exit Sub
        End If

        If Text1.Text <> "" Then
            If Val(Text1.Text) > 0 Then
                Label10.Text = Val(Label7.Text) - Val(Text1.Text)

            Else
                Label10.Text = ""

            End If
        Else

            Label10.Text = ""

        End If
        ' If Label26.Text = "" Then
        'Label7.Text = ""
        '  Exit Sub
        '  End If
        Label26.Text = weight
        Dim a As Integer
        Dim b As Integer
        a = Val(Label25.Text)
        b = Val(Label26.Text)
        If a < b Then
            Label7.Text = Val(Label26.Text) - Val(Label25.Text)
        End If
        If a > b Then
            Label7.Text = Val(Label25.Text) - Val(Label26.Text)
        End If
    End Sub

    Private Sub Text1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Text1.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            TextBox6.Select()

            'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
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

    Private Sub Text1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Text1.TextChanged

    End Sub

    Private Sub TextBox6_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox6.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then

            Button2.Select()

            'Call Button1_Click(Button1, New System.EventArgs()) 'Button1_Click()(Button1, New System.EventArgs())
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

    Private Sub TextBox6_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox6.TextChanged

    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        On Error GoTo LocalError
        Dim path As String

        If ComboBox1.Text = "" Then
            MsgBox("Please Select The ID")
            Exit Sub
        End If
        Dim sql As String
        sql = "select * from Weight where ID = " & ComboBox1.Text
        Dim rp As New Report.Report_View
        path = Application.StartupPath & "\..\..\Report one1.rpt"
        rp.Scale_Report(sql, path)
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Private Sub ComboBox3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles ComboBox3.KeyPress
        On Error GoTo LocalError

        Dim KeyAscii As Short = Asc(e.KeyChar)
        If KeyAscii = 13 Then
            Dim sql As String

            Dim rs As New ADODB.Recordset

            sql = "select * from Weight where [Truck no]='" & ComboBox3.Text & "' and [Weight Finish]=" & 0 & ""

            If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
            rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            If rs.RecordCount = 0 Then
                ComboBox1.Text = ""
                ComboBox2.Text = ""
                ComboBox3.Text = ""

                Label8.Text = ""
                TextBox2.Text = ""
                TextBox3.Text = ""
                TextBox6.Text = ""
                Text1.Text = ""
                TextBox1.Text = ""
                Text2.Text = ""
                Text3.Text = ""
                TextBox4.Text = ""
                TextBox5.Text = ""
                Label8.Text = ""
                Text4.Text = ""
                Text5.Text = ""
                Text6.Text = ""
                Text7.Text = ""
                Label31.Text = ""
                Label3.Text = ""
                Label32.Text = ""
                Label4.Text = ""
                Label25.Text = ""
                Label26.Text = ""
                Label7.Text = ""

                Exit Sub
            End If


            Label8.Text = rs.Fields("Matrial Name").Value


            ComboBox1.Text = rs.Fields("id").Value
            TextBox2.Text = rs.Fields("Weight Type").Value
            TextBox3.Text = rs.Fields("Matrial id").Value
            Text1.Text = rs.Fields("Quantity").Value
            TextBox1.Text = rs.Fields("operator name").Value
            Text2.Text = rs.Fields("Driver Name").Value
            Text3.Text = rs.Fields("Truck no").Value
            TextBox4.Text = rs.Fields("Client code").Value
            TextBox5.Text = rs.Fields("Client type").Value
            Label8.Text = rs.Fields("Matrial Name").Value
            Text4.Text = rs.Fields("client Name").Value
            Text5.Text = rs.Fields("company").Value
            Text6.Text = rs.Fields("Address").Value
            Text7.Text = rs.Fields("tele fax e-mail").Value
            Label31.Text = rs.Fields("Gross Weight Date").Value
            Label3.Text = rs.Fields("Gross Weight Time").Value
            Label32.Text = rs.Fields("Tare Weight Date").Value
            Label4.Text = rs.Fields("Tare Weight Time").Value
            Label25.Text = rs.Fields("Gross Weight").Value
            Label26.Text = rs.Fields("Tear Weight").Value
            TextBox6.Text = rs.Fields("Challan No").Value
            Text1.Select()
        End If
        e.KeyChar = Chr(KeyAscii)
        If KeyAscii = 0 Then
        End If

        Exit Sub

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next






    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox3.SelectedIndexChanged

        '        On Error GoTo LocalError


        '        Dim sql As String

        '        Set rs = New ADODB.Recordset
        '        Dim rs As New ADODB.Recordset

        '        center
        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'


        '        If ID_Select = True Then Exit Sub


        '        sql = "select * from Weight where [Truck no]='" & ComboBox3.Text & "' and [Weight Finish]=" & 0 & " Order by ID DESC"




        '        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        '        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '        If rs.RecordCount = 0 Then


        '            MsgBox("Not Found")

        '            Exit Sub
        '        End If


        '        Label8.Text = rs.Fields("Matrial Name").Value



        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox2.Text = rs.Fields("Weight Type").Value
        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox3.Text = rs.Fields("Matrial id").Value
        '        Text1.Text = rs.Fields("Quantity").Value
        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox1.Text = rs.Fields("operator name").Value
        '        Text2.Text = rs.Fields("Driver Name").Value
        '        Text3.Text = rs.Fields("Truck no").Value
        '        ComboBox1.Text = rs.Fields("id").Value
        '        AxDataCombo1.CtlText = rs.Fields("Truck no").Value
        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox4.Text = rs.Fields("Client code").Value
        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        '        TextBox5.Text = rs.Fields("Client type").Value
        '        Label8.Text = rs.Fields("Matrial Name").Value
        '        Text4.Text = rs.Fields("client Name").Value
        '        Text5.Text = rs.Fields("company").Value
        '        Text6.Text = rs.Fields("Address").Value
        '        Text7.Text = rs.Fields("tele fax e-mail").Value
        '        Label31.Text = rs.Fields("Gross Weight Date").Value
        '        Label3.Text = rs.Fields("Gross Weight Time").Value
        '        Label32.Text = rs.Fields("Tare Weight Date").Value
        '        Label4.Text = rs.Fields("Tare Weight Time").Value
        '        Label25.Text = rs.Fields("Gross Weight").Value
        '        Label26.Text = Val(rs.Fields("Tear Weight").Value)
        '        TextBox6.Text = rs.Fields("Challan No").Value
        '        Exit Sub

        'LocalError:
        '        MsgBox(Err.Number & " - " & Err.Description)
        '        Resume Next





        Try
            con2.Open()
            Dim queryString As String = "select ID,[Weight Type],[Matrial ID],Quantity,[Challan No],[Driver Name],[Operator Name],[Client Code],[Client Type],[Matrial Name],[Client Name],Company,Address,[Tele Fax E-mail],[Gross Weight],[Gross Weight Date],[Gross Weight Time],[Station Number],[Station Location] from Weight where [Truck No]='" & ComboBox3.Text & "' and [Weight Finish]=" & 0 & ""
            Dim SqlCommand As New SqlCommand(queryString, con2)
            Dim rdr As SqlDataReader = SqlCommand.ExecuteReader
            While rdr.Read
                ComboBox1.Text = rdr(0)
                TextBox2.Text = rdr(1)
                TextBox3.Text = rdr(2)
                Text1.Text = rdr(3)
                TextBox6.Text = rdr(4)
                Text2.Text = rdr(5)
                TextBox1.Text = rdr(6)
                TextBox4.Text = rdr(7)
                TextBox5.Text = rdr(8)
                Label8.Text = rdr(9)
                Text4.Text = rdr(10)
                Text5.Text = rdr(11)
                Text6.Text = rdr(12)
                Text7.Text = rdr(13)
                Label25.Text = rdr(14)
                Label31.Text = rdr(15)
                Label3.Text = Convert.ToDateTime(rdr(16)).ToLongTimeString
                Label43.Text = rdr(17)
                Label41.Text = rdr(18)
                Label26.Text = weight
                Label4.Text = Now.ToLongTimeString
                Label32.Text = Today.ToShortDateString

            End While
            rdr.Close()
            con2.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con2.Close()
        End Try


    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub

    Private Sub Text2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Text2.TextChanged

    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click

    End Sub

    Private Sub Button6_MouseLeave(sender As Object, e As EventArgs) Handles Button6.MouseLeave
        Button6.Image = My.Resources.e_0
    End Sub

    Private Sub Button6_MouseMove(sender As Object, e As MouseEventArgs) Handles Button6.MouseMove
        Button6.Image = My.Resources.e_1
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.Image = My.Resources.r_0
    End Sub

    Private Sub Button1_MouseMove(sender As Object, e As MouseEventArgs) Handles Button1.MouseMove
        Button1.Image = My.Resources.r_1
    End Sub

    Private Sub Button2_MouseLeave(sender As Object, e As EventArgs) Handles Button2.MouseLeave
        Button2.Image = My.Resources.snw_0
    End Sub

    Private Sub Button2_MouseMove(sender As Object, e As MouseEventArgs) Handles Button2.MouseMove
        Button2.Image = My.Resources.snw_1
    End Sub

    Private Sub Button3_MouseLeave(sender As Object, e As EventArgs) Handles Button3.MouseLeave
        Button3.Image = My.Resources.c_0
    End Sub

    Private Sub Button3_MouseMove(sender As Object, e As MouseEventArgs) Handles Button3.MouseMove
        Button3.Image = My.Resources.c_1
    End Sub
End Class