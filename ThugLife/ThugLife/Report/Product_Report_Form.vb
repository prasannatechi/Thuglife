Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Public Class Product_Report_Form
    Dim st, st1, st2 As String
    Dim da, da1, da2, da3 As New OleDbDataAdapter
    Dim ds, ds1, ds2, ds3 As New DataSet
    Dim bill As New Product_Report

    Private Sub btn_view_all_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view_all.Click
        Try
            con_db()
            st = ""
            st = "select [Barcode],[Brand_Name] as [Brand],[Product_Name] as [Product],[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] order by [Barcode] asc"
            da1 = New OleDbDataAdapter(st, con)
            ds1.Clear()
            da1.Fill(ds1, "Product_Master_Table")
            DataGridView1.DataSource = ds1.Tables(0).DefaultView
            discon_db()
            ds1.Tables(0).Columns.Add("Total WholeSales")
            ds1.Tables(0).Columns.Add("Total Retails")
            Dim totws, totret, totqty, totmar, marPer As Double
            totret = 0
            totws = 0
            totqty = 0
            totmar = 0
            marPer = 0
            For i = 0 To DataGridView1.Rows.Count - 2
                Me.DataGridView1.Rows(i).Cells(10).Value = (Me.DataGridView1.Rows(i).Cells(5).Value * Me.DataGridView1.Rows(i).Cells(7).Value)
                Me.DataGridView1.Rows(i).Cells(11).Value = (Me.DataGridView1.Rows(i).Cells(6).Value * Me.DataGridView1.Rows(i).Cells(7).Value)
                totws = totws + Me.DataGridView1.Rows(i).Cells(10).Value
                totret = totret + Me.DataGridView1.Rows(i).Cells(11).Value
                totqty = totqty + Me.DataGridView1.Rows(i).Cells(7).Value
            Next
            totmar = totret - totws
            If totmar = 0 Then
                marPer = 0
            Else
                marPer = ((totmar * 100) / totws)
                marPer = Math.Round(marPer, 2)
            End If
            txtNetMarginPer.Text = Convert.ToString(marPer)
            txtNetMargin.Text = Convert.ToString(totmar)
            txtTotalRT.Text = Convert.ToString(totret)
            txtTotalWS.Text = Convert.ToString(totws)
            txtNetQty.Text = Convert.ToString(totqty)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_view_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view.Click
        Try
            If txtBarcode.Text <> "" And txtBrand.Text = "" And txtProduct.Text = "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as Brand,[Product_Name] as Product,[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Barcode]='" & txtBarcode.Text & "' order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text = "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as Brand,[Product_Name] as Product,[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Brand_Name]='" & txtBrand.Text & "' order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text <> "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as [Brand],[Product_Name] as [Product],[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Product_Name]='" & txtProduct.Text & "' order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text = "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as Brand,[Product_Name] as [Product],[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Size]='" & txtSize.Text & "' order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as Brand,[Product_Name] as [Product],[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "'  order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as Brand,[Product_Name] as [Product],[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text = "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as Brand,[Product_Name] as [Product],[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "'  order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as Brand,[Product_Name] as [Product],[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Product_Name]='" & txtProduct.Text & "' and [Size]='" & txtSize.Text & "'  order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text <> "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name] as Brand,[Product_Name] as [Product],[Size],[Description],[MRP] as [WholeSale],[Retail],[Quantity],[MarginPer] as [Margin%],[MarginAmount] from [Product_Master_Table] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and [Barcode]='" & txtBarcode.Text & "'  order by [Barcode] asc"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Product_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            End If
            Dim dsCount As Double
            dsCount = ds.Tables(0).Columns.Count
            If dsCount < 11 Then
                ds.Tables(0).Columns.Add("Total WholeSales")
                ds.Tables(0).Columns.Add("Total Retails")
            End If
            Dim totws, totret, totqty, totmar, marPer As Double
            totret = 0
            totws = 0
            totqty = 0
            totmar = 0
            marPer = 0
            For i = 0 To DataGridView1.Rows.Count - 2
                Me.DataGridView1.Rows(i).Cells(10).Value = (Me.DataGridView1.Rows(i).Cells(5).Value * Me.DataGridView1.Rows(i).Cells(7).Value)
                Me.DataGridView1.Rows(i).Cells(11).Value = (Me.DataGridView1.Rows(i).Cells(6).Value * Me.DataGridView1.Rows(i).Cells(7).Value)
                totws = totws + Me.DataGridView1.Rows(i).Cells(10).Value
                totret = totret + Me.DataGridView1.Rows(i).Cells(11).Value
                totqty = totqty + Me.DataGridView1.Rows(i).Cells(7).Value
            Next
            totmar = totret - totws
            If totmar = 0 Then
                marPer = 0
            Else
                marPer = ((totmar * 100) / totws)
                marPer = Math.Round(marPer, 2)
            End If
            txtNetMarginPer.Text = Convert.ToString(marPer)
            txtNetMargin.Text = Convert.ToString(totmar)
            txtTotalRT.Text = Convert.ToString(totret)
            txtTotalWS.Text = Convert.ToString(totws)
            txtNetQty.Text = Convert.ToString(totqty)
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
            st1 = "select [Barcode],[Brand_Name],[Product_Name],[Size],[Description],[MRP],[Retail],[Quantity] from [Product_Master_Table] where [Brand_Name]='" & txtBrand.Text & "' order by [Barcode] asc"
            da2 = New OleDbDataAdapter(st1, con)
            ds2.Clear()
            da2.Fill(ds2, "Product_Master_Table")
            bill.Database.Tables(0).SetDataSource(ds2)
            bill.PrintToPrinter(1, True, 0, 0)
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_print_all_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print_all.Click
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            con_db()
            st1 = ""
            st1 = "select * from [Product_Master_Table]  order by [Brand_Name] asc"
            da3 = New OleDbDataAdapter(st1, con)
            ds3.Clear()
            da3.Fill(ds3, "Product_Master_Table")
            bill.Database.Tables(0).SetDataSource(ds3)
            bill.PrintToPrinter(1, True, 0, 0)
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

    Private Sub btn_print_all_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_print_all.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_view_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_view.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_view_all_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_view_all.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_customercode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBrand.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub


    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        Me.Close()

    End Sub

    Private Sub txt_customercode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBrand.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtBarcode.Text = ""
        txtBrand.Text = ""
        txtProduct.Text = ""
        txtSize.Text = ""
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class