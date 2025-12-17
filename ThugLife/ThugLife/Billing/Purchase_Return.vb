Imports System.Data.OleDb
Imports System.IO
Imports System.Data
Public Class Purchase_Return
    Dim st, st1, st2 As String
    Dim da, da1, da2 As New OleDbDataAdapter
    Dim ds, ds1, ds2 As New DataSet
    Dim dr, dr1, dr2 As OleDbDataReader
    Dim mode As String
    Dim bill_amt, recv_amt, bal_amt, tot_amt, amtt As Double
    Dim barcode, brand, product, material, size As String
    Dim qty, qt, rate, amt As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            If txt_billno.Text = "" Then
                MsgBox("Please Enter the Invoice No.")
            ElseIf Cbx_select.Checked = False And (txt_return.Text = "" Or txt_return.Text = "0") Then
                MsgBox("Please Enter the values")
            Else
                Dim dt, dt1 As New DateTime
                dt = Now.Date
                Dim paymode, status As String
                Dim recvamt, balamt As Double
                Dim pdr As OleDbDataReader
                con_db()
                paymode = ""
                st = ""
                st = "select [Mode],[Received_Amount],[Balance_Amount] from [Invoice_Table] where [Inv_No]=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st, con)
                pdr = cmd.ExecuteReader()
                If (pdr.Read()) Then
                    paymode = Convert.ToString(pdr("Mode"))
                    recvamt = Convert.ToDouble(pdr("Received_Amount").ToString())
                    balamt = Convert.ToDouble(pdr("Balance_Amount").ToString())
                End If
                pdr.Close()
                con.Close()
                If Cbx_select.Checked = True Then
                    con_db()
                    st1 = ""
                    st1 = "select [Net_Amount] from [Invoice_Bill] where [Inv_No]=" & txt_billno.Text & ""
                    cmd = New OleDbCommand(st1, con)
                    dr1 = cmd.ExecuteReader()
                    If (dr1.Read()) Then
                        'tot_amt = Convert.ToDouble(dr1("Total_Amount"))
                        bill_amt = Convert.ToDouble(dr1("Net_Amount"))
                    End If
                    dr1.Close()
                    st1 = ""
                    st1 = "insert into [Purchase_Return_Table] values('" & txt_billno.Text & "','" & txt_customer.Text & "','','ALL PRODUCT','RETURN','" & txt_reason.Text & "',0," & bill_amt & ",'" & dt.ToString("MM/dd/yyyy") & "')"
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
                        If dr1.Read Then
                            qt = Convert.ToDouble(dr1("Quantity").ToString())
                        End If
                        dr1.Close()
                        qt = qt - qty
                        st2 = ""
                        st2 = "update [Product_Master_Table] set [Quantity]=" & qt & " where [Barcode]='" & barcode & "' and [Brand_Name]='" & brand & "' and [Product_Name]='" & product & "' and [Size]='" & size & "'"
                        cmd = New OleDbCommand(st2, con)
                        cmd.ExecuteNonQuery()
                    Next
                    st2 = ""
                    st2 = "delete from [Invoice_Table] where [Inv_No]=" & txt_billno.Text & ""
                    cmd = New OleDbCommand(st2, con)
                    cmd.ExecuteNonQuery()
                    st2 = ""
                    st2 = "delete from [Invoice_Bill] where [Inv_No]=" & txt_billno.Text & ""
                    cmd = New OleDbCommand(st2, con)
                    cmd.ExecuteNonQuery()
                    discon_db()
                    MsgBox("Saved")
                Else
                    con_db()
                    st1 = ""
                    st1 = "insert into [Purchase_Return_Table] values('" & txt_billno.Text & "','" & txt_customer.Text & "','" & txt_barcode.Text & "','" & txt_product.Text & "','RETURN','" & txt_reason.Text & "'," & txt_return.Text & "," & txt_return_amt.Text & ",'" & dt.ToString("MM/dd/yyyy") & "')"
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()
                    Dim tqty As Double
                    st2 = ""
                    st2 = "select [Quantity] from [Product_Master_Table] where [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                    cmd = New OleDbCommand(st2, con)
                    dr = cmd.ExecuteReader
                    If (dr.Read()) Then
                        tqty = Convert.ToDouble(dr("Quantity").ToString())
                    End If
                    dr.Close()
                    tqty = tqty - Val(txt_return.Text)
                    st1 = ""
                    st1 = "update [Product_Master_Table] set [Quantity]=" & tqty & " where [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()

                    st1 = ""
                    st1 = "select [Amount],[Total_Amount],[Net_Amount] from [Invoice_Bill] where [Inv_No]=" & txt_billno.Text & " and [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                    cmd = New OleDbCommand(st1, con)
                    dr1 = cmd.ExecuteReader()
                    If (dr1.Read()) Then
                        tot_amt = Convert.ToDouble(dr1("Amount"))
                        amtt = Convert.ToDouble(dr1("Total_Amount"))
                        bill_amt = Convert.ToDouble(dr1("Net_Amount"))
                    End If
                    dr1.Close()
                    bill_amt = bill_amt - Convert.ToDouble(txt_return_amt.Text)
                    tot_amt = tot_amt - Convert.ToDouble(txt_return_amt.Text)
                    amtt = amtt - Convert.ToDouble(txt_return_amt.Text)
                    If txt_qty.Text = txt_return.Text Then
                        st1 = ""
                        st1 = "delete from [Invoice_Bill] where [Inv_No]=" & txt_billno.Text & " and [Barcode]='" & txt_barcode.Text & "' and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                        cmd = New OleDbCommand(st1, con)
                        cmd.ExecuteNonQuery()
                    Else
                        txt_qty.Text = Val(txt_qty.Text) - Val(txt_return.Text)
                        st1 = ""
                        st1 = "update [Invoice_Bill] set [Amount]=" & tot_amt & ",[Quantity]=" & txt_qty.Text & " where [Inv_No]=" & txt_billno.Text & " and [Barcode]='" & txt_barcode.Text & "'  and [Brand_Name]='" & t_brand.Text & "' and [Product_Name]='" & t_product.Text & "' and [Size]='" & t_size.Text & "'"
                        cmd = New OleDbCommand(st1, con)
                        cmd.ExecuteNonQuery()
                    End If
                    If (bill_amt = 0) Then
                        st2 = ""
                        st2 = "delete from [Invoice_Table] where [Inv_No]=" & txt_billno.Text & ""
                        cmd = New OleDbCommand(st2, con)
                        cmd.ExecuteNonQuery()
                    Else

                        If ("CREDIT" = paymode) Then
                            If bill_amt <= recvamt Then
                                status = "CLOSE"
                                recvamt = bill_amt
                                balamt = 0
                            Else
                                status = "PENDING"
                                balamt = bill_amt - recvamt
                            End If
                            st2 = ""
                            st2 = "update [Invoice_Table] set [Bill_Amount]=" & bill_amt & ",[Received_Amount]=" & recvamt & ",[Balance_Amount]=" & balamt & ",[Status]='" & status & "' where Inv_No=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()
                        Else
                            st2 = ""
                            st2 = "update [Invoice_Table] set [Bill_Amount]=" & bill_amt & ",[Received_Amount]=" & bill_amt & ",[Balance_Amount]=0 where [Inv_No]=" & txt_billno.Text & ""
                            cmd = New OleDbCommand(st2, con)
                            cmd.ExecuteNonQuery()
                        End If
                        st2 = ""
                        st2 = "update [Invoice_Bill] set [Net_Amount]=" & bill_amt & ",[Total_Amount]=" & amtt & " where [Inv_No]=" & txt_billno.Text & ""
                        cmd = New OleDbCommand(st2, con)
                        cmd.ExecuteNonQuery()
                    End If
                    discon_db()
                    MsgBox("Saved")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_return_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_return.KeyDown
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

    Private Sub txt_return_LostFocus(sender As Object, e As EventArgs) Handles txt_return.LostFocus
        Try
            txt_stk.Text = Val(txt_stk.Text) - Val(txt_return.Text)
            txt_return_amt.Text = Val(txt_return.Text) * Val(txt_amt.Text)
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

    Private Sub txt_billno_LostFocus(sender As Object, e As EventArgs) Handles txt_billno.LostFocus
        Try
            con_db()
            st = ""
            st = "select [Barcode],[Brand_Name],[Product_Name],[Size],[Quantity],[Rate],[Amount] from [Invoice_Bill] where [Inv_No]=" & txt_billno.Text & ""
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "Invoice_Bill")
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            st1 = ""
            st1 = "select [Vendor_Name] from [Invoice_Bill] where [Inv_No]=" & txt_billno.Text & ""
            cmd = New OleDbCommand(st1, con)
            dr = cmd.ExecuteReader
            While (dr.Read())
                txt_customer.Text = dr("Vendor_Name")
                '    mode = dr("Mode")
            End While
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub pic_close_Click(sender As Object, e As EventArgs) Handles pic_close.Click
        Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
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

  
    Private Sub Cbx_select_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Cbx_select.KeyDown
        Try
            If txt_billno.Text = "" Then
                MsgBox("Enter the Invoice Number")
                Cbx_select.Checked = False

            End If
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

    Private Sub txt_amt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_amt.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_barcode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_barcode.KeyDown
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

    Private Sub txt_product_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_product.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_qty_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_qty.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_reason_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_reason.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_return_amt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_return_amt.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_stk_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_stk.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub Purchase_Return_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    'Private Sub Purchase_Return_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

    Private Sub txt_billno_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_billno.KeyPress
        Try
            OnlyAlphanumeric(e)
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

    Private Sub txt_reason_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_reason.KeyPress
        Try
            AllCharacters(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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