Imports System.IO
Imports System.Data
Imports System.Data.OleDb

Public Class Sales_Return
    Dim st, st1, st2 As String
    Dim da, da1, da2 As New OleDbDataAdapter
    Dim ds, ds1, ds2 As New DataSet
    Dim dr, dr1, dr2 As OleDbDataReader
    Dim mode As String
    Dim bill_amt, recv_amt, bal_amt, tot_amt, amtt As Double
    Dim barcode, brand, product, material, size As String
    Dim qty, qt, rate, amt As Double
    Dim paymentNo As Double
    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Me.Close()
    End Sub

    Private Sub txt_billno_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_billno.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_billno_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_billno.LostFocus
        Try
            Dim bdt As DateTime
            If rdgst.Checked = True Then
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name],[Product_Name],[Size],[Quantity],[Rate],[Amount],[Net_Amount] as [NetAmount] from [Bill] where [Bill_No]=" & txt_billno.Text & ""
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Bill")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                st1 = ""
                st1 = "select [Customer_Name],[Mode],[Discount],[DiscountPer],[Bill_Date],[MobileNo] from [Bill] where [Bill_No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st1, con)
                dr = cmd.ExecuteReader
                While (dr.Read())
                    txt_customer.Text = Convert.ToString(dr("Customer_Name"))
                    mode = Convert.ToString(dr("Mode"))
                    txtDiscAmount.Text = Convert.ToString(dr("Discount"))
                    txtDiscountper.Text = Convert.ToString(dr("DiscountPer"))
                    bdt = Convert.ToDateTime(dr("Bill_Date"))
                    lblBillDate.Text = Convert.ToString(bdt)
                    txtMobile.Text = Convert.ToString(dr("MobileNo"))
                End While
                dr.Close()
                discon_db()
                paymentNo = autono("Payment_No", "GSTCustomerPayment")
            ElseIf rdnormal.Checked = True Then
                Dim nds As New DataSet
                con_db()
                st = ""
                st = "select [Barcode],[Brand_Name],[Product_Name],[Size],[Quantity],[Rate],[Amount],[Net_Amount] as [NetAmount] from [NormalBill] where [Bill_No]=" & txt_billno.Text & ""
                da = New OleDbDataAdapter(st, con)
                nds.Clear()
                da.Fill(nds, "NormalBill")
                DataGridView1.DataSource = nds.Tables(0).DefaultView
                st1 = ""
                st1 = "select [Customer_Name],[Mode],[Discount],[DiscountPer],[Bill_Date] from [NormalBill] where [Bill_No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st1, con)
                dr = cmd.ExecuteReader
                While (dr.Read())
                    txt_customer.Text = Convert.ToString(dr("Customer_Name"))
                    mode = Convert.ToString(dr("Mode"))
                    txtDiscAmount.Text = Convert.ToString(dr("Discount"))
                    txtDiscountper.Text = Convert.ToString(dr("DiscountPer"))
                    bdt = Convert.ToDateTime(dr("Bill_Date"))
                    lblBillDate.Text = Convert.ToString(bdt)
                End While
                dr.Close()
                discon_db()
                paymentNo = autono("Payment_No", "CustomerPayment")
            Else
                MsgBox("Please Select the Bill Type")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try
            txt_barcode.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(1).Value
            txt_product.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(2).Value & Me.DataGridView1.Rows(e.RowIndex).Cells(3).Value & Me.DataGridView1.Rows(e.RowIndex).Cells(4).Value
            txt_qty.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(5).Value
            txt_amt.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(6).Value
            t_brand.Text = ""
            t_product.Text = ""
            t_size.Text = ""
            t_brand.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(2).Value
            t_product.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(3).Value
            t_size.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(4).Value

            con_db()
            st2 = ""
            st2 = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & Me.DataGridView1.Rows(e.RowIndex).Cells(2).Value & "' and [Product_Name]='" & Me.DataGridView1.Rows(e.RowIndex).Cells(3).Value & "' and [Size]='" & Me.DataGridView1.Rows(e.RowIndex).Cells(4).Value & "'"
            cmd = New OleDbCommand(st2, con)
            dr = cmd.ExecuteReader
            If (dr.Read()) Then
                txt_stk.Text = dr("Quantity")
            End If
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_return_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            Dim sts1 As String
            Dim dt, bdtt As DateTime
            bdtt = Convert.ToDateTime(lblBillDate.Text)
            dt = Now.Date
            If txt_defect.Checked = True Then
                sts1 = "DEFECT"
            ElseIf txt_retrn.Checked = True Then
                sts1 = "RETURN"
            End If
            If txt_defect.Checked = False And txt_retrn.Checked = False Then
                MsgBox("Please Select the Defect or Return")
            Else
                If rdnormal.Checked = True Then
                    con_db()
                    str = ""
                    str = "select * from [Sales_Return_Table] where [Inv_No]=" & Txt_retno.Text & ""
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
                        If Cbx_select.Checked = True Then
                            con_db()
                            st1 = ""
                            st1 = "select [Net_Amount] from [NormalBill] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st1, con)
                            dr1 = cmd.ExecuteReader()
                            If (dr1.Read()) Then
                                'tot_amt = Convert.ToDouble(dr1("Total_Amount"))
                                bill_amt = Convert.ToDouble(dr1("Net_Amount"))
                            End If
                            dr1.Close()
                            st1 = ""
                            st1 = "insert into [Sales_Return_Table] values(" & Txt_retno.Text & "," & txt_billno.Text & ",'" & txt_customer.Text & "','','ALL PRODUCT','" & sts1 & "','" & txt_reason.Text & "',0," & bill_amt & ",'" & dt.ToString("MM/dd/yyyy") & "','" & bdtt.ToString("MM/dd/yyyy") & "')"
                            cmd = New OleDbCommand(st1, con)
                            cmd.ExecuteNonQuery()

                            For i = 0 To DataGridView1.Rows.Count - 1
                                barcode = DataGridView1.Rows(i).Cells(1).Value
                                brand = DataGridView1.Rows(i).Cells(2).Value
                                product = DataGridView1.Rows(i).Cells(3).Value
                                'material = DataGridView1.Rows(i).Cells(4).Value
                                size = DataGridView1.Rows(i).Cells(4).Value
                                qty = Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                                rate = Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
                                amt = Convert.ToDouble(DataGridView1.Rows(i).Cells(7).Value)

                                st1 = ""
                                st1 = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                cmd = New OleDbCommand(st1, con)
                                dr1 = cmd.ExecuteReader()
                                If dr1.Read() Then
                                    qt = Convert.ToDouble(dr1("Quantity").ToString())
                                End If
                                dr1.Close()
                                If "RETURN" = sts1 Then
                                    qt = qt + qty
                                End If
                                st2 = ""
                                st2 = "update [Product_Master_Table] set [Quantity]=" & qt & " where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                cmd = New OleDbCommand(st2, con)
                                cmd.ExecuteNonQuery()
                            Next
                            st2 = ""
                            st2 = "delete from [Normal_Bill_Table] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()
                            st2 = ""
                            st2 = "delete from [NormalBill] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()
                            st2 = ""
                            st2 = "delete from [CustomerPayment] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()
                            discon_db()
                            MsgBox("saved")
                        Else
                            con_db()
                            st1 = ""
                            st1 = "insert into [Sales_Return_Table] values(" & Txt_retno.Text & "," & txt_billno.Text & ",'" & txt_customer.Text & "','" & txt_barcode.Text & "','" & txt_product.Text & "','" & sts1 & "','" & txt_reason.Text & "'," & txt_return.Text & "," & txt_return_amt.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & bdtt.ToString("MM/dd/yyyy") & "')"
                            cmd = New OleDbCommand(st1, con)
                            cmd.ExecuteNonQuery()
                            Dim tqty As Double
                            st2 = ""
                            st2 = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                            cmd = New OleDbCommand(st2, con)
                            dr = cmd.ExecuteReader
                            If (dr.Read()) Then
                                tqty = Convert.ToDouble(dr("Quantity"))
                            End If
                            dr.Close()
                            If "RETURN" = sts1 Then
                                tqty = tqty + Val(txt_return.Text)
                            End If
                            st1 = ""
                            st1 = "update [Product_Master_Table] set [Quantity]=" & tqty & " where [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                            cmd = New OleDbCommand(st1, con)
                            cmd.ExecuteNonQuery()

                            st1 = ""
                            st1 = "select [Amount],[Total_Amount],[Net_Amount] from [NormalBill] where [Bill_No]=" & txt_billno.Text & " and [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                            cmd = New OleDbCommand(st1, con)
                            dr1 = cmd.ExecuteReader()
                            If (dr1.Read()) Then
                                tot_amt = Convert.ToDouble(dr1("Amount"))
                                amtt = Convert.ToDouble(dr1("Total_Amount"))
                                bill_amt = Convert.ToDouble(dr1("Net_Amount"))
                            End If
                            dr1.Close()
                            st1 = ""
                            st1 = "select [Mode],[Received_Amount] from [Normal_Bill_Table] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st1, con)
                            dr2 = cmd.ExecuteReader()
                            If (dr2.Read()) Then
                                recv_amt = Convert.ToDouble(dr2("Received_Amount"))
                                mode = Convert.ToString(dr2("Mode"))
                            End If
                            dr2.Close()

                            If txt_qty.Text = txt_return.Text Then
                                st1 = ""
                                st1 = "delete from [NormalBill] where [Bill_No]=" & txt_billno.Text & "and [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                                cmd = New OleDbCommand(st1, con)
                                cmd.ExecuteNonQuery()
                            Else
                                txt_qty.Text = Val(txt_qty.Text) - Val(txt_return.Text)
                                tot_amt = Val(tot_amt) - Val(txt_return_amt.Text)
                                amtt = Val(amtt) - Val(txt_return_amt.Text)
                                st1 = ""
                                st1 = "update [NormalBill] set [Quantity]=" & txt_qty.Text & ", [Amount]=" & tot_amt & " where [Bill_No]=" & txt_billno.Text & "and [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                                cmd = New OleDbCommand(st1, con)
                                cmd.ExecuteNonQuery()
                            End If
                            bill_amt = bill_amt - Convert.ToDouble(txt_return_amt.Text)
                            st1 = ""
                            st1 = "delete from [CustomerPayment] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st1, con)
                            cmd.ExecuteNonQuery()
                            If bill_amt <= 0 Then
                                st1 = ""
                                st1 = "delete from [Normal_Bill_Table] where [Bill_No]=" & txt_billno.Text & ""
                                cmd = New OleDbCommand(st1, con)
                                cmd.ExecuteNonQuery()
                            Else
                                Dim nsts As String = ""
                                If bill_amt > recv_amt Then
                                    bal_amt = bill_amt - recv_amt
                                    nsts = "PENDING"
                                ElseIf bill_amt <= recv_amt Then
                                    bal_amt = 0
                                    recv_amt = bill_amt
                                    nsts = "CLOSE"
                                End If
                                st1 = ""
                                st1 = "update [Normal_Bill_Table] set [Bill_Amount]=" & bill_amt & ",[Received_Amount]=" & recv_amt & ",[Balance_Amount]=" & bal_amt & ",[Status]='" & nsts & "' where [Bill_No]=" & txt_billno.Text & ""
                                cmd = New OleDbCommand(st1, con)
                                cmd.ExecuteNonQuery()
                                st1 = ""
                                st1 = "update [NormalBill] set [Net_Amount]=" & bill_amt & ",[Total_Amount]=" & amtt & " where [Bill_No]=" & txt_billno.Text & ""
                                cmd = New OleDbCommand(st1, con)
                                cmd.ExecuteNonQuery()
                            End If

                            Dim cpdt As New DateTime
                            Dim cpst As String
                            Dim cpcmd As New OleDbCommand
                            If "CREDIT" = mode Then
                                cpdt = Now.Date
                                cpst = ""
                                cpst = "insert into [CustomerPayment] values(" & paymentNo & ",'" & cpdt.ToString("MM/dd/yyyy") & "'," & txt_billno.Text & ",'" & txt_customer.Text & "'," & bill_amt & "," & recv_amt & "," & bal_amt & ")"
                                cpcmd = New OleDbCommand(cpst, con)
                                cpcmd.ExecuteNonQuery()
                            End If
                            MsgBox("Saved")
                            discon_db()
                        End If
                    End If
                ElseIf rdgst.Checked = True Then
                    con_db()
                    str = ""
                    str = "select * from [GSTSales_Return_Table] where [Inv_No]=" & Txt_retno.Text & ""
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
                        If Cbx_select.Checked = True Then
                            con_db()
                            st1 = ""
                            st1 = "select [Net_Amount] from [Bill] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st1, con)
                            dr1 = cmd.ExecuteReader()
                            If (dr1.Read()) Then
                                'tot_amt = Convert.ToDouble(dr1("Total_Amount"))
                                bill_amt = Convert.ToDouble(dr1("Net_Amount"))
                            End If
                            dr1.Close()
                            st1 = ""
                            st1 = "insert into [GSTSales_Return_Table] values(" & Txt_retno.Text & "," & txt_billno.Text & ",'" & txt_customer.Text & "','','ALL PRODUCT','" & sts1 & "','" & txt_reason.Text & "',0," & bill_amt & ",'" & dt.ToString("MM/dd/yyyy") & "','" & bdtt.ToString("MM/dd/yyyy") & "')"
                            cmd = New OleDbCommand(st1, con)
                            cmd.ExecuteNonQuery()

                            For i = 0 To DataGridView1.Rows.Count - 1
                                barcode = DataGridView1.Rows(i).Cells(1).Value
                                brand = DataGridView1.Rows(i).Cells(2).Value
                                product = DataGridView1.Rows(i).Cells(3).Value
                                'material = DataGridView1.Rows(i).Cells(4).Value
                                size = DataGridView1.Rows(i).Cells(4).Value
                                qty = Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                                rate = Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
                                amt = Convert.ToDouble(DataGridView1.Rows(i).Cells(7).Value)

                                st1 = ""
                                st1 = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                cmd = New OleDbCommand(st1, con)
                                dr1 = cmd.ExecuteReader()
                                If dr1.Read() Then
                                    qt = Convert.ToDouble(dr1("Quantity").ToString())
                                End If
                                dr1.Close()
                                If "RETURN" = sts1 Then
                                    qt = qt + qty
                                End If
                                st2 = ""
                                st2 = "update [Product_Master_Table] set [Quantity]=" & qt & " where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                                cmd = New OleDbCommand(st2, con)
                                cmd.ExecuteNonQuery()
                            Next
                            st2 = ""
                            st2 = "delete from [Bill_Table] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()
                            st2 = ""
                            st2 = "delete from GSTCustomerPayment where Bill_No=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()
                            discon_db()
                            MsgBox("saved")
                        Else
                            con_db()
                            st2 = ""
                            st2 = "delete from GSTCustomerPayment where Bill_No=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()

                            st1 = ""
                            st1 = "insert into [GSTSales_Return_Table] values(" & Txt_retno.Text & "," & txt_billno.Text & ",'" & txt_customer.Text & "','" & txt_barcode.Text & "','" & txt_product.Text & "','" & sts1 & "','" & txt_reason.Text & "'," & txt_return.Text & "," & txt_return_amt.Text & ",'" & dt.ToString("MM/dd/yyyy") & "','" & bdtt.ToString("MM/dd/yyyy") & "')"
                            cmd = New OleDbCommand(st1, con)
                            cmd.ExecuteNonQuery()
                            Dim tqty As Double
                            st2 = ""
                            st2 = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                            cmd = New OleDbCommand(st2, con)
                            dr = cmd.ExecuteReader
                            If (dr.Read()) Then
                                tqty = Convert.ToDouble(dr("Quantity"))
                            End If
                            dr.Close()
                            If "RETURN" = sts1 Then
                                tqty = tqty + Val(txt_return.Text)
                            End If
                            st1 = ""
                            st1 = "update [Product_Master_Table] set [Quantity]=" & tqty & " where [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                            cmd = New OleDbCommand(st1, con)
                            cmd.ExecuteNonQuery()

                            st1 = ""
                            st1 = "select [Amount],[Total_Amount],[Net_Amount] from [Bill] where [Bill_No]=" & txt_billno.Text & " and [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                            cmd = New OleDbCommand(st1, con)
                            dr1 = cmd.ExecuteReader()
                            If (dr1.Read()) Then
                                tot_amt = Convert.ToDouble(dr1("Amount"))
                                amtt = Convert.ToDouble(dr1("Total_Amount"))

                            End If
                            dr1.Close()
                            st1 = ""
                            st1 = "select [Bill_Amount],[Mode],[Received_Amount] from [Bill_Table] where [Bill_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st1, con)
                            dr2 = cmd.ExecuteReader()
                            If (dr2.Read()) Then
                                bill_amt = Convert.ToDouble(dr2("Bill_Amount"))
                                recv_amt = Convert.ToDouble(dr2("Received_Amount"))
                                mode = Convert.ToString(dr2("Mode"))
                            End If
                            dr2.Close()
                            bill_amt = bill_amt - Convert.ToDouble(txt_return_amt.Text)
                            If bill_amt <= 0 Then
                                st1 = ""
                                st1 = "delete from [Bill_Table] where [Bill_No]=" & txt_billno.Text & ""
                                cmd = New OleDbCommand(st1, con)
                                cmd.ExecuteNonQuery()
                            Else
                                Dim nsts As String = ""
                                If bill_amt > recv_amt Then
                                    bal_amt = bill_amt - recv_amt
                                    nsts = "PENDING"
                                ElseIf bill_amt <= recv_amt Then
                                    bal_amt = 0
                                    recv_amt = bill_amt
                                    nsts = "CLOSE"
                                End If
                                st1 = ""
                                st1 = "update [Bill_Table] set [Bill_Amount]=" & bill_amt & ",[Received_Amount]=" & recv_amt & ",[Balance_Amount]=" & bal_amt & ",[Status]='" & nsts & "' where  [Bill_No]=" & txt_billno.Text & ""
                                cmd = New OleDbCommand(st1, con)
                                cmd.ExecuteNonQuery()
                            End If
                            Dim cpdt As New DateTime
                            Dim cpst As String
                            Dim cpcmd As New OleDbCommand
                            If "CREDIT" = mode Then
                                cpdt = Now.Date
                                cpst = ""
                                cpst = "insert into [GSTCustomerPayment] values(" & paymentNo & ",'" & cpdt.ToString("MM/dd/yyyy") & "'," & txt_billno.Text & ",'" & txt_customer.Text & "'," & bill_amt & "," & recv_amt & "," & bal_amt & ")"
                                cpcmd = New OleDbCommand(cpst, con)
                                cpcmd.ExecuteNonQuery()
                            End If
                            discon_db()
                            MsgBox("Saved")
                        End If
                    End If
                End If
                End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_barcode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_product_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub txt_stk_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_reason_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub txt_return_amt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub txt_amt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub txt_qty_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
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
    Private Sub btn_new_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Cbx_select_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Cbx_select.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_defect_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_replace_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_retrn_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_return_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_return.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_return_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_return.LostFocus
        Try
            If Val(txt_qty.Text) >= Val(txt_return.Text) Then
                If txt_defect.Checked = True Then
                    txt_stk.Text = txt_stk.Text
                    txt_return_amt.Text = Val(txt_return.Text) * Val(txt_amt.Text)
                    txtNetAmount.Text = Val(Me.DataGridView1.Rows(0).Cells(8).Value) - Val(txt_return_amt.Text)
                ElseIf txt_retrn.Checked = True Then
                    txt_stk.Text = Val(txt_stk.Text) + Val(txt_return.Text)
                    txt_return_amt.Text = Val(txt_return.Text) * Val(txt_amt.Text)
                    txtNetAmount.Text = Val(Me.DataGridView1.Rows(0).Cells(8).Value) - Val(txt_return_amt.Text)
                Else
                    MsgBox("Please Select the Defect or Return")
                    txt_return.Text = ""
                    txt_return.Focus()
                End If
            ElseIf Val(txt_qty.Text) < Val(txt_return.Text) Then
                txt_return.Text = ""
                MsgBox("Please Enter the Correct Value")
                txt_return.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub rdgst_CheckedChanged(sender As Object, e As EventArgs) Handles rdgst.CheckedChanged
        Try
            Txt_retno.Text = Convert.ToString(autono("Inv_No", "GSTSales_Return_Table"))
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub rdnormal_CheckedChanged(sender As Object, e As EventArgs) Handles rdnormal.CheckedChanged
        Try
            Txt_retno.Text = Convert.ToString(autono("Inv_No", "Sales_Return_Table"))
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Sales_Return_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try
            ClearTextBox(Me)
            Cbx_select.Checked = False
            Dim count As Integer
            count = DataGridView1.Rows.Count - 2
            While (count >= 0)
                DataGridView1.Rows.RemoveAt(count)
                count -= 1
            End While
            rdgst.Checked = False
            rdnormal.Checked = False
            txt_defect.Checked = False
            txt_retrn.Checked = False
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_billno_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_billno.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub txt_return_KeyDown_1(sender As Object, e As KeyEventArgs) Handles txt_return.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)
        End If
    End Sub

    Private Sub txt_reason_KeyDown_1(sender As Object, e As KeyEventArgs) Handles txt_reason.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)
        End If
    End Sub

    Private Sub txt_reason_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_reason.KeyPress
        Try
            AllCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub txt_return_amt_LostFocus(sender As Object, e As EventArgs) Handles txt_return_amt.LostFocus
        Try
            txtNetAmount.Text = Val(Me.DataGridView1.Rows(0).Cells(8).Value) - Val(txt_return_amt.Text)

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class