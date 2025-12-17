Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument

Public Class TotalSales_Rep
    Dim st As String
    Dim com As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim tot, tot1 As Double
    Dim bill As New NormalSales_Report
    Dim srds, srds1 As New DataSet

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            tot1 = 0
            tot = 0
            Dim totmar As Double = 0
            Dim marper As Double = 0
            Dim totValue As Double = 0
            Dim PurValue As Double = 0
            Dim totmar1 As Double = 0
            Dim marper1 As Double = 0
            Dim totValue1 As Double = 0
            Dim PurValue1 As Double = 0
            con_db()
            st = ""
            st = "select [Bill_No],[Bill_Date],[Bill_Amount],[MarginPer] as [MarginPerc],[MarginAmount] as[Margin] from [Normal_Bill_Table] where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Bill_No] asc"
            da = New OleDbDataAdapter(st, con)
            srds.Clear()
            da.Fill(srds, "Normal_Bill_Table")
            Me.DataGridView1.DataSource = srds.Tables(0).DefaultView
            For i = 0 To srds.Tables(0).Rows.Count - 1
                tot = tot + Convert.ToDouble(srds.Tables(0).Rows(i)(2).ToString())
                totmar = totmar + Convert.ToDouble(srds.Tables(0).Rows(i)(4).ToString())
            Next
            txt_tot.Text = tot.ToString()
            LblTotMargin.Text = Convert.ToString(totmar)
            PurValue = tot - Val(LblTotMargin.Text)
            marper = (Val(LblTotMargin.Text) * 100) / PurValue
            marper = Math.Round(marper, 2)
            lblMargin.Text = Convert.ToString(marper)

            ' 👉 Bill count for Normal_Bill_Table
            lblNormalBillCount.Text = srds.Tables(0).Rows.Count.ToString()
            ' 👉 Average Bill Value for Normal Bill
            If Val(lblNormalBillCount.Text) > 0 Then
                Dim avgNormalBill As Double = Val(txt_tot.Text) / Val(lblNormalBillCount.Text)
                avgNormalBill = Math.Round(avgNormalBill, 2)
                lblAvgNormalBill.Text = avgNormalBill.ToString()
            Else
                lblAvgNormalBill.Text = "0"
            End If

            Dim qtyTotal As Integer = 0
            Dim qtyQuery As String = "SELECT ISNULL(SUM(Quantity),0) FROM NormalBill " &
                                     "WHERE Bill_Date >= '" & dt1.ToString("yyyy-MM-dd HH:mm:ss.fff") & "' " &
                                     "AND Bill_Date <= '" & dt2.ToString("yyyy-MM-dd HH:mm:ss.fff") & "'"

            Dim cmd As New OleDbCommand(qtyQuery, con)
            Dim result As Object = cmd.ExecuteScalar()
            If Not IsDBNull(result) Then
                qtyTotal = Convert.ToInt32(result)
            End If

            lblTotalQty.Text = qtyTotal.ToString()

            st = ""
            st = "select [Bill_No],[Bill_Date],[Bill_Amount],[MarginPer] as [MarginPerc],[MarginAmount] as[Margin] from [Bill_Table] where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Bill_No] asc"
            da = New OleDbDataAdapter(st, con)
            srds1.Clear()
            da.Fill(srds1, "Bill_Table")
            Me.DataGridView2.DataSource = srds1.Tables(0).DefaultView
            For i = 0 To srds1.Tables(0).Rows.Count - 1
                tot1 = tot1 + Convert.ToDouble(srds1.Tables(0).Rows(i)(2).ToString())
                totmar1 = totmar1 + Convert.ToDouble(srds1.Tables(0).Rows(i)(4).ToString())
            Next
            txt_tot1.Text = tot1.ToString()
            LblTotMargin1.Text = Convert.ToString(totmar1)
            PurValue1 = tot1 - Val(LblTotMargin1.Text)
            marper1 = (Val(LblTotMargin1.Text) * 100) / PurValue1
            marper1 = Math.Round(marper1, 2)
            ' 👉 Bill count for Bill_Table
            lblqtygst.Text = srds1.Tables(0).Rows.Count.ToString()

            ' 👉 Average Bill Value for GST Bill
            If Val(lblqtygst.Text) > 0 Then
                Dim avgGstBill As Double = Val(txt_tot1.Text) / Val(lblqtygst.Text)
                avgGstBill = Math.Round(avgGstBill, 2)
                lblAvgGstBill.Text = avgGstBill.ToString()
            Else
                lblAvgGstBill.Text = "0"
            End If



            ' 🔹 Total Quantity for Bill
            Dim qtyBill As Integer = 0
            Dim qtyQueryBill As String = "SELECT ISNULL(SUM(Quantity),0) FROM Bill " &
                                         "WHERE Bill_Date >= '" & dt1.ToString("yyyy-MM-dd HH:mm:ss.fff") & "' " &
                                         "AND Bill_Date <= '" & dt2.ToString("yyyy-MM-dd HH:mm:ss.fff") & "'"

            Dim cmdBill As New OleDbCommand(qtyQueryBill, con)
            Dim resultBill As Object = cmdBill.ExecuteScalar()
            If Not IsDBNull(resultBill) Then
                qtyBill = Convert.ToInt32(resultBill)
            End If
            lblQtyBill.Text = qtyBill.ToString()
            lblMargin1.Text = Convert.ToString(marper1)
            lblNetSales.Text = Val(txt_tot.Text) + Val(txt_tot1.Text)
            lblNetMargin.Text = Val(LblTotMargin.Text) + Val(LblTotMargin1.Text)
            Dim netmarper As Double = 0
            Dim netpur As Double = 0
            netpur = Val(lblNetSales.Text) - Val(lblNetMargin.Text)
            netmarper = (Val(lblNetMargin.Text) * 100) / netpur
            netmarper = Math.Round(netmarper, 2)
            lblNetMarginPer.Text = Convert.ToString(netmarper)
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

            Dim srds1 As New DataSet
            con_db()
            st = ""
            st = "select [Bill_No],[Bill_Date],[Bill_Amount] from [Normal_Bill_Table] where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Bill_No] asc"
            da = New OleDbDataAdapter(st, con)
            srds1.Clear()
            da.Fill(srds1, "Normal_Bill_Table")
            bill.Database.Tables(0).SetDataSource(srds1)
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            Dim totmar As Double = 0
            Dim totmar1 As Double = 0
            Dim gtds As New DataSet
            If txtBarcode.Text <> "" And txtBrand.Text = "" And txtProduct.Text = "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Barcode]='" & txtBarcode.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Barcode]='" & txtBarcode.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text = "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Brand_Name]='" & txtBrand.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Brand_Name]='" & txtBrand.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text <> "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Product_Name]='" & txtProduct.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text = "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Size]='" & txtSize.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Size]='" & txtSize.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "'  and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "'  and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text = "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Size]='" & txtSize.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Product_Name]='" & txtProduct.Text & "' and [Size]='" & txtSize.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text <> "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and [Barcode]='" & txtBarcode.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and [Barcode]='" & txtBarcode.Text & "' and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                gtds.Clear()
                da.Fill(gtds, "Bill")
                DataGridView2.DataSource = gtds.Tables(0).DefaultView
                discon_db()
            End If
            Dim PurValue As Double = 0
            Dim totValue As Double = 0
            Dim marPer As Double = 0
            For i = 0 To ds.Tables(0).Rows.Count - 1
                totmar = totmar + Convert.ToDouble(ds.Tables(0).Rows(i)(6).ToString())
                totValue = totValue + Convert.ToDouble(ds.Tables(0).Rows(i)(7).ToString())
            Next
            ' 👉 Bill count for Normal_Bill_Table
            lblNormalBillCount.Text = DataGridView1.Rows.Count.ToString()

            LblTotMargin.Text = Convert.ToString(totmar)
            PurValue = totValue - Val(LblTotMargin.Text)
            marPer = (Val(LblTotMargin.Text) * 100) / PurValue
            marPer = Math.Round(marPer, 2)
            lblMargin.Text = Convert.ToString(marPer)

            txt_tot.Text = Convert.ToString(totValue)
            If Val(lblNormalBillCount.Text) > 0 Then
                Dim avgNormalBill As Double = Val(txt_tot.Text) / Val(lblNormalBillCount.Text)
                avgNormalBill = Math.Round(avgNormalBill, 2)
                lblAvgNormalBill.Text = avgNormalBill.ToString()
            Else
                lblAvgNormalBill.Text = "0"
            End If
            con_db()
            Dim totalQty As Integer = 0

            Dim qtyQuery As String = "select sum([Quantity]) as TotalQuantity from [NormalBill] " &
                                     "where [Product_Name] = '" & txtProduct.Text & "' " &
                                     "and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' " &
                                     "and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"

            Dim cmd As New OleDbCommand(qtyQuery, con)
            Dim result = cmd.ExecuteScalar()

            If Not IsDBNull(result) Then
                totalQty = Convert.ToInt32(result)
            End If

            discon_db()

            lblTotalQty.Text = totalQty.ToString()



            Dim PurValue1 As Double = 0
            Dim totValue1 As Double = 0
            Dim marPer1 As Double = 0
            For i = 0 To gtds.Tables(0).Rows.Count - 1
                totmar1 = totmar1 + Convert.ToDouble(gtds.Tables(0).Rows(i)(6).ToString())
                totValue1 = totValue1 + Convert.ToDouble(gtds.Tables(0).Rows(i)(7).ToString())
            Next
            ' 👉 Bill count for gst
            lblqtygst.Text = DataGridView2.Rows.Count.ToString()

            LblTotMargin1.Text = Convert.ToString(totmar1)
            PurValue1 = totValue1 - Val(LblTotMargin1.Text)
            marPer1 = (Val(LblTotMargin1.Text) * 100) / PurValue1
            marPer1 = Math.Round(marPer1, 2)
            lblMargin1.Text = Convert.ToString(marPer1)

            txt_tot1.Text = Convert.ToString(totValue1)
            If Val(lblqtygst.Text) > 0 Then
                Dim avergaevalue As Double = Val(txt_tot1.Text) / Val(lblqtygst.Text)
                avergaevalue = Math.Round(avergaevalue, 2)
                lblAvgGstBill.Text = avergaevalue.ToString()
            Else
                lblqtygst.Text = "0"
            End If
            con_db()
            Dim totalQty1 As Integer = 0

            Dim qtyQuery1 As String = "select sum([Quantity]) as TotalQuantity from [Bill] " &
                                     "where [Product_Name] = '" & txtProduct.Text & "' " &
                                     "and Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' " &
                                     "and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"

            Dim cmmd As New OleDbCommand(qtyQuery1, con)
            Dim result1 = cmmd.ExecuteScalar()

            If Not IsDBNull(result) Then
                totalQty1 = Convert.ToInt32(result1)
            End If

            discon_db()

            lblQtyBill.Text = totalQty1.ToString()



            lblNetSales.Text = Val(txt_tot.Text) + Val(txt_tot1.Text)
            lblNetMargin.Text = Val(LblTotMargin.Text) + Val(LblTotMargin1.Text)
            Dim netmarper As Double = 0
            Dim netpur As Double = 0
            netpur = Val(lblNetSales.Text) - Val(lblNetMargin.Text)
            netmarper = (Val(lblNetMargin.Text) * 100) / netpur
            netmarper = Math.Round(netmarper, 2)
            lblNetMarginPer.Text = Convert.ToString(netmarper)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtBarcode.Text = ""
        txtBrand.Text = ""
        txtProduct.Text = ""
        txtSize.Text = ""
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            Dim totmar As Double
            Dim totmar1 As Double
            totmar = 0
            totmar1 = 0
            Dim totValue As Double = 0
            Dim PurValue As Double = 0
            Dim marPer As Double = 0
            Dim totValue1 As Double = 0
            Dim PurValue1 As Double = 0
            Dim marPer1 As Double = 0
            con_db()
            st = ""
            st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "NormalBill")
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            discon_db()
            For i = 0 To ds.Tables(0).Rows.Count - 1
                totmar = totmar + Convert.ToDouble(ds.Tables(0).Rows(i)(6).ToString())
                totValue = totValue + Convert.ToDouble(ds.Tables(0).Rows(i)(7).ToString())
            Next
            LblTotMargin.Text = Convert.ToString(totmar)
            PurValue = totValue - Val(LblTotMargin.Text)
            marPer = (Val(LblTotMargin.Text) * 100) / PurValue
            marPer = Math.Round(marPer, 2)
            lblMargin.Text = Convert.ToString(marPer)
            Dim gsds As New DataSet
            con_db()
            st = ""
            st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [Bill] where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' group by [Barcode],[Brand_Name],[Product_Name],[Size]"
            da = New OleDbDataAdapter(st, con)
            gsds.Clear()
            da.Fill(gsds, "Bill")
            DataGridView2.DataSource = gsds.Tables(0).DefaultView
            discon_db()
            For i = 0 To gsds.Tables(0).Rows.Count - 1
                totmar1 = totmar1 + Convert.ToDouble(gsds.Tables(0).Rows(i)(6).ToString())
                totValue1 = totValue1 + Convert.ToDouble(gsds.Tables(0).Rows(i)(7).ToString())
            Next
            LblTotMargin1.Text = Convert.ToString(totmar1)
            PurValue1 = totValue1 - Val(LblTotMargin1.Text)
            marPer1 = (Val(LblTotMargin1.Text) * 100) / PurValue1
            marPer1 = Math.Round(marPer1, 2)
            lblMargin1.Text = Convert.ToString(marPer1)
            lblNetSales.Text = Val(txt_tot.Text) + Val(txt_tot1.Text)
            lblNetMargin.Text = Val(LblTotMargin.Text) + Val(LblTotMargin1.Text)
            Dim netmarper As Double = 0
            Dim netpur As Double = 0
            netpur = Val(lblNetSales.Text) - Val(lblNetMargin.Text)
            netmarper = (Val(lblNetMargin.Text) * 100) / netpur
            netmarper = Math.Round(netmarper, 2)
            lblNetMarginPer.Text = Convert.ToString(netmarper)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub TotalSales_Rep_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class