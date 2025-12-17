Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO

Public Class CashDiscountInvoice
    Dim st, st1, st2, st3 As String
    Dim cmd As New OleDbCommand
    Dim dr, dr1 As OleDbDataReader
    Dim daa As New OleDbDataAdapter
    Dim dss As New DataSet
    Dim qt As Double
    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CashDiscountInvoice_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            txt_date.Text = Now.Date
            txtDate.Text = Now.Date
            txt_vendor.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_vendor.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData As New AutoCompleteStringCollection()
            getData(combData)
            txt_vendor.AutoCompleteCustomSource = combData
            txt_vendor.Focus()
            'lbllogin.Text = userlogin
            txtDicountAmount.Text = "0.00"
            txtDiscountPer.Text = "0.00"
            txtNo.Text = Convert.ToString(autono("CDNo", "CashDiscount"))
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Public Sub getData(ByVal dataCollection As AutoCompleteStringCollection)
        'Dim connetionString As String = Nothing
        'Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        'connetionString = "Provider=SQLOLEDB;Data Source=.;User ID=sa;Initial Catalog=mahil;"
        con_db()
        Dim sql As String = "SELECT DISTINCT [Vendor_Name] FROM [Vendor_Master_Table]"
        Try
            adapter = New OleDbDataAdapter(sql, con)
            adapter.Fill(ds)
            adapter.Dispose()
            '  command.Dispose()
            discon_db()
            For Each row As DataRow In ds.Tables(0).Rows
                dataCollection.Add(row(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Can not open connection ! ")
        Finally
            con.Dispose()
        End Try
    End Sub

    Public Sub total_amt()
        Try
            Dim tot As Double = 0
            Dim i As Integer = 0
            'If Bill_View.Rows(Bill_View.CurrentRow.Index).IsNewRow <> True Then
            For i = 0 To Bill_View.Rows.Count - 1
                tot = tot + Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                tot = Math.Round(tot, 2)
                txt_tax_per.Text = Bill_View.Rows(0).Cells(9).Value
            Next i
            'End If
            If Bill_View.Rows.Count > 0 Then
                lbltotal.Text = tot.ToString()
                Dim disamt As Double
                disamt = Val(lbltotal.Text) * Val(txt_tax_per.Text) / 100
                disamt = Math.Round(disamt, 2)
                txt_Tax_amt.Text = disamt.ToString()
                lbl_tot_cgst.Text = Val(txt_Tax_amt.Text) / 2
                lbl_tot_sgst.Text = Val(txt_Tax_amt.Text) / 2
                txt_net.Text = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
                Dim dis_amt As Double
                Dim gross_amt As Double
                dis_amt = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
                txt_net.Text = dis_amt
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_disc_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_tax_per.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_disc_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_tax_per.LostFocus
        Dim disc_amt, taxper, whlrate, rtlrate, marper As Double
        Try
            If txt_tax_per.Text = "" Then
                MsgBox("Please check the Tax Percentage")
                txt_tax_per.Text = 0
            Else

                disc_amt = Val(lbltotal.Text) * Val(txt_tax_per.Text) / 100
                disc_amt = Math.Round(disc_amt, 2)
                txt_Tax_amt.Text = disc_amt.ToString()
                lbl_tot_cgst.Text = Val(txt_Tax_amt.Text) / 2
                lbl_tot_sgst.Text = Val(txt_Tax_amt.Text) / 2
                txt_net.Text = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
                taxper = disc_amt
                For i = 0 To Bill_View.Rows.Count - 2
                    whlrate = 0
                    rtlrate = 0
                    Me.Bill_View.Rows(i).Cells(9).Value = txt_tax_per.Text
                    Me.Bill_View.Rows(i).Cells(14).Value = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(9).Value)) / 100
                    Me.Bill_View.Rows(i).Cells(15).Value = (Val(Me.Bill_View.Rows(i).Cells(14).Value) * Val(Me.Bill_View.Rows(i).Cells(6).Value))
                    Me.Bill_View.Rows(i).Cells(8).Value = Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(6).Value)
                    Me.Bill_View.Rows(i).Cells(10).Value = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(9).Value) / 100) + Val(Me.Bill_View.Rows(i).Cells(7).Value)
                    whlrate = Me.Bill_View.Rows(i).Cells(10).Value
                    whlrate = Math.Round(whlrate, 0)
                    Me.Bill_View.Rows(i).Cells(10).Value = whlrate
                    'Me.Bill_View.Rows(i).Cells(12).Value = (Val(Me.Bill_View.Rows(i).Cells(10).Value) * Val(Me.Bill_View.Rows(i).Cells(11).Value) / 100) + Val(Me.Bill_View.Rows(i).Cells(10).Value)
                    rtlrate = Me.Bill_View.Rows(i).Cells(12).Value
                    rtlrate = Math.Round(rtlrate, 0)
                    Me.Bill_View.Rows(i).Cells(12).Value = rtlrate
                    Me.Bill_View.Rows(i).Cells(13).Value = rtlrate - whlrate
                    marper = (Val(Me.Bill_View.Rows(i).Cells(13).Value) * 100) / whlrate
                    marper = Math.Round(marper, 0)
                    Me.Bill_View.Rows(i).Cells(11).Value = marper
                Next i
                Call total_amt()
            End If
        Catch ex As Exception
            MsgBox("Enter The Tax")
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_casgh_paid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_casgh_paid.Click
        Try
            Dim dt As New DateTime
            dt = Convert.ToDateTime(txt_date.Text)
            Dim dt1 As New DateTime
            dt1 = Convert.ToDateTime(txtDate.Text)
            Dim mode As String
            mode = ""
            Dim billamt, recvamt, balamt As Double
            billamt = 0
            recvamt = 0
            balamt = 0
            If txt_billno.Text = "" Then
                MsgBox("Please Type the Invoice No.")
            ElseIf Bill_View.Rows(0).Cells(1).Value = "" Or Bill_View.Rows(0).Cells(2).Value = "" Or Bill_View.Rows(0).Cells(3).Value = "" Then
                MsgBox("Please Enter the Product")
            Else
                con_db()
                st = ""
                st = "select * from [Invoice_Table] where [Inv_No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st, con)
                Dim indr As OleDbDataReader
                indr = cmd.ExecuteReader()
                If (indr.Read()) Then
                    billamt = Convert.ToDouble(indr("Bill_Amount"))
                    recvamt = Convert.ToDouble(indr("Received_Amount"))
                    balamt = Convert.ToDouble(indr("Balance_Amount"))
                    mode = Convert.ToString(indr("Mode"))
                End If
                indr.Close()
                Dim stt As String
                stt = ""
                stt = "select * from [CashDiscount] where [CDNo]=" & txtNo.Text & ""
                cmd = New OleDbCommand(stt, con)
                dr = cmd.ExecuteReader()
                If dr.HasRows = True Then
                    MsgBox("Already Exist")
                Else
                    dr.Close()
                    Dim barcode, brand, product, size, material As String
                    Dim qty, rate, amt, wsrate, retrate, marper, maramt, taxper, pdttax As Double
                    For i = 0 To Bill_View.Rows.Count
                        If Bill_View.Rows(i).Cells(1).Value = "" And Bill_View.Rows(i).Cells(2).Value = "" And Bill_View.Rows(i).Cells(3).Value = "" Then
                            MsgBox("Saved")
                            Exit For
                        Else
                            barcode = Bill_View.Rows(i).Cells(1).Value
                            brand = Bill_View.Rows(i).Cells(3).Value
                            product = Bill_View.Rows(i).Cells(4).Value
                            material = Bill_View.Rows(i).Cells(2).Value
                            size = Bill_View.Rows(i).Cells(5).Value
                            qty = Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                            rate = Convert.ToDouble(Bill_View.Rows(i).Cells(7).Value)
                            amt = Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                            taxper = Convert.ToDouble(Bill_View.Rows(i).Cells(9).Value)
                            wsrate = Convert.ToDouble(Bill_View.Rows(i).Cells(10).Value)
                            wsrate = Math.Round(wsrate, 2)
                            retrate = Convert.ToDouble(Bill_View.Rows(i).Cells(12).Value)
                            retrate = Math.Round(retrate, 2)
                            marper = Convert.ToDouble(Bill_View.Rows(i).Cells(11).Value)
                            maramt = Convert.ToDouble(Bill_View.Rows(i).Cells(13).Value)
                            pdttax = Convert.ToDouble(Bill_View.Rows(i).Cells(15).Value)
                            maramt = retrate - wsrate
                            st = "insert into [CashDiscount] values(" & txtNo.Text & ",'" & dt1.ToString("MM/dd/yyyy") & "'," & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & txt_vendor.Text & "','" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & "," & rate & "," & amt & "," & lbltotal.Text & "," & txt_tax_per.Text & "," & lbl_tot_cgst.Text & "," & lbl_tot_sgst.Text & "," & txt_Tax_amt.Text & "," & txt_net.Text & ",'" & lbllogin.Text & "'," & taxper & "," & wsrate & "," & marper & "," & retrate & "," & maramt & "," & pdttax & "," & txtDiscountPer.Text & "," & txtDicountAmount.Text & ")"
                            cmd = New OleDbCommand(st, con)
                            cmd.ExecuteNonQuery()
                            st = ""
                            st = "update [Invoice_Bill] set [Rate]=" & rate & ",[Amount]=" & amt & ",[Total_Amount]=" & lbltotal.Text & ",[Tax_Per]=" & txt_tax_per.Text & ",[Tot_CGST]=" & lbl_tot_cgst.Text & ",[Tot_SGST]=" & lbl_tot_sgst.Text & ",[Tax_Amount]=" & txt_Tax_amt.Text & ",[Net_Amount]=" & txt_net.Text & ",[TaxPer]=" & taxper & ",[WholeSaleRate]=" & wsrate & ",[MarginPer]=" & marper & ",[RetailRate]=" & retrate & ",[MarginAmount]=" & maramt & ",[ProductTax]=" & pdttax & ",[Discount]=" & txtDiscountPer.Text & " where [Inv_No]=" & txt_billno.Text & " and [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                            cmd = New OleDbCommand(st, con)
                            cmd.ExecuteNonQuery()
                            st1 = ""
                            st1 = "select * from [Product_Master_Table] where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                            cmd = New OleDbCommand(st1, con)
                            dr1 = cmd.ExecuteReader()
                            If dr1.Read Then
                                qt = Convert.ToDouble(dr1("Quantity").ToString())
                                dr1.Close()
                                qt = qt + qty
                                st2 = ""
                                st2 = "update [Product_Master_Table] set [MRP]=" & wsrate & ",[Retail]=" & retrate & ",[MarginPer]=" & marper & ",[MarginAmount]=" & maramt & " where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                cmd = New OleDbCommand(st2, con)
                                cmd.ExecuteNonQuery()
                            End If
                        End If
                    Next
                    st3 = ""
                    If mode = "CREDIT" Then
                        If recvamt >= Val(txt_net.Text) Then
                            st3 = "update [Invoice_Table] set [Bill_Amount]=" & txt_net.Text & ",[Received_Amount]=" & txt_net.Text & ",[Balance_Amount]=0,[Status]='CLOSE' where [Inv_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st3, con)
                            cmd.ExecuteNonQuery()
                        ElseIf recvamt < Val(txt_net.Text) Then
                            balamt = Val(txt_net.Text) - recvamt
                            st3 = "update [Invoice_Table] set [Bill_Amount]=" & txt_net.Text & ",[Received_Amount]=" & recvamt & ",[Balance_Amount]=" & balamt & " where [Inv_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st3, con)
                            cmd.ExecuteNonQuery()
                        End If
                    Else
                        st3 = "update [Invoice_Table] set [Bill_Amount]=" & txt_net.Text & ",[Received_Amount]=" & txt_net.Text & ",[Balance_Amount]=0,[Status]='CLOSE' where [Inv_No]=" & txt_billno.Text & ""
                        cmd = New OleDbCommand(st3, con)
                        cmd.ExecuteNonQuery()
                    End If
                End If
                discon_db()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try

    End Sub


    Private Sub btn_new_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_new.Click
        Try
            txt_billno.Text = ""
            lbltotal.Text = ""
            lbltotal.Text = "0.00"
            Bill_View.Rows.Clear()
            txt_vendor.Text = ""
            txt_tax_per.Text = ""
            txt_tax_per.Text = ""
            txt_tax_per.Text = "0"
            lbl_tot_cgst.Text = ""
            lbl_tot_cgst.Text = "0.00"
            lbl_tot_sgst.Text = ""
            lbl_tot_sgst.Text = "0.00"
            txt_Tax_amt.Text = ""
            txt_Tax_amt.Text = "0.00"
            txt_net.Text = ""
            txt_net.Text = "0.00"
            qt = 0
            txtDicountAmount.Text = "0.00"
            txtDiscountPer.Text = "0.00"
            txtNo.Text = Convert.ToString(autono("CDNo", "CashDiscount"))
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Private Sub txt_billno_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_billno.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_date_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Bill_View_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_casgh_paid_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_casgh_paid.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_minim_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_minim.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_new_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_new.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_mode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_vendor_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_vendor.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_discount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dis_amt As Double = 0
            Dim gross_amt As Double = 0
            dis_amt = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
            'gross_amt = dis_amt * Val(txt_discount.Text) / 100
            dis_amt = Math.Round(dis_amt, 2)
            gross_amt = Math.Round(gross_amt, 2)
            txt_net.Text = dis_amt - gross_amt
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Bill_View_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Bill_View.CellContentClick
        Try
            If Bill_View.CurrentCell.ColumnIndex = 0 Then
                If Bill_View.Columns(0).Name = "btndelete" Then
                    MsgBox("Product deleted")
                    Bill_View.Rows.RemoveAt(e.RowIndex)
                End If
            End If
            Call total_amt()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Bill_View_CellEndEdit_1(sender As Object, e As DataGridViewCellEventArgs) Handles Bill_View.CellEndEdit
        Try
            Dim whlrate, rtlrate, marper As Double
            con_db()
            st = ""
            st = "select [Barcode],[Description],[Brand_Name],[Product_Name],[Size] from [Product_Master_Table]  where [Barcode]='" & Me.Bill_View.Rows(e.RowIndex).Cells(1).Value & "'"
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader()
            While (dr.Read())
                Me.Bill_View.Rows(e.RowIndex).Cells(1).Value = Convert.ToString(dr("Barcode"))
                Me.Bill_View.Rows(e.RowIndex).Cells(2).Value = Convert.ToString(dr("Description"))
                Me.Bill_View.Rows(e.RowIndex).Cells(3).Value = Convert.ToString(dr("Brand_Name"))
                Me.Bill_View.Rows(e.RowIndex).Cells(4).Value = Convert.ToString(dr("Product_Name"))
                Me.Bill_View.Rows(e.RowIndex).Cells(5).Value = Convert.ToString(dr("Size"))
            End While
            discon_db()
            '789

            Dim discamt As Double = 0
            discamt = (Val(Me.Bill_View.Rows(e.RowIndex).Cells(7).Value) * Val(txtDiscountPer.Text)) / 100
            Me.Bill_View.Rows(e.RowIndex).Cells(7).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(7).Value) - discamt
            Me.Bill_View.Rows(e.RowIndex).Cells(8).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(7).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(6).Value)
            Me.Bill_View.Rows(e.RowIndex).Cells(10).Value = (Val(Me.Bill_View.Rows(e.RowIndex).Cells(7).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(9).Value) / 100) + Val(Me.Bill_View.Rows(e.RowIndex).Cells(7).Value)
            whlrate = Me.Bill_View.Rows(e.RowIndex).Cells(10).Value
            whlrate = Math.Round(whlrate, 0)
            Me.Bill_View.Rows(e.RowIndex).Cells(10).Value = whlrate
            'Me.Bill_View.Rows(e.RowIndex).Cells(12).Value = (Val(Me.Bill_View.Rows(e.RowIndex).Cells(10).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(11).Value) / 100) + Val(Me.Bill_View.Rows(e.RowIndex).Cells(10).Value)
            rtlrate = Me.Bill_View.Rows(e.RowIndex).Cells(12).Value
            rtlrate = Math.Round(rtlrate, 0)
            Me.Bill_View.Rows(e.RowIndex).Cells(12).Value = rtlrate
            Me.Bill_View.Rows(e.RowIndex).Cells(13).Value = rtlrate - whlrate
            marper = (Val(Me.Bill_View.Rows(e.RowIndex).Cells(13).Value) * 100) / whlrate
            marper = Math.Round(marper, 0)
            Me.Bill_View.Rows(e.RowIndex).Cells(11).Value = marper
            Me.Bill_View.Rows(e.RowIndex).Cells(14).Value = (Val(Me.Bill_View.Rows(e.RowIndex).Cells(7).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(9).Value)) / 100
            Me.Bill_View.Rows(e.RowIndex).Cells(14).Value = Math.Round(Me.Bill_View.Rows(e.RowIndex).Cells(14).Value, 2)
            Me.Bill_View.Rows(e.RowIndex).Cells(15).Value = (Val(Me.Bill_View.Rows(e.RowIndex).Cells(14).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(6).Value))
            Call total_amt()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Public Sub BillViewRowsEdit()
        Try
            loadData()
            For i = 0 To Bill_View.Rows.Count - 2
                Dim whlrate, rtlrate, marper As Double
                Dim discamt As Double = 0
                con_db()
                st = ""
                st = "select [Barcode],[Description],[Brand_Name],[Product_Name],[Size] from [Product_Master_Table]  where [Barcode]='" & Me.Bill_View.Rows(i).Cells(1).Value & "'"
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader()
                While (dr.Read())
                    Me.Bill_View.Rows(i).Cells(1).Value = Convert.ToString(dr("Barcode"))
                    Me.Bill_View.Rows(i).Cells(2).Value = Convert.ToString(dr("Description"))
                    Me.Bill_View.Rows(i).Cells(3).Value = Convert.ToString(dr("Brand_Name"))
                    Me.Bill_View.Rows(i).Cells(4).Value = Convert.ToString(dr("Product_Name"))
                    Me.Bill_View.Rows(i).Cells(5).Value = Convert.ToString(dr("Size"))
                End While
                discon_db()
                discamt = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(txtDiscountPer.Text)) / 100
                Me.Bill_View.Rows(i).Cells(7).Value = Val(Me.Bill_View.Rows(i).Cells(7).Value) - discamt
                Me.Bill_View.Rows(i).Cells(8).Value = Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(6).Value)
                Me.Bill_View.Rows(i).Cells(10).Value = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(9).Value) / 100) + Val(Me.Bill_View.Rows(i).Cells(7).Value)
                whlrate = Me.Bill_View.Rows(i).Cells(10).Value
                whlrate = Math.Round(whlrate, 0)
                Me.Bill_View.Rows(i).Cells(10).Value = whlrate
                'Me.Bill_View.Rows(e.RowIndex).Cells(12).Value = (Val(Me.Bill_View.Rows(e.RowIndex).Cells(10).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(11).Value) / 100) + Val(Me.Bill_View.Rows(e.RowIndex).Cells(10).Value)
                rtlrate = Me.Bill_View.Rows(i).Cells(12).Value
                rtlrate = Math.Round(rtlrate, 0)
                Me.Bill_View.Rows(i).Cells(12).Value = rtlrate
                Me.Bill_View.Rows(i).Cells(13).Value = rtlrate - whlrate
                marper = (Val(Me.Bill_View.Rows(i).Cells(13).Value) * 100) / whlrate
                marper = Math.Round(marper, 0)
                Me.Bill_View.Rows(i).Cells(11).Value = marper
                Me.Bill_View.Rows(i).Cells(14).Value = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(9).Value)) / 100
                Me.Bill_View.Rows(i).Cells(14).Value = Math.Round(Me.Bill_View.Rows(i).Cells(14).Value, 2)
                Me.Bill_View.Rows(i).Cells(15).Value = (Val(Me.Bill_View.Rows(i).Cells(14).Value) * Val(Me.Bill_View.Rows(i).Cells(6).Value))
            Next i
            Call total_amt()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Private Sub txt_billno_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_billno.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_date_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_date.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_vendor_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_vendor.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_mode_KeyPress(sender As Object, e As KeyPressEventArgs)
        Try
            NoCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Bill_View_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles Bill_View.EditingControlShowing
        Try

            Dim titleText As String = Bill_View.Columns(2).HeaderText

            If titleText.Equals("Description") Then
                Dim autoText As TextBox = TryCast(e.Control, TextBox)
                autoText.Width = 500
                If autoText IsNot Nothing Then
                    autoText.AutoCompleteMode = AutoCompleteMode.Suggest
                    autoText.AutoCompleteSource = AutoCompleteSource.CustomSource
                    Dim datacollection As New AutoCompleteStringCollection()
                    Griddata(datacollection)

                    autoText.AutoCompleteCustomSource = datacollection
                End If
            End If
            Dim titleText1 As String = Bill_View.Columns(2).HeaderText

            If titleText1.Equals("Barcode") Then
                Dim autoText As TextBox = TryCast(e.Control, TextBox)
                autoText.Width = 500
                If autoText IsNot Nothing Then
                    autoText.AutoCompleteMode = AutoCompleteMode.Suggest
                    autoText.AutoCompleteSource = AutoCompleteSource.CustomSource
                    Dim datacollection As New AutoCompleteStringCollection()
                    Griddata1(datacollection)

                    autoText.AutoCompleteCustomSource = datacollection
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Griddata(ByVal datacollection As AutoCompleteStringCollection)
        ' Dim connectionstring As String = Nothing
        Dim connection As New OleDbConnection
        Dim command As New OleDbCommand
        Dim adapter As New OleDbDataAdapter
        Dim ds As New DataSet
        Dim sql As String = "select DISTINCT[Description] FROM [Product_Master_Table]"
        connection = New OleDbConnection(connectionString)
        Try
            connection.Open()
            command = New OleDbCommand(sql, connection)
            adapter.SelectCommand = command
            ds.Clear()
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
            connection.Close()
            For Each row As DataRow In ds.Tables(0).Rows
                datacollection.Add(row(0).ToString())
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            connection.Dispose()
        End Try
    End Sub
    Private Sub Griddata1(ByVal datacollection As AutoCompleteStringCollection)
        ' Dim connectionstring As String = Nothing
        Dim connection As New OleDbConnection
        Dim command As New OleDbCommand
        Dim adapter As New OleDbDataAdapter
        Dim ds As New DataSet
        Dim sql As String = "select DISTINCT[Barcode] FROM [Product_Master_Table]"
        connection = New OleDbConnection(connectionString)
        Try
            connection.Open()
            command = New OleDbCommand(sql, connection)
            adapter.SelectCommand = command
            ds.Clear()
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
            connection.Close()
            For Each row As DataRow In ds.Tables(0).Rows
                datacollection.Add(row(0).ToString())
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            connection.Dispose()
        End Try
    End Sub

    Private Sub txt_date_KeyDown_1(sender As Object, e As KeyEventArgs) Handles txt_date.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_tax_per_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_tax_per.KeyPress
        Try
            onlynumericdot(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_discount_KeyDown(sender As Object, e As KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_discount_KeyPress(sender As Object, e As KeyPressEventArgs)
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_Tax_amt_LostFocus(sender As Object, e As EventArgs) Handles txt_Tax_amt.LostFocus
        Dim disc_amt, taxper, whlrate, rtlrate, marper As Double
        Try
            taxper = 0
            If txt_Tax_amt.Text = "" Then
                MsgBox("Please check the Tax Percentage")
                txt_Tax_amt.Text = 0
            Else
                'disc_amt = Val(lbltotal.Text) * Val(txt_discount.Text) / 100
                'disc_amt = Math.Round(disc_amt, 2)

                'txt_discount.Text = disc_amt.ToString()
                taxper = (Val(txt_Tax_amt.Text) * 100) / Val(lbltotal.Text)
                taxper = Math.Round(taxper, 2)
                txt_tax_per.Text = taxper
                For i = 0 To Bill_View.Rows.Count - 2
                    whlrate = 0
                    rtlrate = 0
                    Me.Bill_View.Rows(i).Cells(9).Value = taxper
                    Me.Bill_View.Rows(i).Cells(14).Value = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(9).Value)) / 100
                    Me.Bill_View.Rows(i).Cells(15).Value = (Val(Me.Bill_View.Rows(i).Cells(14).Value) * Val(Me.Bill_View.Rows(i).Cells(6).Value))
                    Me.Bill_View.Rows(i).Cells(8).Value = Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(6).Value)
                    Me.Bill_View.Rows(i).Cells(10).Value = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(9).Value) / 100) + Val(Me.Bill_View.Rows(i).Cells(7).Value)
                    whlrate = Me.Bill_View.Rows(i).Cells(10).Value
                    whlrate = Math.Round(whlrate, 0)
                    Me.Bill_View.Rows(i).Cells(10).Value = whlrate
                    'Me.Bill_View.Rows(i).Cells(12).Value = (Val(Me.Bill_View.Rows(i).Cells(10).Value) * Val(Me.Bill_View.Rows(i).Cells(11).Value) / 100) + Val(Me.Bill_View.Rows(i).Cells(10).Value)
                    rtlrate = Me.Bill_View.Rows(i).Cells(12).Value
                    rtlrate = Math.Round(rtlrate, 0)
                    Me.Bill_View.Rows(i).Cells(12).Value = rtlrate
                    Me.Bill_View.Rows(i).Cells(13).Value = rtlrate - whlrate
                    marper = (Val(Me.Bill_View.Rows(i).Cells(13).Value) * 100) / whlrate
                    marper = Math.Round(marper, 0)
                    Me.Bill_View.Rows(i).Cells(11).Value = marper

                Next i
                Call total_amt()
                'lbl_tot_cgst.Text = Val(txt_Tax_amt.Text) / 2
                'lbl_tot_sgst.Text = Val(txt_Tax_amt.Text) / 2
                txt_net.Text = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
            End If
        Catch ex As Exception
            MsgBox("Enter The Tax")
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_billno_LostFocus(sender As Object, e As EventArgs) Handles txt_billno.LostFocus
        Try
            Dim count As Integer = 0
            count = Bill_View.Rows.Count - 2
            If count >= 0 Then
                While (count >= 0)
                    Bill_View.Rows.RemoveAt(count)
                    count -= 1
                End While
            End If
            Dim i As Integer = 0
            con_db()
            st = ""
            st = "select * from [Invoice_Bill] where [Inv_No]=" & txt_billno.Text & ""
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader
            While dr.Read()
                If dr.HasRows = True Then
                    txt_vendor.Text = dr("Vendor_Name")
                    txt_date.Text = Convert.ToDateTime(dr("Inv_Date"))
                    Bill_View.Rows.Add(1)
                    Bill_View.Rows(i).Cells(1).Value = dr("Barcode")
                    Bill_View.Rows(i).Cells(3).Value = dr("Brand_Name")
                    Bill_View.Rows(i).Cells(4).Value = dr("Product_Name")
                    Bill_View.Rows(i).Cells(5).Value = dr("Size")
                    Bill_View.Rows(i).Cells(6).Value = dr("Quantity")
                    Bill_View.Rows(i).Cells(7).Value = dr("Rate")
                    Bill_View.Rows(i).Cells(8).Value = dr("Amount")
                    Bill_View.Rows(i).Cells(9).Value = dr("TaxPer")
                    Bill_View.Rows(i).Cells(10).Value = dr("WholeSaleRate")
                    Bill_View.Rows(i).Cells(11).Value = dr("MarginPer")
                    Bill_View.Rows(i).Cells(12).Value = dr("RetailRate")
                    Bill_View.Rows(i).Cells(13).Value = dr("MarginAmount")
                    Bill_View.Rows(i).Cells(15).Value = dr("ProductTax")
                    Me.Bill_View.Rows(i).Cells(14).Value = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(9).Value)) / 100
                    Me.Bill_View.Rows(i).Cells(14).Value = Math.Round(Me.Bill_View.Rows(i).Cells(14).Value, 2)
                    i += 1
                End If
            End While
            dr.Close()
            discon_db()
            Call BillViewRowsEdit()
            Call total_amt()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Public Sub loadData()
        Try
            Dim count1 As Integer = 0
            count1 = Bill_View.Rows.Count - 2
            If count1 >= 0 Then
                While (count1 >= 0)
                    Bill_View.Rows.RemoveAt(count1)
                    count1 -= 1
                End While
            End If
            Dim i As Integer = 0
            con_db()
            st = ""
            st = "select * from [Invoice_Bill] where [Inv_No]=" & txt_billno.Text & ""
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader
            While dr.Read()
                If dr.HasRows = True Then
                    txt_vendor.Text = dr("Vendor_Name")
                    txt_date.Text = Convert.ToDateTime(dr("Inv_Date"))
                    Bill_View.Rows.Add(1)
                    Bill_View.Rows(i).Cells(1).Value = dr("Barcode")
                    Bill_View.Rows(i).Cells(3).Value = dr("Brand_Name")
                    Bill_View.Rows(i).Cells(4).Value = dr("Product_Name")
                    Bill_View.Rows(i).Cells(5).Value = dr("Size")
                    Bill_View.Rows(i).Cells(6).Value = dr("Quantity")
                    Bill_View.Rows(i).Cells(7).Value = dr("Rate")
                    Bill_View.Rows(i).Cells(8).Value = dr("Amount")
                    Bill_View.Rows(i).Cells(9).Value = dr("TaxPer")
                    Bill_View.Rows(i).Cells(10).Value = dr("WholeSaleRate")
                    Bill_View.Rows(i).Cells(11).Value = dr("MarginPer")
                    Bill_View.Rows(i).Cells(12).Value = dr("RetailRate")
                    Bill_View.Rows(i).Cells(13).Value = dr("MarginAmount")
                    Bill_View.Rows(i).Cells(15).Value = dr("ProductTax")
                    Me.Bill_View.Rows(i).Cells(14).Value = (Val(Me.Bill_View.Rows(i).Cells(7).Value) * Val(Me.Bill_View.Rows(i).Cells(9).Value)) / 100
                    Me.Bill_View.Rows(i).Cells(14).Value = Math.Round(Me.Bill_View.Rows(i).Cells(14).Value, 2)
                    i += 1
                End If
            End While
            dr.Close()
            discon_db()
            'Call BillViewRowsEdit()
            Call total_amt()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub txtDiscountPer_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscountPer.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtDiscountPer_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDiscountPer.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtDicountAmount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDicountAmount.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtDicountAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDicountAmount.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtDiscountPer_LostFocus(sender As Object, e As EventArgs) Handles txtDiscountPer.LostFocus
        Try
            Dim disamt, netamt As Double
            disamt = 0
            netamt = 0
            disamt = (Val(txt_net.Text) * Val(txtDiscountPer.Text)) / 100
            txtDicountAmount.Text = disamt
            netamt = Val(txt_net.Text) - Val(disamt)
            netamt = Math.Round(netamt, 2)
            txt_net.Text = Convert.ToString(netamt)
            Call BillViewRowsEdit()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txtDicountAmount_LostFocus(sender As Object, e As EventArgs) Handles txtDicountAmount.LostFocus
        Try
            Dim disamt, netamt, disPer As Double
            disamt = 0
            netamt = 0
            disPer = 0
            disPer = (Val(txtDicountAmount.Text) * 100) / Val(txt_net.Text)
            disPer = Math.Round(disPer, 2)
            txtDiscountPer.Text = Convert.ToString(disPer)
            netamt = Val(txt_net.Text) - Val(txtDicountAmount.Text)
            netamt = Math.Round(netamt, 2)
            txt_net.Text = Convert.ToString(netamt)
            Call BillViewRowsEdit()
            txt_net.Text = Convert.ToString(netamt)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
End Class