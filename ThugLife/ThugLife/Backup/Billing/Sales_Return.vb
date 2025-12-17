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
    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Me.Close()
    End Sub

    Private Sub Sales_Return_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

    Private Sub txt_billno_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_billno.LostFocus
        Try
            con_db()
            st = ""
            st = "select Barcode,Brand_Name,Product_Name,Size,Quantity,Rate,Amount from Bill where Bill_No=" & txt_billno.Text & ""
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "Bill")
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            st1 = ""
            st1 = "select Customer_Name,Mode from Bill where Bill_No=" & txt_billno.Text & ""
            cmd = New OleDbCommand(st1, con)
            dr = cmd.ExecuteReader
            While (dr.Read())
                txt_customer.Text = dr("Customer_Name")
                mode = dr("Mode")
            End While
            dr.Close()
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try
            txt_barcode.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(1).Value
            txt_product.Text = Me.DataGridView1.Rows(e.RowIndex).Cells(2).Value & "-" & Me.DataGridView1.Rows(e.RowIndex).Cells(3).Value & "-" & Me.DataGridView1.Rows(e.RowIndex).Cells(4).Value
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
            st2 = "select Quantity from Stock_Master_Table where Barcode='" & txt_barcode.Text & "' and Brand_Name='" & Me.DataGridView1.Rows(e.RowIndex).Cells(2).Value & "' and Product_Name='" & Me.DataGridView1.Rows(e.RowIndex).Cells(3).Value & "' and Size='" & Me.DataGridView1.Rows(e.RowIndex).Cells(4).Value & "'"
            cmd = New OleDbCommand(st2, con)
            dr = cmd.ExecuteReader
            If (dr.Read()) Then
                txt_stk.Text = dr("Quantity")
            End If
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_return_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)

        End If
    End Sub

    Private Sub txt_return_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            Dim sts1 As String
            Dim dt As DateTime
            dt = Date.Now
            If txt_defect.Checked = True Then
                sts1 = "DEFECT"
            ElseIf txt_replace.Checked = True Then
                sts1 = "REPLACE"
            ElseIf txt_retrn.Checked = True Then
                sts1 = "RETURN"
            End If
            
            If Cbx_select.Checked = True Then
                con_db()

                st1 = ""
                st1 = "select Net_Amount from Bill where Bill_No=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st1, con)
                dr1 = cmd.ExecuteReader()
                If (dr1.Read()) Then
                    'tot_amt = Convert.ToDouble(dr1("Total_Amount"))
                    bill_amt = Convert.ToDouble(dr1("Net_Amount"))
                End If
                dr1.Close()
                st1 = ""
                st1 = "insert into Sales_Return_Table values(" & txt_billno.Text & ",'" & txt_customer.Text & "','','ALL PRODUCT','" & sts1 & "','" & txt_reason.Text & "',0," & bill_amt & ",'" & dt & "')"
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
                    st1 = "select Quantity from Stock_Master_Table where Barcode='" & barcode & "' and Brand_Name='" & brand & "' and Product_Name='" & product & "' and Size='" & size & "'"
                    cmd = New OleDbCommand(st1, con)
                    dr1 = cmd.ExecuteReader()
                    If dr1.Read() Then
                        qt = Convert.ToDouble(dr1("Quantity").ToString())
                    End If
                    dr1.Close()
                    If "RETURN" = sts1 Or "REPLACE" = sts1 Then
                        qt = qt + qty
                    End If

                    st2 = ""
                    st2 = "update Stock_Master_Table set Quantity=" & qt & " where Barcode='" & barcode & "' and Brand_Name='" & brand & "' and Product_Name='" & product & "' and Size='" & size & "'"
                    cmd = New OleDbCommand(st2, con)
                    cmd.ExecuteNonQuery()
                Next
                st2 = ""
                st2 = "delete from Bill_Table where Bill_No=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st2, con)
                cmd.ExecuteNonQuery()
                st2 = ""
                st2 = "delete from Bill where Bill_No=" & txt_billno.Text & ""
                cmd = New OleDbCommand(st2, con)
                cmd.ExecuteNonQuery()
                discon_db()
            Else
                con_db()
                st1 = ""
                st1 = "insert into Sales_Return_Table values(" & txt_billno.Text & ",'" & txt_customer.Text & "','" & txt_barcode.Text & "','" & txt_product.Text & "','" & sts1 & "','" & txt_reason.Text & "'," & txt_return.Text & "," & txt_return_amt.Text & ",'" & dt & "')"
                cmd = New OleDbCommand(st1, con)
                cmd.ExecuteNonQuery()

                st1 = ""
                st1 = "update Stock_Master_Table set Quantity=" & txt_stk.Text & " where Barcode='" & txt_barcode.Text & "' and Brand_Name='" & t_brand.Text & "' and Product_Name='" & t_product.Text & "' and Size='" & t_size.Text & "'"
                cmd = New OleDbCommand(st1, con)
                cmd.ExecuteNonQuery()

                st1 = ""
                st1 = "select Amount,Total_Amount,Net_Amount from Bill where Bill_No=" & txt_billno.Text & " and Barcode='" & txt_barcode.Text & "' and Brand_Name='" & t_brand.Text & "' and Product_Name='" & t_product.Text & "' and Size='" & t_size.Text & "'"
                cmd = New OleDbCommand(st1, con)
                dr1 = cmd.ExecuteReader()
                If (dr1.Read()) Then
                    tot_amt = Convert.ToDouble(dr1("Amount"))
                    amtt = Convert.ToDouble(dr1("Total_Amount"))
                    bill_amt = Convert.ToDouble(dr1("Net_Amount"))
                End If
                dr1.Close()

                If txt_qty.Text = txt_return.Text Then
                    st1 = ""
                    st1 = "delete from Bill where Bill_No=" & txt_billno.Text & "and Barcode='" & txt_barcode.Text & "' and Brand_Name='" & t_brand.Text & "' and Product_Name='" & t_product.Text & "' and Size='" & t_size.Text & "'"
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()
                Else
                    txt_qty.Text = Val(txt_qty.Text) - Val(txt_return.Text)
                    tot_amt = Val(tot_amt) - Val(txt_return_amt.Text)
                    amtt = Val(amtt) - Val(txt_return_amt.Text)
                    st1 = ""
                    st1 = "update Bill set Quantity=" & txt_qty.Text & ", Amount=" & tot_amt & " where Bill_No=" & txt_billno.Text & "and Barcode='" & txt_barcode.Text & "' and Brand_Name='" & t_brand.Text & "' and Product_Name='" & t_product.Text & "' and Size='" & t_size.Text & "'"
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()

                End If

                bill_amt = bill_amt - Convert.ToDouble(txt_return_amt.Text)
                If bill_amt = 0 Then
                    st1 = ""
                    st1 = "delete from Bill_Table where Bill_No=" & txt_billno.Text & ""
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()
                Else
                    st1 = ""
                    st1 = "update Bill_Table set Bill_Amount=" & bill_amt & " where  Bill_No=" & txt_billno.Text & ""
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()
                    st1 = ""
                    st1 = "update Bill set Net_Amount=" & bill_amt & ", Total_Amount=" & amtt & " where Bill_No=" & txt_billno.Text & ""
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()
                End If
                discon_db()
            End If
            MsgBox("Saved")
        Catch ex As Exception
            MsgBox(ex.Message)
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

    Private Sub txt_return_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_return.LostFocus
        If txt_defect.Checked = True Then
            txt_stk.Text = txt_stk.Text
        ElseIf txt_retrn.Checked = True Or txt_replace.Checked = True Then
            txt_stk.Text = Val(txt_stk.Text) + Val(txt_return.Text)
        End If
        txt_return_amt.Text = Val(txt_return.Text) * Val(txt_amt.Text)
    End Sub

    'Private Sub Sales_Return_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub
End Class