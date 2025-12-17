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
            st = "select [Vendor_code] from [Vendor_Master_Table] order by [Vendor_code] desc"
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
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_cat_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_cat_save.Click
        Try
            If Txt_Name.Text = "" Then
                MsgBox("Enter the Vendor Name")
                Txt_Name.Focus()
            ElseIf Txt_Address.Text = "" Then
                MsgBox("Enter the Address")
                Txt_Address.Focus()
            ElseIf Txt_Mobile.Text = "" Then
                MsgBox("Enter the Mobile No.")
                Txt_Mobile.Focus()
            Else
                con_db()
                st1 = ""
                st1 = "select * from [Vendor_Master_Table] where [Vendor_Name]='" & Txt_Name.Text & "' and [Vendor_Address]='" & Txt_Address.Text & "' and [Mobile]='" & Txt_Mobile.Text & "'"
                cmd = New OleDbCommand(st1, con)
                dr = cmd.ExecuteReader()
                dr.Read()
                If dr.HasRows = True Then
                    MsgBox("Already Exist")
                Else
                    st2 = ""
                    st2 = "insert into [Vendor_Master_Table] values(" & Txt_Code.Text & ",'" & Txt_Name.Text & "','" & Txt_Address.Text & "','" & Txt_TIN.Text & "','" & Txt_Aadhaar.Text & "','" & Txt_Email.Text & "','" & Txt_Mobile.Text & "','" & txt_bank.Text & "','" & txt_branch.Text & "','" & txt_acc_no.Text & "','" & txt_acc_name.Text & "','" & txt_acc_type.Text & "','" & txt_ifsc.Text & "')"
                    cmd2 = New OleDbCommand(st2, con)
                    cmd2.ExecuteNonQuery()
                    MsgBox("Vendor Details are Stored")
                End If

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
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            load()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Public Sub load()
        Try
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select [Vendor_Code] as Code,[Vendor_Name] as Name,[Vendor_Address] as Address,[TIN],[Aadhaar] AS GST,[Email],[Mobile],[Bank_Name] as Bank,[Branch],[Account_No] as AccountNo,[Account_Name] as AccName,[Account_Type] as Type,[IFSC] from Vendor_Master_Table order by [Vendor_code] asc"
            da = New OleDbDataAdapter(st3, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_Edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Edit.Click
        Try
            DataGridView1.Enabled = True
            btn_update.Enabled = True
            MsgBox("Table can be Edited")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_update.Click
        Try
            For i = 0 To DataGridView1.Rows.Count - 2
                code = Convert.ToInt32(DataGridView1.Rows(i).Cells(0).Value)
                name = Convert.ToString(DataGridView1.Rows(i).Cells(1).Value)
                addr = Convert.ToString(DataGridView1.Rows(i).Cells(2).Value)
                tin = Convert.ToString(DataGridView1.Rows(i).Cells(3).Value)
                aadhaar = Convert.ToString(DataGridView1.Rows(i).Cells(4).Value)
                email = Convert.ToString(DataGridView1.Rows(i).Cells(5).Value)
                mob = Convert.ToString(DataGridView1.Rows(i).Cells(6).Value)
                bank = Convert.ToString(DataGridView1.Rows(i).Cells(7).Value)
                branch = Convert.ToString(DataGridView1.Rows(i).Cells(8).Value)
                acc_no = Convert.ToString(DataGridView1.Rows(i).Cells(9).Value)
                acc_name = Convert.ToString(DataGridView1.Rows(i).Cells(10).Value)
                acc_type = Convert.ToString(DataGridView1.Rows(i).Cells(11).Value)
                ifsc = Convert.ToString(DataGridView1.Rows(i).Cells(12).Value)
                'mode = DataGridView1.Rows(i).Cells(13).Value
                con_db()
                str = "update [Vendor_Master_Table] set [Vendor_Name]='" & name & "',[Vendor_Address]='" & addr & "',[TIN]='" & tin & "',[Aadhaar]='" & aadhaar & "',[Email]='" & email & "',[Mobile]='" & mob & "',[Bank_Name]='" & bank & "',[Branch]='" & branch & "',[Account_No]='" & acc_no & "',[Account_Name]='" & acc_name & "',[Account_Type]='" & acc_type & "',[IFSC]='" & ifsc & "' where [Vendor_code]=" & code & ""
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
        Finally
            con.Dispose()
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
        Finally
            con.Dispose()
        End Try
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

    Private Sub Txt_Name_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txt_Name.KeyPress
        Try
            onlyAlphabetics(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Txt_Address_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txt_Address.KeyPress
        Try
            AllCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Txt_TIN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txt_TIN.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Txt_Aadhaar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txt_Aadhaar.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Txt_Email_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txt_Email.KeyPress
        Try
            Email_Format(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Txt_Mobile_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Txt_Mobile.KeyPress
        Try
            Mobile_number_Format(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_bank_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_bank.KeyPress
        Try
            onlyAlphabetics(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_branch_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_branch.KeyPress
        Try
            onlyAlphabetics(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_acc_no_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_acc_no.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_acc_name_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_acc_name.KeyPress
        Try
            onlyAlphabetics(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_acc_type_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_acc_type.KeyPress
        Try
            onlyAlphabetics(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_ifsc_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_ifsc.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class