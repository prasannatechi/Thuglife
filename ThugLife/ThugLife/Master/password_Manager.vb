Imports System.Data.OleDb
Imports System.Data
Public Class password_Manager

    Dim cmd As New OleDbCommand
    Dim str, role As String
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
            str = "insert into [login] values('" & role & "','" & txt_un.Text & "','" & txt_pwd.Text & "')"
            cmd = New OleDbCommand(str, con)
            cmd.ExecuteNonQuery()
            con.Close()
            MsgBox("SAVED")
            rb_admin.Checked = False
            rb_employ.Checked = False
            txt_pwd.Text = ""
            txt_un.Text = ""
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()

    End Sub

    Private Sub PictureBox2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox2.Click
        Me.Close()

    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub password_Manager_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class