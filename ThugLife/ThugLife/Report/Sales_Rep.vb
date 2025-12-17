Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument

Public Class Sales_Rep
    Dim st As String
    Dim com As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim tot As Double
    Dim bill As New NormalSales_Report
    Dim srds As New DataSet

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            Dim totmar As Double = 0
            Dim marper As Double = 0
            Dim totValue As Double = 0
            Dim PurValue As Double = 0
            tot = 0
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

    Private Sub Sales_Rep_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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
            dt1 = Convert.ToDateTime(Me.DateTimePicker1.Text).ToShortDateString()
            dt2 = Convert.ToDateTime(Me.DateTimePicker2.Text).ToShortDateString()
            Dim totmar As Double = 0

            If txtBarcode.Text <> "" And txtBrand.Text = "" And txtProduct.Text = "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Barcode]='" & txtBarcode.Text & "' and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text = "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Brand_Name]='" & txtBrand.Text & "' and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text <> "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text = "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Size]='" & txtSize.Text & "' and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text = "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "'  and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text <> "" And txtProduct.Text = "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text = "" And txtBrand.Text = "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Size]='" & txtSize.Text & "' and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            ElseIf txtBarcode.Text <> "" And txtBrand.Text <> "" And txtProduct.Text <> "" And txtSize.Text <> "" Then
                con_db()
                st = ""
                st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Product_Name]='" & txtProduct.Text & "' and [Brand_Name]='" & txtBrand.Text & "' and [Size]='" & txtSize.Text & "' and [Barcode]='" & txtBarcode.Text & "' and [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "NormalBill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                discon_db()
            End If
            Dim PurValue As Double = 0
            Dim totValue As Double = 0
            Dim marPer As Double = 0
            For i = 0 To ds.Tables(0).Rows.Count - 1
                totmar = totmar + Convert.ToDouble(ds.Tables(0).Rows(i)(6).ToString())
                totValue = totValue + Convert.ToDouble(ds.Tables(0).Rows(i)(7).ToString())
            Next
            LblTotMargin.Text = Convert.ToString(totmar)
            PurValue = totValue - Val(LblTotMargin.Text)
            marPer = (Val(LblTotMargin.Text) * 100) / PurValue
            marPer = Math.Round(marPer, 2)
            lblMargin.Text = Convert.ToString(marPer)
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
            dt1 = Convert.ToDateTime(Me.DateTimePicker1.Text).ToShortDateString()
            dt2 = Convert.ToDateTime(Me.DateTimePicker2.Text).ToShortDateString()
            Dim totmar As Double
            totmar = 0
            Dim totValue As Double = 0
            Dim PurValue As Double = 0
            Dim marPer As Double = 0
            con_db()
            st = ""
            st = "select distinct([Barcode]),[Brand_Name] as Brand,[Product_Name] as Product,[Size],sum([Quantity]) as Quantity,sum([MarginPer]) as MarginPer,sum([MarginAmount]) as MarginAmount,sum([Amount]) as Amount from [NormalBill] where [Bill_Date] between Format(#" & dt1 & "#, 'dd/MM/yyyy') and Format(#" & dt2 & "#, 'dd/MM/yyyy') group by [Barcode],[Brand_Name],[Product_Name],[Size]"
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
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class