Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO
Imports CrystalDecisions.CrystalReports


Public Class Bill
    Dim st, st1, st2, st3 As String
    Dim cmd As New OleDbCommand
    Dim dr, dr1 As OleDbDataReader
    Dim daa As New OleDbDataAdapter
    Dim dss As New DataSet
    Dim qt As Double
    Dim no As Integer
    Dim Bill As New Bill_Report
    Dim Nbill As New Normal_Bill_Report
    Dim paymentNo As Double

    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Private Sub Invoice_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            rdgst.Checked = False
            rdnormal.Checked = True
            Call normalbill()

            ' txt_billno.Text = ""
            txt_date.Text = Now.Date
            txt_time.Text = Date.Now.ToShortTimeString
            'Call autono()
            txt_customer.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_customer.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData As New AutoCompleteStringCollection()
            getData(combData)
            txt_customer.AutoCompleteCustomSource = combData
            txt_customer.Focus()
            txt_mob.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_mob.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData1 As New AutoCompleteStringCollection()
            getData1(combData1)
            txt_mob.AutoCompleteCustomSource = combData1
            btn_print.Enabled = False
            btn_print.BackColor = Color.Gray
            lbllogin.Text = userlogin
            BtnUpdate.Enabled = False
            txtCardAmt.Text = "0.00"
            txtCashAmt.Text = "0.00"
            txt_mode.Text = "CASH"
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Public Sub getData(ByVal dataCollection As AutoCompleteStringCollection)
        Try

            Dim connetionString As String = Nothing
            Dim command As OleDbCommand
            Dim adapter As New OleDbDataAdapter()
            Dim ds As New DataSet()
            con_db()
            Dim sql As String = "SELECT DISTINCT [Customer_Name] FROM [Customer_Master_Table]"
            command = New OleDbCommand(sql, con)
            adapter.SelectCommand = command
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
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
    Public Sub getData1(ByVal dataCollection As AutoCompleteStringCollection)
        Try

            Dim connetionString As String = Nothing
            Dim command As OleDbCommand
            Dim adapter As New OleDbDataAdapter()
            Dim ds As New DataSet()
            con_db()
            Dim sql As String = "SELECT DISTINCT [Mobile] FROM [Customer_Master_Table]"
            command = New OleDbCommand(sql, con)
            adapter.SelectCommand = command
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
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

    Private Sub txt_mode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_mode.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_mode.SelectedIndexChanged
        Try
            If "CASH" = txt_mode.SelectedItem Then
                txt_receive_amt.Enabled = True
            ElseIf "CARD" = txt_mode.SelectedItem Or "PAYTM" = txt_mode.SelectedItem Then
                txt_receive_amt.Text = txt_net.Text
                txt_receive_amt.Enabled = True
            ElseIf "CREDIT" = txt_mode.SelectedItem Then
                txt_receive_amt.Text = " 0"
                txt_receive_amt.Enabled = True
                lbl_bal_amt.Text = "0"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

 
    Public Sub total_amt()
        Try
            Dim tot_qty As Integer = 0
            Dim tot As Double = 0
            Dim totmar As Double = 0
            Dim marperc As Double = 0
            Dim totpur As Double = 0
            Dim i As Integer = 0
            If Bill_View.Rows(Bill_View.CurrentRow.Index).IsNewRow <> True Then
                For i = 0 To Bill_View.Rows.Count - 1
                    tot_qty = tot_qty + Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                    tot = tot + Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                    totmar = totmar + Convert.ToDouble(Bill_View.Rows(i).Cells(10).Value)
                    totpur = totpur + Convert.ToDouble(Bill_View.Rows(i).Cells(11).Value)
                Next i
            End If
            If Bill_View.Rows.Count > 0 Then
                lbl_qty.Text = tot_qty.ToString()

                lbltotal.Text = tot.ToString()
                lblMargin.Text = Convert.ToString(totmar)
                txtMargin.Text = Convert.ToString(totmar)
                marperc = (Val(txtMargin.Text) * 100) / Val(totpur)
                marperc = Math.Round(marperc, 2)
                lblMarginPer.Text = Convert.ToString(marperc)
                Dim disc_amt As Double
                disc_amt = Convert.ToDouble(lbltotal.Text) * Convert.ToDouble(txt_tax_per.Text) / 100
                disc_amt = Math.Round(disc_amt, 2)
                txt_Tax_amt.Text = disc_amt.ToString()
                lbl_tot_cgst.Text = Math.Round(Val(txt_Tax_amt.Text) / 2, 2)
                lbl_tot_sgst.Text = Math.Round(Val(txt_Tax_amt.Text) / 2, 2)
                txt_Tax_amt.Text = Val(lbl_tot_cgst.Text) + Val(lbl_tot_sgst.Text)
                txt_net.Text = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
                Dim dis_amt As Double
                Dim gross_amt As Double
                dis_amt = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
                dis_amt = Math.Round(dis_amt, 2)
                gross_amt = dis_amt * Val(txt_discount.Text) / 100
                gross_amt = Math.Round(gross_amt, 2)
                txt_net.Text = dis_amt - gross_amt
                If gross_amt > 0 Then
                    txtDisc_Amt.Text = Convert.ToString(gross_amt)
                End If
                txt_net.Text = Math.Round(Convert.ToDouble(txt_net.Text), 2)
            End If
            txt_receive_amt.Text = txt_net.Text
            If txt_mode.SelectedItem = "CASH" Then
                txtCashAmt.Text = txt_net.Text
            End If
            If txt_mode.SelectedItem = "CARD" Then
                txtCardAmt.Text = txt_net.Text
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub txt_disc_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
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
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_tax_per_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_tax_per.LostFocus
        Dim disc_amt As Double
        Try
            If txt_tax_per.Text = "" Then
                MsgBox("Please check the Tax Percentage")
                txt_tax_per.Text = 0
            Else
                disc_amt = Convert.ToDouble(lbltotal.Text) * Convert.ToDouble(txt_tax_per.Text) / 100
                disc_amt = Math.Round(disc_amt, 2)
                txt_Tax_amt.Text = Convert.ToString(disc_amt)
                lbl_tot_cgst.Text = Math.Round(Val(txt_Tax_amt.Text) / 2, 2)
                lbl_tot_sgst.Text = Math.Round(Val(txt_Tax_amt.Text) / 2, 2)
                txt_Tax_amt.Text = Val(lbl_tot_cgst.Text) + Val(lbl_tot_sgst.Text)
                txt_net.Text = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
            End If
            txt_net.Text = Val(txt_net.Text) - Val(txtDisc_Amt.Text)
            txt_receive_amt.Text = txt_net.Text
            If txt_mode.SelectedItem = "CASH" Then
                txtCashAmt.Text = txt_net.Text
            End If
            If txt_mode.SelectedItem = "CARD" Then
                txtCardAmt.Text = txt_net.Text
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub txt_receive_amt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_receive_amt.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_receive_amt_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_receive_amt.LostFocus
        Try
            If Val(txt_receive_amt.Text) >= Val(txt_net.Text) Then
                lbl_bal_amt.Text = (Convert.ToDouble(txt_receive_amt.Text) - Convert.ToDouble(txt_net.Text)).ToString()
                lbl_bal_amt.Text = Math.Round(Convert.ToDouble(lbl_bal_amt.Text), 2)
            Else
                lbl_bal_amt.Text = (Convert.ToDouble(txt_net.Text) - Convert.ToDouble(txt_receive_amt.Text)).ToString()
                lbl_bal_amt.Text = Math.Round(Convert.ToDouble(lbl_bal_amt.Text), 2)
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try

    End Sub

    Private Sub btn_casgh_paid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_casgh_paid.Click
        Try
            Dim discountPerc, discountAmnt, marginPerc, marginAmnt, puramt As Double
            Dim dt As New DateTime
            dt = Convert.ToDateTime(txt_date.Text)
            If rdgst.Checked = False And rdnormal.Checked = False Then
                MsgBox("Please Select the GST Bill or Normal Bill")
                'ElseIf txt_customer.Text = "" Then
                '    MsgBox("Please Type the Customer Name")
                'ElseIf txt_mode.Text = "---SELECT---" Then
                '    MsgBox("Please Select the Payment Mode")
            ElseIf Bill_View.Rows(0).Cells(1).Value = "" And Bill_View.Rows(0).Cells(2).Value = "" And Bill_View.Rows(0).Cells(6).Value = "" Then
                MsgBox("Please Enter the Product")
            Else
                st = ""
                Dim cuscode As String
                cuscode = Convert.ToString(autono("Customer_Code", "Customer_Master_Table"))
                If txt_mob.Text = "" Then
                    txt_mob.Text = cuscode
                End If
                con_db()
                st = "select * from [Customer_Master_Table] where [Customer_Name]='" & txt_customer.Text & "' and [Mobile]='" & txt_mob.Text & "'"
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader()
                dr.Read()
                If dr.HasRows = False Then
                    dr.Close()
                    st = ""
                    st = "insert into [Customer_Master_Table] values(" & cuscode & ",'" & txt_customer.Text & "','" & txtAddress.Text & "','','" & txt_Aadhaar.Text & "','','" & txt_mob.Text & "')"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()
                End If
                dr.Close()
                con.Close()
                discountAmnt = Convert.ToDouble(txtDisc_Amt.Text)
                If rdgst.Checked = True Then
                    If txt_customer.Text = "" Then
                        If txt_customer.Text = True Then
                            ErrorProvider1.SetError(txt_customer, "Enter the CustomerName")
                        End If
                    ElseIf txt_mode.Text = "---SELECT---" Then
                        MsgBox("Please Select the Payment Mode")
                    Else
                        con_db()
                        str = ""
                        str = "select * from [Bill] where [Bill_No]=" & txt_billno.Text & ""
                        cmd = New OleDbCommand(str, con)
                        Dim bdr As OleDbDataReader
                        bdr = cmd.ExecuteReader
                        bdr.Read()
                        If bdr.HasRows = True Then
                            MsgBox("Already Exist")
                            bdr.Close()
                            con.Close()
                        Else
                            bdr.Close()
                            con.Close()
                            ErrorProvider1.Dispose()
                            Dim barcode, brand, product, size As String
                            Dim qty, rate, amt As Double
                            For i = 0 To Bill_View.Rows.Count - 1
                                If Bill_View.Rows(i).Cells(1).Value = "" And Bill_View.Rows(i).Cells(2).Value = "" And Bill_View.Rows(i).Cells(3).Value = "" And Bill_View.Rows(i).Cells(4).Value = "" Then
                                    MsgBox("Saved")
                                    Exit For
                                Else
                                    barcode = Bill_View.Rows(i).Cells(1).Value
                                    brand = Bill_View.Rows(i).Cells(3).Value
                                    product = Bill_View.Rows(i).Cells(4).Value
                                    '                  material = Bill_View.Rows(i).Cells(3).Value
                                    size = Bill_View.Rows(i).Cells(5).Value
                                    qty = Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                                    rate = Convert.ToDouble(Bill_View.Rows(i).Cells(7).Value)
                                    amt = Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                                    marginPerc = Convert.ToDouble(Bill_View.Rows(i).Cells(9).Value)
                                    marginAmnt = Convert.ToDouble(Bill_View.Rows(i).Cells(10).Value)
                                    puramt = Convert.ToDouble(Bill_View.Rows(i).Cells(11).Value)
                                    If discountAmnt > 0 Then
                                        If marginAmnt > discountAmnt Then
                                            marginAmnt = marginAmnt - discountAmnt
                                            discountAmnt = 0
                                            marginPerc = marginAmnt * 100 / puramt
                                        Else
                                            discountAmnt = discountAmnt - marginAmnt
                                            marginAmnt = 0
                                            marginPerc = 0
                                        End If
                                    End If
                                    con_db()
                                    st = "insert into [Bill] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & txt_time.Text & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "','" & txt_mob.Text & "','" & txt_Aadhaar.Text & "','" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & "," & rate & "," & amt & "," & lbltotal.Text & "," & txt_tax_per.Text & "," & lbl_tot_cgst.Text & "," & lbl_tot_sgst.Text & "," & txt_Tax_amt.Text & "," & txtDisc_Amt.Text & "," & txt_net.Text & ",'" & lbllogin.Text & "'," & txt_discount.Text & "," & marginPerc & "," & marginAmnt & ")"
                                    cmd = New OleDbCommand(st, con)
                                    cmd.ExecuteNonQuery()

                                    st1 = ""
                                    st1 = "select * from [Product_Master_Table] where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                    cmd = New OleDbCommand(st1, con)
                                    dr1 = cmd.ExecuteReader()
                                    If dr1.Read Then
                                        qt = Convert.ToDouble(dr1("Quantity").ToString())
                                        dr1.Close()
                                        qt = qt - qty
                                        st2 = ""
                                        st2 = "update [Product_Master_Table] set [Quantity]=" & qt & " where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                        cmd = New OleDbCommand(st2, con)
                                        cmd.ExecuteNonQuery()
                                    End If
                                    discon_db()
                                End If
                            Next
                            If txt_mode.SelectedItem = "CASH" Or txt_mode.SelectedItem = "CARD" Or txt_mode.SelectedItem = "PAYTM" Then
                                con_db()
                                st = ""
                                st = "insert into [Bill_Table] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_net.Text & ",0,'CLOSE'," & lblMarginPer.Text & "," & txtMargin.Text & ",'" & txt_mob.Text & "'," & txtCashAmt.Text & "," & txtCardAmt.Text & ")"
                                cmd = New OleDbCommand(st, con)
                                cmd.ExecuteNonQuery()
                                discon_db()
                            ElseIf txt_mode.SelectedItem = "CREDIT" Then
                                Dim balance As Double
                                balance = Val(txt_net.Text) - Val(txt_receive_amt.Text)
                                con_db()
                                st = ""
                                st = "insert into [Bill_Table] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_receive_amt.Text & "," & balance & ",'PENDING'," & lblMarginPer.Text & "," & txtMargin.Text & ",'" & txt_mob.Text & "'," & txtCashAmt.Text & "," & txtCardAmt.Text & ")"
                                cmd = New OleDbCommand(st, con)
                                cmd.ExecuteNonQuery()
                                If Val(txt_receive_amt.Text) > 0 Then
                                    st = ""
                                    st = "insert into [GSTCustomerPayment] values(" & paymentNo & ",'" & dt.ToString("MM/dd/yyyy") & "'," & txt_billno.Text & ",'" & txt_customer.Text & "'," & txt_net.Text & "," & txt_receive_amt.Text & "," & balance & ")"
                                    cmd = New OleDbCommand(st, con)
                                    cmd.ExecuteNonQuery()
                                End If
                                discon_db()
                            End If
                        End If
                        btn_print.Enabled = True
                        btn_print.BackColor = Color.FromArgb(255, 128, 0)
                    End If
                ElseIf rdnormal.Checked = True Then
                    If txt_customer.Text = " " Then
                        If txt_customer.Text = True Then
                            ErrorProvider1.SetError(txt_customer, "Enter the CustomerName")
                        End If
                    ElseIf txt_mode.Text = "---SELECT---" Then
                        MsgBox("Please Select the Payment Mode")
                    Else
                        con_db()
                        str = ""
                        str = "select * from [NormalBill] where [Bill_No]=" & txt_billno.Text & ""
                        cmd = New OleDbCommand(str, con)
                        Dim bdr As OleDbDataReader
                        bdr = cmd.ExecuteReader
                        bdr.Read()
                        If bdr.HasRows = True Then
                            MsgBox("Already Exist")
                            bdr.Close()
                            con.Close()
                        Else
                            bdr.Close()
                            con.Close()
                            ErrorProvider1.Dispose()
                            Dim barcode, brand, product, size As String
                            Dim qty, rate, amt As Double
                            For i = 0 To Bill_View.Rows.Count - 1
                                If Bill_View.Rows(i).Cells(1).Value = "" And Bill_View.Rows(i).Cells(2).Value = "" And Bill_View.Rows(i).Cells(3).Value = "" And Bill_View.Rows(i).Cells(4).Value = "" Then
                                    MsgBox("Saved")
                                    Exit For
                                Else
                                    barcode = Bill_View.Rows(i).Cells(1).Value
                                    brand = Bill_View.Rows(i).Cells(3).Value
                                    product = Bill_View.Rows(i).Cells(4).Value
                                    '                  material = Bill_View.Rows(i).Cells(3).Value
                                    size = Bill_View.Rows(i).Cells(5).Value
                                    qty = Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                                    rate = Convert.ToDouble(Bill_View.Rows(i).Cells(7).Value)
                                    amt = Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                                    marginPerc = Convert.ToDouble(Bill_View.Rows(i).Cells(9).Value)
                                    marginAmnt = Convert.ToDouble(Bill_View.Rows(i).Cells(10).Value)
                                    puramt = Convert.ToDouble(Bill_View.Rows(i).Cells(11).Value)
                                    If discountAmnt > 0 Then
                                        If marginAmnt > discountAmnt Then
                                            marginAmnt = marginAmnt - discountAmnt
                                            discountAmnt = 0
                                            marginPerc = marginAmnt * 100 / puramt
                                        Else
                                            discountAmnt = discountAmnt - marginAmnt
                                            marginAmnt = 0
                                            marginPerc = 0
                                        End If
                                    End If
                                    con_db()
                                    st = "insert into [NormalBill] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & txt_time.Text & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "','" & txt_mob.Text & "','" & txt_Aadhaar.Text & "','" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & "," & rate & "," & amt & "," & lbltotal.Text & "," & txt_tax_per.Text & "," & lbl_tot_cgst.Text & "," & lbl_tot_sgst.Text & "," & txt_Tax_amt.Text & "," & txtDisc_Amt.Text & "," & txt_net.Text & ",'" & lbllogin.Text & "'," & txt_discount.Text & "," & marginPerc & "," & marginAmnt & ")"
                                    cmd = New OleDbCommand(st, con)
                                    cmd.ExecuteNonQuery()

                                    st1 = ""
                                    st1 = "select * from [Product_Master_Table] where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                    cmd = New OleDbCommand(st1, con)
                                    dr1 = cmd.ExecuteReader()
                                    If dr1.Read Then
                                        qt = Convert.ToDouble(dr1("Quantity").ToString())
                                        dr1.Close()
                                        qt = qt - qty
                                        st2 = ""
                                        st2 = "update [Product_Master_Table] set [Quantity]=" & qt & " where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                        cmd = New OleDbCommand(st2, con)
                                        cmd.ExecuteNonQuery()
                                    End If
                                    discon_db()
                                End If
                            Next
                            If txt_mode.SelectedItem = "CASH" Or txt_mode.SelectedItem = "CARD" Or txt_mode.SelectedItem = "PAYTM" Then
                                con_db()
                                st = ""
                                st = "insert into [Normal_Bill_Table] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_net.Text & ",0,'CLOSE'," & lblMarginPer.Text & "," & txtMargin.Text & ",'" & txt_mob.Text & "'," & txtCashAmt.Text & "," & txtCardAmt.Text & ")"
                                cmd = New OleDbCommand(st, con)
                                cmd.ExecuteNonQuery()
                                discon_db()
                            ElseIf txt_mode.SelectedItem = "CREDIT" Then
                                Dim balance As Double
                                balance = Val(txt_net.Text) - Val(txt_receive_amt.Text)
                                con_db()
                                st = ""
                                st = "insert into [Normal_Bill_Table] values(" & txt_billno.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_receive_amt.Text & "," & balance & ",'PENDING'," & lblMarginPer.Text & "," & txtMargin.Text & ",'" & txt_mob.Text & "'," & txtCashAmt.Text & "," & txtCardAmt.Text & ")"
                                cmd = New OleDbCommand(st, con)
                                cmd.ExecuteNonQuery()
                                If Val(txt_receive_amt.Text) > 0 Then
                                    st = ""
                                    st = "insert into [CustomerPayment] values(" & paymentNo & ",'" & dt.ToString("MM/dd/yyyy") & "'," & txt_billno.Text & ",'" & txt_customer.Text & "'," & txt_net.Text & "," & txt_receive_amt.Text & "," & balance & ")"
                                    cmd = New OleDbCommand(st, con)
                                    cmd.ExecuteNonQuery()
                                End If
                                discon_db()
                            End If
                        End If
                        btn_print.Enabled = True
                        btn_print.BackColor = Color.FromArgb(255, 128, 0)
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Private Sub Paymentautono()
        'Dim no As Integer
        Try

            con_db()
            str = ""
            str = "select [Payment_No] from [CustomerPayment] order by [Payment_No] desc"
            cmd = New OleDbCommand(str, con)
            no = cmd.ExecuteScalar()
            If no > 0 Then
                paymentNo = Val(no) + 1
            Else
                paymentNo = 1
            End If
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try

    End Sub

    Private Sub btn_new_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_new.Click
        Try
            BtnUpdate.Enabled = False
            txt_mob.Text = "0"
            txtAddress.Text = ""
            txt_Aadhaar.Text = ""
            rdgst.Checked = False
            rdnormal.Checked = True
            ' txt_billno.Text = ""
            'Call autono()
            Bill_View.Rows.Clear()
            txt_receive_amt.Text = ""
            lbl_bal_amt.Text = "0"
            txt_customer.Text = ""
            txt_tax_per.Text = ""
            txt_mode.Text = "CASH"
            ' txt_mode.Text = "---SELECT---"
            lbltotal.Text = ""
            lbltotal.Text = "0.00"
            txt_tax_per.Text = ""
            txt_tax_per.Text = "0"
            lbl_tot_cgst.Text = ""
            lbl_tot_cgst.Text = "0.00"
            lbl_tot_sgst.Text = ""
            lbl_tot_sgst.Text = "0.00"
            txt_Tax_amt.Text = ""
            txt_Tax_amt.Text = "0.00"
            txt_discount.Text = ""
            txt_discount.Text = "0"
            txt_net.Text = ""
            txt_net.Text = "0.00"
            txtMargin.Text = "0.00"
            lblMargin.Text = "0.00"
            lblMarginPer.Text = "0.00"
            CheckBox1.Checked = False
            CheckBox2.Checked = False
            qt = 0
            txtAvailQty.Text = "0"
            'cbx_tax.Text = "--SELECT--"
            'txt_Tax_amt.Text = "0.00"
            btn_print.Enabled = False
            btn_print.BackColor = Color.Gray
            txtDisc_Amt.Text = "0.00"
            txtCardAmt.Text = "0.00"
            txtCashAmt.Text = "0.00"
            txt_customer.Text = "Customer"
            Call normalbill()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub
    Private Sub btn_print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print.Click
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            If rdgst.Checked = True Then

                con_db()
                str = "select * from [Bill] where [Bill_No]=" & txt_billno.Text & ""
                daa = New OleDbDataAdapter(str, con)
                dss.Clear()
                daa.Fill(dss, "Bill")
                Bill.Database.Tables(0).SetDataSource(dss)
                Bill.PrintToPrinter(1, True, 0, 0)
                discon_db()
            ElseIf rdnormal.Checked = True Then
                con_db()
                str = "select * from [NormalBill] where [Bill_No]=" & txt_billno.Text & ""
                daa = New OleDbDataAdapter(str, con)
                dss.Clear()
                daa.Fill(dss, "NormalBill")
                Nbill.Database.Tables(0).SetDataSource(dss)
                Nbill.PrintToPrinter(1, True, 0, 0)
                discon_db()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub txt_customer_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_customer.KeyDown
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

    Private Sub Bill_View_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)
        Try
            If Bill_View.CurrentCell.ColumnIndex = 0 Then
                If Bill_View.Columns(0).Name = "btndelete" Then
                    MsgBox("Product deleted")
                    Bill_View.Rows.RemoveAt(e.RowIndex)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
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

    Private Sub Bill_View_CellContentClick1(sender As Object, e As DataGridViewCellEventArgs) Handles Bill_View.CellContentClick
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


    Private Sub Bill_View_CellEndEdit1(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Bill_View.CellEndEdit

        Try
            Dim mr As Double
            con_db()
            st = ""
            st = "select * from [Product_Master_Table] where [Barcode]='" & Me.Bill_View.Rows(e.RowIndex).Cells(1).Value & "'"
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader()
            While (dr.Read())

                Me.Bill_View.Rows(e.RowIndex).Cells(1).Value = Convert.ToString(dr("Barcode"))
                Me.Bill_View.Rows(e.RowIndex).Cells(2).Value = Convert.ToString(dr("Description"))
                Me.Bill_View.Rows(e.RowIndex).Cells(3).Value = Convert.ToString(dr("Brand_Name"))
                Me.Bill_View.Rows(e.RowIndex).Cells(4).Value = Convert.ToString(dr("Product_Name"))
                Me.Bill_View.Rows(e.RowIndex).Cells(5).Value = Convert.ToString(dr("Size"))
                Me.Bill_View.Rows(e.RowIndex).Cells(7).Value = Convert.ToString(dr("Retail"))
                Me.Bill_View.Rows(e.RowIndex).Cells(9).Value = Convert.ToString(dr("MarginPer"))
                Me.Bill_View.Rows(e.RowIndex).Cells(10).Value = Convert.ToString(dr("MarginAmount"))
                Me.Bill_View.Rows(e.RowIndex).Cells(11).Value = Convert.ToString(dr("MRP"))
                txtAvailQty.Text = Convert.ToString(dr("Quantity"))
            End While
            discon_db()
            Me.Bill_View.Rows(e.RowIndex).Cells(8).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(6).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(7).Value)
            Me.Bill_View.Rows(e.RowIndex).Cells(9).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(9).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(6).Value)
            Me.Bill_View.Rows(e.RowIndex).Cells(10).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(10).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(6).Value)
            Me.Bill_View.Rows(e.RowIndex).Cells(11).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(11).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(6).Value)
            Call total_amt()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_mob_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_mob.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_discount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_discount.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub txt_discount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_discount.LostFocus
        Try
            Dim dis_amt As Double
            Dim gross_amt As Double
            Dim marperc As Double
            Dim tot As Double = 0
            Dim totmar As Double = 0
            Dim totpur As Double = 0
            Dim i As Integer = 0
            If Bill_View.Rows(Bill_View.CurrentRow.Index).IsNewRow <> True Then
                For i = 0 To Bill_View.Rows.Count - 1
                    tot = tot + Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                    totmar = totmar + Convert.ToDouble(Bill_View.Rows(i).Cells(10).Value)
                    totpur = totpur + Convert.ToDouble(Bill_View.Rows(i).Cells(11).Value)
                Next i
            End If
            dis_amt = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
            dis_amt = Math.Round(dis_amt, 2)
            gross_amt = dis_amt * Val(txt_discount.Text) / 100
            gross_amt = Math.Round(gross_amt, 2)
            txtDisc_Amt.Text = Convert.ToString(gross_amt)
            txt_net.Text = dis_amt - Val(txtDisc_Amt.Text)
            txt_net.Text = Math.Round(Convert.ToDouble(txt_net.Text), 2)
            txtMargin.Text = Val(lblMargin.Text) - Val(txtDisc_Amt.Text)
            marperc = (Val(txtMargin.Text) * 100) / Val(totpur)
            marperc = Math.Round(marperc, 2)
            lblMarginPer.Text = Convert.ToString(marperc)
            txt_receive_amt.Text = txt_net.Text
            If txt_mode.SelectedItem = "CASH" Then
                txtCashAmt.Text = txt_net.Text
            End If
            If txt_mode.SelectedItem = "CARD" Then
                txtCardAmt.Text = txt_net.Text
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Public Sub normalbill()
        Try
            con_db()
            str = "select [Bill_No] from [NormalBill] order by [Bill_No] desc"
            cmd = New OleDbCommand(str, con)
            no = cmd.ExecuteScalar()
            If no > 0 Then
                txt_billno.Text = Val(no) + 1
            Else
                txt_billno.Text = 1
            End If
            discon_db()
            txt_tax_per.Enabled = False
            paymentNo = autono("Payment_No", "CustomerPayment")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Private Sub rdnormal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdnormal.CheckedChanged
        Try
            con_db()
            str = "select [Bill_No] from [NormalBill] order by [Bill_No] desc"
            cmd = New OleDbCommand(str, con)
            no = cmd.ExecuteScalar()
            If no > 0 Then
                txt_billno.Text = Val(no) + 1
            Else
                txt_billno.Text = 1
            End If
            discon_db()
            txt_tax_per.Enabled = False
            paymentNo = autono("Payment_No", "CustomerPayment")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub rdgst_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdgst.CheckedChanged
        Try

            con_db()
            str = "select [Bill_No] from [Bill] order by [Bill_No] desc"
            cmd = New OleDbCommand(str, con)
            no = cmd.ExecuteScalar()
            If no > 0 Then
                txt_billno.Text = Val(no) + 1
            Else
                txt_billno.Text = 1
            End If
            discon_db()
            txt_tax_per.Enabled = True
            paymentNo = autono("Payment_No", "GSTCustomerPayment")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_edit_Click(sender As Object, e As EventArgs) Handles btn_edit.Click
        Try
            txt_billno.Enabled = True
            txt_billno.Text = ""
            txt_billno.Focus()
            BtnUpdate.Enabled = True
            btn_casgh_paid.Enabled = False
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_billno_LostFocus(sender As Object, e As EventArgs) Handles txt_billno.LostFocus
        Try
            If rdgst.Checked = True Then
                con_db()
                st = ""
                st = "select * from [Bill] where [Bill_No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader()
                Dim i As Integer = 0
                While (dr.Read())
                    txt_date.Text = Convert.ToDateTime(dr("Bill_Date"))
                    txt_customer.Text = Convert.ToString(dr("Customer_Name"))
                    txt_mob.Text = Convert.ToString(dr("MobileNo"))
                    txt_Aadhaar.Text = Convert.ToString(dr("AadhaarNo"))
                    Bill_View.Rows.Add(1)
                    Bill_View.Rows(i).Cells(1).Value = Convert.ToString(dr("Barcode"))
                    Bill_View.Rows(i).Cells(2).Value = Convert.ToString(dr("Brand_Name") & dr("Product_Name") & dr("Size"))
                    Bill_View.Rows(i).Cells(3).Value = Convert.ToString(dr("Brand_Name"))
                    Bill_View.Rows(i).Cells(4).Value = Convert.ToString(dr("Product_Name"))
                    Bill_View.Rows(i).Cells(5).Value = Convert.ToString(dr("Size"))
                    Bill_View.Rows(i).Cells(6).Value = Convert.ToString(dr("Quantity"))
                    Bill_View.Rows(i).Cells(7).Value = Convert.ToString(dr("Rate"))
                    Bill_View.Rows(i).Cells(8).Value = Convert.ToString(dr("Amount"))
                    lbltotal.Text = Convert.ToString(dr("Total_Amount"))
                    txt_tax_per.Text = Convert.ToString(dr("Tax_Per"))
                    lbl_tot_cgst.Text = Convert.ToString(dr("Tot_CGST"))
                    lbl_tot_sgst.Text = Convert.ToString(dr("Tot_SGST"))
                    txt_Tax_amt.Text = Convert.ToString(dr("Tax_Amount"))
                    txt_discount.Text = Convert.ToString(dr("DiscountPer"))
                    txtDisc_Amt.Text = Convert.ToString(dr("Discount"))
                    txt_net.Text = Convert.ToString(dr("Net_Amount"))
                    i += 1
                End While
                dr.Close()
                Dim dr1, dr2 As OleDbDataReader
                st = ""
                st = "select * from [Bill_Table] where [Bill_No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st, con)
                dr1 = cmd.ExecuteReader
                dr1.Read()
                If dr1.HasRows = True Then
                    txt_mode.Text = Convert.ToString(dr1("Mode"))
                    txt_receive_amt.Text = Convert.ToString(dr1("Received_Amount"))
                End If
                dr1.Close()
                con.Close()
            ElseIf rdnormal.Checked = True Then
                con_db()
                st = ""
                st = "select * from [NormalBill] where [Bill_No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader
                Dim i As Integer = 0
                While (dr.Read())
                    txt_date.Text = Convert.ToDateTime(dr("Bill_Date"))
                    txt_customer.Text = Convert.ToString(dr("Customer_Name"))
                    txt_mob.Text = Convert.ToString(dr("MobileNo"))
                    txt_Aadhaar.Text = Convert.ToString(dr("AadhaarNo"))
                    Bill_View.Rows.Add(1)
                    Bill_View.Rows(i).Cells(1).Value = Convert.ToString(dr("Barcode"))
                    Bill_View.Rows(i).Cells(2).Value = Convert.ToString(dr("Brand_Name") & dr("Product_Name") & dr("Size"))
                    Bill_View.Rows(i).Cells(3).Value = Convert.ToString(dr("Brand_Name"))
                    Bill_View.Rows(i).Cells(4).Value = Convert.ToString(dr("Product_Name"))
                    Bill_View.Rows(i).Cells(5).Value = Convert.ToString(dr("Size"))
                    Bill_View.Rows(i).Cells(6).Value = Convert.ToString(dr("Quantity"))
                    Bill_View.Rows(i).Cells(7).Value = Convert.ToString(dr("Rate"))
                    Bill_View.Rows(i).Cells(8).Value = Convert.ToString(dr("Amount"))
                    lbltotal.Text = Convert.ToString(dr("Total_Amount"))
                    txt_tax_per.Text = Convert.ToString(dr("Tax_Per"))
                    lbl_tot_cgst.Text = Convert.ToString(dr("Tot_CGST"))
                    lbl_tot_sgst.Text = Convert.ToString(dr("Tot_SGST"))
                    txt_Tax_amt.Text = Convert.ToString(dr("Tax_Amount"))
                    txt_discount.Text = Convert.ToString(dr("DiscountPer"))
                    txtDisc_Amt.Text = Convert.ToString(dr("Discount"))
                    txt_net.Text = Convert.ToString(dr("Net_Amount"))
                    i += 1
                End While
                dr.Close()
                Dim dr1 As OleDbDataReader
                st = ""
                st = "select [Mode],[Received_Amount] from [Normal_Bill_Table] where [Bill_No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st, con)
                dr1 = cmd.ExecuteReader
                dr1.Read()
                txt_mode.Text = Convert.ToString(dr1("Mode"))
                txt_receive_amt.Text = Convert.ToString(dr1("Received_Amount"))
                dr1.Close()
                con.Close()
            End If
        Catch ex As Exception
            'MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub txtDisc_Amt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDisc_Amt.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtDisc_Amt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDisc_Amt.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtDisc_Amt_LostFocus(sender As Object, e As EventArgs) Handles txtDisc_Amt.LostFocus
        Try
            Dim tot As Double = 0
            Dim totmar As Double = 0
            Dim marperc As Double = 0
            Dim totpur As Double = 0
            Dim i As Integer = 0
            If Bill_View.Rows(Bill_View.CurrentRow.Index).IsNewRow <> True Then
                For i = 0 To Bill_View.Rows.Count - 1
                    tot = tot + Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                    totmar = totmar + Convert.ToDouble(Bill_View.Rows(i).Cells(10).Value)
                    totpur = totpur + Convert.ToDouble(Bill_View.Rows(i).Cells(11).Value)
                Next i
            End If
            Dim dis_amt As Double
            dis_amt = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
            dis_amt = Math.Round(dis_amt, 2)
            Dim discper As Double
            discper = Val(txtDisc_Amt.Text) * 100 / Val(dis_amt)
            discper = Math.Round(discper, 2)
            txt_discount.Text = Convert.ToString(discper)
            txt_net.Text = dis_amt - Val(txtDisc_Amt.Text)
            txt_net.Text = Math.Round(Convert.ToDouble(txt_net.Text), 2)
            txtMargin.Text = Val(lblMargin.Text) - Val(txtDisc_Amt.Text)
            marperc = (Val(txtMargin.Text) * 100) / Val(totpur)
            marperc = Math.Round(marperc, 2)
            lblMarginPer.Text = Convert.ToString(marperc)
            txt_receive_amt.Text = txt_net.Text
            If txt_mode.SelectedItem = "CASH" Then
                txtCashAmt.Text = txt_net.Text
            End If
            If txt_mode.SelectedItem = "CARD" Then
                txtCardAmt.Text = txt_net.Text
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        Try
            If rdgst.Checked = True Then
                Dim stt As String
                Dim dap As New OleDbDataAdapter
                Dim das As New DataSet
                Dim edititemcode, size As String
                Dim editqty As Double
                Dim drr As OleDbDataReader
                Dim bdt As New DateTime
                Dim recvamt As Double
                con_db()
                stt = ""
                stt = "Select [Received_Amount] from [Bill_Table] where [Bill_No]='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(stt, con)
                recvamt = Convert.ToDouble(cmd.ExecuteScalar())

                stt = ""
                stt = "select * from [Bill] where [Bill_N]o='" & txt_billno.Text & "'"
                dap = New OleDbDataAdapter(stt, con)
                das.Clear()
                dap.Fill(das, "[Bill]")
                For j = 0 To das.Tables(0).Rows.Count - 1
                    bdt = Convert.ToDateTime(das.Tables(0).Rows(j)(1).ToString())
                    edititemcode = ""
                    edititemcode = das.Tables(0).Rows(j)(7).ToString()
                    editqty = 0
                    editqty = Convert.ToDouble(das.Tables(0).Rows(j)(11).ToString())
                    Dim qtystock As Double = 0
                    Dim currqty As Double = 0
                    str = ""
                    str = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & edititemcode & "'"
                    cmd = New OleDbCommand(str, con)
                    drr = cmd.ExecuteReader
                    drr.Read()
                    If drr.HasRows = True Then
                        qtystock = drr("Quantity")
                    End If
                    drr.Close()
                    'Stock quantity reduced
                    'If qtystock > toqt Then
                    currqty = qtystock + editqty
                    Dim dt1, dt2 As DateTime
                    dt1 = Now.Date
                    ' con_db()

                    st = ""
                    st = "update [Product_Master_Table] set [Quantity]=" & currqty & " where [Barcode]='" & edititemcode & "'"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()

                Next
                stt = ""
                stt = "delete from [Bill] where [Bill_No]='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(stt, con)
                cmd.ExecuteNonQuery()
                stt = ""
                stt = "delete from [Bill_Table] where [Bill_No]='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(stt, con)
                cmd.ExecuteNonQuery()
                stt = ""
                stt = "delete from [GSTCustomerPayment] where [Bill_No]='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(stt, con)
                cmd.ExecuteNonQuery()
                con.Close()
                Dim barcode, brand, product As String
                Dim qty, rate, amt As Double
                For i = 0 To Bill_View.Rows.Count - 1
                    If Bill_View.Rows(i).Cells(1).Value = "" And Bill_View.Rows(i).Cells(2).Value = "" And Bill_View.Rows(i).Cells(3).Value = "" And Bill_View.Rows(i).Cells(4).Value = "" Then
                        MsgBox("Saved")
                        Exit For
                    Else
                        barcode = Bill_View.Rows(i).Cells(1).Value
                        brand = Bill_View.Rows(i).Cells(3).Value
                        product = Bill_View.Rows(i).Cells(4).Value
                        '                  material = Bill_View.Rows(i).Cells(3).Value
                        size = Bill_View.Rows(i).Cells(5).Value
                        qty = Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                        rate = Convert.ToDouble(Bill_View.Rows(i).Cells(7).Value)
                        amt = Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                        con_db()
                        st = "insert into [Bill] values(" & txt_billno.Text & ",'" & bdt.ToString("MM/dd/yyyy") & "','" & txt_time.Text & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "','" & txt_mob.Text & "','" & txt_Aadhaar.Text & "','" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & "," & rate & "," & amt & "," & lbltotal.Text & "," & txt_tax_per.Text & "," & lbl_tot_cgst.Text & "," & lbl_tot_sgst.Text & "," & txt_Tax_amt.Text & "," & txtDisc_Amt.Text & "," & txt_net.Text & ",'" & lbllogin.Text & "'," & txt_discount.Text & ")"
                        cmd = New OleDbCommand(st, con)
                        cmd.ExecuteNonQuery()

                        st1 = ""
                        st1 = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                        cmd = New OleDbCommand(st1, con)
                        dr1 = cmd.ExecuteReader()
                        If dr1.Read Then
                            qt = Convert.ToDouble(dr1("Quantity").ToString())
                            dr1.Close()
                            qt = qt - qty
                            st2 = ""
                            st2 = "update [Product_Master_Table] set [Quantity]=" & qt & " where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()
                        End If
                        discon_db()
                    End If
                Next
                If txt_mode.SelectedItem = "CASH" Or txt_mode.SelectedItem = "CARD" Or txt_mode.SelectedItem = "PAYTM" Then
                    con_db()
                    st = ""
                    st = "insert into [Bill_Table] values(" & txt_billno.Text & ",'" & bdt.ToString("MM/dd/yyyy") & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_net.Text & ",0,'CLOSE')"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()
                    discon_db()
                ElseIf txt_mode.SelectedItem = "CREDIT" Then
                    Dim balance As Double
                    Dim sts As String
                    If (Val(txt_net.Text) <= Val(recvamt)) Then
                        sts = "CLOSE"
                        balance = 0
                        txt_receive_amt.Text = txt_net.Text
                    Else
                        sts = "PENDING"
                        txt_receive_amt.Text = recvamt
                        balance = Val(txt_net.Text) - Val(recvamt)
                    End If
                    con_db()
                    st = ""
                    st = "insert into [Bill_Table] values(" & txt_billno.Text & ",'" & bdt.ToString("MM/dd/yyyy") & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_receive_amt.Text & "," & balance & ",'" & sts & "')"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()
                    discon_db()
                    Dim pno As Double
                    pno = autono("Payment_No", "GSTCustomerPayment")
                    con_db()
                    st = ""
                    st = "insert into [GSTCustomerPayment] values(" & pno & ",'" & bdt.ToString("MM/dd/yyyy") & "'," & txt_billno.Text & ",'" & txt_customer.Text & "'," & txt_net.Text & "," & txt_receive_amt.Text & "," & balance & ")"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()
                    discon_db()
                End If
            ElseIf rdnormal.Checked = True Then
                Dim stt As String
                Dim dap As New OleDbDataAdapter
                Dim das As New DataSet
                Dim edititemcode, size As String
                Dim editqty As Double
                Dim drr As OleDbDataReader
                Dim bdt As New DateTime
                Dim recvamt As Double
                con_db()
                stt = ""
                stt = "Select [Received_Amount] from [Normal_Bill_Table] where [Bill_No]='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(stt, con)
                recvamt = Convert.ToDouble(cmd.ExecuteScalar())

                stt = ""
                stt = "select * from [NormalBill] where [Bill_No]='" & txt_billno.Text & "'"
                dap = New OleDbDataAdapter(stt, con)
                das.Clear()
                dap.Fill(das, "[NormalBill]")
                For j = 0 To das.Tables(0).Rows.Count - 1
                    bdt = Convert.ToDateTime(das.Tables(0).Rows(j)(1).ToString())
                    edititemcode = ""
                    edititemcode = das.Tables(0).Rows(j)(7).ToString()
                    editqty = 0
                    editqty = Convert.ToDouble(das.Tables(0).Rows(j)(11).ToString())
                    Dim qtystock As Double = 0
                    Dim currqty As Double = 0
                    str = ""
                    str = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & edititemcode & "'"
                    cmd = New OleDbCommand(str, con)
                    drr = cmd.ExecuteReader
                    drr.Read()
                    If drr.HasRows = True Then
                        qtystock = drr("Quantity")
                    End If
                    drr.Close()
                    'Stock quantity reduced
                    'If qtystock > toqt Then
                    currqty = qtystock + editqty
                    Dim dt1, dt2 As DateTime
                    dt1 = Now.Date
                    ' con_db()

                    st = ""
                    st = "update [Product_Master_Table] set [Quantity]=" & currqty & " where [Barcode]='" & edititemcode & "'"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()

                Next
                stt = ""
                stt = "delete from [NormalBill] where [Bill_No]='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(stt, con)
                cmd.ExecuteNonQuery()
                stt = ""
                stt = "delete from [Normal_Bill_Table] where [Bill_No]='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(stt, con)
                cmd.ExecuteNonQuery()
                stt = ""
                stt = "delete from [CustomerPayment] where [Bill_No]='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(stt, con)
                cmd.ExecuteNonQuery()
                con.Close()
                If txt_customer.Text = " " Then
                    If txt_customer.Text = True Then
                        ErrorProvider1.SetError(txt_customer, "Enter the CustomerName")
                    End If
                ElseIf txt_mode.Text = "---SELECT---" Then
                    MsgBox("Please Select the Payment Mode")
                Else
                    ErrorProvider1.Dispose()
                    Dim barcode, brand, product As String
                    Dim qty, rate, amt As Double
                    For i = 0 To Bill_View.Rows.Count - 1
                        If Bill_View.Rows(i).Cells(1).Value = "" And Bill_View.Rows(i).Cells(2).Value = "" And Bill_View.Rows(i).Cells(3).Value = "" And Bill_View.Rows(i).Cells(4).Value = "" Then
                            MsgBox("Saved")
                            Exit For
                        Else
                            barcode = Bill_View.Rows(i).Cells(1).Value
                            brand = Bill_View.Rows(i).Cells(3).Value
                            product = Bill_View.Rows(i).Cells(4).Value
                            '                  material = Bill_View.Rows(i).Cells(3).Value
                            size = Bill_View.Rows(i).Cells(5).Value
                            qty = Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                            rate = Convert.ToDouble(Bill_View.Rows(i).Cells(7).Value)
                            amt = Convert.ToDouble(Bill_View.Rows(i).Cells(8).Value)
                            con_db()
                            st = "insert into [NormalBill] values(" & txt_billno.Text & ",'" & bdt.ToString("MM/dd/yyyy") & "','" & txt_time.Text & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "','" & txt_mob.Text & "','" & txt_Aadhaar.Text & "','" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & "," & rate & "," & amt & "," & lbltotal.Text & "," & txt_tax_per.Text & "," & lbl_tot_cgst.Text & "," & lbl_tot_sgst.Text & "," & txt_Tax_amt.Text & "," & txtDisc_Amt.Text & "," & txt_net.Text & ",'" & lbllogin.Text & "'," & txt_discount.Text & ")"
                            cmd = New OleDbCommand(st, con)
                            cmd.ExecuteNonQuery()

                            st1 = ""
                            st1 = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                            cmd = New OleDbCommand(st1, con)
                            dr1 = cmd.ExecuteReader()
                            If dr1.Read Then
                                qt = Convert.ToDouble(dr1("[Quantity]").ToString())
                                dr1.Close()
                                qt = qt - qty
                                st2 = ""
                                st2 = "update [Product_Master_Table] set [Quantity]=" & qt & " where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                cmd = New OleDbCommand(st2, con)
                                cmd.ExecuteNonQuery()
                            End If
                            discon_db()
                        End If
                    Next
                    If txt_mode.SelectedItem = "CASH" Or txt_mode.SelectedItem = "CARD" Or txt_mode.SelectedItem = "PAYTM" Then
                        con_db()
                        st = ""
                        st = "insert into [Normal_Bill_Table] values(" & txt_billno.Text & ",'" & bdt.ToString("MM/dd/yyyy") & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_net.Text & ",0,'CLOSE')"
                        cmd = New OleDbCommand(st, con)
                        cmd.ExecuteNonQuery()
                        discon_db()
                    ElseIf txt_mode.SelectedItem = "CREDIT" Then
                        Dim balance As Double
                        Dim sts As String
                        If (Val(txt_net.Text) <= Val(recvamt)) Then
                            sts = "CLOSE"
                            balance = 0
                            txt_receive_amt.Text = txt_net.Text
                        Else
                            sts = "PENDING"
                            txt_receive_amt.Text = recvamt
                            balance = Val(txt_net.Text) - Val(recvamt)
                        End If
                        con_db()
                        st = ""
                        st = "insert into [Normal_Bill_Table] values(" & txt_billno.Text & ",'" & bdt.ToString("MM/dd/yyyy") & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_receive_amt.Text & "," & balance & ",'" & sts & "')"
                        cmd = New OleDbCommand(st, con)
                        cmd.ExecuteNonQuery()
                        discon_db()
                        Dim pno As Double
                        pno = autono("Payment_No", "CustomerPayment")
                        con_db()
                        st = ""
                        st = "insert into [CustomerPayment] values(" & pno & ",'" & bdt.ToString("MM/dd/yyyy") & "'," & txt_billno.Text & ",'" & txt_customer.Text & "'," & txt_net.Text & "," & txt_receive_amt.Text & "," & balance & ")"
                        cmd = New OleDbCommand(st, con)
                        cmd.ExecuteNonQuery()
                        discon_db()
                    End If
                End If
            End If
            BtnUpdate.Enabled = False
            btn_casgh_paid.Enabled = True
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Bill_View_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles Bill_View.EditingControlShowing
        Try
            Dim titleText1 As String = Bill_View.Columns(1).HeaderText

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
            Dim titleText As String = Bill_View.Columns(2).HeaderText

            If titleText.Equals("Description") Then
                Dim autoText1 As TextBox = TryCast(e.Control, TextBox)
                autoText1.Width = 500
                If autoText1 IsNot Nothing Then
                    autoText1.AutoCompleteMode = AutoCompleteMode.Suggest
                    autoText1.AutoCompleteSource = AutoCompleteSource.CustomSource
                    Dim datacollection1 As New AutoCompleteStringCollection()
                    Griddata(datacollection1)

                    autoText1.AutoCompleteCustomSource = datacollection1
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

    Private Sub txt_billno_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_billno.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_customer_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_customer.KeyPress
        Try
            onlyAlphabetics(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_mode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_mode.KeyPress
        Try
            NoCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_mob_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_mob.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_Aadhaar_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_Aadhaar.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_Aadhaar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_Aadhaar.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_receive_amt_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_receive_amt.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_discount_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_discount.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_tax_per_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_tax_per.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_mob_LostFocus(sender As Object, e As EventArgs) Handles txt_mob.LostFocus
        Try
            If txt_mob.Text <> "" Then
                con_db()
                st = ""
                st = "select * from Customer_Master_Table where Mobile='" & Trim(txt_mob.Text) & "'"
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader()
                dr.Read()
                If dr.HasRows = True Then
                    txt_customer.Text = Convert.ToString(dr("Customer_Name"))
                    txtAddress.Text = Convert.ToString(dr("Address"))
                    txt_Aadhaar.Text = Convert.ToString(dr("Aadhaar"))
                End If
                dr.Close()

                Dim stt As String
                Dim cmm As New OleDbCommand
                Dim drs As OleDbDataReader

                stt = ""
                stt = "select SUM(Bill_Amount) from Normal_Bill_Table where Mobile='" & Trim(txt_mob.Text) & "'"
                cmm = New OleDbCommand(stt, con)
                drs = cmm.ExecuteReader()
                drs.Read()
                If drs.HasRows = True Then
                    lbl_purchase.Text = ""
                    lbl_purchase.Text = Convert.ToString(drs(0))
                End If
                drs.Close()



                con.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txtAddress_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAddress.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtAddress_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAddress.KeyPress
        AllCharacters(e)
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            txtMargin.Visible = True
        Else
            txtMargin.Visible = False
        End If
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            lblMarginPer.Visible = True
        Else
            lblMarginPer.Visible = False
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call normalbill()

    End Sub
End Class



