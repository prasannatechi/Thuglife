Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument

Public Class PrintPreviewPage
    Dim st As String
    Dim com As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim tot As Double
    Dim salbill As New Sales_Report_Letter
    Dim srds As New DataSet

    Private Sub btn_View_Click(sender As Object, e As EventArgs) Handles btn_View.Click
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            Dim srds1 As New DataSet
            con_db()
            st = ""
            st = "select * from [Monthly_Sales_Table] where FromDate >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and FromDate <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
            ' st = "select * from [Monthly_Sales_Table]"
            da = New OleDbDataAdapter(st, con)
            srds1.Clear()
            da.Fill(srds1, "Monthly_Sales_Table")
            salbill.Database.Tables(0).SetDataSource(srds1)

            salbill.SetParameterValue("From_Date", DateTimePicker1.Value)
            salbill.SetParameterValue("To_Date", DateTimePicker2.Value)
            CrystalReportViewer1.ReportSource = salbill
            ' salbill.PrintToPrinter(1, True, 0, 0)
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

   
  
End Class