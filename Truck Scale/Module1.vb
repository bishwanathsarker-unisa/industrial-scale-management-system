Imports System.Data.SqlClient

Module Module1
    Public conStr As String = My.MySettings.Default.ConnectionString
    Private con As New SqlConnection(conStr)
    Public CustomCode As Boolean
    Public RX As String
    Public Set_Baud As String
    Public Set_Parity As String
    Public Set_DataBit As String
    Public Set_stopBit As String
    Public Try_No As Integer
    Public Const STX = Chr(2)
    Public Const ETX = Chr(3)
    Public EX As Boolean
    Public ID_Select As Boolean
    Public TruckNo_Select As Boolean

    Public Logon_Name As Object
    Public weight, weightNew As Object
    Public LastID As Object
    Public BAUD As Integer
    Public ComSetupOn As Boolean
    Public conn As New ADODB.Connection

    'Public Const DataCon As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\Truck Scale 3.0\Truck Scale.mdb;Jet OLEDB:Database Password=hafsa1234hafsa;Persist Security Info=False"



    Public Const DataCon As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Truck Scale.mdb;Jet OLEDB:Database Password=hafsa1234hafsa;Persist Security Info=False"
    Public cnn As OleDb.OleDbConnection = New OleDb.OleDbConnection(DataCon)




    Public Sub OpenConnection()
        '    If Len(MerchandiseingERP_CONN_STRING) < 5 Then
        '        Call main
        '    End If
        'Screen.MousePointer = vbHourglass
        conn.CursorLocation = ADODB.CursorLocationEnum.adUseClient
        conn.CommandTimeout = 90
        conn.Open(DataCon)
    End Sub
    Public Function CHECK_DUPLICTE(ByVal MNAME As String, ByVal MID As String) As Boolean
        Dim EXIST As Boolean = False
        con.Open()
        Dim QS As String = " SELECT [Matrial Name],[ID] FROM Matrial"
        Dim SqlCommand1 As New SqlCommand(QS, con)
        Dim rdr As SqlDataReader = SqlCommand1.ExecuteReader

        While rdr.Read
            If rdr("Matrial Name") = MNAME Then
                EXIST = True
                MsgBox("This Material Name Already Exist")

            ElseIf rdr("ID") = MID Then
                EXIST = True
                MsgBox("This Material Code Already Exist")
            End If
        End While
        con.Close()
        Return EXIST
    End Function

    Public Function CHECK_DUPLICTE_MATNAME(ByVal MNAME As String) As Boolean
        Dim EXIST As Boolean = False
        con.Open()
        Dim QS As String = " SELECT [Matrial Name] FROM Matrial"
        Dim SqlCommand1 As New SqlCommand(QS, con)
        Dim rdr As SqlDataReader = SqlCommand1.ExecuteReader

        While rdr.Read
            If rdr("Matrial Name") = MNAME Then
                EXIST = True
                MsgBox("This Material Name Already Exist")
            End If
            Return True
        End While

        Return False
        con.Close()
        Return EXIST

    End Function

    Public Function CHECK_DUPLICTE_CODE(ByVal MID As String) As Boolean
        Dim EXIST1 As Boolean = False
        con.Open()
        Dim QS As String = " SELECT [ID] FROM Matrial"
        Dim SqlCommand1 As New SqlCommand(QS, con)
        Dim rdr As SqlDataReader = SqlCommand1.ExecuteReader

        While rdr.Read
            If rdr("ID") = MID Then
                EXIST1 = True
                MsgBox("This Material Code Already Exist")
            End If
            Return True
        End While

        Return False

        con.Close()
        Return EXIST1
    End Function
    Public Function CHECK_DUPLICTE_CLIENT(ByVal CODE As Int16, ByVal NAME As String) As Boolean
        Dim EXIST As Boolean = False
        con.Open()
        Dim QS As String = " SELECT [Client Code],[Client Name] FROM Client"
        Dim SqlCommand1 As New SqlCommand(QS, con)
        Dim rdr As SqlDataReader = SqlCommand1.ExecuteReader

        While rdr.Read
            If rdr("Client Code") = CODE Then
                EXIST = True
                MsgBox("This Client Code Already Exist")


            ElseIf rdr("Client Name") = NAME Then
                EXIST = True
                MsgBox("This Client Name Already Exist")
            End If
        End While
        con.Close()
        Return EXIST
    End Function
    Public Function CHECK_DUPLICTE_OPERATOR(ByVal MNAME As String) As Boolean
        Dim EXIST As Boolean = False
        con.Open()
        Dim QS As String = " SELECT [UserName],[Password] FROM [user]"
        Dim SqlCommand1 As New SqlCommand(QS, con)
        Dim rdr As SqlDataReader = SqlCommand1.ExecuteReader

        While rdr.Read
            If rdr("UserName") = MNAME Then
                EXIST = True
                MsgBox("This Operator Name Already Exist")

            End If
        End While
        con.Close()
        Return EXIST
    End Function

    'Public Function CHECK_DUPLICTE_TRUCK(ByVal TRCKNO As String) As Boolean
    '    Dim EXIST As Boolean = False
    '    con.Open()
    '    Dim QS As String = "select * from [Weight] where [Truck No] = '" & TRCKNO & "'" & " And [Weight Finish] IS NULL"
    '    Dim SqlCommand1 As New SqlCommand(QS, con)
    '    Dim rdr As SqlDataReader = SqlCommand1.ExecuteReader

    '    While rdr.Read
    '        If rdr("Truck No") = TRCKNO Then
    '            EXIST = True
    '            con.Close()
    '            MsgBox("This Truck Number Already Exist")
    '            con.Close()
    '            Return True
    '        End If
    '    End While

    '    Return False
    '    con.Close()
    '    Return EXIST
    'End Function



    Public Function CHECK_DUPLICTE_TRUCK(ByVal TRCKNO As String) As Boolean
        Dim EXIST As Boolean = False
        con.Open()
        Dim QS As String = "select * from [Weight] where [Truck No] = '" & TRCKNO & "'"
        Dim SqlCommand1 As New SqlCommand(QS, con)
        Dim rdr As SqlDataReader = SqlCommand1.ExecuteReader

        While rdr.Read
            If rdr("Truck No") = TRCKNO Then
                EXIST = True
                MsgBox("This Truck Number Already Exist")
            End If
        End While
        con.Close()
        Return EXIST
    End Function

    Public Function Truck_valid(ByVal Truck As String) As Boolean
        On Error GoTo LocalError


        Dim sql As String

        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset

        'center
        'UPGRADE_NOTE: Text was upgraded to CtlText. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        sql = "select * from Weight where [Truck no]='" & Truck & "' and [Weight Finish]=" & 0 & ""

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        If rs.RecordCount = 0 Then


            Truck_valid = True
            Exit Function
        Else

            Truck_valid = False
            Exit Function


        End If
        Exit Function

