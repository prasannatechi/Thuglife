Imports System.Data
Imports System.Data.OleDb

Public Class frmVendorCreditList
    Dim str As String
    Dim paymentNo, billno As Double

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Public Sub loadName()
        Try
            con_db()
            str = ""
            str = "select distinct(Vendor_Name) from Invoice_Table where [Mode]='CREDIT' and [Status]='PENDING' order by [Vendor_Name] asc"
            cmd = New OleDbCommand(str, con)
            dr = cmd.ExecuteReader
            txt_Cusname.Items.Clear()
            While dr.Read()
                txt_Cusname.Items.Add(dr("Vendor_Name").ToString())
            End While
            dr.Close()
            discon_db()
            txt_Cusname.Text = "---SELECT---"
        Catch ex As Exception
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Close()
    End Sub

    Private Sub btn_View_Click(sender As Object, e As EventArgs) Handles btn_View.Click
        Try
            Dim st As String
            Dim creds As New DataSet
            con_db()
            st = ""
            st = "select [Inv_No] as [InvNo],[Inv_Date] as [Date],[Vendor_Name] as [VendorName],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Invoice_Table] where [Vendor_Name]='" & txt_Cusname.SelectedItem & "' and [Status]='PENDING' order by [Inv_Date] asc"
            da = New OleDbDataAdapter(st, con)
            creds.Clear()
            creds.Clear()
            da.Fill(creds, "Invoice_Table")
            DataGridView1.DataSource = creds.Tables(0).DefaultView
            discon_db()
            Dim totamt, totpaid, totbal As Double
            totamt = 0
            totbal = 0
            totpaid = 0
            For i = 0 To DataGridView1.Rows.Count - 1
                totamt = totamt + Convert.ToDouble(DataGridView1.Rows(i).Cells(3).Value)
                totamt = Math.Round(totamt, 2)
                totpaid = totpaid + Convert.ToDouble(DataGridView1.Rows(i).Cells(4).Value)
                totpaid = Math.Round(totpaid, 2)
                totbal = totbal + Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                totbal = Math.Round(totbal, 2)
            Next i
            txt_bill_amt.Text = Convert.ToString(totamt)
            txt_recv_amt.Text = Convert.ToString(totpaid)
            txt_bal_amt.Text = Convert.ToString(totbal)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim st As String
            Dim creds1 As New DataSet
            con_db()
            st = ""
            st = "select [Inv_No] as [InvNo],[Inv_Date] as [Date],[Vendor_Name] as [VendorName],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Invoice_Table] where [Status]='PENDING' order by [Vendor_Name] asc, [Inv_Date] asc"
            da = New OleDbDataAdapter(st, con)
            creds1.Clear()
            creds1.Clear()
            da.Fill(creds1, "Bill_Table")
            DataGridView1.DataSource = creds1.Tables(0).DefaultView
            discon_db()
            Dim totamt, totpaid, totbal As Double
            totamt = 0
            totbal = 0
            totpaid = 0
            For i = 0 To DataGridView1.Rows.Count - 1
                totamt = totamt + Convert.ToDouble(DataGridView1.Rows(i).Cells(3).Value)
                totamt = Math.Round(totamt, 2)
                totpaid = totpaid + Convert.ToDouble(DataGridView1.Rows(i).Cells(4).Value)
                totpaid = Math.Round(totpaid, 2)
                totbal = totbal + Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                totbal = Math.Round(totbal, 2)
            Next i
            txt_bill_amt.Text = Convert.ToString(totamt)
            txt_recv_amt.Text = Convert.ToString(totpaid)
            txt_bal_amt.Text = Convert.ToString(totbal)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub frmCustomerCreditList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadName()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim st As String
            Dim creds2 As New DataSet
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
                        dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            con_db()
            st = ""
            st = "select [Inv_No] as [InvNo],[Inv_Date] as [Date],[Vendor_Name] as [VendorName],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Invoice_Table] where [Status]='PENDING' and Inv_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Inv_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Vendor_Name] asc,[Inv_No] asc"
            da = New OleDbDataAdapter(st, con)
            creds2.Clear()
            creds2.Clear()
            da.Fill(creds2, "Bill_Table")
            DataGridView1.DataSource = creds2.Tables(0).DefaultView
            discon_db()
           
            Dim totamt, totpaid, totbal As Double
            totamt = 0
            totbal = 0
            totpaid = 0
            For i = 0 To DataGridView1.Rows.Count - 1
                totamt = totamt + Convert.ToDouble(DataGridView1.Rows(i).Cells(3).Value)
                totamt = Math.Round(totamt, 2)
                totpaid = totpaid + Convert.ToDouble(DataGridView1.Rows(i).Cells(4).Value)
                totpaid = Math.Round(totpaid, 2)
                totbal = totbal + Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                totbal = Math.Round(totbal, 2)
            Next i
            txt_bill_amt.Text = Convert.ToString(totamt)
            txt_recv_amt.Text = Convert.ToString(totpaid)
            txt_bal_amt.Text = Convert.ToString(totbal)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
End Class