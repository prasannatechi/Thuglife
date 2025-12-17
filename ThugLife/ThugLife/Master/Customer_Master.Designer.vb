<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Customer_Master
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Grpbx_cust = New System.Windows.Forms.GroupBox()
        Me.Txt_Code = New System.Windows.Forms.TextBox()
        Me.Lbl_Cusmas_Cmpcode = New System.Windows.Forms.Label()
        Me.btn_update = New System.Windows.Forms.Button()
        Me.btn_cat_save = New System.Windows.Forms.Button()
        Me.Txt_Address = New System.Windows.Forms.RichTextBox()
        Me.btn_Edit = New System.Windows.Forms.Button()
        Me.Txt_Mobile = New System.Windows.Forms.TextBox()
        Me.Txt_Email = New System.Windows.Forms.TextBox()
        Me.Txt_TIN = New System.Windows.Forms.TextBox()
        Me.btn_View = New System.Windows.Forms.Button()
        Me.Txt_Aadhaar = New System.Windows.Forms.TextBox()
        Me.Txt_Name = New System.Windows.Forms.TextBox()
        Me.Lbl_Cusmas_Telno = New System.Windows.Forms.Label()
        Me.Lbl_Cusmas_Cusname = New System.Windows.Forms.Label()
        Me.Lbl_Cusmas_Cusaddr = New System.Windows.Forms.Label()
        Me.Lbl_Cusmas_Faxno = New System.Windows.Forms.Label()
        Me.Lbl_Cusmas_Email = New System.Windows.Forms.Label()
        Me.Lbl_Cusmas_Mobile = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.btn_minim = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Grpbx_cust.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Panel1.Controls.Add(Me.btn_minim)
        Me.Panel1.Controls.Add(Me.PictureBox4)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Location = New System.Drawing.Point(1, 2)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1307, 76)
        Me.Panel1.TabIndex = 141
        '
        'PictureBox4
        '
        Me.PictureBox4.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox4.Image = Global.ReadyMadeShop.My.Resources.Resources._001_29
        Me.PictureBox4.Location = New System.Drawing.Point(1214, 23)
        Me.PictureBox4.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(28, 23)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 380
        Me.PictureBox4.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ReadyMadeShop.My.Resources.Resources.customer_male_light_256
        Me.PictureBox1.Location = New System.Drawing.Point(4, 4)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(66, 62)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Verdana", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(78, 23)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(193, 25)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Customer Master"
        '
        'Grpbx_cust
        '
        Me.Grpbx_cust.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Grpbx_cust.BackColor = System.Drawing.Color.White
        Me.Grpbx_cust.Controls.Add(Me.Txt_Code)
        Me.Grpbx_cust.Controls.Add(Me.Lbl_Cusmas_Cmpcode)
        Me.Grpbx_cust.Controls.Add(Me.btn_update)
        Me.Grpbx_cust.Controls.Add(Me.btn_cat_save)
        Me.Grpbx_cust.Controls.Add(Me.Txt_Address)
        Me.Grpbx_cust.Controls.Add(Me.btn_Edit)
        Me.Grpbx_cust.Controls.Add(Me.Txt_Mobile)
        Me.Grpbx_cust.Controls.Add(Me.Txt_Email)
        Me.Grpbx_cust.Controls.Add(Me.Txt_TIN)
        Me.Grpbx_cust.Controls.Add(Me.btn_View)
        Me.Grpbx_cust.Controls.Add(Me.Txt_Aadhaar)
        Me.Grpbx_cust.Controls.Add(Me.Txt_Name)
        Me.Grpbx_cust.Controls.Add(Me.Lbl_Cusmas_Telno)
        Me.Grpbx_cust.Controls.Add(Me.Lbl_Cusmas_Cusname)
        Me.Grpbx_cust.Controls.Add(Me.Lbl_Cusmas_Cusaddr)
        Me.Grpbx_cust.Controls.Add(Me.Lbl_Cusmas_Faxno)
        Me.Grpbx_cust.Controls.Add(Me.Lbl_Cusmas_Email)
        Me.Grpbx_cust.Controls.Add(Me.Lbl_Cusmas_Mobile)
        Me.Grpbx_cust.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Grpbx_cust.ForeColor = System.Drawing.Color.Black
        Me.Grpbx_cust.Location = New System.Drawing.Point(2, 80)
        Me.Grpbx_cust.Margin = New System.Windows.Forms.Padding(4)
        Me.Grpbx_cust.Name = "Grpbx_cust"
        Me.Grpbx_cust.Padding = New System.Windows.Forms.Padding(4)
        Me.Grpbx_cust.Size = New System.Drawing.Size(1255, 256)
        Me.Grpbx_cust.TabIndex = 138
        Me.Grpbx_cust.TabStop = False
        Me.Grpbx_cust.Text = "Customer Master"
        '
        'Txt_Code
        '
        Me.Txt_Code.Enabled = False
        Me.Txt_Code.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_Code.Location = New System.Drawing.Point(234, 27)
        Me.Txt_Code.Margin = New System.Windows.Forms.Padding(4)
        Me.Txt_Code.Name = "Txt_Code"
        Me.Txt_Code.Size = New System.Drawing.Size(259, 27)
        Me.Txt_Code.TabIndex = 0
        '
        'Lbl_Cusmas_Cmpcode
        '
        Me.Lbl_Cusmas_Cmpcode.AutoSize = True
        Me.Lbl_Cusmas_Cmpcode.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Cusmas_Cmpcode.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Cusmas_Cmpcode.Location = New System.Drawing.Point(57, 27)
        Me.Lbl_Cusmas_Cmpcode.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Lbl_Cusmas_Cmpcode.Name = "Lbl_Cusmas_Cmpcode"
        Me.Lbl_Cusmas_Cmpcode.Size = New System.Drawing.Size(133, 18)
        Me.Lbl_Cusmas_Cmpcode.TabIndex = 0
        Me.Lbl_Cusmas_Cmpcode.Text = "Customer Code"
        '
        'btn_update
        '
        Me.btn_update.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_update.Enabled = False
        Me.btn_update.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_update.Location = New System.Drawing.Point(1025, 198)
        Me.btn_update.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Size = New System.Drawing.Size(83, 43)
        Me.btn_update.TabIndex = 10
        Me.btn_update.Text = "&Update"
        Me.btn_update.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btn_update.UseVisualStyleBackColor = False
        '
        'btn_cat_save
        '
        Me.btn_cat_save.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_cat_save.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_cat_save.Location = New System.Drawing.Point(729, 197)
        Me.btn_cat_save.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_cat_save.Name = "btn_cat_save"
        Me.btn_cat_save.Size = New System.Drawing.Size(73, 43)
        Me.btn_cat_save.TabIndex = 7
        Me.btn_cat_save.Text = "&Save"
        Me.btn_cat_save.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btn_cat_save.UseVisualStyleBackColor = False
        '
        'Txt_Address
        '
        Me.Txt_Address.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_Address.Location = New System.Drawing.Point(234, 123)
        Me.Txt_Address.Margin = New System.Windows.Forms.Padding(4)
        Me.Txt_Address.Name = "Txt_Address"
        Me.Txt_Address.Size = New System.Drawing.Size(259, 62)
        Me.Txt_Address.TabIndex = 2
        Me.Txt_Address.Text = ""
        '
        'btn_Edit
        '
        Me.btn_Edit.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_Edit.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Edit.Location = New System.Drawing.Point(916, 197)
        Me.btn_Edit.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_Edit.Name = "btn_Edit"
        Me.btn_Edit.Size = New System.Drawing.Size(101, 43)
        Me.btn_Edit.TabIndex = 9
        Me.btn_Edit.Text = "&Edit Table"
        Me.btn_Edit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btn_Edit.UseVisualStyleBackColor = False
        '
        'Txt_Mobile
        '
        Me.Txt_Mobile.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_Mobile.Location = New System.Drawing.Point(840, 113)
        Me.Txt_Mobile.Margin = New System.Windows.Forms.Padding(4)
        Me.Txt_Mobile.MaxLength = 13
        Me.Txt_Mobile.Name = "Txt_Mobile"
        Me.Txt_Mobile.Size = New System.Drawing.Size(257, 27)
        Me.Txt_Mobile.TabIndex = 6
        '
        'Txt_Email
        '
        Me.Txt_Email.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_Email.Location = New System.Drawing.Point(840, 69)
        Me.Txt_Email.Margin = New System.Windows.Forms.Padding(4)
        Me.Txt_Email.Name = "Txt_Email"
        Me.Txt_Email.Size = New System.Drawing.Size(257, 27)
        Me.Txt_Email.TabIndex = 5
        '
        'Txt_TIN
        '
        Me.Txt_TIN.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_TIN.Location = New System.Drawing.Point(234, 209)
        Me.Txt_TIN.Margin = New System.Windows.Forms.Padding(4)
        Me.Txt_TIN.MaxLength = 15
        Me.Txt_TIN.Name = "Txt_TIN"
        Me.Txt_TIN.Size = New System.Drawing.Size(259, 27)
        Me.Txt_TIN.TabIndex = 3
        '
        'btn_View
        '
        Me.btn_View.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_View.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_View.Location = New System.Drawing.Point(819, 197)
        Me.btn_View.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_View.Name = "btn_View"
        Me.btn_View.Size = New System.Drawing.Size(89, 43)
        Me.btn_View.TabIndex = 8
        Me.btn_View.Text = "&View"
        Me.btn_View.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btn_View.UseVisualStyleBackColor = False
        '
        'Txt_Aadhaar
        '
        Me.Txt_Aadhaar.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_Aadhaar.Location = New System.Drawing.Point(840, 21)
        Me.Txt_Aadhaar.Margin = New System.Windows.Forms.Padding(4)
        Me.Txt_Aadhaar.MaxLength = 15
        Me.Txt_Aadhaar.Name = "Txt_Aadhaar"
        Me.Txt_Aadhaar.Size = New System.Drawing.Size(257, 27)
        Me.Txt_Aadhaar.TabIndex = 4
        '
        'Txt_Name
        '
        Me.Txt_Name.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_Name.Location = New System.Drawing.Point(234, 76)
        Me.Txt_Name.Margin = New System.Windows.Forms.Padding(4)
        Me.Txt_Name.Name = "Txt_Name"
        Me.Txt_Name.Size = New System.Drawing.Size(259, 27)
        Me.Txt_Name.TabIndex = 1
        '
        'Lbl_Cusmas_Telno
        '
        Me.Lbl_Cusmas_Telno.AutoSize = True
        Me.Lbl_Cusmas_Telno.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Cusmas_Telno.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Cusmas_Telno.Location = New System.Drawing.Point(678, 21)
        Me.Lbl_Cusmas_Telno.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Lbl_Cusmas_Telno.Name = "Lbl_Cusmas_Telno"
        Me.Lbl_Cusmas_Telno.Size = New System.Drawing.Size(109, 18)
        Me.Lbl_Cusmas_Telno.TabIndex = 0
        Me.Lbl_Cusmas_Telno.Text = "Aadhaar No."
        '
        'Lbl_Cusmas_Cusname
        '
        Me.Lbl_Cusmas_Cusname.AutoSize = True
        Me.Lbl_Cusmas_Cusname.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Cusmas_Cusname.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Cusmas_Cusname.Location = New System.Drawing.Point(51, 76)
        Me.Lbl_Cusmas_Cusname.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Lbl_Cusmas_Cusname.Name = "Lbl_Cusmas_Cusname"
        Me.Lbl_Cusmas_Cusname.Size = New System.Drawing.Size(139, 18)
        Me.Lbl_Cusmas_Cusname.TabIndex = 0
        Me.Lbl_Cusmas_Cusname.Text = "Customer Name"
        '
        'Lbl_Cusmas_Cusaddr
        '
        Me.Lbl_Cusmas_Cusaddr.AutoSize = True
        Me.Lbl_Cusmas_Cusaddr.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Cusmas_Cusaddr.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Cusmas_Cusaddr.Location = New System.Drawing.Point(33, 123)
        Me.Lbl_Cusmas_Cusaddr.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Lbl_Cusmas_Cusaddr.Name = "Lbl_Cusmas_Cusaddr"
        Me.Lbl_Cusmas_Cusaddr.Size = New System.Drawing.Size(157, 18)
        Me.Lbl_Cusmas_Cusaddr.TabIndex = 0
        Me.Lbl_Cusmas_Cusaddr.Text = "Customer Address"
        '
        'Lbl_Cusmas_Faxno
        '
        Me.Lbl_Cusmas_Faxno.AutoSize = True
        Me.Lbl_Cusmas_Faxno.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Cusmas_Faxno.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Cusmas_Faxno.Location = New System.Drawing.Point(119, 209)
        Me.Lbl_Cusmas_Faxno.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Lbl_Cusmas_Faxno.Name = "Lbl_Cusmas_Faxno"
        Me.Lbl_Cusmas_Faxno.Size = New System.Drawing.Size(59, 18)
        Me.Lbl_Cusmas_Faxno.TabIndex = 0
        Me.Lbl_Cusmas_Faxno.Text = "GSTIN"
        '
        'Lbl_Cusmas_Email
        '
        Me.Lbl_Cusmas_Email.AutoSize = True
        Me.Lbl_Cusmas_Email.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Cusmas_Email.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Cusmas_Email.Location = New System.Drawing.Point(711, 69)
        Me.Lbl_Cusmas_Email.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Lbl_Cusmas_Email.Name = "Lbl_Cusmas_Email"
        Me.Lbl_Cusmas_Email.Size = New System.Drawing.Size(76, 18)
        Me.Lbl_Cusmas_Email.TabIndex = 0
        Me.Lbl_Cusmas_Email.Text = "Email Id"
        '
        'Lbl_Cusmas_Mobile
        '
        Me.Lbl_Cusmas_Mobile.AutoSize = True
        Me.Lbl_Cusmas_Mobile.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Cusmas_Mobile.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_Cusmas_Mobile.Location = New System.Drawing.Point(698, 113)
        Me.Lbl_Cusmas_Mobile.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Lbl_Cusmas_Mobile.Name = "Lbl_Cusmas_Mobile"
        Me.Lbl_Cusmas_Mobile.Size = New System.Drawing.Size(89, 18)
        Me.Lbl_Cusmas_Mobile.TabIndex = 0
        Me.Lbl_Cusmas_Mobile.Text = "Mobile No"
        '
        'DataGridView1
        '
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.DataBindings.Add(New System.Windows.Forms.Binding("Font", Global.ReadyMadeShop.My.MySettings.Default, "font", True, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged))
        Me.DataGridView1.Enabled = False
        Me.DataGridView1.Font = Global.ReadyMadeShop.My.MySettings.Default.font
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(5, 355)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(4)
        Me.DataGridView1.Name = "DataGridView1"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridView1.RowsDefaultCellStyle = DataGridViewCellStyle6
        Me.DataGridView1.RowTemplate.DefaultCellStyle.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridView1.Size = New System.Drawing.Size(1252, 277)
        Me.DataGridView1.TabIndex = 144
        Me.DataGridView1.Visible = False
        '
        'btn_minim
        '
        Me.btn_minim.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_minim.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_minim.Location = New System.Drawing.Point(1159, 23)
        Me.btn_minim.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btn_minim.Name = "btn_minim"
        Me.btn_minim.Size = New System.Drawing.Size(34, 34)
        Me.btn_minim.TabIndex = 381
        Me.btn_minim.Text = "---"
        Me.btn_minim.UseVisualStyleBackColor = False
        '
        'Customer_Master
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Ivory
        Me.ClientSize = New System.Drawing.Size(1282, 697)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Grpbx_cust)
        Me.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Customer_Master"
        Me.Text = "Customer_Master"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Grpbx_cust.ResumeLayout(False)
        Me.Grpbx_cust.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents PictureBox4 As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Grpbx_cust As System.Windows.Forms.GroupBox
    Friend WithEvents Txt_Code As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Cusmas_Cmpcode As System.Windows.Forms.Label
    Friend WithEvents Txt_Address As System.Windows.Forms.RichTextBox
    Friend WithEvents Txt_Mobile As System.Windows.Forms.TextBox
    Friend WithEvents Txt_Email As System.Windows.Forms.TextBox
    Friend WithEvents Txt_TIN As System.Windows.Forms.TextBox
    Friend WithEvents Txt_Aadhaar As System.Windows.Forms.TextBox
    Friend WithEvents Txt_Name As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Cusmas_Telno As System.Windows.Forms.Label
    Friend WithEvents Lbl_Cusmas_Cusname As System.Windows.Forms.Label
    Friend WithEvents Lbl_Cusmas_Cusaddr As System.Windows.Forms.Label
    Friend WithEvents Lbl_Cusmas_Faxno As System.Windows.Forms.Label
    Friend WithEvents Lbl_Cusmas_Email As System.Windows.Forms.Label
    Friend WithEvents Lbl_Cusmas_Mobile As System.Windows.Forms.Label
    Friend WithEvents btn_View As System.Windows.Forms.Button
    Friend WithEvents btn_cat_save As System.Windows.Forms.Button
    Friend WithEvents btn_Edit As System.Windows.Forms.Button
    Friend WithEvents btn_update As System.Windows.Forms.Button
    Friend WithEvents btn_minim As System.Windows.Forms.Button
End Class
