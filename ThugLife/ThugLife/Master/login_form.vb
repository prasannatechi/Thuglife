Imports System.Data.OleDb
Imports System.Data

Public Class login_form
    Dim cmd As New OleDbCommand
    Dim str, st3, role As String
    Dim rol, use, pass As String

    Private Sub btn_cat_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_cat_save.Click
        Try
            str = ""
            con_db()
            If rb_admin.Checked = True Then
                role = "ADMIN"
            End If
            If rb_employ.Checked = True Then
                role = "EMPLOYEE"
            End If
            If rb_admin.Checked = False And rb_employ.Checked = False Then
                MsgBox("Please Select the Role (Admin or Employee")
            ElseIf txt_un.Text = "" Then
                MsgBox("Please Enter the User Name")
                txt_un.Focus()
            ElseIf txt_pwd.Text = "" Then
                MsgBox("Please Enter the Password")
                txt_pwd.Focus()
            Else
                str = ""
                str = "select * from [login] where [Role]='" & role & "' and [UserName]='" & txt_un.Text & "'"
                cmd = New OleDbCommand(str, con)
                dr = cmd.ExecuteReader()
                dr.Read()
                If dr.HasRows = True Then
                    MsgBox("Already Exist")
                    rb_admin.Checked = False
                    rb_employ.Checked = False
                    txt_pwd.Text = ""
                    txt_un.Text = ""
                Else
                    dr.Close()
                    str = ""
                    str = "insert into [login] values('" & role & "','" & txt_un.Text & "','" & txt_pwd.Text & "')"
                    cmd = New OleDbCommand(str, con)
                    cmd.ExecuteNonQuery()
                    con.Close()
                    MsgBox("SAVED")
                    rb_admin.Checked = False
                    rb_employ.Checked = False
                    txt_pwd.Text = ""
                    txt_un.Text = ""
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox2.Click
        Me.Close()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            load1()
            Btn_Edit.Visible = True
            Btn_update.Visible = True
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Public Sub load1()
        Try
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select * from [Login]"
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

    Private Sub Btn_Edit_Click(sender As Object, e As EventArgs) Handles Btn_Edit.Click
        Try
            DataGridView1.Enabled = True
            Btn_update.Enabled = True
            MsgBox("Table can be Edited")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Btn_update_Click(sender As Object, e As EventArgs) Handles Btn_update.Click
        Try
            For i = 0 To DataGridView1.Rows.Count - 1
                rol = Convert.ToString(DataGridView1.Rows(i).Cells(0).Value)
                use = Convert.ToString(DataGridView1.Rows(i).Cells(1).Value)
                pass = Convert.ToString(DataGridView1.Rows(i).Cells(2).Value)
                con_db()
                str = "update [Login] set [Role]='" & rol & "', [Password]='" & pass & "' where [UserName]='" & use & "'"
                cmd = New OleDbCommand(str, con)
                cmd.ExecuteNonQuery()
                discon_db()
            Next i
            DataGridView1.Enabled = False
            Btn_update.Enabled = False
            Btn_Edit.Enabled = True
            load1()
            MsgBox("Data are Updated")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try

    End Sub

    Private Sub login_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txt_un_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_un.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)
        End If
    End Sub

    Private Sub txt_pwd_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_pwd.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)
        End If
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.Close()

    End Sub

    Private Sub txt_un_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_un.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_pwd_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_pwd.KeyPress
        Try
            AllCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class