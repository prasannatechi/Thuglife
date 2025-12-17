<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmBalanceSheet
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btn_minim = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btn_View = New System.Windows.Forms.Button()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.otherExpenses = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.indirectExpenses = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.directExpenses = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.salaryExpenses = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.totalExpenses = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.invenTotalAmount = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.GSTTotalAmount = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.normalTotalAmount = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtManualSales = New System.Windows.Forms.TextBox()
        Me.I = New System.Windows.Forms.Label()
        Me.totalSales = New System.Windows.Forms.TextBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtProfitPer = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.txtProfit = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.expenseReturn = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtProfitOtherPer = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtProfitOther = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtLoss = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtCreditReturn = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Panel1.Controls.Add(Me.btn_minim)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.PictureBox4)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Location = New System.Drawing.Point(4, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1321, 45)
        Me.Panel1.TabIndex = 161
        '
        'btn_minim
        '
        Me.btn_minim.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_minim.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btn_minim.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_minim.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_minim.ForeColor = System.Drawing.Color.Black
        Me.btn_minim.Location = New System.Drawing.Point(865, 10)
        Me.btn_minim.Name = "btn_minim"
        Me.btn_minim.Size = New System.Drawing.Size(26, 25)
        Me.btn_minim.TabIndex = 162
        Me.btn_minim.Text = "---"
        Me.btn_minim.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ReadyMadeShop.My.Resources.Resources._014_cash
        Me.PictureBox1.Location = New System.Drawing.Point(8, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(83, 39)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 162
        Me.PictureBox1.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox4.Image = Global.ReadyMadeShop.My.Resources.Resources._001_29
        Me.PictureBox4.Location = New System.Drawing.Point(923, 10)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(26, 25)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 380
        Me.PictureBox4.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Verdana", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(116, 10)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(181, 29)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Balance Sheet"
        '
        'btn_View
        '
        Me.btn_View.BackColor = System.Drawing.Color.OrangeRed
        Me.btn_View.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_View.Location = New System.Drawing.Point(651, 64)
        Me.btn_View.Name = "btn_View"
        Me.btn_View.Size = New System.Drawing.Size(92, 35)
        Me.btn_View.TabIndex = 157
        Me.btn_View.Text = "VIEW"
        Me.btn_View.UseVisualStyleBackColor = False
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker2.Location = New System.Drawing.Point(477, 64)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(133, 27)
        Me.DateTimePicker2.TabIndex = 155
        Me.DateTimePicker2.Value = New Date(2017, 8, 26, 0, 0, 0, 0)
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CustomFormat = "Date"
        Me.DateTimePicker1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(245, 64)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(115, 27)
        Me.DateTimePicker1.TabIndex = 154
        Me.DateTimePicker1.Value = New Date(2017, 8, 26, 0, 0, 0, 0)
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(388, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 18)
        Me.Label2.TabIndex = 153
        Me.Label2.Text = "To Date"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(146, 70)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 18)
        Me.Label1.TabIndex = 152
        Me.Label1.Text = "From Date"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(14, 100)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(110, 23)
        Me.Label4.TabIndex = 381
        Me.Label4.Text = "EXPENSES"
        '
        'otherExpenses
        '
        Me.otherExpenses.Enabled = False
        Me.otherExpenses.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.otherExpenses.Location = New System.Drawing.Point(185, 236)
        Me.otherExpenses.Name = "otherExpenses"
        Me.otherExpenses.Size = New System.Drawing.Size(257, 27)
        Me.otherExpenses.TabIndex = 389
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(24, 239)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(137, 18)
        Me.Label5.TabIndex = 388
        Me.Label5.Text = "Other Expenses"
        '
        'indirectExpenses
        '
        Me.indirectExpenses.Enabled = False
        Me.indirectExpenses.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.indirectExpenses.Location = New System.Drawing.Point(185, 203)
        Me.indirectExpenses.Name = "indirectExpenses"
        Me.indirectExpenses.Size = New System.Drawing.Size(257, 27)
        Me.indirectExpenses.TabIndex = 387
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(24, 206)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(154, 18)
        Me.Label8.TabIndex = 386
        Me.Label8.Text = "Indirect Expenses"
        '
        'directExpenses
        '
        Me.directExpenses.Enabled = False
        Me.directExpenses.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.directExpenses.Location = New System.Drawing.Point(185, 170)
        Me.directExpenses.Name = "directExpenses"
        Me.directExpenses.Size = New System.Drawing.Size(257, 27)
        Me.directExpenses.TabIndex = 385
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(24, 173)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(139, 18)
        Me.Label9.TabIndex = 384
        Me.Label9.Text = "Direct Expenses"
        '
        'salaryExpenses
        '
        Me.salaryExpenses.Enabled = False
        Me.salaryExpenses.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.salaryExpenses.Location = New System.Drawing.Point(185, 137)
        Me.salaryExpenses.Name = "salaryExpenses"
        Me.salaryExpenses.Size = New System.Drawing.Size(257, 27)
        Me.salaryExpenses.TabIndex = 383
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(24, 134)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(119, 18)
        Me.Label6.TabIndex = 382
        Me.Label6.Text = "Salary Wages"
        '
        'totalExpenses
        '
        Me.totalExpenses.Enabled = False
        Me.totalExpenses.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totalExpenses.Location = New System.Drawing.Point(185, 319)
        Me.totalExpenses.Name = "totalExpenses"
        Me.totalExpenses.Size = New System.Drawing.Size(257, 27)
        Me.totalExpenses.TabIndex = 391
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(24, 319)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(131, 18)
        Me.Label7.TabIndex = 390
        Me.Label7.Text = "Total Expenses"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(14, 359)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(203, 23)
        Me.Label10.TabIndex = 392
        Me.Label10.Text = "INVENTORY GOODS"
        '
        'invenTotalAmount
        '
        Me.invenTotalAmount.Enabled = False
        Me.invenTotalAmount.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.invenTotalAmount.Location = New System.Drawing.Point(185, 399)
        Me.invenTotalAmount.Name = "invenTotalAmount"
        Me.invenTotalAmount.Size = New System.Drawing.Size(257, 27)
        Me.invenTotalAmount.TabIndex = 402
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(24, 390)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(87, 36)
        Me.Label11.TabIndex = 401
        Me.Label11.Text = "Purchase " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Value" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(557, 100)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(72, 23)
        Me.Label12.TabIndex = 403
        Me.Label12.Text = "SALES"
        '
        'GSTTotalAmount
        '
        Me.GSTTotalAmount.Enabled = False
        Me.GSTTotalAmount.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GSTTotalAmount.Location = New System.Drawing.Point(731, 128)
        Me.GSTTotalAmount.Name = "GSTTotalAmount"
        Me.GSTTotalAmount.Size = New System.Drawing.Size(213, 27)
        Me.GSTTotalAmount.TabIndex = 411
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(584, 131)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(90, 18)
        Me.Label14.TabIndex = 410
        Me.Label14.Text = "GST Sales"
        '
        'normalTotalAmount
        '
        Me.normalTotalAmount.Enabled = False
        Me.normalTotalAmount.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.normalTotalAmount.Location = New System.Drawing.Point(731, 161)
        Me.normalTotalAmount.Name = "normalTotalAmount"
        Me.normalTotalAmount.Size = New System.Drawing.Size(213, 27)
        Me.normalTotalAmount.TabIndex = 421
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(584, 164)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(116, 18)
        Me.Label20.TabIndex = 420
        Me.Label20.Text = "Normal Sales"
        '
        'txtManualSales
        '
        Me.txtManualSales.Enabled = False
        Me.txtManualSales.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtManualSales.Location = New System.Drawing.Point(731, 197)
        Me.txtManualSales.Name = "txtManualSales"
        Me.txtManualSales.Size = New System.Drawing.Size(213, 27)
        Me.txtManualSales.TabIndex = 425
        Me.txtManualSales.Visible = False
        '
        'I
        '
        Me.I.AutoSize = True
        Me.I.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.I.Location = New System.Drawing.Point(584, 197)
        Me.I.Name = "I"
        Me.I.Size = New System.Drawing.Size(116, 18)
        Me.I.TabIndex = 424
        Me.I.Text = "Manual Sales"
        Me.I.Visible = False
        '
        'totalSales
        '
        Me.totalSales.Enabled = False
        Me.totalSales.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.totalSales.Location = New System.Drawing.Point(731, 230)
        Me.totalSales.Name = "totalSales"
        Me.totalSales.Size = New System.Drawing.Size(213, 27)
        Me.totalSales.TabIndex = 423
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(584, 236)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(98, 18)
        Me.Label24.TabIndex = 422
        Me.Label24.Text = "Total Sales"
        '
        'txtProfitPer
        '
        Me.txtProfitPer.Enabled = False
        Me.txtProfitPer.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProfitPer.Location = New System.Drawing.Point(731, 390)
        Me.txtProfitPer.Name = "txtProfitPer"
        Me.txtProfitPer.Size = New System.Drawing.Size(213, 27)
        Me.txtProfitPer.TabIndex = 429
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(584, 390)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(75, 18)
        Me.Label23.TabIndex = 428
        Me.Label23.Text = "Profit %"
        '
        'txtProfit
        '
        Me.txtProfit.Enabled = False
        Me.txtProfit.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProfit.Location = New System.Drawing.Point(731, 319)
        Me.txtProfit.Name = "txtProfit"
        Me.txtProfit.Size = New System.Drawing.Size(213, 27)
        Me.txtProfit.TabIndex = 427
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(584, 319)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(137, 36)
        Me.Label25.TabIndex = 426
        Me.Label25.Text = "Profit with " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Other Expenses"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.OrangeRed
        Me.Button1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(803, 64)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(92, 35)
        Me.Button1.TabIndex = 430
        Me.Button1.Text = "PRINT"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'expenseReturn
        '
        Me.expenseReturn.Enabled = False
        Me.expenseReturn.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.expenseReturn.Location = New System.Drawing.Point(731, 269)
        Me.expenseReturn.Name = "expenseReturn"
        Me.expenseReturn.Size = New System.Drawing.Size(213, 27)
        Me.expenseReturn.TabIndex = 432
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(584, 269)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(117, 18)
        Me.Label13.TabIndex = 431
        Me.Label13.Text = "Credit Return"
        '
        'txtProfitOtherPer
        '
        Me.txtProfitOtherPer.Enabled = False
        Me.txtProfitOtherPer.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProfitOtherPer.Location = New System.Drawing.Point(731, 512)
        Me.txtProfitOtherPer.Name = "txtProfitOtherPer"
        Me.txtProfitOtherPer.Size = New System.Drawing.Size(213, 27)
        Me.txtProfitOtherPer.TabIndex = 436
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(584, 512)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(75, 18)
        Me.Label15.TabIndex = 435
        Me.Label15.Text = "Profit %"
        '
        'txtProfitOther
        '
        Me.txtProfitOther.Enabled = False
        Me.txtProfitOther.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProfitOther.Location = New System.Drawing.Point(731, 441)
        Me.txtProfitOther.Name = "txtProfitOther"
        Me.txtProfitOther.Size = New System.Drawing.Size(213, 27)
        Me.txtProfitOther.TabIndex = 434
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(584, 441)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(137, 36)
        Me.Label16.TabIndex = 433
        Me.Label16.Text = "Profit without " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Other Expenses"
        '
        'txtLoss
        '
        Me.txtLoss.Enabled = False
        Me.txtLoss.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLoss.Location = New System.Drawing.Point(731, 565)
        Me.txtLoss.Name = "txtLoss"
        Me.txtLoss.Size = New System.Drawing.Size(213, 27)
        Me.txtLoss.TabIndex = 438
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(584, 565)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(114, 18)
        Me.Label17.TabIndex = 437
        Me.Label17.Text = "Loss Amount"
        '
        'txtCreditReturn
        '
        Me.txtCreditReturn.Enabled = False
        Me.txtCreditReturn.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCreditReturn.Location = New System.Drawing.Point(185, 269)
        Me.txtCreditReturn.Name = "txtCreditReturn"
        Me.txtCreditReturn.Size = New System.Drawing.Size(257, 27)
        Me.txtCreditReturn.TabIndex = 440
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(24, 272)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(117, 36)
        Me.Label18.TabIndex = 439
        Me.Label18.Text = "Credit Return" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Expenses"
        '
        'FrmBalanceSheet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Ivory
        Me.ClientSize = New System.Drawing.Size(1019, 660)
        Me.Controls.Add(Me.txtCreditReturn)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.txtLoss)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.txtProfitOtherPer)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtProfitOther)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.expenseReturn)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtProfitPer)
        Me.Controls.Add(Me.Label23)
        Me.Controls.Add(Me.txtProfit)
        Me.Controls.Add(Me.Label25)
        Me.Controls.Add(Me.txtManualSales)
        Me.Controls.Add(Me.I)
        Me.Controls.Add(Me.totalSales)
        Me.Controls.Add(Me.Label24)
        Me.Controls.Add(Me.normalTotalAmount)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.GSTTotalAmount)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.invenTotalAmount)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.totalExpenses)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.otherExpenses)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.indirectExpenses)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.directExpenses)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.salaryExpenses)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btn_View)
        Me.Controls.Add(Me.DateTimePicker2)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmBalanceSheet"
        Me.Text = "Sales_Return_Report_Form"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents PictureBox4 As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btn_View As System.Windows.Forms.Button
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents btn_minim As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents otherExpenses As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents indirectExpenses As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents directExpenses As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents salaryExpenses As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents totalExpenses As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents invenTotalAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents GSTTotalAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents normalTotalAmount As System.Windows.Forms.TextBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtManualSales As System.Windows.Forms.TextBox
    Friend WithEvents I As System.Windows.Forms.Label
    Friend WithEvents totalSales As System.Windows.Forms.TextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents txtProfitPer As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents txtProfit As System.Windows.Forms.TextBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents expenseReturn As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtProfitOtherPer As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtProfitOther As System.Windows.Forms.TextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtLoss As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtCreditReturn As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
End Class
