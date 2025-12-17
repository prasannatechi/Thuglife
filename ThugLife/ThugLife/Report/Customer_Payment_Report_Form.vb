Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Imports SetPrinter
Public Class Customer_Payment_Report_Form

    Dim st, st1, st2 As String
    Dim da, da1, da2, da3 As New OleDbDataAdapter
    Dim ds, ds1, ds2, ds3 As New DataSet
    Dim stockds, stockds1 As New DataSet

    Dim bill As New CustomerPayment_Report
    Dim gbill As New GSTCustomerPayment_Report
    

    Private Sub btn_view_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view.Click
        
        Try
            If rdgst.Checked = False And rdnormal.Checked = False Then
                MsgBox("Please Select the GST Bill or Normal Bill")
            ElseIf txt_Bill_No.Text = "---SELECT---" Then
                MsgBox("Please Select the Bill No.")
            Else
                If rdgst.Checked = True Then
                    con_db()
                    st = ""
                    st = "select * from [Bill_Table] where [Bill_No]=" & txt_Bill_No.SelectedItem & ""
                    cmd = New OleDbCommand(st, con)
                    dr = cmd.ExecuteReader
                    txt_customer.Text = ""
                    txt_bill_amt.Text = ""
                    txt_recv_amt.Text = ""
                    txt_bal_amt.Text = ""
                    If (dr.Read()) Then
                        txt_customer.Text = dr("Customer_Name")
                        txt_bill_amt.Text = dr("Bill_Amount")
                        txt_recv_amt.Text = dr("Received_Amount")
                        txt_bal_amt.Text = dr("Balance_Amount")
                    End If
                    dr.Close()
                    st = ""
                    st = "select [Payment_No] as [PaymentNo],[Payment_Date] as [Date],[Paid_Amount] as [Amount] from [GSTCustomerPayment] where [Bill_No]=" & txt_Bill_No.SelectedItem & ""
                    da = New OleDbDataAdapter(st, con)
                    stockds.Clear()
                    stockds1.Clear()
                    da.Fill(stockds, "GSTCustomerPayment")
                    DataGridView2.DataSource = stockds.Tables(0).DefaultView
                    discon_db()
                ElseIf rdnormal.Checked = True Then
                    con_db()
                    st = ""
                    st = "select * from [Normal_Bill_Table] where [Bill_No]=" & txt_Bill_No.SelectedItem & ""
                    cmd = New OleDbCommand(st, con)
                    dr = cmd.ExecuteReader
                    txt_customer.Text = ""
                    txt_bill_amt.Text = ""
                    txt_recv_amt.Text = ""
                    txt_bal_amt.Text = ""
                    If (dr.Read()) Then
                        txt_customer.Text = dr("Customer_Name")
                        txt_bill_amt.Text = dr("Bill_Amount")
                        txt_recv_amt.Text = dr("Received_Amount")
                        txt_bal_amt.Text = dr("Balance_Amount")
                    End If
                    dr.Close()
                    st = ""
                    st = "select [Payment_No] as [PaymentNo],[Payment_Date] as [Date],[Paid_Amount] as [Amount] from [CustomerPayment] where [Bill_No]=" & txt_Bill_No.SelectedItem & ""
                    da = New OleDbDataAdapter(st, con)
                    stockds1.Clear()
                    stockds.Clear()
                    da.Fill(stockds1, "CustomerPayment")
                    DataGridView2.DataSource = stockds1.Tables(0).DefaultView
                    discon_db()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try

    End Sub

    Private Sub btn_print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print.Click
        
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            If rdgst.Checked = False And rdnormal.Checked = False Then
                MsgBox("Please Select the GST Bill or Normal Bill")
            ElseIf txt_Bill_No.Text = "---SELECT---" Then
                MsgBox("Please Select the Bill No.")
            Else
                If rdgst.Checked = True Then
                    con_db()
                    st1 = ""
                    st1 = "select [Payment_No],[Payment_Date],[Paid_Amount],[Bill_No],[Bill_Amount],[Customer_Name] from [GSTCustomerPayment] where [Bill_No]=" & txt_Bill_No.SelectedItem & ""
                    da2 = New OleDbDataAdapter(st1, con)
                    ds2.Clear()
                    da2.Fill(ds2, "GSTCustomerPayment")
                    gbill.Database.Tables(0).SetDataSource(ds2)
                    gbill.PrintToPrinter(1, True, 0, 0)
                    discon_db()
                ElseIf rdnormal.Checked = True Then
                    con_db()
                    st1 = ""
                    st1 = "select [Payment_No],[Payment_Date],[Paid_Amount],[Bill_No],[Bill_Amount],[Customer_Name] from [CustomerPayment] where [Bill_No]=" & txt_Bill_No.SelectedItem & ""
                    da2 = New OleDbDataAdapter(st1, con)
                    stockds1.Clear()
                    stockds.Clear()
                    da2.Fill(stockds1, "CustomerPayment")
                    bill.Database.Tables(0).SetDataSource(stockds1)
                    bill.PrintToPrinter(1, True, 0, 0)
                    discon_db()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()
    End Sub

    Public Sub loadbillno()
        Try
            Dim st As String
            con_db()
            st = "select [Bill_No] from [Normal_Bill_Table] where [Mode]='CREDIT'"
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader
            txt_Bill_No.Items.Clear()
            While (dr.Read())
                txt_Bill_No.Items.Add(dr("Bill_No"))
            End While
            dr.Close()
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub
    Public Sub gstloadbillno()
        Try
            Dim st As String
            con_db()
            st = "select [Bill_No] from [Bill_Table] where [Mode]='CREDIT'"
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader
            txt_Bill_No.Items.Clear()
            While (dr.Read())
                txt_Bill_No.Items.Add(dr("Bill_No"))
            End While
            dr.Close()
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub
    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized

    End Sub

    Private Sub rdgst_CheckedChanged(sender As Object, e As EventArgs) Handles rdgst.CheckedChanged
        gstloadbillno()
        txt_Bill_No.Text = ""
        txt_Bill_No.Text = "---SELECT---"
    End Sub

    Private Sub rdnormal_CheckedChanged(sender As Object, e As EventArgs) Handles rdnormal.CheckedChanged
        loadbillno()
        txt_Bill_No.Text = ""
        txt_Bill_No.Text = "---SELECT---"
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Close()
    End Sub

    Private Sub txt_Bill_No_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_Bill_No.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_Bill_No_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_Bill_No.KeyPress
        Try
            NoCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click

    End Sub
End Class