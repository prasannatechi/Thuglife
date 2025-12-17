<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class password_Manager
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_pwd = New System.Windows.Forms.TextBox()
        Me.txt_un = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btn_cat_save = New System.Windows.Forms.Button()
        Me.rb_admin = New System.Windows.Forms.RadioButton()
        Me.lbl_pwd = New System.Windows.Forms.Label()
        Me.rb_employ = New System.Windows.Forms.RadioButton()
        Me.lbl_un = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.pic_close = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_close, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(64, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 17)
        Me.Label1.TabIndex = 60
        Me.Label1.Text = "Role"
        '
        'txt_pwd
        '
        Me.txt_pwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_pwd.Location = New System.Drawing.Point(133, 115)
        Me.txt_pwd.Name = "txt_pwd"
        Me.txt_pwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_pwd.Size = New System.Drawing.Size(174, 22)
        Me.txt_pwd.TabIndex = 3
        '
        'txt_un
        '
        Me.txt_un.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_un.Location = New System.Drawing.Point(133, 63)
        Me.txt_un.Name = "txt_un"
        Me.txt_un.Size = New System.Drawing.Size(174, 22)
        Me.txt_un.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.White
        Me.GroupBox1.Controls.Add(Me.btn_cat_save)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txt_pwd)
        Me.GroupBox1.Controls.Add(Me.rb_admin)
        Me.GroupBox1.Controls.Add(Me.txt_un)
        Me.GroupBox1.Controls.Add(Me.lbl_pwd)
        Me.GroupBox1.Controls.Add(Me.rb_employ)
        Me.GroupBox1.Controls.Add(Me.lbl_un)
        Me.GroupBox1.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(12, 67)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(385, 233)
        Me.GroupBox1.TabIndex = 61
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Login"
        '
        'btn_cat_save
        '
        Me.btn_cat_save.BackColor = System.Drawing.Color.OrangeRed
        Me.btn_cat_save.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_cat_save.Location = New System.Drawing.Point(197, 177)
        Me.btn_cat_save.Name = "btn_cat_save"
        Me.btn_cat_save.Size = New System.Drawing.Size(91, 35)
        Me.btn_cat_save.TabIndex = 4
        Me.btn_cat_save.Text = "Save"
        Me.btn_cat_save.UseVisualStyleBackColor = False
        '
        'rb_admin
        '
        Me.rb_admin.AutoSize = True
        Me.rb_admin.Location = New System.Drawing.Point(129, 19)
        Me.rb_admin.Name = "rb_admin"
        Me.rb_admin.Size = New System.Drawing.Size(69, 20)
        Me.rb_admin.TabIndex = 0
        Me.rb_admin.TabStop = True
        Me.rb_admin.Text = "ADMIN"
        Me.rb_admin.UseVisualStyleBackColor = True
        '
        'lbl_pwd
        '
        Me.lbl_pwd.AutoSize = True
        Me.lbl_pwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_pwd.ForeColor = System.Drawing.Color.Black
        Me.lbl_pwd.Location = New System.Drawing.Point(33, 115)
        Me.lbl_pwd.Name = "lbl_pwd"
        Me.lbl_pwd.Size = New System.Drawing.Size(68, 16)
        Me.lbl_pwd.TabIndex = 56
        Me.lbl_pwd.Text = "Password"
        '
        'rb_employ
        '
        Me.rb_employ.AutoSize = True
        Me.rb_employ.Location = New System.Drawing.Point(224, 19)
        Me.rb_employ.Name = "rb_employ"
        Me.rb_employ.Size = New System.Drawing.Size(95, 20)
        Me.rb_employ.TabIndex = 1
        Me.rb_employ.TabStop = True
        Me.rb_employ.Text = "EMPLOYEE"
        Me.rb_employ.UseVisualStyleBackColor = True
        '
        'lbl_un
        '
        Me.lbl_un.AutoSize = True
        Me.lbl_un.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_un.ForeColor = System.Drawing.Color.Black
        Me.lbl_un.Location = New System.Drawing.Point(22, 63)
        Me.lbl_un.Name = "lbl_un"
        Me.lbl_un.Size = New System.Drawing.Size(79, 17)
        Me.lbl_un.TabIndex = 55
        Me.lbl_un.Text = "User Name"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.pic_close)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Location = New System.Drawing.Point(-3, -3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(484, 51)
        Me.Panel1.TabIndex = 60
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.ReadyMadeShop.My.Resources.Resources._001_29
        Me.PictureBox2.Location = New System.Drawing.Point(376, 20)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(28, 17)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 76
        Me.PictureBox2.TabStop = False
        '
        'pic_close
        '
        Me.pic_close.Location = New System.Drawing.Point(376, 16)
        Me.pic_close.Name = "pic_close"
        Me.pic_close.Size = New System.Drawing.Size(0, 25)
        Me.pic_close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_close.TabIndex = 75
        Me.pic_close.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ReadyMadeShop.My.Resources.Resources._013_settings2
        Me.PictureBox1.Location = New System.Drawing.Point(15, 10)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(57, 38)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Bookman Old Style", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(78, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 21)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "LOG IN"
        '
        'password_Manager
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Ivory
        Me.ClientSize = New System.Drawing.Size(410, 319)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "password_Manager"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "password_Manager"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_close, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txt_pwd As System.Windows.Forms.TextBox
    Friend WithEvents txt_un As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btn_cat_save As System.Windows.Forms.Button
    Friend WithEvents rb_admin As System.Windows.Forms.RadioButton
    Friend WithEvents lbl_pwd As System.Windows.Forms.Label
    Friend WithEvents rb_employ As System.Windows.Forms.RadioButton
    Friend WithEvents lbl_un As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents pic_close As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
End Class
