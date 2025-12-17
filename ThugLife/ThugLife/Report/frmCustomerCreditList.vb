Imports System.Data
Imports System.Data.OleDb

Public Class frmCustomerCreditList
    Dim str As String
    Dim paymentNo, billno As Double

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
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

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Me.Close()
    End Sub

    Private Sub rdgst_CheckedChanged(sender As Object, e As EventArgs) Handles rdgst.CheckedChanged
        Try
            loadName("Bill_Table")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub rdnormal_CheckedChanged(sender As Object, e As EventArgs) Handles rdnormal.CheckedChanged
        Try
            loadName("Normal_Bill_Table")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_View_Click(sender As Object, e As EventArgs) Handles btn_View.Click
        Try
            Dim st As String
            Dim creds As New DataSet
            If rdgst.Checked = True Then
                con_db()
                st = ""
                st = "select [Bill_No] as [BillNo],[Bill_Date] as [Date],[Customer_Name] as [Customer],[Mobile],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Bill_Table] where [Customer_Name]='" & txt_Cusname.SelectedItem & "' and [Status]='PENDING' order by [Bill_No] asc"
                da = New OleDbDataAdapter(st, con)
                creds.Clear()
                creds.Clear()
                da.Fill(creds, "Bill_Table")
                DataGridView1.DataSource = creds.Tables(0).DefaultView
                discon_db()
            ElseIf rdnormal.Checked = True Then
                con_db()
                st = ""
                st = "select [Bill_No] as [BillNo],[Bill_Date] as [Date],[Customer_Name] as [Customer],[Mobile],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Normal_Bill_Table] where [Customer_Name]='" & txt_Cusname.SelectedItem & "' and [Status]='PENDING' order by [Bill_No] asc"
                da = New OleDbDataAdapter(st, con)
                creds.Clear()
                creds.Clear()
                da.Fill(creds, "Normal_Bill_Table")
                DataGridView1.DataSource = creds.Tables(0).DefaultView
                discon_db()
            Else
                MsgBox("Select the GST or Normal Bill")
            End If
            Dim totamt, totpaid, totbal As Double
            totamt = 0
            totpaid = 0
            totbal = 0
            For i = 0 To DataGridView1.Rows.Count - 1
                totamt = totamt + Convert.ToDouble(DataGridView1.Rows(i).Cells(4).Value)
                totamt = Math.Round(totamt, 2)
                totpaid = totpaid + Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                totpaid = Math.Round(totpaid, 2)
                totbal = totbal + Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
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
            If rdgst.Checked = True Then
                con_db()
                st = ""
                st = "select [Bill_No] as [BillNo],[Bill_Date] as [Date],[Customer_Name] as [Customer],[Mobile],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Bill_Table] where [Status]='PENDING' order by [Customer_Name] asc,[Bill_No] asc"
                da = New OleDbDataAdapter(st, con)
                creds1.Clear()
                creds1.Clear()
                da.Fill(creds1, "Bill_Table")
                DataGridView1.DataSource = creds1.Tables(0).DefaultView
                discon_db()
            ElseIf rdnormal.Checked = True Then
                con_db()
                st = ""
                st = "select [Bill_No] as [BillNo],[Bill_Date] as [Date],[Customer_Name] as [Customer],[Mobile],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Normal_Bill_Table] where [Status]='PENDING' order by [Customer_Name] asc,[Bill_No] asc"
                da = New OleDbDataAdapter(st, con)
                creds1.Clear()
                creds1.Clear()
                da.Fill(creds1, "Normal_Bill_Table")
                DataGridView1.DataSource = creds1.Tables(0).DefaultView
                discon_db()
            Else
                MsgBox("Select the GST or Normal Bill")
            End If
            Dim totamt, totpaid, totbal As Double
            totamt = 0
            totbal = 0
            totpaid = 0
            For i = 0 To DataGridView1.Rows.Count - 1
                totamt = totamt + Convert.ToDouble(DataGridView1.Rows(i).Cells(4).Value)
                totamt = Math.Round(totamt, 2)
                totpaid = totpaid + Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                totpaid = Math.Round(totpaid, 2)
                totbal = totbal + Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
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

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim st As String
            Dim creds2 As New DataSet
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()
            If rdgst.Checked = True Then
                con_db()
                st = ""
                st = "select [Bill_No] as [BillNo],[Bill_Date] as [Date],[Customer_Name] as [Customer],[Mobile],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Bill_Table] where [Status]='PENDING' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Customer_Name] asc,[Bill_No] asc"
                da = New OleDbDataAdapter(st, con)
                creds2.Clear()
                creds2.Clear()
                da.Fill(creds2, "Bill_Table")
                DataGridView1.DataSource = creds2.Tables(0).DefaultView
                discon_db()
            ElseIf rdnormal.Checked = True Then
                con_db()
                st = ""
                st = "select [Bill_No] as [BillNo],[Bill_Date] as [Date],[Customer_Name] as [Customer],[Mobile],[Bill_Amount] as [BillAmount],[Received_Amount] as [ReceivedAmount],[Balance_Amount] as [BalanceAmount] from [Normal_Bill_Table] where [Status]='PENDING' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Customer_Name] asc,[Bill_No] asc"
                da = New OleDbDataAdapter(st, con)
                creds2.Clear()
                creds2.Clear()
                da.Fill(creds2, "Normal_Bill_Table")
                DataGridView1.DataSource = creds2.Tables(0).DefaultView
                discon_db()
            Else
                MsgBox("Select the GST or Normal Bill")
            End If
            Dim totamt, totpaid, totbal As Double
            totamt = 0
            totbal = 0
            totpaid = 0
            For i = 0 To DataGridView1.Rows.Count - 1
                totamt = totamt + Convert.ToDouble(DataGridView1.Rows(i).Cells(4).Value)
                totamt = Math.Round(totamt, 2)
                totpaid = totpaid + Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                totpaid = Math.Round(totpaid, 2)
                totbal = totbal + Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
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