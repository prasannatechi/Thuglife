Imports System.Data
Imports System.Data.OleDb

Public Class CustomerPayment_Report_Form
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
            str = "select [Payment_No] from CustomerPayment order by [Payment_No] desc"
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
        Try
            txt_date.Text = Now.Date
            lbltime.Text = Date.Now.ToShortTimeString()
        Catch ex As Exception

            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Public Sub loadBillNo(ByVal tbl As String)
        Try
            con_db()
            str = ""
            str = "select [Bill_No] from " & tbl & " where [Mode]='CREDIT' and [Status]='PENDING' order by [Bill_No] asc"
            cmd = New OleDbCommand(str, con)
            dr = cmd.ExecuteReader
            txt_pending_billno.Items.Clear()
            While dr.Read()
                txt_pending_billno.Items.Add(dr("Bill_No").ToString())
            End While
            dr.Close()
            discon_db()
            txt_pending_billno.Text = "---SELECT---"
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Public Sub loadName(ByVal tbl As String)
        Try
            con_db()
            str = ""
            str = "select distinct(Customer_Name) from " & tbl & " where [Mode]='CREDIT' and [Status]='PENDING' order by [Customer_Name] asc"
            cmd = New OleDbCommand(str, con)
            dr = cmd.ExecuteReader
            txt_Cusname.Items.Clear()
            While dr.Read()
                txt_Cusname.Items.Add(dr("Customer_Name").ToString())
            End While
            dr.Close()
            discon_db()
            txt_Cusname.Text = "---SELECT---"
        Catch ex As Exception
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_pending_billno_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txt_pending_billno.SelectedIndexChanged
        If txt_Cusname.Text = "---SELECT---" Then
            Try
                If rdgst.Checked = False And rdnormal.Checked = False Then
                    MsgBox("Please select the type of Bill")
                Else

                    If rdgst.Checked = True Then
                        con_db()
                        str = ""
                        str = "select Customer_Name,Bill_Amount,Received_Amount from Bill_Table where Mode='CREDIT' and Status='PENDING' and Bill_No=" & txt_pending_billno.SelectedItem & ""
                        cmd = New OleDbCommand(str, con)
                        dr = cmd.ExecuteReader
                        dr.Read()

                        txt_Cusname.Text = dr("Customer_Name").ToString()
                        txt_bill_amt.Text = dr("Bill_Amount").ToString()
                        txt_recv_Amt.Text = dr("Received_Amount").ToString()
                        dr.Close()
                        discon_db()
                    ElseIf rdnormal.Checked = True Then
                        con_db()
                        str = ""
                        str = "select Customer_Name,Bill_Amount,Received_Amount from Normal_Bill_Table where Mode='CREDIT' and Status='PENDING' and Bill_No=" & txt_pending_billno.SelectedItem & ""
                        cmd = New OleDbCommand(str, con)
                        dr = cmd.ExecuteReader
                        dr.Read()

                        txt_Cusname.Text = dr("Customer_Name").ToString()
                        txt_bill_amt.Text = dr("Bill_Amount").ToString()
                        txt_recv_Amt.Text = dr("Received_Amount").ToString()

                        dr.Close()
                        discon_db()
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                con.Dispose()
            End Try
        End If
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

    Private Sub txt_paid_Amt_LostFocus(sender As Object, e As EventArgs) Handles txt_paid_Amt.LostFocus
        Try
            txt_balamt.Text = Val(txt_bill_amt.Text) - (Val(txt_recv_Amt.Text) + Val(txt_paid_Amt.Text))
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_casgh_paid_Click(sender As Object, e As EventArgs) Handles btn_casgh_paid.Click
        Try
            If rdgst.Checked = False And rdnormal.Checked = False Then
                MsgBox("Please Select the Gst Or Normal Bill")
            ElseIf txt_pending_billno.Text = "---SELECT---" Then
                MsgBox("Please Select the Bill No.")
            ElseIf txt_paid_Amt.Text = "0" Or txt_paid_Amt.Text = "" Then
                MsgBox("Please Enter the Paid Amount")
            Else
                If rdnormal.Checked = True Then
                    Dim tot As Double
                    tot = Val(txt_recv_Amt.Text) + Val(txt_paid_Amt.Text)
                    Dim dt As DateTime
                    dt = Convert.ToDateTime(txt_date.Text)
                    con_db()
                    str = ""
                    str = "select * from [CustomerPayment] where [Payment_No]=" & txt_billno.Text & ""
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
                        con_db()
                        str = ""
                        str = "insert into [CustomerPayment] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "'," & txt_pending_billno.SelectedItem & ",'" & txt_Cusname.Text & "'," & txt_bill_amt.Text & "," & txt_paid_Amt.Text & "," & txt_balamt.Text & ")"
                        cmd = New OleDbCommand(str, con)
                        cmd.ExecuteNonQuery()
                        If Val(txt_balamt.Text) = 0 Then
                            str = ""
                            str = "update [Normal_Bill_Table] set [Status]='CLOSE',[Received_Amount]=" & tot & ",[Balance_Amount]=" & txt_balamt.Text & " where Bill_No=" & txt_pending_billno.SelectedItem & ""
                            cmd = New OleDbCommand(str, con)
                            cmd.ExecuteNonQuery()
                        Else
                            str = ""
                            str = "update [Normal_Bill_Table] set [Received_Amount]=" & tot & ",[Balance_Amount]=" & txt_balamt.Text & " where Bill_No=" & txt_pending_billno.SelectedItem & ""
                            cmd = New OleDbCommand(str, con)
                            cmd.ExecuteNonQuery()
                        End If
                        discon_db()
                        MsgBox("SAVED")
                    End If
                ElseIf rdgst.Checked = True Then
                    Dim tot As Double
                    tot = Val(txt_recv_Amt.Text) + Val(txt_paid_Amt.Text)
                    Dim dt As DateTime
                    dt = Convert.ToDateTime(txt_date.Text)
                    con_db()
                    str = ""
                    str = "select * from [GSTCustomerPayment] where [Payment_No]=" & txt_billno.Text & ""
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
                        con_db()
                        str = ""
                        str = "insert into [GSTCustomerPayment] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "'," & txt_pending_billno.SelectedItem & ",'" & txt_Cusname.Text & "'," & txt_bill_amt.Text & "," & txt_paid_Amt.Text & "," & txt_balamt.Text & ")"
                        cmd = New OleDbCommand(str, con)
                        cmd.ExecuteNonQuery()
                        If Val(txt_balamt.Text) = 0 Then
                            str = ""
                            str = "update [Bill_Table] set [Status]='CLOSE',[Received_Amount]=" & tot & ",[Balance_Amount]=" & txt_balamt.Text & " where Bill_No=" & txt_pending_billno.SelectedItem & ""
                            cmd = New OleDbCommand(str, con)
                            cmd.ExecuteNonQuery()
                        Else
                            str = ""
                            str = "update [Bill_Table] set [Received_Amount]=" & tot & ",[Balance_Amount]=" & txt_balamt.Text & " where Bill_No=" & txt_pending_billno.SelectedItem & ""
                            cmd = New OleDbCommand(str, con)
                            cmd.ExecuteNonQuery()
                        End If
                        discon_db()
                        MsgBox("SAVED")
                    End If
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
            txt_pending_billno.Items.Clear()
            txt_Cusname.Items.Clear()
            rdgst.Checked = False
            rdnormal.Checked = False
            txt_billno.Text = ""
        Catch ex As Exception

            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Close()

    End Sub

    Private Sub rdgst_CheckedChanged(sender As Object, e As EventArgs) Handles rdgst.CheckedChanged
        Try
            txt_billno.Text = Convert.ToString(autono("Payment_No", "GSTCustomerPayment"))
            loadBillNo("Bill_Table")
            loadName("Bill_Table")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub rdnormal_CheckedChanged(sender As Object, e As EventArgs) Handles rdnormal.CheckedChanged
        Try
            txt_billno.Text = Convert.ToString(autono("Payment_No", "CustomerPayment"))
            loadBillNo("Normal_Bill_Table")
            loadName("Normal_Bill_Table")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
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

    Private Sub txt_pending_billno_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_pending_billno.KeyPress
        Try
            NoCharacters(e)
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

    Private Sub txt_Cusname_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txt_Cusname.SelectedIndexChanged
        If txt_pending_billno.Text = "---SELECT---" Then
            Try
                If rdgst.Checked = False And rdnormal.Checked = False Then
                    MsgBox("Please select the type of Bill")
                Else

                    If rdgst.Checked = True Then
                        con_db()
                        str = ""
                        str = "select Bill_No,Bill_Amount,Received_Amount from Bill_Table where Mode='CREDIT' and Status='PENDING' and Customer_Name='" & txt_Cusname.Text & "' order by Bill_No asc"
                        cmd = New OleDbCommand(str, con)
                        dr = cmd.ExecuteReader
                        dr.Read()
                        txt_pending_billno.Text = Convert.ToString(dr("Bill_No"))
                        txt_bill_amt.Text = dr("Bill_Amount").ToString()
                        txt_recv_Amt.Text = dr("Received_Amount").ToString()
                        dr.Close()
                        discon_db()
                    ElseIf rdnormal.Checked = True Then
                        con_db()
                        str = ""
                        str = "select Bill_No,Bill_Amount,Received_Amount from Normal_Bill_Table where Mode='CREDIT' and Status='PENDING' and Customer_Name='" & txt_Cusname.Text & "' order by Bill_No asc"
                        cmd = New OleDbCommand(str, con)
                        dr = cmd.ExecuteReader
                        dr.Read()
                        txt_pending_billno.Text = Convert.ToString(dr("Bill_No"))
                        txt_bill_amt.Text = dr("Bill_Amount").ToString()
                        txt_recv_Amt.Text = dr("Received_Amount").ToString()

                        dr.Close()
                        discon_db()
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                con.Dispose()
            End Try
        End If
    End Sub
End Class