Imports System.Data
Imports System.Data.OleDb
Imports System.Data.OleDb.OleDbConnection
Public Class Login_Page

    Private Sub lnk_sign_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)
        
    End Sub


    Private Sub rbtn_emp_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtn_emp.CheckedChanged
        txt_un.Text = ""
        txt_pwd.Text = ""
        txt_un.Focus()

    End Sub

    Private Sub rbtn_admin_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtn_admin.CheckedChanged
        txt_un.Text = ""
        txt_pwd.Text = ""
        txt_un.Focus()
    End Sub

    Private Sub Login_Page_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
        ' RepaintForm(Me)
    End Sub

    Private Sub txt_un_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_un.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)
        End If
    End Sub

    Private Sub txt_pwd_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_pwd.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)
        End If
    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click
        Me.Close()
    End Sub

    Private Sub lnk_sign_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lnk_sign.Click
        If rbtn_admin.Checked = False And rbtn_emp.Checked = False Then
            MsgBox("Please Select the Admin Or Employee Role")
        ElseIf txt_pwd.Text = "" And txt_un.Text = "" Then
            MsgBox("Please Enter the User Name and Password")
        ElseIf txt_un.Text = "" Then
            MsgBox("Please Enter the User Name")
        ElseIf txt_pwd.Text = "" Then
            MsgBox("Please Enter the Password")
        Else
            If rbtn_admin.Checked = True Then
                con_db()
                str = ""
                str = "select * from login where UserName='" & txt_un.Text & "' and Password='" & txt_pwd.Text & "' and Role='ADMIN'"
                cmd = New OleDbCommand(str, con)
                dr = cmd.ExecuteReader()
                dr.Read()
                If dr.HasRows Then
                    dr.Close()
                    con.Close()
                    userlogin = txt_un.Text
                    Home.Show()
                Else
                    MsgBox("INCORRECT")
                End If
                dr.Close()
                con.Close()
            ElseIf rbtn_emp.Checked = True Then
                con_db()
                str = ""
                str = "select * from login where UserName='" & txt_un.Text & "'and Password='" & txt_pwd.Text & "' and Role='EMPLOYEE'"
                cmd = New OleDbCommand(str, con)
                dr = cmd.ExecuteReader()
                dr.Read()
                If dr.HasRows Then
                    dr.Close()
                    con.Close()
                    userlogin = txt_un.Text
                    Emp_Page.Show()
                Else
                    MsgBox("INCORRECT")
                End If
                con.Close()
            End If
        End If
    End Sub

    Private Sub txt_un_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_un.KeyPress
        Try
            AllCharacters(e)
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