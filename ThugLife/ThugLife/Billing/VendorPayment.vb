Imports System.Data
Imports System.Data.OleDb

Public Class VendorPayment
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
            con_db()
            str = ""
            str = "select [Payment_No] from [VendorPayment] order by [Payment_No] desc"
            cmd = New OleDbCommand(str, con)
            billno = cmd.ExecuteScalar()
            If billno > 0 Then
                txt_billno.Text = Val(billno) + 1
            Else
                txt_billno.Text = 1
            End If

            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try

    End Sub

    Private Sub CustomerPayment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txt_date.Text = Now.Date
        lbltime.Text = Date.Now.ToShortTimeString()
        Try
            Paymentautono()
            loadBillNo()
            'loadName()
        Catch ex As Exception

            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub
    Public Sub loadBillNo()
        Try
            con_db()
            str = ""
            str = "select [Inv_No] from [Invoice_Table] where [Mode]='CREDIT' and [Status]='PENDING' order by Inv_No asc"
            cmd = New OleDbCommand(str, con)
            dr = cmd.ExecuteReader
            txt_pending_billno.Items.Clear()
            While dr.Read()
                txt_pending_billno.Items.Add(dr("Inv_No").ToString())
            End While
            dr.Close()
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Public Sub loadName()
        Try
            con_db()
            str = ""
            str = "select [Vendor_Name] from [Invoice_Table] where [Mode]='CREDIT' and [Status]='PENDING' order by [Vendor_Name] asc"
            cmd = New OleDbCommand(str, con)
            dr = cmd.ExecuteReader
            txt_Cusname.Items.Clear()
            While dr.Read()
                txt_Cusname.Items.Add(dr("Vendor_Name").ToString())
            End While
            dr.Close()
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_pending_billno_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_pending_billno.KeyPress
        Try
            NoCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_pending_billno_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txt_pending_billno.SelectedIndexChanged
        Try
            con_db()
            str = ""
            str = "select [Vendor_Name],[Bill_Amount],[Received_Amount] from [Invoice_Table] where [Mode]='CREDIT' and [Status]='PENDING' and [Inv_No]=" & txt_pending_billno.SelectedItem & ""
            cmd = New OleDbCommand(str, con)
            dr = cmd.ExecuteReader
            dr.Read()
            txt_Cusname.Text = dr("Vendor_Name").ToString()
            txt_bill_amt.Text = dr("Bill_Amount").ToString()
            txt_recv_Amt.Text = dr("Received_Amount").ToString()
            dr.Close()
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_paid_Amt_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_paid_Amt.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_paid_Amt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_paid_Amt.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_paid_Amt_LostFocus(sender As Object, e As EventArgs) Handles txt_paid_Amt.LostFocus
        Try
            txt_balamt.Text = Val(txt_bill_amt.Text) - (Val(txt_recv_Amt.Text) + Val(txt_paid_Amt.Text))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_casgh_paid_Click(sender As Object, e As EventArgs) Handles btn_casgh_paid.Click
        Try
            If txt_pending_billno.Text = "---SELECT---" Then
                MsgBox("Please Select the Invoice No.")
            ElseIf txt_paid_Amt.Text = "" Or txt_paid_Amt.Text = "0" Then
                MsgBox("Please Enter the Paid amount")
            ElseIf cbxMode.Text = "---SELECT---" Then
                MsgBox("Please Select the Payment Mode")
            ElseIf txtCheckedby.Text = "" Then
                MsgBox("Please Enter the Checked Name")
            Else
                con_db()
                str = ""
                str = "select * from [VendorPayment] where [Payment_No]=" & txt_billno.Text & ""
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
                    Dim tot As Double
                    tot = Val(txt_recv_Amt.Text) + Val(txt_paid_Amt.Text)
                    Dim dt As DateTime
                    dt = Convert.ToDateTime(txt_date.Text)
                    con_db()
                    str = ""
                    str = "insert into [VendorPayment] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "'," & txt_pending_billno.SelectedItem & ",'" & txt_Cusname.Text & "'," & txt_bill_amt.Text & "," & txt_paid_Amt.Text & "," & txt_balamt.Text & ",'" & cbxMode.SelectedItem & "','" & txtCheckedby.Text & "')"
                    cmd = New OleDbCommand(str, con)
                    cmd.ExecuteNonQuery()
                    If Val(txt_balamt.Text) = 0 Then
                        str = ""
                        str = "update [Invoice_Table] set [Status]='FINISHED',[Received_Amount]=" & tot & ",[Balance_Amount]=" & txt_balamt.Text & " where [Inv_No]=" & txt_pending_billno.SelectedItem & ""
                        cmd = New OleDbCommand(str, con)
                        cmd.ExecuteNonQuery()

                    Else
                        str = ""
                        str = "update [Invoice_Table] set [Received_Amount]=" & tot & ",[Balance_Amount]=" & txt_balamt.Text & " where [Inv_No]=" & txt_pending_billno.SelectedItem & ""
                        cmd = New OleDbCommand(str, con)
                        cmd.ExecuteNonQuery()

                    End If
                    discon_db()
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
        txt_cusname.Text = ""
        txt_bill_amt.Text = ""
        txt_recv_Amt.Text = ""
        txt_paid_Amt.Text = ""
        txt_balamt.Text = ""
        Try
            Paymentautono()
            txt_pending_billno.Items.Clear()
            loadBillNo()
            txt_pending_billno.Text = "---SELECT---"
            cbxMode.Text = "---SELECT---"
            txtCheckedby.Text = ""
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Close()

    End Sub

    Private Sub txt_pending_billno_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_pending_billno.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class