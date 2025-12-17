Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument

Public Class Sales_Return_Report_Form

    Dim st As String
    Dim com As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim tot As Double
    Dim bill As New GSTSalesReturn_Report

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()


            If rdgst.Checked = -False And rdnormal.Checked = False Then
                MsgBox("Please Select the GST Bill or Normal Bill")
            Else
                If rdgst.Checked = True Then
                    tot = 0
                    con_db()
                    st = ""
                    st = "select [Bill_No] as [BillNo],[Return_Date] as [Date],[Reason],[Status],[Amount] from [GSTSales_Return_Table] where Return_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Return_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Return_Date] asc"
                    da = New OleDbDataAdapter(st, con)
                    ds.Clear()
                    da.Fill(ds, "GSTSales_Return_Table")
                    DataGridView1.DataSource = ds.Tables(0).DefaultView
                    For i = 0 To ds.Tables(0).Rows.Count - 1
                        tot = tot + Convert.ToDouble(ds.Tables(0).Rows(i)(4).ToString())
                    Next
                    txt_tot.Text = tot.ToString()
                    con.Close()
                ElseIf rdnormal.Checked = True Then
                    Dim nds As New DataSet
                    tot = 0
                    con_db()
                    st = ""
                    st = "select [Bill_No] as [BillNo],[Return_Date] as [Date],[Reason],[Status],[Amount] from [Sales_Return_Table] where Return_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Return_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Return_Date] asc"
                    da = New OleDbDataAdapter(st, con)
                    nds.Clear()
                    da.Fill(nds, "Sales_Return_Table")
                    DataGridView1.DataSource = nds.Tables(0).DefaultView
                    For i = 0 To nds.Tables(0).Rows.Count - 1
                        tot = tot + Convert.ToDouble(nds.Tables(0).Rows(i)(4).ToString())
                    Next
                    txt_tot.Text = tot.ToString()
                    con.Close()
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
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            If rdgst.Checked = -False And rdnormal.Checked = False Then
                MsgBox("Please Select the GST Bill or Normal Bill")
            Else
                If rdgst.Checked = True Then
                    con_db()
                    st = ""
                    st = "select * from [GSTSales_Return_Table] where Return_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Return_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Return_Date] asc"
                    da = New OleDbDataAdapter(st, con)
                    ds.Clear()
                    da.Fill(ds, "GSTSales_Return_Table")
                    bill.Database.Tables(0).SetDataSource(ds)
                    bill.SetParameterValue("FromDate", DateTimePicker1.Value)
                    bill.SetParameterValue("ToDate", DateTimePicker2.Value)
                    bill.PrintToPrinter(1, True, 0, 0)
                    con.Close()
                ElseIf rdnormal.Checked = True Then
                    Dim bil As New SalesReturn_Report
                    con_db()
                    st = ""
                    st = "select * from [Sales_Return_Table] where Return_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Return_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Return_Date] asc"
                    da = New OleDbDataAdapter(st, con)
                    ds.Clear()
                    da.Fill(ds, "Sales_Return_Table")
                    bil.Database.Tables(0).SetDataSource(ds)
                    bil.SetParameterValue("FromDate", DateTimePicker1.Value)
                    bil.SetParameterValue("ToDate", DateTimePicker2.Value)
                    bil.PrintToPrinter(1, True, 0, 0)
                    con.Close()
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

    Private Sub Sales_Return_Report_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btn_print_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_print.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_View_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_View.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub DateTimePicker1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DateTimePicker1.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub DateTimePicker2_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DateTimePicker2.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub PictureBox3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox3.Click
        Me.Close()
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class