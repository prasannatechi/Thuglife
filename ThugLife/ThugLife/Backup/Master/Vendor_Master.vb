Imports System.IO
Imports System.Data
Imports System.Data.OleDb

Public Class Vendor_Master
    Dim st, st1, st2, st3 As String
    Dim cmd, cmd1, cmd2 As New OleDbCommand
    Dim dr As OleDbDataReader
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim no As String
    Dim code As Integer
    Dim name, addr, tin, aadhaar, email, mob, mode, bank, branch, acc_no, acc_name, acc_type, ifsc As String

    Public Sub autono()
        Try
            con_db()
            st = "select Vendor_code from Vendor_Master_Table order by Vendor_code desc"
            cmd = New OleDbCommand(st, con)
            no = cmd.ExecuteScalar()
            If (Val(no) > 0) Then
                Txt_Code.Text = Val(no) + 1
            Else
                Txt_Code.Text = 1
            End If
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_cat_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_cat_save.Click
        Try
            If Txt_Name.Text = "" Then
                MsgBox("Enter the Vendor Name")
            ElseIf Txt_Address.Text = "" Then
                MsgBox("Enter the Address")
            ElseIf Txt_Mobile.Text = "" Then
                MsgBox("Enter the Mobile No.")
                'ElseIf txt_mode.Text = "---SELECT---" Then
                '    MsgBox("Select the Mode")
            Else
                con_db()
                st2 = ""
                st2 = "insert into Vendor_Master_Table values(" & Txt_Code.Text & ",'" & Txt_Name.Text & "','" & Txt_Address.Text & "','" & Txt_TIN.Text & "','" & Txt_Aadhaar.Text & "','" & Txt_Email.Text & "','" & Txt_Mobile.Text & "','" & txt_bank.Text & "','" & txt_branch.Text & "','" & txt_acc_no.Text & "','" & txt_acc_name.Text & "','" & txt_acc_type.Text & "','" & txt_ifsc.Text & "')"
                cmd2 = New OleDbCommand(st2, con)
                cmd2.ExecuteNonQuery()
                MsgBox("Vendor Details are Stored")

                Txt_Aadhaar.Text = ""
                Txt_Address.Text = ""
                Txt_Email.Text = ""
                Txt_Mobile.Text = ""
                'txt_mode.Text = ""
                'txt_mode.Text = "---SELECT---"
                Txt_Name.Text = ""
                Txt_TIN.Text = ""
                txt_bank.Text = ""
                txt_branch.Text = ""
                txt_acc_no.Text = ""
                txt_acc_name.Text = ""
                txt_acc_type.Text = ""
                txt_ifsc.Text = ""
                discon_db()
                autono()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        load()
    End Sub

    Public Sub load()
        Try
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select Vendor_Code as Code,Vendor_Name as Name,Vendor_Address as Address,TIN,Aadhaar AS GST,Email,Mobile,Bank_Name as Bank,Branch,Account_No as AccountNo,Account_Name as AccName,Account_Type as Type,IFSC from Vendor_Master_Table order by Vendor_code asc"
            da = New OleDbDataAdapter(st3, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_Edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Edit.Click
        DataGridView1.Enabled = True
        btn_update.Enabled = True
        MsgBox("Table can be Edited")
    End Sub

    Private Sub btn_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_update.Click
        Try
            For i = 0 To DataGridView1.Rows.Count - 2
                code = Convert.ToInt32(DataGridView1.Rows(i).Cells(0).Value)
                name = DataGridView1.Rows(i).Cells(1).Value
                addr = DataGridView1.Rows(i).Cells(2).Value
                tin = DataGridView1.Rows(i).Cells(3).Value
                aadhaar = DataGridView1.Rows(i).Cells(4).Value
                email = DataGridView1.Rows(i).Cells(5).Value
                mob = DataGridView1.Rows(i).Cells(6).Value
                bank = DataGridView1.Rows(i).Cells(7).Value
                branch = DataGridView1.Rows(i).Cells(8).Value
                acc_no = DataGridView1.Rows(i).Cells(9).Value
                acc_name = DataGridView1.Rows(i).Cells(10).Value
                acc_type = DataGridView1.Rows(i).Cells(11).Value
                ifsc = DataGridView1.Rows(i).Cells(12).Value
                'mode = DataGridView1.Rows(i).Cells(13).Value
                con_db()
                str = "update Vendor_Master_Table set Vendor_Name='" & name & "',Vendor_Address='" & addr & "',TIN='" & tin & "',Aadhaar='" & aadhaar & "',Email='" & email & "',Mobile='" & mob & "',Bank_Name='" & bank & "',Branch='" & branch & "',Account_No='" & acc_no & "',Account_Name='" & acc_name & "',Account_Type='" & acc_type & "',IFSC='" & ifsc & "' where Vendor_code=" & code & ""
                cmd = New OleDbCommand(str, con)
                cmd.ExecuteNonQuery()
                discon_db()
            Next i
            MsgBox("Data are Updated")
            DataGridView1.Enabled = False
            btn_update.Enabled = False
            btn_Edit.Enabled = True
            load()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()
    End Sub

    Private Sub Vendor_Master_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Call autono()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'Private Sub Vendor_Master_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Grpbx_cust_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Grpbx_cust.Enter

    End Sub

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Txt_Name_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Name.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_Address_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Address.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_TIN_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_TIN.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_Aadhaar_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Aadhaar.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_Email_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Email.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_Mobile_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Mobile.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_bank_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_bank.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_branch_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_branch.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_acc_no_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_acc_no.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_acc_name_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_acc_name.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_acc_type_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_acc_type.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_ifsc_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_ifsc.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    'Private Sub txt_mode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
    '    Try
    '        If e.KeyCode = Keys.Enter Then
    '            e.SuppressKeyPress = True
    '            ProcessTabKey(True)

    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try

    'End Sub

    Private Sub btn_cat_save_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_cat_save.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_View_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_View.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_Edit_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_Edit.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_update_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_update.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub Lbl_Cusmas_Email_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lbl_Cusmas_Email.Click

    End Sub
End Class