LocalError:
        ' MsgBox(Err.Number & " - " & Err.Description)
        Resume Next

    End Function


    Public Function Auto_Option(ByVal Option_No As Integer) As Boolean



    End Function

    Public Function Dublicate(ByVal Value As String, ByVal Table As String, ByVal Field As String) As Boolean
        Dim s, foundflag1 As Object
        Dim t As String
        Dim foundflag2 As Boolean = False
        Dim sql As String
        Dim sql1 As String
        Dim rs As New ADODB.Recordset

        sql = "select* from " & Table

        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        s = Value
        If Len(s) > 0 Then
            rs.MoveFirst()
            foundflag1 = False
            Do While (Not foundflag1) And (Not rs.EOF)
                If (rs.Fields(Field)).Value = s Then
                    foundflag1 = True
                    Return True
                    Exit Function
                Else
                    rs.MoveNext()
                End If

            Loop

        End If

        Return True

    End Function
    Public Function DuplicateCodeCheck(ByVal Table As String, ByVal ColName As String, ByVal Value As String) As Boolean
        On Error GoTo LocalError
        '  cnn = New OleDb.OleDbConnection(DataCon)
        If cnn.State = ConnectionState.Closed Then cnn.Open()
        Dim sql As String = "select [" & Table & " Name] from " & Table & " where [" & ColName & "] = " & Value & ""
        Dim rd As OleDb.OleDbDataReader
        Dim cmd As New OleDb.OleDbCommand(sql, cnn)
        rd = cmd.ExecuteReader()

        Dim name As String = ""
        While rd.Read


            If name = "" Then
                name += rd(0)
            Else
                name += ", " + rd(0)
            End If


        End While

        If name <> "" Then
            MessageBox.Show("Same " & ColName & " found with " & Table & " Name:" & name & ". Same Code not Allowed.")
            cnn.Close()
            Return True
        End If
        cnn.Close()
        Return False
