Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Imports SetPrinter
Public Class FrmDailyAccountsReport

    Dim st As String
    Dim com As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
                        dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()
            con_db()
            st = ""
            st = "select [Date],[OpeningBalance],[CashOwner],[GSTCashSales],[GSTCardSales],[GSTCreditSales],[NormalCashSales],[NormalCardSales],[NormalCreditSales],[TotalSales],[CustomerPayment],[TotalInward],[CashToOwner],[CashPurchase],[Expenses],[VendorPayment],[BankTransaction],[CreditTransaction],[TotalOutward],[ClosingBalance],[SalesReturn],[MarginAmount],[MarginPer],[CreditReturn] from DailyAccounts where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "DailyAccounts")
            DataGridView1.DataSource = ds.Tables(0).DefaultView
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
End Class