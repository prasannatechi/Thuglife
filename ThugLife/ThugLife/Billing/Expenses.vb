Imports System.Data
Imports System.Data.OleDb

Public Class Expenses
    Dim str As String
    Dim paymentNo, billno As Double

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub pic_close_Click(sender As Object, e As EventArgs) Handles pic_close.Click
        Me.Close()
    End Sub
    Private Sub Paymentautono()
        'Dim no As Integer
        Try
            If rbExpenses.Checked = False And rbReturnExpense.Checked = False Then
                MsgBox("Select the Expenses or Return Expense")
            Else
                Dim tbl As String
                tbl = ""
                If rbExpenses.Checked = True Then
                    tbl = "Expenses"
                ElseIf rbReturnExpense.Checked = True Then
                    tbl = "ExpenseReturn"
                End If
                con_db()
                str = ""
                str = "select [No] from " & tbl & " order by [No] desc"
                cmd = New OleDbCommand(str, con)
                billno = cmd.ExecuteScalar()
                If billno > 0 Then
                    txt_billno.Text = Val(billno) + 1
                Else
                    txt_billno.Text = 1
                End If
                discon_db()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Expenses_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            rbExpenses.Checked = False
            rbReturnExpense.Checked = False
            txt_date.Text = Now.Date
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_casgh_paid_Click(sender As Object, e As EventArgs) Handles btn_casgh_paid.Click
        Try
            If txt_exp_name.Text = "---SELECT---" Then
                MsgBox("Please Select the Expenses Type")
            ElseIf txt_Amt.Text = "" Or txt_Amt.Text = "0" Then
                MsgBox("Please Enter the Amount")
            ElseIf rbExpenses.Checked = False And rbReturnExpense.Checked = False Then
                MsgBox("Please Select the Expenses or Return Expenses")
            Else
                Dim tbl As String
                tbl = ""
                If rbExpenses.Checked = True Then
                    tbl = "Expenses"
                ElseIf rbReturnExpense.Checked = True Then
                    tbl = "ExpenseReturn"
                End If
                con_db()
                str = ""
                str = "select * from " & tbl & " where [No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(str, con)
                Dim bdr As OleDbDataReader
                bdr = cmd.ExecuteReader
                bdr.Read()
                If bdr.HasRows = True Then
                    MsgBox("Already Exist")
                    bdr.Close()
                    con.Close()
                Else
                    bdr.Close()
                    con.Close()
                    Dim dt As New DateTime
                    dt = Convert.ToDateTime(txt_date.Text)
                    Dim stt As String
                    con_db()
                    stt = "insert into " & tbl & " values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & txt_exp_name.SelectedItem & "','" & txt_desc.Text & "'," & txt_Amt.Text & ")"
                    cmd = New OleDbCommand(stt, con)
                    cmd.ExecuteNonQuery()
                    con.Close()
                    MsgBox("SAVED")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_new_Click(sender As Object, e As EventArgs) Handles btn_new.Click
        txt_Amt.Text = ""
        txt_desc.Text = ""
        txt_exp_name.Text = ""
        txt_exp_name.Text = "---SELECT---"
        rbExpenses.Checked = False
        rbReturnExpense.Checked = False
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Close()
    End Sub

    Private Sub txt_exp_name_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_exp_name.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_desc_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_desc.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_Amt_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_Amt.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_exp_name_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_exp_name.KeyPress
        Try
            NoCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_desc_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_desc.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_Amt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_Amt.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub rbExpenses_CheckedChanged(sender As Object, e As EventArgs) Handles rbExpenses.CheckedChanged
        Try
            txt_exp_name.Items.Clear()
            If rbExpenses.Checked = True Then
                txt_exp_name.Items.Add("SALARY WAGES")
                txt_exp_name.Items.Add("DIRECT Expenses")
                txt_exp_name.Items.Add("INDIRECT Expenses")
                txt_exp_name.Items.Add("CREDIT RETURN")
                txt_exp_name.Items.Add("OTHER Expenses")
                txt_exp_name.Text = ""
                txt_exp_name.Text = "---SELECT---"
                Call Paymentautono()
            ElseIf rbReturnExpense.Checked = True Then
                txt_exp_name.Items.Add("Credit to SomeOne")
                txt_exp_name.Text = ""
                txt_exp_name.Text = "---SELECT---"
                Call Paymentautono()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub rbReturnExpense_CheckedChanged(sender As Object, e As EventArgs) Handles rbReturnExpense.CheckedChanged
        Try
            txt_exp_name.Items.Clear()
            If rbExpenses.Checked = True Then
                txt_exp_name.Items.Add("SALARY WAGES")
                txt_exp_name.Items.Add("DIRECT Expenses")
                txt_exp_name.Items.Add("INDIRECT Expenses")
                txt_exp_name.Items.Add("CREDIT RETURN")
                txt_exp_name.Items.Add("OTHER Expenses")
                txt_exp_name.Text = ""
                txt_exp_name.Text = "---SELECT---"
                Call Paymentautono()
            ElseIf rbReturnExpense.Checked = True Then
                txt_exp_name.Items.Add("Credit to SomeOne")
                txt_exp_name.Text = ""
                txt_exp_name.Text = "---SELECT---"
                Call Paymentautono()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class