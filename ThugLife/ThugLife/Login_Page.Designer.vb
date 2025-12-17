<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login_Page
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
        Me.rbtn_emp = New System.Windows.Forms.RadioButton()
        Me.rbtn_admin = New System.Windows.Forms.RadioButton()
        Me.txt_pwd = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lbl_un = New System.Windows.Forms.Label()
        Me.txt_un = New System.Windows.Forms.TextBox()
        Me.lbl_pwd = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.lnk_sign = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'rbtn_emp
        '
        Me.rbtn_emp.AutoSize = True
        Me.rbtn_emp.BackColor = System.Drawing.Color.Transparent
        Me.rbtn_emp.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtn_emp.ForeColor = System.Drawing.Color.Black
        Me.rbtn_emp.Location = New System.Drawing.Point(201, 243)
        Me.rbtn_emp.Name = "rbtn_emp"
        Me.rbtn_emp.Size = New System.Drawing.Size(105, 22)
        Me.rbtn_emp.TabIndex = 4
        Me.rbtn_emp.TabStop = True
        Me.rbtn_emp.Text = "Employee"
        Me.rbtn_emp.UseVisualStyleBackColor = False
        '
        'rbtn_admin
        '
        Me.rbtn_admin.AutoSize = True
        Me.rbtn_admin.BackColor = System.Drawing.Color.Transparent
        Me.rbtn_admin.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtn_admin.ForeColor = System.Drawing.Color.Black
        Me.rbtn_admin.Location = New System.Drawing.Point(104, 243)
        Me.rbtn_admin.Name = "rbtn_admin"
        Me.rbtn_admin.Size = New System.Drawing.Size(77, 22)
        Me.rbtn_admin.TabIndex = 3
        Me.rbtn_admin.TabStop = True
        Me.rbtn_admin.Text = "Admin"
        Me.rbtn_admin.UseVisualStyleBackColor = False
        '
        'txt_pwd
        '
        Me.txt_pwd.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_pwd.ForeColor = System.Drawing.Color.Black
        Me.txt_pwd.Location = New System.Drawing.Point(103, 325)
        Me.txt_pwd.Name = "txt_pwd"
        Me.txt_pwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_pwd.Size = New System.Drawing.Size(203, 23)
        Me.txt_pwd.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Algerian", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(110, 23)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 32)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Log in"
        '
        'lbl_un
        '
        Me.lbl_un.AutoSize = True
        Me.lbl_un.BackColor = System.Drawing.Color.Transparent
        Me.lbl_un.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_un.ForeColor = System.Drawing.Color.Black
        Me.lbl_un.Location = New System.Drawing.Point(-1, 287)
        Me.lbl_un.Name = "lbl_un"
        Me.lbl_un.Size = New System.Drawing.Size(98, 18)
        Me.lbl_un.TabIndex = 7
        Me.lbl_un.Text = "User Name"
        '
        'txt_un
        '
        Me.txt_un.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_un.ForeColor = System.Drawing.Color.Black
        Me.txt_un.Location = New System.Drawing.Point(103, 286)
        Me.txt_un.Name = "txt_un"
        Me.txt_un.Size = New System.Drawing.Size(203, 23)
        Me.txt_un.TabIndex = 0
        '
        'lbl_pwd
        '
        Me.lbl_pwd.AutoSize = True
        Me.lbl_pwd.BackColor = System.Drawing.Color.Transparent
        Me.lbl_pwd.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_pwd.ForeColor = System.Drawing.Color.Black
        Me.lbl_pwd.Location = New System.Drawing.Point(12, 326)
        Me.lbl_pwd.Name = "lbl_pwd"
        Me.lbl_pwd.Size = New System.Drawing.Size(85, 18)
        Me.lbl_pwd.TabIndex = 9
        Me.lbl_pwd.Text = "Password"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(53, 244)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 18)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Role"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(415, 88)
        Me.Panel1.TabIndex = 15
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ReadyMadeShop.My.Resources.Resources._001_291
        Me.PictureBox1.Location = New System.Drawing.Point(281, 23)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(24, 25)
        Me.PictureBox1.TabIndex = 14
        Me.PictureBox1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(0, 424)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(344, 82)
        Me.Panel2.TabIndex = 15
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(70, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Algerian", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(173, Byte), Integer), CType(CType(53, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(77, 18)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(175, 32)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = """Welcome"""
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.ReadyMadeShop.My.Resources.Resources.boss_11
        Me.PictureBox2.Location = New System.Drawing.Point(104, 104)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(127, 107)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 16
        Me.PictureBox2.TabStop = False
        '
        'lnk_sign
        '
        Me.lnk_sign.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnk_sign.ForeColor = System.Drawing.Color.Black
        Me.lnk_sign.Location = New System.Drawing.Point(201, 372)
        Me.lnk_sign.Name = "lnk_sign"
        Me.lnk_sign.Size = New System.Drawing.Size(75, 33)
        Me.lnk_sign.TabIndex = 2
        Me.lnk_sign.Text = "Log In"
        Me.lnk_sign.UseVisualStyleBackColor = True
        '
        'Login_Page
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Ivory
        Me.ClientSize = New System.Drawing.Size(314, 503)
        Me.Controls.Add(Me.lnk_sign)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.rbtn_emp)
        Me.Controls.Add(Me.rbtn_admin)
        Me.Controls.Add(Me.txt_pwd)
        Me.Controls.Add(Me.lbl_un)
        Me.Controls.Add(Me.txt_un)
        Me.Controls.Add(Me.lbl_pwd)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Login_Page"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login_Page"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents rbtn_emp As System.Windows.Forms.RadioButton
    Friend WithEvents rbtn_admin As System.Windows.Forms.RadioButton
    Friend WithEvents txt_pwd As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lbl_un As System.Windows.Forms.Label
    Friend WithEvents txt_un As System.Windows.Forms.TextBox
    Friend WithEvents lbl_pwd As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lnk_sign As System.Windows.Forms.Button
End Class