LocalError:
        cnn.Close()
        MsgBox(Err.Number & " - " & Err.Description)
        Return True
    End Function

    Public Function DuplicateEditCheck(ByVal Table As String, ByVal Col1 As String, ByVal Col2 As String, ByVal Val1 As String, ByVal Val2 As String, ByVal idCol As String, ByVal idVal As Integer) As Boolean
        On Error GoTo LocalError
        Dim foundCol1 As Boolean = False
        Dim foundCol2 As Boolean = False
        If cnn.State = ConnectionState.Closed Then cnn.Open()
        Dim sql As String = "select [" & Col1 & "],[" & Col2 & "] from " & Table & " where [" & idCol & "] <> " & idVal
        Dim rd As OleDb.OleDbDataReader
        Dim cmd As New OleDb.OleDbCommand(sql, cnn)
        rd = cmd.ExecuteReader()


        While rd.Read

            If rd(Col1).ToString() = Val1 Then foundCol1 = True

            If rd(Col2).ToString() = Val2 Then foundCol2 = True

        End While

        If foundCol1 = True And foundCol2 = True Then
            MessageBox.Show("Same " & Col1 & " and " & Col2 & " found. Please change " & Col1 & " and " & Col2)
            cnn.Close()
            Return True
        ElseIf foundCol1 = True Then
            MessageBox.Show("Same " & Col1 & " found. Please change " & Col1)
            cnn.Close()
            Return True
        ElseIf foundCol2 = True Then
            MessageBox.Show("Same " & Col2 & " found. Please change " & Col2)
            cnn.Close()
            Return True
        End If
        cnn.Close()
        Return False
