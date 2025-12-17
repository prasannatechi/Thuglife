Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument

Public Class Purchase_Report_Form

    Dim st As String
    Dim com As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim invds As New DataSet
    Dim tot As Double
    Dim bill As New Invoice_Report

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            tot = 0
            con_db()
            st = ""
            st = "select [Inv_No],[Inv_Date],[Vendor_Name],[Bill_Amount] from [Invoice_Table] where Inv_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Inv_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Inv_No] asc"
            da = New OleDbDataAdapter(st, con)
            invds.Clear()
            da.Fill(invds, "Invoice_Table")
            DataGridView1.DataSource = invds.Tables(0).DefaultView
            For i = 0 To invds.Tables(0).Rows.Count - 1
                tot = tot + Convert.ToDouble(invds.Tables(0).Rows(i)(3).ToString())
            Next
            txt_tot.Text = tot.ToString()
            con.Close()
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

            tot = 0
            con_db()
            st = ""
            st = "select [Inv_No],[Inv_Date],[Bill_Amount] from [Invoice_Table] where Inv_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Inv_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by Inv_Date asc"
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "Invoice_Table")
            bill.Database.Tables(0).SetDataSource(ds)
            bill.SetParameterValue("FromDate", DateTimePicker1.Value)
            bill.SetParameterValue("ToDate", DateTimePicker2.Value)
            bill.PrintToPrinter(1, True, 0, 0)
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Purchase_Report_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()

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

    Private Sub DateTimePicker1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles DateTimePicker1.KeyPress
        Try
            NoCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DateTimePicker2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles DateTimePicker2.KeyPress
        Try
            NoCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Convert.ToDateTime(Me.DateTimePicker1.Text).ToShortDateString()
            dt2 = Convert.ToDateTime(Me.DateTimePicker2.Text).ToShortDateString()
            tot = 0
            con_db()
            st = ""
            st = "select [Inv_No] as InvNo,[Inv_Date] as InvDate,[Vendor_Name] as Vendor,[Mode],[Barcode],[Brand_Name],[Product_Name],[Size],[Quantity],[Rate],[Amount],[Total_Amount],[Tax_Per],[Tot_CGST],[Tot_SGST],[Tax_Amount],[Discount],[Net_Amount],[Bill_By] from [Invoice_Bill] where [Inv_No]=" & txt_customercode.Text & ""
            da = New OleDbDataAdapter(st, con)
            ds1.Clear()
            da.Fill(ds1, "Invoice_Bill")
            DataGridView1.DataSource = ds1.Tables(0).DefaultView
            'For i = 0 To ds.Tables(0).Rows.Count - 1
            '    tot = tot + Convert.ToDouble(ds.Tables(0).Rows(i)(17).ToString())
            'Next
            'txt_tot.Text = tot.ToString()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub txt_customercode_TextChanged(sender As Object, e As EventArgs) Handles txt_customercode.TextChanged

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub
End Class