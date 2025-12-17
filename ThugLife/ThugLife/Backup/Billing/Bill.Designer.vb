<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Bill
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
        Me.components = New System.ComponentModel.Container
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.rdnormal = New System.Windows.Forms.RadioButton
        Me.txt_time = New System.Windows.Forms.Label
        Me.rdgst = New System.Windows.Forms.RadioButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.btn_minim = New System.Windows.Forms.Button
        Me.pic_close = New System.Windows.Forms.PictureBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txt_billno = New System.Windows.Forms.TextBox
        Me.txt_date = New System.Windows.Forms.Label
        Me.btn_new = New System.Windows.Forms.Button
        Me.txt_Aadhaar = New System.Windows.Forms.MaskedTextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.txt_mob = New System.Windows.Forms.TextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.txt_mode = New System.Windows.Forms.ComboBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txt_customer = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.lbl_tot_sgst = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.lbl_tot_cgst = New System.Windows.Forms.Label
        Me.lblcgst = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.btn_print = New System.Windows.Forms.Button
        Me.Label10 = New System.Windows.Forms.Label
        Me.txt_tax_per = New System.Windows.Forms.TextBox
        Me.txt_net = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.lbl_bal_amt = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.txt_receive_amt = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.btn_casgh_paid = New System.Windows.Forms.Button
        Me.lbltotal = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ErrorProvider2 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ErrorProvider3 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ErrorProvider4 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.ErrorProvider5 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.txt_Tax_amt = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.lblDiscount = New System.Windows.Forms.Label
        Me.txt_discount = New System.Windows.Forms.TextBox
        Me.lbllogin = New System.Windows.Forms.Label
        Me.Bill_View = New System.Windows.Forms.DataGridView
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Description = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Rate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Metres = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Total = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_close, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Bill_View, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Maroon
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.rdnormal)
        Me.Panel1.Controls.Add(Me.txt_time)
        Me.Panel1.Controls.Add(Me.rdgst)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.btn_minim)
        Me.Panel1.Controls.Add(Me.pic_close)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.txt_billno)
        Me.Panel1.Controls.Add(Me.txt_date)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1282, 69)
        Me.Panel1.TabIndex = 400
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Mahil.My.Resources.Resources._014_cash
        Me.PictureBox1.Location = New System.Drawing.Point(12, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(64, 63)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 201
        Me.PictureBox1.TabStop = False
        '
        'rdnormal
        '
        Me.rdnormal.AutoSize = True
        Me.rdnormal.Checked = True
        Me.rdnormal.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdnormal.ForeColor = System.Drawing.Color.Yellow
        Me.rdnormal.Location = New System.Drawing.Point(539, 17)
        Me.rdnormal.Name = "rdnormal"
        Me.rdnormal.Size = New System.Drawing.Size(108, 30)
        Me.rdnormal.TabIndex = 0
        Me.rdnormal.TabStop = True
        Me.rdnormal.Text = "Normal"
        Me.rdnormal.UseVisualStyleBackColor = True
        '
        'txt_time
        '
        Me.txt_time.AutoSize = True
        Me.txt_time.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_time.ForeColor = System.Drawing.Color.White
        Me.txt_time.Location = New System.Drawing.Point(848, 27)
        Me.txt_time.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.txt_time.Name = "txt_time"
        Me.txt_time.Size = New System.Drawing.Size(0, 18)
        Me.txt_time.TabIndex = 66
        '
        'rdgst
        '
        Me.rdgst.AutoSize = True
        Me.rdgst.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rdgst.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.rdgst.Location = New System.Drawing.Point(427, 16)
        Me.rdgst.Name = "rdgst"
        Me.rdgst.Size = New System.Drawing.Size(76, 30)
        Me.rdgst.TabIndex = 40
        Me.rdgst.Text = "GST"
        Me.rdgst.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(206, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(83, 26)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(177, 25)
        Me.Label2.TabIndex = 64
        Me.Label2.Text = "SALES INVOICE"
        '
        'btn_minim
        '
        Me.btn_minim.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btn_minim.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_minim.Location = New System.Drawing.Point(1152, 17)
        Me.btn_minim.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_minim.Name = "btn_minim"
        Me.btn_minim.Size = New System.Drawing.Size(35, 34)
        Me.btn_minim.TabIndex = 37
        Me.btn_minim.Text = "---"
        Me.btn_minim.UseVisualStyleBackColor = False
        '
        'pic_close
        '
        Me.pic_close.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.pic_close.BackColor = System.Drawing.Color.Transparent
        Me.pic_close.Image = Global.Mahil.My.Resources.Resources._001_291
        Me.pic_close.Location = New System.Drawing.Point(1212, 18)
        Me.pic_close.Margin = New System.Windows.Forms.Padding(4)
        Me.pic_close.Name = "pic_close"
        Me.pic_close.Size = New System.Drawing.Size(35, 31)
        Me.pic_close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_close.TabIndex = 63
        Me.pic_close.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(683, 26)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(68, 18)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Bill No."
        '
        'txt_billno
        '
        Me.txt_billno.Enabled = False
        Me.txt_billno.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_billno.Location = New System.Drawing.Point(753, 21)
        Me.txt_billno.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_billno.Name = "txt_billno"
        Me.txt_billno.Size = New System.Drawing.Size(95, 27)
        Me.txt_billno.TabIndex = 200
        '
        'txt_date
        '
        Me.txt_date.AutoSize = True
        Me.txt_date.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_date.ForeColor = System.Drawing.Color.White
        Me.txt_date.Location = New System.Drawing.Point(961, 29)
        Me.txt_date.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.txt_date.Name = "txt_date"
        Me.txt_date.Size = New System.Drawing.Size(48, 18)
        Me.txt_date.TabIndex = 29
        Me.txt_date.Text = "dddd"
        '
        'btn_new
        '
        Me.btn_new.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_new.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_new.Location = New System.Drawing.Point(545, 609)
        Me.btn_new.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_new.Name = "btn_new"
        Me.btn_new.Size = New System.Drawing.Size(102, 43)
        Me.btn_new.TabIndex = 10
        Me.btn_new.Text = "NEW "
        Me.btn_new.UseVisualStyleBackColor = False
        '
        'txt_Aadhaar
        '
        Me.txt_Aadhaar.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_Aadhaar.Location = New System.Drawing.Point(702, 123)
        Me.txt_Aadhaar.Mask = "000000000000"
        Me.txt_Aadhaar.Name = "txt_Aadhaar"
        Me.txt_Aadhaar.Size = New System.Drawing.Size(146, 27)
        Me.txt_Aadhaar.TabIndex = 3
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(699, 92)
        Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(118, 18)
        Me.Label15.TabIndex = 5
        Me.Label15.Text = "Aadhaar No."
        '
        'txt_mob
        '
        Me.txt_mob.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_mob.Location = New System.Drawing.Point(477, 123)
        Me.txt_mob.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_mob.Name = "txt_mob"
        Me.txt_mob.Size = New System.Drawing.Size(170, 27)
        Me.txt_mob.TabIndex = 2
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(514, 92)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(64, 18)
        Me.Label13.TabIndex = 3
        Me.Label13.Text = "Mobile"
        '
        'txt_mode
        '
        Me.txt_mode.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_mode.FormattingEnabled = True
        Me.txt_mode.Items.AddRange(New Object() {"CASH", "CARD"})
        Me.txt_mode.Location = New System.Drawing.Point(298, 124)
        Me.txt_mode.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_mode.Name = "txt_mode"
        Me.txt_mode.Size = New System.Drawing.Size(130, 26)
        Me.txt_mode.TabIndex = 1
        Me.txt_mode.Text = "---SELECT---"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(295, 92)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(139, 18)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Payment Mode"
        '
        'txt_customer
        '
        Me.txt_customer.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_customer.Location = New System.Drawing.Point(13, 124)
        Me.txt_customer.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_customer.Name = "txt_customer"
        Me.txt_customer.Size = New System.Drawing.Size(243, 27)
        Me.txt_customer.TabIndex = 0
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(10, 92)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(149, 18)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Customer Name"
        '
        'lbl_tot_sgst
        '
        Me.lbl_tot_sgst.AutoSize = True
        Me.lbl_tot_sgst.BackColor = System.Drawing.Color.Transparent
        Me.lbl_tot_sgst.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tot_sgst.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbl_tot_sgst.Location = New System.Drawing.Point(1081, 569)
        Me.lbl_tot_sgst.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_tot_sgst.Name = "lbl_tot_sgst"
        Me.lbl_tot_sgst.Size = New System.Drawing.Size(53, 23)
        Me.lbl_tot_sgst.TabIndex = 55
        Me.lbl_tot_sgst.Text = "0.00"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label17.Location = New System.Drawing.Point(932, 569)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(98, 18)
        Me.Label17.TabIndex = 54
        Me.Label17.Text = "Total SGST"
        '
        'lbl_tot_cgst
        '
        Me.lbl_tot_cgst.AutoSize = True
        Me.lbl_tot_cgst.BackColor = System.Drawing.Color.Transparent
        Me.lbl_tot_cgst.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tot_cgst.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbl_tot_cgst.Location = New System.Drawing.Point(1079, 536)
        Me.lbl_tot_cgst.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_tot_cgst.Name = "lbl_tot_cgst"
        Me.lbl_tot_cgst.Size = New System.Drawing.Size(53, 23)
        Me.lbl_tot_cgst.TabIndex = 53
        Me.lbl_tot_cgst.Text = "0.00"
        '
        'lblcgst
        '
        Me.lblcgst.AutoSize = True
        Me.lblcgst.BackColor = System.Drawing.Color.Transparent
        Me.lblcgst.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcgst.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblcgst.Location = New System.Drawing.Point(925, 536)
        Me.lblcgst.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblcgst.Name = "lblcgst"
        Me.lblcgst.Size = New System.Drawing.Size(105, 18)
        Me.lblcgst.TabIndex = 52
        Me.lblcgst.Text = "Total  CGST"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label14.Location = New System.Drawing.Point(884, 597)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(146, 26)
        Me.Label14.TabIndex = 50
        Me.Label14.Text = "Tax Amount"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label11.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Maroon
        Me.Label11.Location = New System.Drawing.Point(924, 496)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(106, 26)
        Me.Label11.TabIndex = 49
        Me.Label11.Text = "TAX PER"
        '
        'btn_print
        '
        Me.btn_print.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_print.Enabled = False
        Me.btn_print.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_print.Location = New System.Drawing.Point(388, 609)
        Me.btn_print.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_print.Name = "btn_print"
        Me.btn_print.Size = New System.Drawing.Size(109, 45)
        Me.btn_print.TabIndex = 9
        Me.btn_print.Text = "PRINT"
        Me.btn_print.UseVisualStyleBackColor = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label10.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Maroon
        Me.Label10.Location = New System.Drawing.Point(1140, 498)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(25, 18)
        Me.Label10.TabIndex = 47
        Me.Label10.Text = "%"
        '
        'txt_tax_per
        '
        Me.txt_tax_per.BackColor = System.Drawing.Color.White
        Me.txt_tax_per.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_tax_per.Location = New System.Drawing.Point(1048, 495)
        Me.txt_tax_per.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_tax_per.Name = "txt_tax_per"
        Me.txt_tax_per.Size = New System.Drawing.Size(84, 27)
        Me.txt_tax_per.TabIndex = 5
        '
        'txt_net
        '
        Me.txt_net.AutoSize = True
        Me.txt_net.BackColor = System.Drawing.Color.Transparent
        Me.txt_net.Font = New System.Drawing.Font("Verdana", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_net.ForeColor = System.Drawing.Color.DarkBlue
        Me.txt_net.Location = New System.Drawing.Point(163, 521)
        Me.txt_net.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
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
        Me.Label12.Location = New System.Drawing.Point(134, 463)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(139, 26)
        Me.Label12.TabIndex = 43
        Me.Label12.Text = "Bill Amount"
        '
        'lbl_bal_amt
        '
        Me.lbl_bal_amt.AutoSize = True
        Me.lbl_bal_amt.BackColor = System.Drawing.Color.Transparent
        Me.lbl_bal_amt.Font = New System.Drawing.Font("Verdana", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_bal_amt.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbl_bal_amt.Location = New System.Drawing.Point(684, 521)
        Me.lbl_bal_amt.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_bal_amt.Name = "lbl_bal_amt"
        Me.lbl_bal_amt.Size = New System.Drawing.Size(110, 48)
        Me.lbl_bal_amt.TabIndex = 40
        Me.lbl_bal_amt.Text = "0.00"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Red
        Me.Label6.Location = New System.Drawing.Point(682, 463)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(97, 26)
        Me.Label6.TabIndex = 39
        Me.Label6.Text = "Balance"
        '
        'txt_receive_amt
        '
        Me.txt_receive_amt.BackColor = System.Drawing.Color.White
        Me.txt_receive_amt.Font = New System.Drawing.Font("Verdana", 30.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_receive_amt.Location = New System.Drawing.Point(358, 518)
        Me.txt_receive_amt.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_receive_amt.Name = "txt_receive_amt"
        Me.txt_receive_amt.Size = New System.Drawing.Size(235, 56)
        Me.txt_receive_amt.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label5.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Maroon
        Me.Label5.Location = New System.Drawing.Point(422, 465)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(58, 26)
        Me.Label5.TabIndex = 37
        Me.Label5.Text = "Paid"
        '
        'btn_casgh_paid
        '
        Me.btn_casgh_paid.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_casgh_paid.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_casgh_paid.Location = New System.Drawing.Point(227, 609)
        Me.btn_casgh_paid.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_casgh_paid.Name = "btn_casgh_paid"
        Me.btn_casgh_paid.Size = New System.Drawing.Size(110, 45)
        Me.btn_casgh_paid.TabIndex = 8
        Me.btn_casgh_paid.Text = "SAVE"
        Me.btn_casgh_paid.UseVisualStyleBackColor = False
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.BackColor = System.Drawing.Color.Transparent
        Me.lbltotal.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltotal.ForeColor = System.Drawing.Color.DarkBlue
        Me.lbltotal.Location = New System.Drawing.Point(1075, 465)
        Me.lbltotal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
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
        Me.Label4.Location = New System.Drawing.Point(913, 462)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(117, 26)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Total  Rs."
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'ErrorProvider2
        '
        Me.ErrorProvider2.ContainerControl = Me
        '
        'ErrorProvider3
        '
        Me.ErrorProvider3.ContainerControl = Me
        '
        'ErrorProvider4
        '
        Me.ErrorProvider4.ContainerControl = Me
        '
        'ErrorProvider5
        '
        Me.ErrorProvider5.ContainerControl = Me
        '
        'txt_Tax_amt
        '
        Me.txt_Tax_amt.AutoSize = True
        Me.txt_Tax_amt.BackColor = System.Drawing.Color.Transparent
        Me.txt_Tax_amt.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_Tax_amt.ForeColor = System.Drawing.Color.DarkBlue
        Me.txt_Tax_amt.Location = New System.Drawing.Point(1079, 600)
        Me.txt_Tax_amt.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.txt_Tax_amt.Name = "txt_Tax_amt"
        Me.txt_Tax_amt.Size = New System.Drawing.Size(53, 23)
        Me.txt_Tax_amt.TabIndex = 401
        Me.txt_Tax_amt.Text = "0.00"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label3.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(1136, 637)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(25, 18)
        Me.Label3.TabIndex = 403
        Me.Label3.Text = "%"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.BackColor = System.Drawing.Color.Transparent
        Me.lblDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblDiscount.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDiscount.ForeColor = System.Drawing.Color.Maroon
        Me.lblDiscount.Location = New System.Drawing.Point(923, 635)
        Me.lblDiscount.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(107, 26)
        Me.lblDiscount.TabIndex = 404
        Me.lblDiscount.Text = "Discount"
        '
        'txt_discount
        '
        Me.txt_discount.BackColor = System.Drawing.Color.White
        Me.txt_discount.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_discount.Location = New System.Drawing.Point(1044, 634)
        Me.txt_discount.Margin = New System.Windows.Forms.Padding(4)
        Me.txt_discount.Name = "txt_discount"
        Me.txt_discount.Size = New System.Drawing.Size(84, 27)
        Me.txt_discount.TabIndex = 6
        '
        'lbllogin
        '
        Me.lbllogin.AutoSize = True
        Me.lbllogin.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbllogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbllogin.Location = New System.Drawing.Point(1168, 92)
        Me.lbllogin.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbllogin.Name = "lbllogin"
        Me.lbllogin.Size = New System.Drawing.Size(52, 18)
        Me.lbllogin.TabIndex = 405
        Me.lbllogin.Text = "Login"
        '
        'Bill_View
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bill_View.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.Bill_View.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Bill_View.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.Bill_View.BackgroundColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Verdana", 9.75!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Bill_View.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.Bill_View.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Bill_View.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Description, Me.Rate, Me.Metres, Me.Total, Me.Column2, Me.Column3})
        Me.Bill_View.DataBindings.Add(New System.Windows.Forms.Binding("Font", Global.Mahil.My.MySettings.Default, "font", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Verdana", 9.75!)
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Bill_View.DefaultCellStyle = DataGridViewCellStyle10
        Me.Bill_View.Font = Global.Mahil.My.MySettings.Default.font
        Me.Bill_View.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Bill_View.Location = New System.Drawing.Point(0, 192)
        Me.Bill_View.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Bill_View.Name = "Bill_View"
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Bill_View.RowHeadersDefaultCellStyle = DataGridViewCellStyle11
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bill_View.RowsDefaultCellStyle = DataGridViewCellStyle12
        Me.Bill_View.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.Bill_View.Size = New System.Drawing.Size(1282, 256)
        Me.Bill_View.TabIndex = 4
        '
        'Column1
        '
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Column1.DefaultCellStyle = DataGridViewCellStyle3
        Me.Column1.HeaderText = "Barcode"
        Me.Column1.Name = "Column1"
        '
        'Description
        '
        Me.Description.DataPropertyName = "Product_Name"
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Description.DefaultCellStyle = DataGridViewCellStyle4
        Me.Description.FillWeight = 75.0!
        Me.Description.HeaderText = "Brand"
        Me.Description.Name = "Description"
        Me.Description.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        '
        'Rate
        '
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Rate.DefaultCellStyle = DataGridViewCellStyle5
        Me.Rate.FillWeight = 150.0!
        Me.Rate.HeaderText = "Product "
        Me.Rate.Name = "Rate"
        '
        'Metres
        '
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Metres.DefaultCellStyle = DataGridViewCellStyle6
        Me.Metres.FillWeight = 75.0!
        Me.Metres.HeaderText = "Size"
        Me.Metres.Name = "Metres"
        '
        'Total
        '
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Total.DefaultCellStyle = DataGridViewCellStyle7
        Me.Total.FillWeight = 75.0!
        Me.Total.HeaderText = "Quantity"
        Me.Total.Name = "Total"
        '
        'Column2
        '
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Column2.DefaultCellStyle = DataGridViewCellStyle8
        Me.Column2.FillWeight = 75.0!
        Me.Column2.HeaderText = "Rate"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Column3.DefaultCellStyle = DataGridViewCellStyle9
        Me.Column3.FillWeight = 125.0!
        Me.Column3.HeaderText = "Amount"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Bill
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1282, 697)
        Me.Controls.Add(Me.lbllogin)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblDiscount)
        Me.Controls.Add(Me.txt_discount)
        Me.Controls.Add(Me.txt_Tax_amt)
        Me.Controls.Add(Me.lbl_tot_sgst)
        Me.Controls.Add(Me.btn_new)
        Me.Controls.Add(Me.btn_print)
        Me.Controls.Add(Me.txt_Aadhaar)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.btn_casgh_paid)
        Me.Controls.Add(Me.Bill_View)
        Me.Controls.Add(Me.lbl_tot_cgst)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.lblcgst)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txt_mob)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txt_mode)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txt_tax_per)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_customer)
        Me.Controls.Add(Me.lbl_bal_amt)
        Me.Controls.Add(Me.lbltotal)
        Me.Controls.Add(Me.txt_net)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txt_receive_amt)
        Me.Controls.Add(Me.Label5)
        Me.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Bill"
        Me.Text = "Bill"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_close, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Bill_View, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btn_minim As System.Windows.Forms.Button
    Friend WithEvents pic_close As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txt_billno As System.Windows.Forms.TextBox
    Friend WithEvents txt_date As System.Windows.Forms.Label
    Friend WithEvents btn_new As System.Windows.Forms.Button
    Friend WithEvents txt_mode As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txt_customer As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents btn_print As System.Windows.Forms.Button
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txt_tax_per As System.Windows.Forms.TextBox
    Friend WithEvents txt_net As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents lbl_bal_amt As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txt_receive_amt As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btn_casgh_paid As System.Windows.Forms.Button
    Friend WithEvents lbltotal As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Bill_View As System.Windows.Forms.DataGridView
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txt_mob As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txt_Aadhaar As System.Windows.Forms.MaskedTextBox
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents ErrorProvider2 As System.Windows.Forms.ErrorProvider
    Friend WithEvents ErrorProvider3 As System.Windows.Forms.ErrorProvider
    Friend WithEvents ErrorProvider4 As System.Windows.Forms.ErrorProvider
    Friend WithEvents ErrorProvider5 As System.Windows.Forms.ErrorProvider
    Friend WithEvents txt_time As System.Windows.Forms.Label
    Friend WithEvents rdnormal As System.Windows.Forms.RadioButton
    Friend WithEvents rdgst As System.Windows.Forms.RadioButton
    Friend WithEvents lbl_tot_sgst As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents lbl_tot_cgst As System.Windows.Forms.Label
    Friend WithEvents lblcgst As System.Windows.Forms.Label
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Description As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Rate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Metres As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Total As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txt_Tax_amt As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lblDiscount As System.Windows.Forms.Label
    Friend WithEvents txt_discount As System.Windows.Forms.TextBox
    Friend WithEvents lbllogin As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
End Class
