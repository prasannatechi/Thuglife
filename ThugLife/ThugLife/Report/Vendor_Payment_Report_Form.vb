Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Imports SetPrinter
Public Class Vendor_Payment_Report_Form

    Dim st, st1, st2 As String
    Dim da, da1, da2, da3 As New OleDbDataAdapter
    Dim ds, ds1, ds2, ds3 As New DataSet
    Dim stockds As New DataSet
    Dim bill As New VendorPayment_Report

    Private Sub btn_view_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view.Click

        Try
            If txt_Bill_No.Text = "---SELECT---" Then
                MsgBox("Please Select the Invoice No.")
            Else
                con_db()
                st = ""
                st = "select * from [Invoice_Table] where [Inv_No]=" & txt_Bill_No.SelectedItem & ""
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader
                txt_customer.Text = ""
                txt_bill_amt.Text = ""
                txt_recv_amt.Text = ""
                txt_bal_amt.Text = ""
                If (dr.Read()) Then
                    txt_customer.Text = dr("Vendor_Name")
                    txt_bill_amt.Text = dr("Bill_Amount")
                    txt_recv_amt.Text = dr("Received_Amount")
                    txt_bal_amt.Text = dr("Balance_Amount")
                End If
                dr.Close()
                st = ""
                st = "select [Payment_No] as [PaymentNo],[Payment_Date] as [Date],[Paid_Amount] as [Amount],[PaymentMode],[CheckedBy] from [VendorPayment] where [Inv_No]=" & txt_Bill_No.SelectedItem & ""
                da = New OleDbDataAdapter(st, con)
                stockds.Clear()
                da.Fill(stockds, "VendorPayment")
                DataGridView2.DataSource = stockds.Tables(0).DefaultView
                discon_db()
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
            con_db()
            st1 = ""
            st1 = "select [Payment_No],[Payment_Date],[Paid_Amount],[Inv_No],[Bill_Amount],[Customer_Name] from [VendorPayment] where [Inv_No]=" & txt_Bill_No.SelectedItem & ""
            da2 = New OleDbDataAdapter(st1, con)
            ds2.Clear()
            da2.Fill(ds2, "VendorPayment")
            Bill.Database.Tables(0).SetDataSource(ds2)
            Bill.PrintToPrinter(1, True, 0, 0)
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub



    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()
    End Sub

    Private Sub Stock_Report_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Dim st As String
            con_db()
            st = "select [Inv_No] from [Invoice_Table] where [Mode]='CREDIT'"
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader
            While (dr.Read())
                txt_Bill_No.Items.Add(dr("Inv_No"))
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

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        Try
            Dim stt, sts As String
            Dim bamt, recvamt, balamt As Double
            bamt = Val(txt_bill_amt.Text) - Val(txtDiscount.Text)
            recvamt = Val(txt_recv_amt.Text)
            balamt = bamt - recvamt
            If balamt = 0 Then
                sts = "FINISHED"
            Else
                sts = "PENDING"
            End If
            con_db()
            stt = ""
            stt = "update [Invoice_Table] set [Bill_Amount]=" & bamt & ",[Balance_Amount]=" & balamt & ",[Status]='" & sts & "' where [Inv_No]=" & txt_Bill_No.SelectedItem & ""
            cmd = New OleDbCommand(stt, con)
            cmd.ExecuteNonQuery()
            con.Close()

            txtDiscount.Text = "0"
            con_db()
            st = ""
            st = "select * from [Invoice_Table] where [Inv_No]=" & txt_Bill_No.SelectedItem & ""
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader
            txt_customer.Text = ""
            txt_bill_amt.Text = ""
            txt_recv_amt.Text = ""
            txt_bal_amt.Text = ""
            If (dr.Read()) Then
                txt_customer.Text = dr("Vendor_Name")
                txt_bill_amt.Text = dr("Bill_Amount")
                txt_recv_amt.Text = dr("Received_Amount")
                txt_bal_amt.Text = dr("Balance_Amount")
            End If
            dr.Close()
            st = ""
            st = "select [Payment_No] as [PaymentNo],[Payment_Date] as [Date],[Paid_Amount] as [Amount] from [VendorPayment] where [Inv_No]=" & txt_Bill_No.SelectedItem & ""
            da = New OleDbDataAdapter(st, con)
            stockds.Clear()
            da.Fill(stockds, "VendorPayment")
            DataGridView2.DataSource = stockds.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_Bill_No_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_Bill_No.KeyPress
        Try
            NoCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_Bill_No_SelectedIndexChanged(sender As Object, e As EventArgs) Handles txt_Bill_No.SelectedIndexChanged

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
End Class