Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Imports SetPrinter
Public Class FrmBalanceSheet

    Dim st As String
    Dim com As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim invwt, invamt, gstwt, gstamt, norwt, noramt, invtax, gsttax, nordisc, creret As String
    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            invwt = "0"
            invamt = "0"
            gstwt = "0"
            gstamt = "0"
            norwt = "0"
            noramt = "0"
            invtax = "0"
            gsttax = "0"
            nordisc = "0"
            creret = "0"
            txtCreditReturn.Text = "0"
            salaryExpenses.Text = "0"
            directExpenses.Text = "0"
            indirectExpenses.Text = "0"
            otherExpenses.Text = "0"
            invenTotalAmount.Text = "0"
            GSTTotalAmount.Text = "0"
            normalTotalAmount.Text = "0"
            totalExpenses.Text = "0"
            totalSales.Text = "0"
            txtManualSales.Text = "0"
            txtProfit.Text = "0"
            txtProfitPer.Text = "0"
            expenseReturn.Text = "0"
            txtProfitOther.Text = "0"
            txtProfitOtherPer.Text = "0"
            txtLoss.Text = "0"
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()


            con_db()
            st = ""
            st = "SELECT SUM(Amount) FROM [Expenses] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='SALARY WAGES'"
            com = New OleDbCommand(st, con)
            salaryExpenses.Text = Convert.ToString(com.ExecuteScalar())
            st = ""
            st = "SELECT SUM(Amount) FROM [Expenses] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='DIRECT EXPENSES'"
            com = New OleDbCommand(st, con)
            directExpenses.Text = Convert.ToString(com.ExecuteScalar())
            st = ""
            st = "SELECT SUM(Amount) FROM [Expenses] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='INDIRECT EXPENSES'"
            com = New OleDbCommand(st, con)
            indirectExpenses.Text = Convert.ToString(com.ExecuteScalar())
            st = ""
            st = "SELECT SUM(Amount) FROM [Expenses] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='OTHER EXPENSES'"
            com = New OleDbCommand(st, con)
            otherExpenses.Text = Convert.ToString(com.ExecuteScalar())
            st = ""
            st = "SELECT SUM(Amount) FROM [Expenses] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='CREDIT RETURN'"
            com = New OleDbCommand(st, con)
            txtCreditReturn.Text = Convert.ToString(com.ExecuteScalar())
            totalExpenses.Text = Val(salaryExpenses.Text) + Val(directExpenses.Text) + Val(indirectExpenses.Text) + Val(otherExpenses.Text) + Val(txtCreditReturn.Text)
            st = ""
            st = "select sum(Bill_Amount) as Amount from [Invoice_Table] where Inv_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Inv_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            com = New OleDbCommand(st, con)
            invenTotalAmount.Text = Convert.ToString(com.ExecuteScalar())
            st = ""
            st = "select sum(Bill_Amount) from [Bill_Table] where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            com = New OleDbCommand(st, con)
            GSTTotalAmount.Text = Convert.ToString(com.ExecuteScalar())
            st = ""
            st = "select sum(Bill_Amount) from [Normal_Bill_Table] where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            com = New OleDbCommand(st, con)
            normalTotalAmount.Text = Convert.ToString(com.ExecuteScalar())
            st = ""
            st = "select sum(ManualTotal) from [DailyAccounts] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            com = New OleDbCommand(st, con)
            txtManualSales.Text = Convert.ToString(com.ExecuteScalar())
            st = ""
            st = "SELECT SUM(Amount) FROM [ExpenseReturn] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            com = New OleDbCommand(st, con)
            expenseReturn.Text = Convert.ToString(com.ExecuteScalar())

            totalSales.Text = Val(GSTTotalAmount.Text) + Val(normalTotalAmount.Text) + Val(txtManualSales.Text)
            Dim totinc, totexp, tototherex As Double
            totinc = Convert.ToDouble(Val(totalSales.Text) + Val(expenseReturn.Text))
            totexp = Convert.ToDouble(totalExpenses.Text) + Convert.ToDouble(invenTotalAmount.Text)
            If totexp > totinc Then
                txtLoss.Text = totexp - totinc
            Else
                txtLoss.Text = "0"
            End If
            txtProfit.Text = Convert.ToString(totinc - totexp)
            txtProfitPer.Text = Convert.ToString(Math.Round((totinc / totexp) * 100, 2))
            tototherex = Convert.ToDouble(Val(totalExpenses.Text) - Val(otherExpenses.Text))
            txtProfitOther.Text = Convert.ToString(totinc - tototherex)
            txtProfitOtherPer.Text = Convert.ToString(Math.Round((totinc / tototherex) * 100, 2))

            'If (Val(txtManualSales.Text) > Val(invenTotalAmount.Text)) Then
            '    txtProfit.Text = Val(txtManualSales.Text) - Val(invenTotalAmount.Text)
            '    txtProfitPer.Text = "0"
            'ElseIf (Val(txtManualSales.Text) < Val(invenTotalAmount.Text)) Then
            '    txtProfitPer.Text = Val(invenTotalAmount.Text) - Val(txtManualSales.Text)
            '    txtProfit.Text = "0"
            'ElseIf (Val(txtManualSales.Text) = Val(invenTotalAmount.Text)) Then
            '    txtProfit.Text = "0"
            '    txtProfitPer.Text = "0"
            'End If
            If expenseReturn.Text = "" Then
                expenseReturn.Text = "0"
            End If
            If salaryExpenses.Text = "" Then
                salaryExpenses.Text = "0"
            End If
            If directExpenses.Text = "" Then
                directExpenses.Text = "0"
            End If
            If indirectExpenses.Text = "" Then
                indirectExpenses.Text = "0"
            End If
            If otherExpenses.Text = "" Then
                otherExpenses.Text = "0"
            End If
            If totalExpenses.Text = "" Then
                totalExpenses.Text = "0"
            End If
            If invenTotalAmount.Text = "" Then
                invenTotalAmount.Text = "0"
            End If
            If GSTTotalAmount.Text = "" Then
                GSTTotalAmount.Text = "0"
            End If
            If normalTotalAmount.Text = "" Then
                normalTotalAmount.Text = "0"
            End If
            If totalSales.Text = "" Then
                totalSales.Text = "0"
            End If
            If txtManualSales.Text = "" Then
                txtManualSales.Text = "0"
            End If
            If txtProfit.Text = "" Then
                txtProfit.Text = "0"
            End If
            If txtProfitPer.Text = "" Then
                txtProfitPer.Text = "0"
            End If
            If txtCreditReturn.Text = "" Then
                txtCreditReturn.Text = "0"
            End If
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()
    End Sub
    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub FrmBalanceSheet_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            Dim badaa As New OleDbDataAdapter
            Dim badss As New DataSet
            'Dim rtbill As New rptBalanceSheet
            con_db()
            st = ""
            st = "delete from [BalanceSheet]"
            cmd = New OleDbCommand(st, con)
            cmd.ExecuteNonQuery()
            st = ""
            st = "insert into [BalanceSheet] values(" & salaryExpenses.Text & "," & directExpenses.Text & "," & indirectExpenses.Text & "," & otherExpenses.Text & "," & totalExpenses.Text & "," & GSTTotalAmount.Text & "," & normalTotalAmount.Text & "," & totalSales.Text & "," & txtManualSales.Text & "," & txtProfit.Text & "," & txtProfitPer.Text & "," & txtProfitOther.Text & "," & txtProfitOtherPer.Text & "," & expenseReturn.Text & "," & txtLoss.Text & "," & invenTotalAmount.Text & "," & txtCreditReturn.Text & ")"
            cmd = New OleDbCommand(st, con)
            cmd.ExecuteNonQuery()
            'PrinterNative.SetDefaultPrinter("EPSON M205 Series")
            str = "select * from [BalanceSheet]"
            badaa = New OleDbDataAdapter(str, con)
            badss.Clear()
            badaa.Fill(badss, "BalanceSheet")
            'rtbill.Database.Tables(0).SetDataSource(badss)
            'rtbill.PrintToPrinter(1, True, 0, 0)
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
End Class