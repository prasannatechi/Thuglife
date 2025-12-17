<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Invoice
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
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle36 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lbllogin = New System.Windows.Forms.Label()
        Me.btn_minim = New System.Windows.Forms.Button()
        Me.pic_close = New System.Windows.Forms.PictureBox()
        Me.txt_date = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_billno = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btn_new = New System.Windows.Forms.Button()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_tax_per = New System.Windows.Forms.TextBox()
        Me.txt_net = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.btn_casgh_paid = New System.Windows.Forms.Button()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_mode = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txt_vendor = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.lbl_tot_sgst = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.lbl_tot_cgst = New System.Windows.Forms.Label()
        Me.lblcgst = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.txt_discount = New System.Windows.Forms.TextBox()
        Me.Bill_View = New System.Windows.Forms.DataGridView()
        Me.btndelete = New System.Windows.Forms.DataGridViewImageColumn()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DESC = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Description = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Rate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Metres = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Total = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txt_Tax_amt = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtDiscountAmt = New System.Windows.Forms.TextBox()
        Me.DataGridViewImageColumn1 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.txtNetMarginPer = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtNetMargin = New System.Windows.Forms.TextBox()
        Me.txtNetQty = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_close, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Bill_View, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.lbllogin)
        Me.Panel1.Controls.Add(Me.btn_minim)
        Me.Panel1.Controls.Add(Me.pic_close)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1247, 69)
        Me.Panel1.TabIndex = 27
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(94, 24)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(225, 25)
        Me.Label9.TabIndex = 410
        Me.Label9.Text = "PURCHASE INVOICE"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ReadyMadeShop.My.Resources.Resources._021_cash_register_11
        Me.PictureBox1.Location = New System.Drawing.Point(18, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(70, 50)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 409
        Me.PictureBox1.TabStop = False
        '
        'lbllogin
        '
        Me.lbllogin.AutoSize = True
        Me.lbllogin.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbllogin.ForeColor = System.Drawing.Color.Yellow
        Me.lbllogin.Location = New System.Drawing.Point(965, 24)
        Me.lbllogin.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbllogin.Name = "lbllogin"
        Me.lbllogin.Size = New System.Drawing.Size(52, 18)
        Me.lbllogin.TabIndex = 408
        Me.lbllogin.Text = "Login"
        '
        'btn_minim
        '
        Me.btn_minim.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btn_minim.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_minim.Location = New System.Drawing.Point(1117, 17)
        Me.btn_minim.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btn_minim.Name = "btn_minim"
        Me.btn_minim.Size = New System.Drawing.Size(34, 34)
        Me.btn_minim.TabIndex = 37
        Me.btn_minim.Text = "---"
        Me.btn_minim.UseVisualStyleBackColor = False
        '
        'pic_close
        '
        Me.pic_close.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.pic_close.BackColor = System.Drawing.Color.Transparent
        Me.pic_close.Image = Global.ReadyMadeShop.My.Resources.Resources._001_29
        Me.pic_close.Location = New System.Drawing.Point(1182, 18)
        Me.pic_close.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.pic_close.Name = "pic_close"
        Me.pic_close.Size = New System.Drawing.Size(34, 31)
        Me.pic_close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_close.TabIndex = 63
        Me.pic_close.TabStop = False
        '
        'txt_date
        '
        Me.txt_date.CalendarTrailingForeColor = System.Drawing.Color.White
        Me.txt_date.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_date.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.txt_date.Location = New System.Drawing.Point(352, 93)
        Me.txt_date.Name = "txt_date"
        Me.txt_date.Size = New System.Drawing.Size(130, 27)
        Me.txt_date.TabIndex = 1
        Me.txt_date.Value = New Date(2018, 8, 20, 0, 0, 0, 0)
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(15, 97)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 18)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Invoice No."
        '
        'txt_billno
        '
        Me.txt_billno.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_billno.Location = New System.Drawing.Point(128, 94)
        Me.txt_billno.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txt_billno.Name = "txt_billno"
        Me.txt_billno.Size = New System.Drawing.Size(143, 27)
        Me.txt_billno.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(296, 97)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 18)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "Date"
        '
        'btn_new
        '
        Me.btn_new.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_new.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_new.Location = New System.Drawing.Point(581, 571)
        Me.btn_new.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btn_new.Name = "btn_new"
        Me.btn_new.Size = New System.Drawing.Size(166, 43)
        Me.btn_new.TabIndex = 8
        Me.btn_new.Text = "NEW INVOICE"
        Me.btn_new.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_new.UseVisualStyleBackColor = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label14.Location = New System.Drawing.Point(841, 553)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(146, 26)
        Me.Label14.TabIndex = 383
        Me.Label14.Text = "Tax Amount"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label11.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Maroon
        Me.Label11.Location = New System.Drawing.Point(881, 456)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(106, 26)
        Me.Label11.TabIndex = 382
        Me.Label11.Text = "TAX PER"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label10.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Maroon
        Me.Label10.Location = New System.Drawing.Point(1156, 456)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(25, 18)
        Me.Label10.TabIndex = 47
        Me.Label10.Text = "%"
        '
        'txt_tax_per
        '
        Me.txt_tax_per.BackColor = System.Drawing.Color.White
        Me.txt_tax_per.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_tax_per.Location = New System.Drawing.Point(1067, 456)
        Me.txt_tax_per.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txt_tax_per.Name = "txt_tax_per"
        Me.txt_tax_per.Size = New System.Drawing.Size(84, 27)
        Me.txt_tax_per.TabIndex = 5
        Me.txt_tax_per.Text = "0"
        '
        'txt_net
        '
        Me.txt_net.AutoSize = True
        Me.txt_net.BackColor = System.Drawing.Color.Transparent
        Me.txt_net.Font = New System.Drawing.Font("Verdana", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_net.ForeColor = System.Drawing.Color.DarkBlue
        Me.txt_net.Location = New System.Drawing.Point(514, 489)
        Me.txt_net.Name = "txt_net"
        Me.txt_net.Size = New System.Drawing.Size(110, 48)
        Me.txt_net.TabIndex = 44
        Me.txt_net.Text = "0.00"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label12.Location = New System.Drawing.Point(475, 445)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(139, 26)
        Me.Label12.TabIndex = 43
        Me.Label12.Text = "Bill Amount"
        '
        'btn_casgh_paid
        '
        Me.btn_casgh_paid.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_casgh_paid.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_casgh_paid.Location = New System.Drawing.Point(420, 571)
        Me.btn_casgh_paid.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btn_casgh_paid.Name = "btn_casgh_paid"
        Me.btn_casgh_paid.Size = New System.Drawing.Size(117, 44)
        Me.btn_casgh_paid.TabIndex = 7
        Me.btn_casgh_paid.Text = "SAVE"
        Me.btn_casgh_paid.UseVisualStyleBackColor = False
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.BackColor = System.Drawing.Color.Transparent
        Me.lbltotal.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltotal.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbltotal.Location = New System.Drawing.Point(1098, 423)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(53, 23)
        Me.lbltotal.TabIndex = 32
        Me.lbltotal.Text = "0.00"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label4.Location = New System.Drawing.Point(870, 421)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(117, 26)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Total  Rs."
        '
        'txt_mode
        '
        Me.txt_mode.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_mode.FormattingEnabled = True
        Me.txt_mode.Items.AddRange(New Object() {"CASH", "CARD", "PAYTM", "CREDIT"})
        Me.txt_mode.Location = New System.Drawing.Point(1023, 95)
        Me.txt_mode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txt_mode.Name = "txt_mode"
        Me.txt_mode.Size = New System.Drawing.Size(159, 26)
        Me.txt_mode.TabIndex = 3
        Me.txt_mode.Text = "---SELECT---"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(878, 97)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(128, 18)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Payment Mode"
        '
        'txt_vendor
        '
        Me.txt_vendor.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_vendor.Location = New System.Drawing.Point(627, 93)
        Me.txt_vendor.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txt_vendor.Name = "txt_vendor"
        Me.txt_vendor.Size = New System.Drawing.Size(239, 27)
        Me.txt_vendor.TabIndex = 2
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(500, 97)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(118, 18)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Vendor Name"
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'lbl_tot_sgst
        '
        Me.lbl_tot_sgst.AutoSize = True
        Me.lbl_tot_sgst.BackColor = System.Drawing.Color.Transparent
        Me.lbl_tot_sgst.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tot_sgst.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbl_tot_sgst.Location = New System.Drawing.Point(1098, 526)
        Me.lbl_tot_sgst.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_tot_sgst.Name = "lbl_tot_sgst"
        Me.lbl_tot_sgst.Size = New System.Drawing.Size(53, 23)
        Me.lbl_tot_sgst.TabIndex = 388
        Me.lbl_tot_sgst.Text = "0.00"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label17.Location = New System.Drawing.Point(889, 526)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(105, 18)
        Me.Label17.TabIndex = 387
        Me.Label17.Text = "Total SGST"
        '
        'lbl_tot_cgst
        '
        Me.lbl_tot_cgst.AutoSize = True
        Me.lbl_tot_cgst.BackColor = System.Drawing.Color.Transparent
        Me.lbl_tot_cgst.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tot_cgst.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbl_tot_cgst.Location = New System.Drawing.Point(1096, 493)
        Me.lbl_tot_cgst.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_tot_cgst.Name = "lbl_tot_cgst"
        Me.lbl_tot_cgst.Size = New System.Drawing.Size(53, 23)
        Me.lbl_tot_cgst.TabIndex = 386
        Me.lbl_tot_cgst.Text = "0.00"
        '
        'lblcgst
        '
        Me.lblcgst.AutoSize = True
        Me.lblcgst.BackColor = System.Drawing.Color.Transparent
        Me.lblcgst.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcgst.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblcgst.Location = New System.Drawing.Point(888, 493)
        Me.lblcgst.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblcgst.Name = "lblcgst"
        Me.lblcgst.Size = New System.Drawing.Size(111, 18)
        Me.lblcgst.TabIndex = 385
        Me.lblcgst.Text = "Total  CGST"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label5.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Maroon
        Me.Label5.Location = New System.Drawing.Point(1155, 591)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(25, 18)
        Me.Label5.TabIndex = 406
        Me.Label5.Text = "%"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.BackColor = System.Drawing.Color.Transparent
        Me.lblDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblDiscount.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiscount.ForeColor = System.Drawing.Color.Maroon
        Me.lblDiscount.Location = New System.Drawing.Point(887, 584)
        Me.lblDiscount.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(107, 26)
        Me.lblDiscount.TabIndex = 407
        Me.lblDiscount.Text = "Discount"
        '
        'txt_discount
        '
        Me.txt_discount.BackColor = System.Drawing.Color.White
        Me.txt_discount.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_discount.Location = New System.Drawing.Point(1067, 587)
        Me.txt_discount.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_discount.Name = "txt_discount"
        Me.txt_discount.Size = New System.Drawing.Size(84, 27)
        Me.txt_discount.TabIndex = 6
        Me.txt_discount.Text = "0"
        '
        'Bill_View
        '
        DataGridViewCellStyle25.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle25.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bill_View.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle25
        Me.Bill_View.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Bill_View.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.Bill_View.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle26.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle26.Font = New System.Drawing.Font("Verdana", 9.75!)
        DataGridViewCellStyle26.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle26.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle26.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle26.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Bill_View.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle26
        Me.Bill_View.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Bill_View.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.btndelete, Me.Column1, Me.DESC, Me.Description, Me.Rate, Me.Metres, Me.Total, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6, Me.Column7, Me.Column8, Me.Column9, Me.Column10})
        Me.Bill_View.DataBindings.Add(New System.Windows.Forms.Binding("Font", Global.ReadyMadeShop.My.MySettings.Default, "font", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        DataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle34.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle34.Font = New System.Drawing.Font("Verdana", 9.75!)
        DataGridViewCellStyle34.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle34.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle34.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle34.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Bill_View.DefaultCellStyle = DataGridViewCellStyle34
        Me.Bill_View.Font = Global.ReadyMadeShop.My.MySettings.Default.font
        Me.Bill_View.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Bill_View.Location = New System.Drawing.Point(18, 148)
        Me.Bill_View.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Bill_View.Name = "Bill_View"
        DataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle35.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle35.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle35.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle35.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle35.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle35.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Bill_View.RowHeadersDefaultCellStyle = DataGridViewCellStyle35
        DataGridViewCellStyle36.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle36.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bill_View.RowsDefaultCellStyle = DataGridViewCellStyle36
        Me.Bill_View.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bill_View.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.Bill_View.Size = New System.Drawing.Size(1184, 256)
        Me.Bill_View.TabIndex = 4
        '
        'btndelete
        '
        Me.btndelete.FillWeight = 30.0!
        Me.btndelete.HeaderText = "DELETE"
        Me.btndelete.Image = Global.ReadyMadeShop.My.Resources.Resources._001_29
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        '
        'Column1
        '
        DataGridViewCellStyle27.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle27
        Me.Column1.FillWeight = 60.0!
        Me.Column1.HeaderText = "Barcode"
        Me.Column1.Name = "Column1"
        '
        'DESC
        '
        Me.DESC.HeaderText = "Description"
        Me.DESC.Name = "DESC"
        '
        'Description
        '
        Me.Description.DataPropertyName = "Product_Name"
        DataGridViewCellStyle28.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Description.DefaultCellStyle = DataGridViewCellStyle28
        Me.Description.FillWeight = 75.0!
        Me.Description.HeaderText = "Brand"
        Me.Description.Name = "Description"
        Me.Description.ReadOnly = True
        Me.Description.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Description.Visible = False
        '
        'Rate
        '
        DataGridViewCellStyle29.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Rate.DefaultCellStyle = DataGridViewCellStyle29
        Me.Rate.FillWeight = 150.0!
        Me.Rate.HeaderText = "Product "
        Me.Rate.Name = "Rate"
        Me.Rate.ReadOnly = True
        Me.Rate.Visible = False
        '
        'Metres
        '
        DataGridViewCellStyle30.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Metres.DefaultCellStyle = DataGridViewCellStyle30
        Me.Metres.FillWeight = 75.0!
        Me.Metres.HeaderText = "Size"
        Me.Metres.Name = "Metres"
        Me.Metres.Visible = False
        '
        'Total
        '
        DataGridViewCellStyle31.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Total.DefaultCellStyle = DataGridViewCellStyle31
        Me.Total.FillWeight = 50.0!
        Me.Total.HeaderText = "Quantity"
        Me.Total.Name = "Total"
        '
        'Column2
        '
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle32
        Me.Column2.FillWeight = 80.0!
        Me.Column2.HeaderText = "Rate"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        DataGridViewCellStyle33.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle33
        Me.Column3.FillWeight = 33.02996!
        Me.Column3.HeaderText = "Amount"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Visible = False
        '
        'Column4
        '
        Me.Column4.FillWeight = 40.0!
        Me.Column4.HeaderText = "Tax% "
        Me.Column4.Name = "Column4"
        '
        'Column5
        '
        Me.Column5.FillWeight = 80.0!
        Me.Column5.HeaderText = "WholeSale Rate"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'Column6
        '
        Me.Column6.FillWeight = 40.0!
        Me.Column6.HeaderText = "Retail Margin%"
        Me.Column6.Name = "Column6"
        '
        'Column7
        '
        Me.Column7.FillWeight = 80.0!
        Me.Column7.HeaderText = "Retail Rate"
        Me.Column7.Name = "Column7"
        '
        'Column8
        '
        Me.Column8.FillWeight = 60.0!
        Me.Column8.HeaderText = "Margin Amount"
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        '
        'Column9
        '
        Me.Column9.FillWeight = 40.0!
        Me.Column9.HeaderText = "Tax Amount"
        Me.Column9.Name = "Column9"
        Me.Column9.ReadOnly = True
        '
        'Column10
        '
        Me.Column10.FillWeight = 60.0!
        Me.Column10.HeaderText = "Total Tax"
        Me.Column10.Name = "Column10"
        Me.Column10.ReadOnly = True
        '
        'txt_Tax_amt
        '
        Me.txt_Tax_amt.BackColor = System.Drawing.Color.White
        Me.txt_Tax_amt.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_Tax_amt.Location = New System.Drawing.Point(1046, 552)
        Me.txt_Tax_amt.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_Tax_amt.Name = "txt_Tax_amt"
        Me.txt_Tax_amt.Size = New System.Drawing.Size(103, 27)
        Me.txt_Tax_amt.TabIndex = 408
        Me.txt_Tax_amt.Text = "0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label6.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Maroon
        Me.Label6.Location = New System.Drawing.Point(785, 623)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(201, 26)
        Me.Label6.TabIndex = 410
        Me.Label6.Text = "Discount Amount"
        '
        'txtDiscountAmt
        '
        Me.txtDiscountAmt.BackColor = System.Drawing.Color.White
        Me.txtDiscountAmt.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscountAmt.Location = New System.Drawing.Point(1067, 622)
        Me.txtDiscountAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDiscountAmt.Name = "txtDiscountAmt"
        Me.txtDiscountAmt.Size = New System.Drawing.Size(84, 27)
        Me.txtDiscountAmt.TabIndex = 409
        Me.txtDiscountAmt.Text = "0"
        '
        'DataGridViewImageColumn1
        '
        Me.DataGridViewImageColumn1.FillWeight = 30.0!
        Me.DataGridViewImageColumn1.HeaderText = "DELETE"
        Me.DataGridViewImageColumn1.Image = Global.ReadyMadeShop.My.Resources.Resources._001_29
        Me.DataGridViewImageColumn1.Name = "DataGridViewImageColumn1"
        Me.DataGridViewImageColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewImageColumn1.Width = 48
        '
        'txtNetMarginPer
        '
        Me.txtNetMarginPer.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNetMarginPer.Location = New System.Drawing.Point(157, 510)
        Me.txtNetMarginPer.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtNetMarginPer.Name = "txtNetMarginPer"
        Me.txtNetMarginPer.Size = New System.Drawing.Size(171, 27)
        Me.txtNetMarginPer.TabIndex = 415
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(15, 477)
        Me.Label2.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(112, 18)
        Me.Label2.TabIndex = 414
        Me.Label2.Text = "NET MARGIN"
        '
        'txtNetMargin
        '
        Me.txtNetMargin.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNetMargin.Location = New System.Drawing.Point(157, 468)
        Me.txtNetMargin.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtNetMargin.Name = "txtNetMargin"
        Me.txtNetMargin.Size = New System.Drawing.Size(171, 27)
        Me.txtNetMargin.TabIndex = 413
        '
        'txtNetQty
        '
        Me.txtNetQty.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNetQty.Location = New System.Drawing.Point(157, 420)
        Me.txtNetQty.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtNetQty.Name = "txtNetQty"
        Me.txtNetQty.Size = New System.Drawing.Size(171, 27)
        Me.txtNetQty.TabIndex = 411
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(15, 429)
        Me.Label13.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(132, 18)
        Me.Label13.TabIndex = 412
        Me.Label13.Text = "NET QUANTITY"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(14, 519)
        Me.Label15.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(135, 18)
        Me.Label15.TabIndex = 416
        Me.Label15.Text = "NET MARGIN %"
        '
        'Invoice
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1247, 669)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtNetMarginPer)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtNetMargin)
        Me.Controls.Add(Me.txtNetQty)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtDiscountAmt)
        Me.Controls.Add(Me.txt_Tax_amt)
        Me.Controls.Add(Me.Bill_View)
        Me.Controls.Add(Me.txt_date)
        Me.Controls.Add(Me.txt_mode)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.lblDiscount)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_vendor)
        Me.Controls.Add(Me.txt_billno)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txt_discount)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.lbl_tot_sgst)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.lbl_tot_cgst)
        Me.Controls.Add(Me.lblcgst)
        Me.Controls.Add(Me.btn_new)
        Me.Controls.Add(Me.txt_net)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.txt_tax_per)
        Me.Controls.Add(Me.btn_casgh_paid)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lbltotal)
        Me.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Name = "Invoice"
        Me.Text = "Invoice"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_close, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Bill_View, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btn_minim As System.Windows.Forms.Button
    Friend WithEvents pic_close As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txt_billno As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btn_new As System.Windows.Forms.Button
    Friend WithEvents btn_casgh_paid As System.Windows.Forms.Button
    Friend WithEvents lbltotal As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txt_mode As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txt_vendor As System.Windows.Forms.TextBox
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txt_tax_per As System.Windows.Forms.TextBox
    Friend WithEvents txt_net As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txt_date As System.Windows.Forms.DateTimePicker
    Friend WithEvents lbl_tot_sgst As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents lbl_tot_cgst As System.Windows.Forms.Label
    Friend WithEvents lblcgst As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblDiscount As System.Windows.Forms.Label
    Friend WithEvents txt_discount As System.Windows.Forms.TextBox
    Friend WithEvents lbllogin As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Bill_View As System.Windows.Forms.DataGridView
    Friend WithEvents txt_Tax_amt As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtDiscountAmt As System.Windows.Forms.TextBox
    Friend WithEvents DataGridViewImageColumn1 As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents btndelete As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DESC As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Description As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Rate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Metres As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Total As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtNetMarginPer As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtNetMargin As System.Windows.Forms.TextBox
    Friend WithEvents txtNetQty As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
End Class
