Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument

Public Class Total_Month_Report

    Dim st As String
    Dim cmd, cmd2 As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim dr As OleDbDataReader

    Dim ds As New DataSet
    Dim tot As Double
    Dim bill As New Sales_Report_Letter
    Dim srds As New DataSet
    Private Sub btn_print_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btn_View_Click(sender As Object, e As EventArgs) Handles btn_View.Click
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()
            Dim amt As Double


            Dim srds1 As New DataSet
            con_db()
            st = ""
            st = "select sum(Bill_Amount) from [Normal_Bill_Table] where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            cmd = New OleDbCommand(st, con)
            txt_month_sales.Text = cmd.ExecuteScalar


            'srds1.Clear()
            'da.Fill(srds1, "Normal_Bill_Table")
            'bill.Database.Tables(0).SetDataSource(srds1)
            'CrystalReportViewer1.ReportSource = srds1
            ''bill.SetParameterValue("FromDate", DateTimePicker1.Value)
            ''Bill.SetParameterValue("ToDate", DateTimePicker2.Value)
            ''Bill.PrintToPrinter(1, True, 0, 0)

            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_Save_Click(sender As Object, e As EventArgs) Handles btn_Save.Click
        Dim dt, dtt As New DateTime
        dt = Convert.ToDateTime(DateTimePicker1.Value)
        dtt = Convert.ToDateTime(DateTimePicker2.Value)
        Dim st1, st2, st3 As String
        Dim dt1 As New DateTime
        Dim dt2 As New DateTime
        dt1 = Me.DateTimePicker1.Value.ToString()
        dt2 = Me.DateTimePicker2.Value.ToString()
        con_db()
        st1 = ""
        st1 = "select * from [Monthly_Sales_Table] where [FromDate]='" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and [ToDate]='" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
        cmd = New OleDbCommand(st1, con)
        Dim cdr As OleDbDataReader
        cdr = cmd.ExecuteReader()
        cdr.Read()
        If cdr.HasRows = True Then
            MsgBox("Already Exist")
        Else
            cdr.Close()
            st2 = ""
            st2 = "insert into [Monthly_Sales_Table] values('" & dt.ToString("MM/dd/yyyy") & "','" & dtt.ToString("MM/dd/yyyy") & "'," & txt_month_sales.Text & ")"
            cmd2 = New OleDbCommand(st2, con)
            cmd2.ExecuteNonQuery()
            MsgBox("Month Sales are Saved")
            DataGridView1.Visible = True
            ' con_db()
            st3 = ""
            st3 = "select * from [Monthly_Sales_Table]"
            da = New OleDbDataAdapter(st3, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            '   discon_db()
        End If
       
        txt_month_sales.Text = ""
        discon_db()
    End Sub

    '    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '        Try
    '            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
    '            Dim dt1 As New DateTime
    '            Dim dt2 As New DateTime
    '            dt1 = Me.DateTimePicker1.Value.ToString()
    '            dt2 = Me.DateTimePicker2.Value.ToString()

    '            Dim srds1 As New DataSet
    '            con_db()
    '            st = ""
    '            st = "select sum(Month_Sales_Amount) from [Monthly_Sales_Table] where FromDate >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and ToDate <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
    '            da = New OleDbDataAdapter(st, con)
    '            srds1.Clear()
    '            da.Fill(srds1, "Monthly_Sales_Table")
    '            bill.Database.Tables(0).SetDataSource(srds1)
    '            bill.SetParameterValue("FromDate", DateTimePicker1.Value)
    '            bill.SetParameterValue("ToDate", DateTimePicker2.Value)
    '            CrystalReportViewer1.ReportSource = bill
    '            'Bill.PrintToPrinter(1, True, 0, 0)
    '            con.Close()
    '        Catch ex As Exception
    '            MsgBox(ex.Message)
    '        Finally
    '            con.Dispose()
    '        End Try
    '    End Sub
End Class