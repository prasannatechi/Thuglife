<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VendorPayment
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
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.lbltime = New System.Windows.Forms.Label()
        Me.btn_minim = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pic_close = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_billno = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_date = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_bill_amt = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_recv_Amt = New System.Windows.Forms.TextBox()
        Me.txt_balamt = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_paid_Amt = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btn_new = New System.Windows.Forms.Button()
        Me.btn_casgh_paid = New System.Windows.Forms.Button()
        Me.txt_Cusname = New System.Windows.Forms.ComboBox()
        Me.txt_pending_billno = New System.Windows.Forms.ComboBox()
        Me.txtCheckedby = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.cbxMode = New System.Windows.Forms.ComboBox()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_close, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.lbltime)
        Me.Panel1.Controls.Add(Me.btn_minim)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.pic_close)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.txt_billno)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txt_date)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(804, 56)
        Me.Panel1.TabIndex = 66
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = Global.ReadyMadeShop.My.Resources.Resources._001_29
        Me.PictureBox2.Location = New System.Drawing.Point(757, 12)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(35, 31)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 84
        Me.PictureBox2.TabStop = False
        '
        'lbltime
        '
        Me.lbltime.AutoSize = True
        Me.lbltime.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltime.ForeColor = System.Drawing.Color.White
        Me.lbltime.Location = New System.Drawing.Point(651, 22)
        Me.lbltime.Name = "lbltime"
        Me.lbltime.Size = New System.Drawing.Size(48, 18)
        Me.lbltime.TabIndex = 69
        Me.lbltime.Text = "Time"
        '
        'btn_minim
        '
        Me.btn_minim.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_minim.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btn_minim.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_minim.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_minim.ForeColor = System.Drawing.Color.Black
        Me.btn_minim.Location = New System.Drawing.Point(725, 15)
        Me.btn_minim.Name = "btn_minim"
        Me.btn_minim.Size = New System.Drawing.Size(26, 25)
        Me.btn_minim.TabIndex = 102
        Me.btn_minim.Text = "---"
        Me.btn_minim.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.ReadyMadeShop.My.Resources.Resources._014_cash
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(100, 50)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 103
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(95, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(186, 25)
        Me.Label2.TabIndex = 64
        Me.Label2.Text = "Vendor Payment"
        '
        'pic_close
        '
        Me.pic_close.Location = New System.Drawing.Point(0, 0)
        Me.pic_close.Name = "pic_close"
        Me.pic_close.Size = New System.Drawing.Size(100, 50)
        Me.pic_close.TabIndex = 104
        Me.pic_close.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(326, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(85, 36)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Payment " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "No."
        '
        'txt_billno
        '
        Me.txt_billno.Enabled = False
        Me.txt_billno.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_billno.Location = New System.Drawing.Point(417, 19)
        Me.txt_billno.Name = "txt_billno"
        Me.txt_billno.Size = New System.Drawing.Size(72, 27)
        Me.txt_billno.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(504, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 18)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "Date"
        '
        'txt_date
        '
        Me.txt_date.Enabled = False
        Me.txt_date.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_date.Location = New System.Drawing.Point(554, 19)
        Me.txt_date.Name = "txt_date"
        Me.txt_date.Size = New System.Drawing.Size(81, 27)
        Me.txt_date.TabIndex = 6
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(419, 95)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(118, 18)
        Me.Label9.TabIndex = 68
        Me.Label9.Text = "Vendor Name"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(72, 95)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(68, 18)
        Me.Label4.TabIndex = 70
        Me.Label4.Text = "Inv No."
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(37, 169)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(103, 18)
        Me.Label5.TabIndex = 72
        Me.Label5.Text = "Bill Amount"
        '
        'txt_bill_amt
        '
        Me.txt_bill_amt.Enabled = False
        Me.txt_bill_amt.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_bill_amt.Location = New System.Drawing.Point(166, 169)
        Me.txt_bill_amt.Name = "txt_bill_amt"
        Me.txt_bill_amt.Size = New System.Drawing.Size(169, 27)
        Me.txt_bill_amt.TabIndex = 73
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(408, 169)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(150, 18)
        Me.Label6.TabIndex = 74
        Me.Label6.Text = "Received Amount"
        '
        'txt_recv_Amt
        '
        Me.txt_recv_Amt.Enabled = False
        Me.txt_recv_Amt.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_recv_Amt.Location = New System.Drawing.Point(564, 166)
        Me.txt_recv_Amt.Name = "txt_recv_Amt"
        Me.txt_recv_Amt.Size = New System.Drawing.Size(169, 27)
        Me.txt_recv_Amt.TabIndex = 75
        '
        'txt_balamt
        '
        Me.txt_balamt.AcceptsReturn = True
        Me.txt_balamt.Enabled = False
        Me.txt_balamt.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_balamt.Location = New System.Drawing.Point(564, 245)
        Me.txt_balamt.Name = "txt_balamt"
        Me.txt_balamt.Size = New System.Drawing.Size(169, 27)
        Me.txt_balamt.TabIndex = 79
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(408, 248)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(141, 18)
        Me.Label7.TabIndex = 78
        Me.Label7.Text = "Balance Amount"
        '
        'txt_paid_Amt
        '
        Me.txt_paid_Amt.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_paid_Amt.Location = New System.Drawing.Point(166, 248)
        Me.txt_paid_Amt.Name = "txt_paid_Amt"
        Me.txt_paid_Amt.Size = New System.Drawing.Size(169, 27)
        Me.txt_paid_Amt.TabIndex = 1
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(37, 248)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(112, 18)
        Me.Label8.TabIndex = 76
        Me.Label8.Text = "Paid Amount"
        '
        'btn_new
        '
        Me.btn_new.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_new.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_new.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_new.Location = New System.Drawing.Point(484, 381)
        Me.btn_new.Name = "btn_new"
        Me.btn_new.Size = New System.Drawing.Size(183, 35)
        Me.btn_new.TabIndex = 3
        Me.btn_new.Text = "New Payment"
        Me.btn_new.UseVisualStyleBackColor = False
        '
        'btn_casgh_paid
        '
        Me.btn_casgh_paid.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_casgh_paid.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_casgh_paid.Location = New System.Drawing.Point(288, 381)
        Me.btn_casgh_paid.Name = "btn_casgh_paid"
        Me.btn_casgh_paid.Size = New System.Drawing.Size(92, 35)
        Me.btn_casgh_paid.TabIndex = 2
        Me.btn_casgh_paid.Text = "Save"
        Me.btn_casgh_paid.UseVisualStyleBackColor = False
        '
        'txt_Cusname
        '
        Me.txt_Cusname.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_Cusname.FormattingEnabled = True
        Me.txt_Cusname.Location = New System.Drawing.Point(565, 89)
        Me.txt_Cusname.Name = "txt_Cusname"
        Me.txt_Cusname.Size = New System.Drawing.Size(169, 26)
        Me.txt_Cusname.TabIndex = 83
        '
        'txt_pending_billno
        '
        Me.txt_pending_billno.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_pending_billno.FormattingEnabled = True
        Me.txt_pending_billno.Location = New System.Drawing.Point(166, 92)
        Me.txt_pending_billno.Name = "txt_pending_billno"
        Me.txt_pending_billno.Size = New System.Drawing.Size(169, 26)
        Me.txt_pending_billno.TabIndex = 0
        Me.txt_pending_billno.Text = "---SELECT---"
        '
        'txtCheckedby
        '
        Me.txtCheckedby.AcceptsReturn = True
        Me.txtCheckedby.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCheckedby.Location = New System.Drawing.Point(570, 307)
        Me.txtCheckedby.Name = "txtCheckedby"
        Me.txtCheckedby.Size = New System.Drawing.Size(169, 27)
        Me.txtCheckedby.TabIndex = 87
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(414, 310)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(81, 18)
        Me.Label10.TabIndex = 86
        Me.Label10.Text = "Check by"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(12, 316)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(128, 18)
        Me.Label11.TabIndex = 85
        Me.Label11.Text = "Payment Mode"
        '
        'cbxMode
        '
        Me.cbxMode.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxMode.FormattingEnabled = True
        Me.cbxMode.Items.AddRange(New Object() {"CASH", "CARD", "RTGS", "NEFT", "CHEQUEE", "DD"})
        Me.cbxMode.Location = New System.Drawing.Point(166, 308)
        Me.cbxMode.Name = "cbxMode"
        Me.cbxMode.Size = New System.Drawing.Size(169, 26)
        Me.cbxMode.TabIndex = 88
        Me.cbxMode.Text = "---SELECT---"
        '
        'VendorPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(804, 440)
        Me.Controls.Add(Me.cbxMode)
        Me.Controls.Add(Me.txtCheckedby)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txt_Cusname)
        Me.Controls.Add(Me.btn_new)
        Me.Controls.Add(Me.btn_casgh_paid)
        Me.Controls.Add(Me.txt_balamt)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_paid_Amt)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txt_recv_Amt)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txt_bill_amt)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txt_pending_billno)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "VendorPayment"
        Me.Text = "CustomerPayment"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_close, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lbltime As System.Windows.Forms.Label
    Friend WithEvents btn_minim As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents pic_close As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txt_billno As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txt_date As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txt_bill_amt As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txt_recv_Amt As System.Windows.Forms.TextBox
    Friend WithEvents txt_balamt As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txt_paid_Amt As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents btn_new As System.Windows.Forms.Button
    Friend WithEvents btn_casgh_paid As System.Windows.Forms.Button
    Friend WithEvents txt_Cusname As System.Windows.Forms.ComboBox
    Friend WithEvents txt_pending_billno As System.Windows.Forms.ComboBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents txtCheckedby As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents cbxMode As System.Windows.Forms.ComboBox
End Class