LocalError:
        cnn.Close()
        MsgBox(Err.Number & " - " & Err.Description)
        Return True
    End Function

    Public Function DublicateCheck(ByVal Table As String, ByVal ColName As String, ByVal Value As String) As Boolean
        On Error GoTo LocalError
        Dim sql As String

        Dim a As String
        Dim i As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset




        sql = "select * from " & Table & " where [" & ColName & "] = '" & Value & "'"


        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        Dim s As String
        Dim foundflag As Boolean
        i = rs.RecordCount
        If i = 0 Then
            Return False
            Exit Function

        End If
        s = Value
        If Len(s) > 0 Then
            rs.MoveFirst()
            foundflag = False
            Do While (Not foundflag) And (Not rs.EOF)
                a = rs.Fields(ColName).Value
                If a = s Then

                    foundflag = True
                    MsgBox("Please Select Another " & ColName, , "Same " & ColName & " Found")
                    Return True

                    Exit Function
                Else
                    rs.MoveNext()

                End If
            Loop
        End If
        Return False


        Exit Function
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
        Return True

    End Function

    Public Function DublicateCheck(ByVal Table As String, ByVal ColName As String, ByVal Value As Integer) As Boolean
        On Error GoTo LocalError
        Dim sql As String

        Dim a As String
        Dim i As Short
        'Set rs = New ADODB.Recordset
        Dim rs As New ADODB.Recordset




        sql = "select * from " & Table & " where [" & ColName & "] = " & Value & ""


        If conn.State = ADODB.ObjectStateEnum.adStateClosed Then OpenConnection()
        rs.Open(sql, conn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        Dim s As String
        Dim foundflag As Boolean
        i = rs.RecordCount
        If i = 0 Then
            Return False
            Exit Function

        End If
        s = Value
        If Len(s) > 0 Then
            rs.MoveFirst()
            foundflag = False
            Do While (Not foundflag) And (Not rs.EOF)
                a = rs.Fields(ColName).Value
                If a = s Then

                    foundflag = True
                    MsgBox("Please Select Another Matrial ", , "Same Matrial Found")
                    Return True

                    Exit Function
                Else
                    rs.MoveNext()

                End If
            Loop
        End If
        Return False


        Exit Function
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
        Return True

    End Function


    Public Sub ReportCreation(ByVal RS_Data As ADODB.Recordset, ByVal Option_ As Integer)

        Select Case Option_
            Case 1
                Dim rpt As New Report_one_Copy
                Report_.CrystalReportViewer1.ReportSource = Nothing
                rpt.SetDataSource(RS_Data)
                Report_.CrystalReportViewer1.ReportSource = rpt
                Report_.Show()
            Case 2
                Dim rpt As New Report_one2
                Report_.CrystalReportViewer1.ReportSource = Nothing
                rpt.SetDataSource(RS_Data)
                Report_.CrystalReportViewer1.ReportSource = rpt
                Report_.Show()

            Case 3
                Dim rpt As New Report_one3
                Report_.CrystalReportViewer1.ReportSource = Nothing
                rpt.SetDataSource(RS_Data)
                Report_.CrystalReportViewer1.ReportSource = rpt
                Report_.Show()
        End Select




        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Public Sub CreateReportThree(ByVal id As String)
        Dim a, b, c, d, q As Integer

        Try
            con.Open()
            Dim compName, address As String
            Dim sql1 As String = "Select * from Setup"
            Dim cmd1 As New SqlCommand(sql1, con)
            Dim rr As SqlDataReader = cmd1.ExecuteReader
            While rr.Read
                compName = rr(1)
                address = rr(2)
            End While
            rr.Close()
            Dim sql As String = "Select * from Weight where id=" & id
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            Dim rpt As New ReportsubThree
            Dim gdt, tdt, gtm, ttm As String

            While rd.Read
                If rd("Gross Weight") Is DBNull.Value Then
                    a = 0

                Else
                    a = rd("Gross Weight")
                End If
                If rd("Tare Weight") Is DBNull.Value Then
                    b = 0
                Else
                    b = rd("Tare Weight")
                End If
                If rd("Quantity") Is DBNull.Value Then
                    q = 0
                Else
                    q = rd("Quantity")
                End If

                If a > b Then
                    c = a - b
                Else
                    c = b - a
                End If
                If q > 0 Then
                    d = c - q
                Else
                    d = 0
                End If



                If rd("Gross Weight Date") Is DBNull.Value Then
                    gdt = ""
                Else
                    Dim gd As Date = rd("Gross Weight Date")
                    gdt = Format(gd, "dd/MM/yyyy")
                End If
                If rd("Tare Weight Date") Is DBNull.Value Then
                    tdt = ""
                Else
                    Dim td As Date = rd("Tare Weight Date")
                    tdt = Format(td, "dd/MM/yyyy")
                End If
                If rd("Gross Weight Time") Is DBNull.Value Then
                    gtm = ""
                Else
                    Dim gt As Date = rd("Gross Weight Time")
                    gtm = Format(gt, "hh:mm:ss tt")
                End If
                If rd("Tare Weight Time") Is DBNull.Value Then
                    ttm = ""
                Else
                    Dim tt As Date = rd("Tare Weight Time")
                    ttm = Format(tt, "hh:mm:ss tt")
                End If


                For i As Integer = 0 To 2
                    rpt.SetParameterValue("Challan", rd("Challan No").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("CompAddr", address, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("CompName", compName, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Qty", q, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ID", rd("ID").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Diff", d.ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Comp", rd("Company").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWTime", gtm, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWDate", gdt, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWTime", ttm, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWDate", tdt, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Wtype", rd("Weight Type").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("OpName", rd("Operator Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("DrName", rd("Driver Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TruckNo", rd("Truck No").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("MatName", rd("Matrial Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("MatId", rd("Matrial ID").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClName", rd("Client Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClType", rd("Client Type").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClCode", rd("Client Code").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("fax", rd("Tele Fax E-mail").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Addr", rd("Address").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWeight", a, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWeight", b, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetWeight", c, rpt.Subreports(i).Name.ToString())

                    rpt.SetParameterValue("StnLocatio", rd("Station Location").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("StnNumber", rd("Station Number").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetStnLoc", rd("Net Station Location").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetStnNumber", rd("Net Station Number").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetWtOperator", rd("Net Weight Operator").ToString(), rpt.Subreports(i).Name.ToString())
                Next
                'Report_.CrystalReportViewer1.ReportSource = rpt
                'Report_.Show()
            End While
            rd.Close()
            con.Close()
            Report_.CrystalReportViewer1.ReportSource = rpt
            Report_.Show()

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Public Sub CreateReportTwo(ByVal id As String)
        Dim a, b, c, d, q As Integer

        Try
            con.Open()
            Dim compName, address As String
            Dim sql1 As String = "Select * from Setup"
            Dim cmd1 As New SqlCommand(sql1, con)
            Dim rr As SqlDataReader = cmd1.ExecuteReader
            While rr.Read
                compName = rr(1)
                address = rr(2)
            End While
            rr.Close()
            Dim sql As String = "Select * from Weight where id=" & id
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            ' Dim rpt As New ReportOneSubReport
            Dim rpt As New ReportsubTwo
            Dim gdt, tdt, gtm, ttm As String
            While rd.Read

                If rd("Gross Weight") Is DBNull.Value Then
                    a = 0

                Else
                    a = rd("Gross Weight")
                End If
                If rd("Tare Weight") Is DBNull.Value Then
                    b = 0
                Else
                    b = rd("Tare Weight")
                End If
                If rd("Quantity") Is DBNull.Value Then
                    q = 0
                Else
                    q = rd("Quantity")
                End If

            If a > b Then
                c = a - b
            Else
                c = b - a
            End If
            If q > 0 Then
                d = c - q
            Else
                d = 0
            End If




                If rd("Gross Weight Date") Is DBNull.Value Then
                    gdt = ""
                Else
                    Dim gd As Date = rd("Gross Weight Date")
                    gdt = Format(gd, "dd/MM/yyyy")
            End If
                If rd("Tare Weight Date") Is DBNull.Value Then
                    tdt = ""
                Else
                    Dim td As Date = rd("Tare Weight Date")
                    tdt = Format(td, "dd/MM/yyyy")
            End If
                If rd("Gross Weight Time") Is DBNull.Value Then
                    gtm = ""
                Else
                    Dim gt As Date = rd("Gross Weight Time")
                    gtm = Format(gt, "hh:mm:ss tt")
            End If
                If rd("Tare Weight Time") Is DBNull.Value Then
                    ttm = ""
                Else
                    Dim tt As Date = rd("Tare Weight Time")
                    ttm = Format(tt, "hh:mm:ss tt")
            End If



                For i As Integer = 0 To 1
                    rpt.SetParameterValue("Challan", rd("Challan No").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("CompAddr", address, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("CompName", compName, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Qty", q, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ID", rd("ID").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Diff", d.ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Comp", rd("Company").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWTime", gtm, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWDate", gdt, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWTime", ttm, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWDate", tdt, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Wtype", rd("Weight Type").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("OpName", rd("Operator Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("DrName", rd("Driver Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TruckNo", rd("Truck No").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("MatName", rd("Matrial Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("MatId", rd("Matrial ID").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClName", rd("Client Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClType", rd("Client Type").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClCode", rd("Client Code").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("fax", rd("Tele Fax E-mail").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Addr", rd("Address").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWeight", a, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWeight", b, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetWeight", c, rpt.Subreports(i).Name.ToString())

                    rpt.SetParameterValue("StnLocatio", rd("Station Location").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("StnNumber", rd("Station Number").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetStnLoc", rd("Net Station Location").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetStnNumber", rd("Net Station Number").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetWtOperator", rd("Net Weight Operator").ToString(), rpt.Subreports(i).Name.ToString())


                Next
                'Report_.CrystalReportViewer1.ReportSource = rpt
                'Report_.Show()  
            End While
            rd.Close()
            con.Close()
            Report_.CrystalReportViewer1.ReportSource = rpt
            Report_.Show()

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Public Sub CreateReportNewOneSub(ByVal id As String)
        Dim a, b, c, d, q As Integer
        Try
            con.Open()
            Dim compName, address As String
            Dim sql1 As String = "Select * from Setup"
            Dim cmd1 As New SqlCommand(sql1, con)
            Dim rr As SqlDataReader = cmd1.ExecuteReader
            While rr.Read
                compName = rr(1)
                address = rr(2)
            End While
            rr.Close()
            Dim sql As String = "Select * from Weight where id=" & id
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            Dim rpt As New ReportOneSubReport

            Dim gdt, tdt, gtm, ttm As String
            While rd.Read


                If rd("Gross Weight") Is DBNull.Value Then
                    a = 0

                Else
                    a = rd("Gross Weight")
                End If
                If rd("Tare Weight") Is DBNull.Value Then
                    b = 0
                Else
                    b = rd("Tare Weight")
                End If
                If rd("Quantity") Is DBNull.Value Then
                    q = 0
                Else
                    q = rd("Quantity")
                End If

                If a > b Then
                    c = a - b
                Else
                    c = b - a
                End If
                If q > 0 Then
                    d = c - q
                Else
                    d = 0
                End If



                If rd("Gross Weight Date") Is DBNull.Value Then
                    gdt = ""
                Else
                    Dim gd As Date = rd("Gross Weight Date")
                    gdt = Format(gd, "dd/MM/yyyy")
                End If
                If rd("Tare Weight Date") Is DBNull.Value Then
                    tdt = ""
                Else
                    Dim td As Date = rd("Tare Weight Date")
                    tdt = Format(td, "dd/MM/yyyy")
                End If
                If rd("Gross Weight Time") Is DBNull.Value Then
                    gtm = ""
                Else
                    Dim gt As Date = rd("Gross Weight Time")
                    gtm = Format(gt, "hh:mm:ss tt")
                End If
                If rd("Tare Weight Time") Is DBNull.Value Then
                    ttm = ""
                Else
                    Dim tt As Date = rd("Tare Weight Time")
                    ttm = Format(tt, "hh:mm:ss tt")
                End If
                '  rpt.Subreports[0].SetDataSource(ds.Tables[1]);
                'rpt.Subreports[0].SetParameterValue("factName", Properties.Settings.Default.factName);

                rpt.SetParameterValue("Challan", rd("Challan No").ToString())
                rpt.SetParameterValue("CompAddr", address)
                rpt.SetParameterValue("CompName", compName)
                rpt.SetParameterValue("Qty", q)
                rpt.SetParameterValue("ID", rd("ID").ToString())
                rpt.SetParameterValue("Diff", d.ToString())
                rpt.SetParameterValue("Comp", rd("Company").ToString())
                rpt.SetParameterValue("GrWTime", gtm)
                rpt.SetParameterValue("GrWDate", gdt)
                rpt.SetParameterValue("TrWTime", ttm)
                rpt.SetParameterValue("TrWDate", tdt)
                rpt.SetParameterValue("Wtype", rd("Weight Type").ToString())
                rpt.SetParameterValue("OpName", rd("Operator Name").ToString())
                rpt.SetParameterValue("DrName", rd("Driver Name").ToString())
                rpt.SetParameterValue("TruckNo", rd("Truck No").ToString())
                rpt.SetParameterValue("MatName", rd("Matrial Name").ToString())
                rpt.SetParameterValue("MatId", rd("Matrial ID").ToString())
                rpt.SetParameterValue("ClName", rd("Client Name").ToString())
                rpt.SetParameterValue("ClType", rd("Client Type").ToString())
                rpt.SetParameterValue("ClCode", rd("Client Code").ToString())
                rpt.SetParameterValue("fax", rd("Tele Fax E-mail").ToString())
                rpt.SetParameterValue("Addr", rd("Address").ToString())
                rpt.SetParameterValue("GrWeight", a)
                rpt.SetParameterValue("TrWeight", b)
                rpt.SetParameterValue("NetWeight", c)
                rpt.SetParameterValue("StnLocatio", rd("Station Location").ToString())
                rpt.SetParameterValue("StnNumber", rd("Station Number").ToString())
                rpt.SetParameterValue("NetStnLoc", rd("Net Station Location").ToString())
                rpt.SetParameterValue("NetStnNumber", rd("Net Station Number").ToString())
                rpt.SetParameterValue("NetWtOperator", rd("Net Weight Operator").ToString())

            End While
            rd.Close()
            con.Close()
            Report_.CrystalReportViewer1.ReportSource = rpt
            Report_.Show()


        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Public Sub PrintReportNewOneSub(ByVal id As String)
        Dim a, b, c, d, q As Integer
        Try
            con.Open()
            Dim compName, address As String
            Dim sql1 As String = "Select * from Setup"
            Dim cmd1 As New SqlCommand(sql1, con)
            Dim rr As SqlDataReader = cmd1.ExecuteReader
            While rr.Read
                compName = rr(1)
                address = rr(2)
            End While
            rr.Close()
            Dim sql As String = "Select * from Weight where id=" & id
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            Dim rpt As New ReportOneSubReport

            Dim gdt, tdt, gtm, ttm As String
            While rd.Read


                If rd("Gross Weight") Is DBNull.Value Then
                    a = 0

                Else
                    a = rd("Gross Weight")
                End If
                If rd("Tare Weight") Is DBNull.Value Then
                    b = 0
                Else
                    b = rd("Tare Weight")
                End If
                If rd("Quantity") Is DBNull.Value Then
                    q = 0
                Else
                    q = rd("Quantity")
                End If

                If a > b Then
                    c = a - b
                Else
                    c = b - a
                End If
                If q > 0 Then
                    d = c - q
                Else
                    d = 0
                End If



                If rd("Gross Weight Date") Is DBNull.Value Then
                    gdt = ""
                Else
                    Dim gd As Date = rd("Gross Weight Date")
                    gdt = Format(gd, "dd/MM/yyyy")
                End If
                If rd("Tare Weight Date") Is DBNull.Value Then
                    tdt = ""
                Else
                    Dim td As Date = rd("Tare Weight Date")
                    tdt = Format(td, "dd/MM/yyyy")
                End If
                If rd("Gross Weight Time") Is DBNull.Value Then
                    gtm = ""
                Else
                    Dim gt As Date = rd("Gross Weight Time")
                    gtm = Format(gt, "hh:mm:ss tt")
                End If
                If rd("Tare Weight Time") Is DBNull.Value Then
                    ttm = ""
                Else
                    Dim tt As Date = rd("Tare Weight Time")
                    ttm = Format(tt, "hh:mm:ss tt")
                End If
                '  rpt.Subreports[0].SetDataSource(ds.Tables[1]);
                'rpt.Subreports[0].SetParameterValue("factName", Properties.Settings.Default.factName);

                rpt.SetParameterValue("Challan", rd("Challan No").ToString())
                rpt.SetParameterValue("CompAddr", address)
                rpt.SetParameterValue("CompName", compName)
                rpt.SetParameterValue("Qty", q)
                rpt.SetParameterValue("ID", rd("ID").ToString())
                rpt.SetParameterValue("Diff", d.ToString())
                rpt.SetParameterValue("Comp", rd("Company").ToString())
                rpt.SetParameterValue("GrWTime", gtm)
                rpt.SetParameterValue("GrWDate", gdt)
                rpt.SetParameterValue("TrWTime", ttm)
                rpt.SetParameterValue("TrWDate", tdt)
                rpt.SetParameterValue("Wtype", rd("Weight Type").ToString())
                rpt.SetParameterValue("OpName", rd("Operator Name").ToString())
                rpt.SetParameterValue("DrName", rd("Driver Name").ToString())
                rpt.SetParameterValue("TruckNo", rd("Truck No").ToString())
                rpt.SetParameterValue("MatName", rd("Matrial Name").ToString())
                rpt.SetParameterValue("MatId", rd("Matrial ID").ToString())
                rpt.SetParameterValue("ClName", rd("Client Name").ToString())
                rpt.SetParameterValue("ClType", rd("Client Type").ToString())
                rpt.SetParameterValue("ClCode", rd("Client Code").ToString())
                rpt.SetParameterValue("fax", rd("Tele Fax E-mail").ToString())
                rpt.SetParameterValue("Addr", rd("Address").ToString())
                rpt.SetParameterValue("GrWeight", a)
                rpt.SetParameterValue("TrWeight", b)
                rpt.SetParameterValue("NetWeight", c)
                rpt.SetParameterValue("StnLocatio", rd("Station Location").ToString())
                rpt.SetParameterValue("StnNumber", rd("Station Number").ToString())
                rpt.SetParameterValue("NetStnLoc", rd("Net Station Location").ToString())
                rpt.SetParameterValue("NetStnNumber", rd("Net Station Number").ToString())
                rpt.SetParameterValue("NetWtOperator", rd("Net Weight Operator").ToString())


                rpt.PrintToPrinter(1, False, 1, 1)
            End While
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Public Sub PrintReportThree(ByVal id As String)
        Dim a, b, c, d, q As Integer

        Try
            con.Open()
            Dim compName, address As String
            Dim sql1 As String = "Select * from Setup"
            Dim cmd1 As New SqlCommand(sql1, con)
            Dim rr As SqlDataReader = cmd1.ExecuteReader
            While rr.Read
                compName = rr(1)
                address = rr(2)
            End While
            rr.Close()
            Dim sql As String = "Select * from Weight where id=" & id
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            Dim rpt As New ReportsubThree
            Dim gdt, tdt, gtm, ttm As String

            While rd.Read
                If rd("Gross Weight") Is DBNull.Value Then
                    a = 0

                Else
                    a = rd("Gross Weight")
                End If
                If rd("Tare Weight") Is DBNull.Value Then
                    b = 0
                Else
                    b = rd("Tare Weight")
                End If
                If rd("Quantity") Is DBNull.Value Then
                    q = 0
                Else
                    q = rd("Quantity")
                End If

                If a > b Then
                    c = a - b
                Else
                    c = b - a
                End If
                If q > 0 Then
                    d = c - q
                Else
                    d = 0
                End If



                If rd("Gross Weight Date") Is DBNull.Value Then
                    gdt = ""
                Else
                    Dim gd As Date = rd("Gross Weight Date")
                    gdt = Format(gd, "dd/MM/yyyy")
                End If
                If rd("Tare Weight Date") Is DBNull.Value Then
                    tdt = ""
                Else
                    Dim td As Date = rd("Tare Weight Date")
                    tdt = Format(td, "dd/MM/yyyy")
                End If
                If rd("Gross Weight Time") Is DBNull.Value Then
                    gtm = ""
                Else
                    Dim gt As Date = rd("Gross Weight Time")
                    gtm = Format(gt, "hh:mm:ss tt")
                End If
                If rd("Tare Weight Time") Is DBNull.Value Then
                    ttm = ""
                Else
                    Dim tt As Date = rd("Tare Weight Time")
                    ttm = Format(tt, "hh:mm:ss tt")
                End If


                For i As Integer = 0 To 2
                    rpt.SetParameterValue("Challan", rd("Challan No").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("CompAddr", address, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("CompName", compName, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Qty", q, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ID", rd("ID").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Diff", d.ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Comp", rd("Company").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWTime", gtm, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWDate", gdt, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWTime", ttm, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWDate", tdt, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Wtype", rd("Weight Type").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("OpName", rd("Operator Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("DrName", rd("Driver Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TruckNo", rd("Truck No").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("MatName", rd("Matrial Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("MatId", rd("Matrial ID").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClName", rd("Client Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClType", rd("Client Type").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClCode", rd("Client Code").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("fax", rd("Tele Fax E-mail").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Addr", rd("Address").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWeight", a, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWeight", b, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetWeight", c, rpt.Subreports(i).Name.ToString())

                    rpt.SetParameterValue("StnLocatio", rd("Station Location").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("StnNumber", rd("Station Number").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetStnLoc", rd("Net Station Location").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetStnNumber", rd("Net Station Number").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetWtOperator", rd("Net Weight Operator").ToString(), rpt.Subreports(i).Name.ToString())
                Next

                rpt.PrintToPrinter(1, False, 1, 1)
            End While
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

    Public Sub PrintReportTwo(ByVal id As String)

        Dim a, b, c, d, q As Integer

        Try
            con.Open()
            Dim compName, address As String
            Dim sql1 As String = "Select * from Setup"
            Dim cmd1 As New SqlCommand(sql1, con)
            Dim rr As SqlDataReader = cmd1.ExecuteReader
            While rr.Read
                compName = rr(1)
                address = rr(2)
            End While
            rr.Close()
            Dim sql As String = "Select * from Weight where id=" & id
            Dim cmd As New SqlCommand(sql, con)
            Dim rd As SqlDataReader = cmd.ExecuteReader
            ' Dim rpt As New ReportOneSubReport
            Dim rpt As New ReportsubTwo
            Dim gdt, tdt, gtm, ttm As String
            While rd.Read

                If rd("Gross Weight") Is DBNull.Value Then
                    a = 0

                Else
                    a = rd("Gross Weight")
                End If
                If rd("Tare Weight") Is DBNull.Value Then
                    b = 0
                Else
                    b = rd("Tare Weight")
                End If
                If rd("Quantity") Is DBNull.Value Then
                    q = 0
                Else
                    q = rd("Quantity")
                End If

                If a > b Then
                    c = a - b
                Else
                    c = b - a
                End If
                If q > 0 Then
                    d = c - q
                Else
                    d = 0
                End If




                If rd("Gross Weight Date") Is DBNull.Value Then
                    gdt = ""
                Else
                    Dim gd As Date = rd("Gross Weight Date")
                    gdt = Format(gd, "dd/MM/yyyy")
                End If
                If rd("Tare Weight Date") Is DBNull.Value Then
                    tdt = ""
                Else
                    Dim td As Date = rd("Tare Weight Date")
                    tdt = Format(td, "dd/MM/yyyy")
                End If
                If rd("Gross Weight Time") Is DBNull.Value Then
                    gtm = ""
                Else
                    Dim gt As Date = rd("Gross Weight Time")
                    gtm = Format(gt, "hh:mm:ss tt")
                End If
                If rd("Tare Weight Time") Is DBNull.Value Then
                    ttm = ""
                Else
                    Dim tt As Date = rd("Tare Weight Time")
                    ttm = Format(tt, "hh:mm:ss tt")
                End If



                For i As Integer = 0 To 1
                    rpt.SetParameterValue("Challan", rd("Challan No").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("CompAddr", address, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("CompName", compName, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Qty", q, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ID", rd("ID").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Diff", d.ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Comp", rd("Company").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWTime", gtm, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWDate", gdt, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWTime", ttm, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWDate", tdt, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Wtype", rd("Weight Type").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("OpName", rd("Operator Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("DrName", rd("Driver Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TruckNo", rd("Truck No").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("MatName", rd("Matrial Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("MatId", rd("Matrial ID").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClName", rd("Client Name").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClType", rd("Client Type").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("ClCode", rd("Client Code").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("fax", rd("Tele Fax E-mail").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("Addr", rd("Address").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("GrWeight", a, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("TrWeight", b, rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetWeight", c, rpt.Subreports(i).Name.ToString())

                    rpt.SetParameterValue("StnLocatio", rd("Station Location").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("StnNumber", rd("Station Number").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetStnLoc", rd("Net Station Location").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetStnNumber", rd("Net Station Number").ToString(), rpt.Subreports(i).Name.ToString())
                    rpt.SetParameterValue("NetWtOperator", rd("Net Weight Operator").ToString(), rpt.Subreports(i).Name.ToString())

                Next
                rpt.PrintToPrinter(1, False, 1, 1)
            End While
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try
        Exit Sub
LocalError:
        MsgBox(Err.Number & " - " & Err.Description)
    End Sub

End Module
