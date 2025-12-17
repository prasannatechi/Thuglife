Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Imports SetPrinter
Public Class DailyAccounts

    Dim st, st1, st2 As String
    Dim da, da1, da2, da3 As New OleDbDataAdapter
    Dim ds, ds1, ds2, ds3 As New DataSet
    Dim stockds As New DataSet

   
    Private Sub txt_opening_LostFocus(sender As Object, e As EventArgs) Handles txt_opening.LostFocus
        Try
            txt_totalinward.Text = Val(txt_opening.Text) + Val(txt_cashfromowner.Text) + Val(txt_totsales.Text) + Val(txt_custpay.Text) + Val(txtManualTotal.Text) + Val(txtCreditReturn.Text)
            txt_total_outward.Text = Val(txt_cash_to_owner.Text) + Val(txt_cashpurchase.Text) + Val(txt_bank.Text) + Val(txt_venpayment.Text) + Val(txt_Credit_Transaction.Text) + Val(txt_expenses.Text) + Val(txtSalesReturn.Text)
            txt_closing.Text = Val(txt_totalinward.Text) - Val(txt_total_outward.Text)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_cashfromowner_LostFocus(sender As Object, e As EventArgs) Handles txt_cashfromowner.LostFocus
        Try
            txt_totalinward.Text = Val(txt_opening.Text) + Val(txt_cashfromowner.Text) + Val(txt_totsales.Text) + Val(txt_custpay.Text) + Val(txtManualTotal.Text) + Val(txtCreditReturn.Text)
            txt_total_outward.Text = Val(txt_cash_to_owner.Text) + Val(txt_cashpurchase.Text) + Val(txt_bank.Text) + Val(txt_venpayment.Text) + Val(txt_Credit_Transaction.Text) + Val(txt_expenses.Text) + Val(txtSalesReturn.Text)
            txt_closing.Text = Val(txt_totalinward.Text) - Val(txt_total_outward.Text)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_cash_to_owner_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_cash_to_owner.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_cash_to_owner_LostFocus(sender As Object, e As EventArgs) Handles txt_cash_to_owner.LostFocus
        Try
            txt_totalinward.Text = Val(txt_opening.Text) + Val(txt_cashfromowner.Text) + Val(txt_totsales.Text) + Val(txt_custpay.Text) + Val(txtManualTotal.Text) + Val(txtCreditReturn.Text)
            txt_total_outward.Text = Val(txt_cash_to_owner.Text) + Val(txt_cashpurchase.Text) + Val(txt_bank.Text) + Val(txt_venpayment.Text) + Val(txt_Credit_Transaction.Text) + Val(txt_expenses.Text) + Val(txtSalesReturn.Text)
            txt_closing.Text = Val(txt_totalinward.Text) - Val(txt_total_outward.Text)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub DailyAccounts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim dt1 As New DateTime
            dt1 = Now.Date
            Dim dt2 As New DateTime
            Dim casinvamt, gstcustpay, cardinvamt, creinvamt, casgstamt, cardgstamt, cregstamt, casnoramt, cardnoramt, crenoramt, metamt, casamt, expamt, custpay, venpay, chitamt, salret, gstsalret, maramt, gstmaramt As String

            Dim trds As New DataSet
            con_db()
            st = ""
            st = "select sum(Bill_Amount) as Bill_Amount from Invoice_Table where Inv_Date = '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Mode='CASH'"
            cmd = New OleDbCommand(st, con)
            casinvamt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Bill_Amount) as Bill_Amount from Invoice_Table where Inv_Date ='" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and (Mode='CARD' or Mode='PAYTM')"
            cmd = New OleDbCommand(st, con)
            cardinvamt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Bill_Amount) as Bill_Amount from Invoice_Table where Inv_Date = '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Mode='CREDIT'"
            cmd = New OleDbCommand(st, con)
            creinvamt = Convert.ToString(cmd.ExecuteScalar())

            st = ""
            st = "select sum(CashAmount) as CashAmount from Bill_Table where Bill_Date = '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            casgstamt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(MarginAmount) as MarginAmount from Bill_Table where Bill_Date = '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            maramt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(MarginAmount) as MarginAmount from Normal_Bill_Table where Bill_Date = '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            gstmaramt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(CardAmount) as CardAmount from Bill_Table where Bill_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            cardgstamt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Bill_Amount) as Bill_Amount from Bill_Table where Bill_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Mode='CREDIT'"
            cmd = New OleDbCommand(st, con)
            cregstamt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(CashAmount) as CashAmount from Normal_Bill_Table where Bill_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            casnoramt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(CardAmount) as CardAmount from Normal_Bill_Table where Bill_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            cardnoramt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Bill_Amount) as Bill_Amount from Normal_Bill_Table where Bill_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Mode='CREDIT'"
            cmd = New OleDbCommand(st, con)
            crenoramt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Amount) as Amount from Expenses where Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' "
            cmd = New OleDbCommand(st, con)
            expamt = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Amount) as Amount from ExpenseReturn where Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' "
            cmd = New OleDbCommand(st, con)
            chitamt = Convert.ToString(cmd.ExecuteScalar())
            st = "select sum(Paid_Amount) as Amount from CustomerPayment where Payment_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' "
            cmd = New OleDbCommand(st, con)
            custpay = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Paid_Amount) as Amount from GSTCustomerPayment where Payment_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' "
            cmd = New OleDbCommand(st, con)
            gstcustpay = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Paid_Amount) as Amount from VendorPayment where Payment_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' "
            cmd = New OleDbCommand(st, con)
            venpay = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Amount) as Amount from Sales_Return_Table where Return_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <>  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            salret = Convert.ToString(cmd.ExecuteScalar())
            st = ""
            st = "select sum(Amount) as Amount from GSTSales_Return_Table where Return_Date =  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <>  '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            gstsalret = Convert.ToString(cmd.ExecuteScalar())
            Dim bdt As New DateTime
            bdt = Now.Date.AddDays(-1)
            Dim openbal As String
            st = ""
            st = "select ClosingBalance from DailyAccounts where Date =  '" & bdt.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            openbal = Convert.ToString(cmd.ExecuteScalar())
            If openbal = "" Then
                openbal = "0"
            End If

            con.Close()
            con.Dispose()
            If maramt = "" Then
                maramt = "0"
            End If
            If gstmaramt = "" Then
                gstmaramt = "0"
            End If
            txt_margin.Text = Val(maramt) + Val(gstmaramt)
            If salret = "" Then
                salret = "0"
            End If
            If gstsalret = "" Then
                gstsalret = "0"
            End If
            txtSalesReturn.Text = Val(salret) + Val(gstsalret)
            If gstcustpay = "" Then
                gstcustpay = "0"
            End If
            If custpay = "" Then
                custpay = "0"
            End If
            If venpay = "" Then
                venpay = "0"
            End If
            If casinvamt = "" Then
                casinvamt = "0"
            End If
            If cardinvamt = "" Then
                cardinvamt = "0"
            End If
            If creinvamt = "" Then
                creinvamt = "0"
            End If
            If casgstamt = "" Then
                casgstamt = "0"
            End If
            If cardgstamt = "" Then
                cardgstamt = "0"
            End If
            If cregstamt = "" Then
                cregstamt = "0"
            End If
            If casnoramt = "" Then
                casnoramt = "0"
            End If
            If cardnoramt = "" Then
                cardnoramt = "0"
            End If
            If crenoramt = "" Then
                crenoramt = "0"
            End If
            If expamt = "" Then
                expamt = "0"
            End If
            If chitamt = "" Then
                chitamt = "0"
            End If
            txt_opening.Text = openbal
            txtCreditReturn.Text = chitamt
            txt_cashsales.Text = casgstamt
            txt_cardsales.Text = cardgstamt
            txt_creditsales.Text = cregstamt
            txt_norcash.Text = casnoramt
            txt_norcard.Text = cardnoramt
            txt_norcredit.Text = crenoramt
            txt_custpay.Text = Val(custpay) + Val(gstcustpay)
            txt_totsales.Text = Val(txt_cashsales.Text) + Val(txt_cardsales.Text) + Val(txt_creditsales.Text) + Val(txt_norcard.Text) + Val(txt_norcash.Text) + Val(txt_norcredit.Text)
            txt_cashpurchase.Text = Val(casinvamt) + Val(cardinvamt) + Val(creinvamt)
            'txt_card_purchase.Text = cardinvamt
            'txt_creditpurchase.Text = creinvamt
            txt_expenses.Text = expamt
            txt_venpayment.Text = venpay
            txt_bank.Text = Val(txt_cardsales.Text) + Val(txt_norcard.Text)
            txt_Credit_Transaction.Text = Val(txt_creditsales.Text) + Val(txt_norcredit.Text)
            txt_totalinward.Text = Val(txt_opening.Text) + Val(txt_cashfromowner.Text) + Val(txt_totsales.Text) + Val(txt_custpay.Text) + Val(txtManualTotal.Text) + Val(txtCreditReturn.Text)
            txt_total_outward.Text = Val(txt_cash_to_owner.Text) + Val(txt_cashpurchase.Text) + Val(txt_bank.Text) + Val(txt_venpayment.Text) + Val(txt_Credit_Transaction.Text) + Val(txt_expenses.Text) + Val(txtSalesReturn.Text)
            txt_closing.Text = Val(txt_totalinward.Text) - Val(txt_total_outward.Text)
            If txt_margin.Text <> 0 Then
                Dim purValue As Double = 0
                Dim marper As Double = 0
                purValue = Val(txt_totsales.Text) - Val(txt_margin.Text)
                marper = (Val(txt_margin.Text) * 100) / purValue
                marper = Math.Round(marper, 2)
                txtMarginper.Text = Convert.ToString(marper)
            Else
                txtMarginper.Text = "0"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Me.Close()

    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized

    End Sub

    Private Sub btn_view_Click(sender As Object, e As EventArgs) Handles btn_view.Click
        Try
            txt_bank.Text = Val(txt_bank.Text)
            Dim ddt As New Date
            ddt = Now.Date
            Dim dst, dst1 As String
            Dim dcom, dcom1 As New OleDbCommand
            Dim ddr As OleDbDataReader
            Dim dt1 As New DateTime
            dt1 = Now.Date

            con_db()
            dst = ""
            dst = "select * from DailyAccounts where [Date]='" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            dcom = New OleDbCommand(dst, con)
            ddr = dcom.ExecuteReader
            ddr.Read()
            If ddr.HasRows = True Then
                ddr.Close()
                dst1 = ""
                dst1 = "update DailyAccounts set [OpeningBalance]=" & txt_opening.Text & ",[CashOwner]=" & txt_cashfromowner.Text & ",[GSTCashSales]=" & txt_cashsales.Text & ",[GSTCardSales]=" & txt_cardsales.Text & ",[GSTCreditSales]=" & txt_creditsales.Text & ",[NormalCashSales]=" & txt_norcash.Text & ",[NormalCardSales]=" & txt_norcard.Text & ",[NormalCreditSales]=" & txt_norcredit.Text & ",[TotalSales]=" & txt_totsales.Text & ",[CustomerPayment]=" & txt_custpay.Text & ",[TotalInward]=" & txt_totalinward.Text & ",[CashToOwner]=" & txt_cash_to_owner.Text & ",[CashPurchase]=" & txt_cashpurchase.Text & ",[Expenses]=" & txt_expenses.Text & ",[VendorPayment]=" & txt_venpayment.Text & ",[BankTransaction]=" & txt_bank.Text & ",[CreditTransaction]=" & txt_Credit_Transaction.Text & ",[TotalOutward]=" & txt_total_outward.Text & ",[ClosingBalance]=" & txt_closing.Text & ",[ManualBillAmount]=" & txt_margin.Text & ",[ManualCard]=" & txtMarginper.Text & ",[ManualTotal]=" & txtManualTotal.Text & ",[SalesReturn]=" & txtSalesReturn.Text & ",[MarginAmount]=" & txt_margin.Text & ",[MarginPer]=" & txtMarginper.Text & ",[CreditReturn]=" & txtCreditReturn.Text & " where Date='" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
                dcom1 = New OleDbCommand(dst1, con)
                dcom1.ExecuteNonQuery()
                MsgBox("UPDATED")
            Else
                ddr.Close()
                dst1 = ""
                dst1 = "insert into  DailyAccounts values('" & ddt.ToString("MM/dd/yyyy") & "'," & txt_opening.Text & "," & txt_cashfromowner.Text & "," & txt_cashsales.Text & "," & txt_cardsales.Text & "," & txt_creditsales.Text & "," & txt_norcash.Text & "," & txt_norcard.Text & "," & txt_norcredit.Text & "," & txt_totsales.Text & "," & txt_custpay.Text & "," & txt_totalinward.Text & "," & txt_cash_to_owner.Text & "," & txt_cashpurchase.Text & "," & txt_expenses.Text & "," & txt_venpayment.Text & "," & txt_bank.Text & "," & txt_Credit_Transaction.Text & "," & txt_total_outward.Text & "," & txt_closing.Text & "," & txt_margin.Text & "," & txtMarginper.Text & "," & txtManualTotal.Text & "," & txtSalesReturn.Text & "," & txt_margin.Text & "," & txtMarginper.Text & "," & txtCreditReturn.Text & ")"
                dcom1 = New OleDbCommand(dst1, con)
                dcom1.ExecuteNonQuery()
                MsgBox("SAVED")
            End If
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub btn_print_Click(sender As Object, e As EventArgs) Handles btn_print.Click
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            Dim ddt As New Date
            ddt = Now.Date
            'Dim rprt As New DailyCashReport
            Dim rpst As String
            Dim rpda As New OleDbDataAdapter
            Dim rpds As New DataSet
            con_db()
            rpst = "select * from DailyAccounts where Date='" & ddt.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            rpda = New OleDbDataAdapter(rpst, con)
            rpds.Clear()
            rpda.Fill(rpds, "DailyAccounts")
            'rprt.Database.Tables(0).SetDataSource(rpds)
            'rprt.PrintToPrinter(1, True, 0, 0)
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    
    Private Sub txt_norcredit_TextChanged(sender As Object, e As EventArgs) Handles txt_norcredit.TextChanged

    End Sub

    Private Sub txt_opening_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_opening.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_cashfromowner_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_cashfromowner.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_manual_amt_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_margin.KeyDown, txtCreditReturn.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_cash_to_owner_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_cash_to_owner.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_opening_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_opening.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_cashfromowner_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_cashfromowner.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_manual_amt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_margin.KeyPress, txtCreditReturn.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtManualCard_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMarginper.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtManualCard_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtMarginper.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

   
End Class