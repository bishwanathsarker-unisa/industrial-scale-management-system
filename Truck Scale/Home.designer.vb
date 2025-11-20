<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Home
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Home))
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DailyReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MonthlyReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CustomReportToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.MatrialToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddMatrialToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditMatrialToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteMatrialToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClaintToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddClaintToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditClaintToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteClaintToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OperatorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddOperatorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditOperatorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteOperatorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AdminToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteRecordToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SetupToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.COMSetupToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AutoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NetWeightToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.WeightReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UpdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.Connection_Status = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Indicator_Model = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Datetime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.PictureBox5 = New System.Windows.Forms.PictureBox()
        Me.Timer3 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Timer1
        '
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Navy
        Me.Label1.Font = New System.Drawing.Font("Arial", 56.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Lime
        Me.Label1.Location = New System.Drawing.Point(250, 63)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(767, 107)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "0"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.DarkCyan
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ReportToolStripMenuItem, Me.MatrialToolStripMenuItem, Me.ClaintToolStripMenuItem, Me.OperatorToolStripMenuItem, Me.AdminToolStripMenuItem, Me.ExitToolStripMenuItem, Me.NetWeightToolStripMenuItem, Me.WeightReportToolStripMenuItem, Me.ExitToolStripMenuItem1, Me.ExitToolStripMenuItem2})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1298, 29)
        Me.MenuStrip1.TabIndex = 40
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ReportToolStripMenuItem
        '
        Me.ReportToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DailyReportToolStripMenuItem, Me.MonthlyReportToolStripMenuItem, Me.CustomReportToolStripMenuItem1})
        Me.ReportToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ReportToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.ReportToolStripMenuItem.Name = "ReportToolStripMenuItem"
        Me.ReportToolStripMenuItem.Size = New System.Drawing.Size(69, 25)
        Me.ReportToolStripMenuItem.Text = "Report"
        '
        'DailyReportToolStripMenuItem
        '
        Me.DailyReportToolStripMenuItem.Name = "DailyReportToolStripMenuItem"
        Me.DailyReportToolStripMenuItem.Size = New System.Drawing.Size(189, 26)
        Me.DailyReportToolStripMenuItem.Text = "Daily Report"
        '
        'MonthlyReportToolStripMenuItem
        '
        Me.MonthlyReportToolStripMenuItem.Name = "MonthlyReportToolStripMenuItem"
        Me.MonthlyReportToolStripMenuItem.Size = New System.Drawing.Size(189, 26)
        Me.MonthlyReportToolStripMenuItem.Text = "Monthly Report"
        '
        'CustomReportToolStripMenuItem1
        '
        Me.CustomReportToolStripMenuItem1.Name = "CustomReportToolStripMenuItem1"
        Me.CustomReportToolStripMenuItem1.Size = New System.Drawing.Size(189, 26)
        Me.CustomReportToolStripMenuItem1.Text = "Custom Report"
        '
        'MatrialToolStripMenuItem
        '
        Me.MatrialToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddMatrialToolStripMenuItem, Me.EditMatrialToolStripMenuItem, Me.DeleteMatrialToolStripMenuItem})
        Me.MatrialToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.MatrialToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.MatrialToolStripMenuItem.Name = "MatrialToolStripMenuItem"
        Me.MatrialToolStripMenuItem.Size = New System.Drawing.Size(83, 25)
        Me.MatrialToolStripMenuItem.Text = "Material "
        '
        'AddMatrialToolStripMenuItem
        '
        Me.AddMatrialToolStripMenuItem.Name = "AddMatrialToolStripMenuItem"
        Me.AddMatrialToolStripMenuItem.Size = New System.Drawing.Size(185, 26)
        Me.AddMatrialToolStripMenuItem.Text = "Add Material"
        '
        'EditMatrialToolStripMenuItem
        '
        Me.EditMatrialToolStripMenuItem.Name = "EditMatrialToolStripMenuItem"
        Me.EditMatrialToolStripMenuItem.Size = New System.Drawing.Size(185, 26)
        Me.EditMatrialToolStripMenuItem.Text = "Edit Material"
        '
        'DeleteMatrialToolStripMenuItem
        '
        Me.DeleteMatrialToolStripMenuItem.Name = "DeleteMatrialToolStripMenuItem"
        Me.DeleteMatrialToolStripMenuItem.Size = New System.Drawing.Size(185, 26)
        Me.DeleteMatrialToolStripMenuItem.Text = "Delete Material"
        '
        'ClaintToolStripMenuItem
        '
        Me.ClaintToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddClaintToolStripMenuItem, Me.EditClaintToolStripMenuItem, Me.DeleteClaintToolStripMenuItem})
        Me.ClaintToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ClaintToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.ClaintToolStripMenuItem.Name = "ClaintToolStripMenuItem"
        Me.ClaintToolStripMenuItem.Size = New System.Drawing.Size(62, 25)
        Me.ClaintToolStripMenuItem.Text = "Client"
        '
        'AddClaintToolStripMenuItem
        '
        Me.AddClaintToolStripMenuItem.Name = "AddClaintToolStripMenuItem"
        Me.AddClaintToolStripMenuItem.Size = New System.Drawing.Size(168, 26)
        Me.AddClaintToolStripMenuItem.Text = "Add Client"
        '
        'EditClaintToolStripMenuItem
        '
        Me.EditClaintToolStripMenuItem.Name = "EditClaintToolStripMenuItem"
        Me.EditClaintToolStripMenuItem.Size = New System.Drawing.Size(168, 26)
        Me.EditClaintToolStripMenuItem.Text = "Edit Client"
        '
        'DeleteClaintToolStripMenuItem
        '
        Me.DeleteClaintToolStripMenuItem.Name = "DeleteClaintToolStripMenuItem"
        Me.DeleteClaintToolStripMenuItem.Size = New System.Drawing.Size(168, 26)
        Me.DeleteClaintToolStripMenuItem.Text = "Delete Client"
        '
        'OperatorToolStripMenuItem
        '
        Me.OperatorToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddOperatorToolStripMenuItem, Me.EditOperatorToolStripMenuItem, Me.DeleteOperatorToolStripMenuItem})
        Me.OperatorToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.OperatorToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.OperatorToolStripMenuItem.Name = "OperatorToolStripMenuItem"
        Me.OperatorToolStripMenuItem.Size = New System.Drawing.Size(85, 25)
        Me.OperatorToolStripMenuItem.Text = "Operator"
        '
        'AddOperatorToolStripMenuItem
        '
        Me.AddOperatorToolStripMenuItem.Name = "AddOperatorToolStripMenuItem"
        Me.AddOperatorToolStripMenuItem.Size = New System.Drawing.Size(191, 26)
        Me.AddOperatorToolStripMenuItem.Text = "Add Operator"
        '
        'EditOperatorToolStripMenuItem
        '
        Me.EditOperatorToolStripMenuItem.Name = "EditOperatorToolStripMenuItem"
        Me.EditOperatorToolStripMenuItem.Size = New System.Drawing.Size(191, 26)
        Me.EditOperatorToolStripMenuItem.Text = "Edit Operator"
        '
        'DeleteOperatorToolStripMenuItem
        '
        Me.DeleteOperatorToolStripMenuItem.Name = "DeleteOperatorToolStripMenuItem"
        Me.DeleteOperatorToolStripMenuItem.Size = New System.Drawing.Size(191, 26)
        Me.DeleteOperatorToolStripMenuItem.Text = "Delete Operator"
        '
        'AdminToolStripMenuItem
        '
        Me.AdminToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteRecordToolStripMenuItem, Me.SetupToolStripMenuItem, Me.COMSetupToolStripMenuItem, Me.AutoToolStripMenuItem})
        Me.AdminToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.AdminToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.AdminToolStripMenuItem.Name = "AdminToolStripMenuItem"
        Me.AdminToolStripMenuItem.Size = New System.Drawing.Size(68, 25)
        Me.AdminToolStripMenuItem.Text = "Admin"
        '
        'DeleteRecordToolStripMenuItem
        '
        Me.DeleteRecordToolStripMenuItem.Name = "DeleteRecordToolStripMenuItem"
        Me.DeleteRecordToolStripMenuItem.Size = New System.Drawing.Size(218, 26)
        Me.DeleteRecordToolStripMenuItem.Text = "Delete Record"
        '
        'SetupToolStripMenuItem
        '
        Me.SetupToolStripMenuItem.Name = "SetupToolStripMenuItem"
        Me.SetupToolStripMenuItem.Size = New System.Drawing.Size(218, 26)
        Me.SetupToolStripMenuItem.Text = "Report Setup"
        '
        'COMSetupToolStripMenuItem
        '
        Me.COMSetupToolStripMenuItem.Name = "COMSetupToolStripMenuItem"
        Me.COMSetupToolStripMenuItem.Size = New System.Drawing.Size(218, 26)
        Me.COMSetupToolStripMenuItem.Text = "Setup"
        '
        'AutoToolStripMenuItem
        '
        Me.AutoToolStripMenuItem.Name = "AutoToolStripMenuItem"
        Me.AutoToolStripMenuItem.Size = New System.Drawing.Size(218, 26)
        Me.AutoToolStripMenuItem.Text = "Auto Port Configure"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ExitToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.ShortcutKeyDisplayString = ""
        Me.ExitToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.A), System.Windows.Forms.Keys)
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(103, 25)
        Me.ExitToolStripMenuItem.Text = "Add Weight"
        '
        'NetWeightToolStripMenuItem
        '
        Me.NetWeightToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.NetWeightToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.NetWeightToolStripMenuItem.Name = "NetWeightToolStripMenuItem"
        Me.NetWeightToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.N), System.Windows.Forms.Keys)
        Me.NetWeightToolStripMenuItem.Size = New System.Drawing.Size(100, 25)
        Me.NetWeightToolStripMenuItem.Text = "Net Weight"
        '
        'WeightReportToolStripMenuItem
        '
        Me.WeightReportToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.WeightReportToolStripMenuItem.ForeColor = System.Drawing.Color.White
        Me.WeightReportToolStripMenuItem.Name = "WeightReportToolStripMenuItem"
        Me.WeightReportToolStripMenuItem.Size = New System.Drawing.Size(122, 25)
        Me.WeightReportToolStripMenuItem.Text = "Weight Report"
        '
        'ExitToolStripMenuItem1
        '
        Me.ExitToolStripMenuItem1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HelpToolStripMenuItem, Me.AboutToolStripMenuItem, Me.UpdateToolStripMenuItem})
        Me.ExitToolStripMenuItem1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ExitToolStripMenuItem1.ForeColor = System.Drawing.Color.White
        Me.ExitToolStripMenuItem1.Name = "ExitToolStripMenuItem1"
        Me.ExitToolStripMenuItem1.Size = New System.Drawing.Size(54, 25)
        Me.ExitToolStripMenuItem1.Text = "Help"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(130, 26)
        Me.HelpToolStripMenuItem.Text = "Help"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(130, 26)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'UpdateToolStripMenuItem
        '
        Me.UpdateToolStripMenuItem.Name = "UpdateToolStripMenuItem"
        Me.UpdateToolStripMenuItem.Size = New System.Drawing.Size(130, 26)
        Me.UpdateToolStripMenuItem.Text = "Update"
        Me.UpdateToolStripMenuItem.Visible = False
        '
        'ExitToolStripMenuItem2
        '
        Me.ExitToolStripMenuItem2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ExitToolStripMenuItem2.ForeColor = System.Drawing.Color.White
        Me.ExitToolStripMenuItem2.Name = "ExitToolStripMenuItem2"
        Me.ExitToolStripMenuItem2.Size = New System.Drawing.Size(46, 25)
        Me.ExitToolStripMenuItem2.Text = "Exit"
        '
        'Timer2
        '
        Me.Timer2.Interval = 1000
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Gainsboro
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(321, 317)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(387, 119)
        Me.GroupBox1.TabIndex = 45
        Me.GroupBox1.TabStop = False
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.DarkGray
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(197, 61)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(172, 30)
        Me.Label5.TabIndex = 48
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.DarkGray
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(197, 26)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(172, 30)
        Me.Label4.TabIndex = 47
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Gainsboro
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.GrayText
        Me.Label3.Location = New System.Drawing.Point(6, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(200, 34)
        Me.Label3.TabIndex = 46
        Me.Label3.Text = "First Weight Unit"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Gainsboro
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.GrayText
        Me.Label2.Location = New System.Drawing.Point(7, 27)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(205, 28)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Last Weight ID"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Connection_Status, Me.Indicator_Model, Me.Datetime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 703)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1298, 22)
        Me.StatusStrip1.TabIndex = 46
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'Connection_Status
        '
        Me.Connection_Status.ActiveLinkColor = System.Drawing.Color.Red
        Me.Connection_Status.Name = "Connection_Status"
        Me.Connection_Status.Size = New System.Drawing.Size(119, 17)
        Me.Connection_Status.Text = "ToolStripStatusLabel1"
        '
        'Indicator_Model
        '
        Me.Indicator_Model.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.Indicator_Model.Name = "Indicator_Model"
        Me.Indicator_Model.Size = New System.Drawing.Size(119, 17)
        Me.Indicator_Model.Text = "ToolStripStatusLabel1"
        '
        'Datetime
        '
        Me.Datetime.BackColor = System.Drawing.Color.MediumTurquoise
        Me.Datetime.Name = "Datetime"
        Me.Datetime.Size = New System.Drawing.Size(119, 17)
        Me.Datetime.Text = "ToolStripStatusLabel1"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(1090, 0)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(30, 24)
        Me.Button1.TabIndex = 47
        Me.Button1.Text = "-"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Navy
        Me.Label8.Location = New System.Drawing.Point(352, 54)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 20)
        Me.Label8.TabIndex = 48
        Me.Label8.Text = "TEAM BD"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.DimGray
        Me.Label10.Location = New System.Drawing.Point(355, 31)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(119, 20)
        Me.Label10.TabIndex = 50
        Me.Label10.Text = "Developed By"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Gray
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Location = New System.Drawing.Point(13, 582)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(674, 114)
        Me.Panel1.TabIndex = 52
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.Truck_Scale.My.Resources.Resources.Truck_Scale_TR
        Me.PictureBox2.Location = New System.Drawing.Point(13, 1)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(259, 99)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 51
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Truck_Scale.My.Resources.Resources.BD_FLAG1
        Me.PictureBox1.Location = New System.Drawing.Point(278, 27)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(77, 54)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 49
        Me.PictureBox1.TabStop = False
        '
        'GroupBox4
        '
        Me.GroupBox4.BackColor = System.Drawing.Color.Gray
        Me.GroupBox4.Controls.Add(Me.PictureBox3)
        Me.GroupBox4.Controls.Add(Me.PictureBox4)
        Me.GroupBox4.Controls.Add(Me.PictureBox5)
        Me.GroupBox4.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.GroupBox4.Location = New System.Drawing.Point(784, 251)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(415, 264)
        Me.GroupBox4.TabIndex = 38
        Me.GroupBox4.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.Truck_Scale.My.Resources.Resources.add_weight_00
        Me.PictureBox3.Location = New System.Drawing.Point(48, 33)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(344, 71)
        Me.PictureBox3.TabIndex = 53
        Me.PictureBox3.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.Image = Global.Truck_Scale.My.Resources.Resources.net_weight_00
        Me.PictureBox4.Location = New System.Drawing.Point(48, 107)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(344, 71)
        Me.PictureBox4.TabIndex = 54
        Me.PictureBox4.TabStop = False
        '
        'PictureBox5
        '
        Me.PictureBox5.Image = Global.Truck_Scale.My.Resources.Resources.weight_report_00
        Me.PictureBox5.Location = New System.Drawing.Point(48, 179)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(344, 66)
        Me.PictureBox5.TabIndex = 55
        Me.PictureBox5.TabStop = False
        '
        'Timer3
        '
        Me.Timer3.Enabled = True
        '
        'Home
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gray
        Me.ClientSize = New System.Drawing.Size(1298, 725)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Home"
        Me.Text = "      "
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents SerialPort1 As System.IO.Ports.SerialPort
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents ReportToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MonthlyReportToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MatrialToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AddMatrialToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ClaintToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OperatorToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EditMatrialToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteMatrialToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AddClaintToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EditClaintToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteClaintToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AddOperatorToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EditOperatorToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteOperatorToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Public WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents AdminToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteRecordToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents NetWeightToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents WeightReportToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents SetupToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents COMSetupToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem2 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Connection_Status As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents Indicator_Model As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents AutoToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UpdateToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DailyReportToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CustomReportToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox4 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox5 As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Datetime As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents Timer3 As System.Windows.Forms.Timer
End Class
