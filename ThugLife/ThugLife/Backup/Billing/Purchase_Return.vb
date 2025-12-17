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
            Dim dt As DateTime
            dt = Date.Now
            If Cbx_select.Checked = True Then
                con_db()
                st1 = ""
                st1 = "select Net_Amount from Invoice_Bill where Inv_No='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(st1, con)
                dr1 = cmd.ExecuteReader()
                If (dr1.Read()) Then
                    'tot_amt = Convert.ToDouble(dr1("Total_Amount"))
                    bill_amt = Convert.ToDouble(dr1("Net_Amount"))
                End If
                dr1.Close()
                st1 = ""
                st1 = "insert into Purchase_Return_Table values('" & txt_billno.Text & "','" & txt_customer.Text & "','','ALL PRODUCT','RETURN','" & txt_reason.Text & "',0," & bill_amt & ",'" & dt & "')"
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
                    If dr1.Read Then
                        qt = Convert.ToDouble(dr1("Quantity").ToString())
                    End If
                    dr1.Close()
                    qt = qt - qty
                    st2 = ""
                    st2 = "update Stock_Master_Table set Quantity=" & qt & " where Barcode='" & barcode & "' and Brand_Name='" & brand & "' and Product_Name='" & product & "' and Size='" & size & "'"
                    cmd = New OleDbCommand(st2, con)
                    cmd.ExecuteNonQuery()
                Next
                st2 = ""
                st2 = "delete from Invoice_Table where Inv_No='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(st2, con)
                cmd.ExecuteNonQuery()
                st2 = ""
                st2 = "delete from Invoice_Bill where Inv_No='" & txt_billno.Text & "'"
                cmd = New OleDbCommand(st2, con)
                cmd.ExecuteNonQuery()
                discon_db()
                MsgBox("Saved")
            Else
                con_db()
                st1 = ""
                st1 = "insert into Purchase_Return_Table values('" & txt_billno.Text & "','" & txt_customer.Text & "','" & txt_barcode.Text & "','" & txt_product.Text & "','RETURN','" & txt_reason.Text & "'," & txt_return.Text & "," & txt_return_amt.Text & ",'" & dt & "')"
                cmd = New OleDbCommand(st1, con)
                cmd.ExecuteNonQuery()

                st1 = ""
                st1 = "update Stock_Master_Table set Quantity=" & txt_stk.Text & " where Barcode='" & txt_barcode.Text & "' and Brand_Name='" & t_brand.Text & "' and Product_Name='" & t_product.Text & "' and Size='" & t_size.Text & "'"
                cmd = New OleDbCommand(st1, con)
                cmd.ExecuteNonQuery()

                st1 = ""
                st1 = "select Amount,Total_Amount,Net_Amount from Invoice_Bill where Inv_No='" & txt_billno.Text & "' and Barcode='" & txt_barcode.Text & "' and Brand_Name='" & t_brand.Text & "' and Product_Name='" & t_product.Text & "' and Size='" & t_size.Text & "'"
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
                    st1 = "delete from Invoice_Bill where Inv_No='" & txt_billno.Text & "' and Barcode='" & txt_barcode.Text & "' and Brand_Name='" & t_brand.Text & "' and Product_Name='" & t_product.Text & "' and Size='" & t_size.Text & "'"
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()
                Else
                    txt_qty.Text = Val(txt_qty.Text) - Val(txt_return.Text)
                    st1 = ""
                    st1 = "update Invoice_Bill set Amount=" & tot_amt & ",Quantity=" & txt_qty.Text & " where Inv_No='" & txt_billno.Text & "' and Barcode='" & txt_barcode.Text & "'  and Brand_Name='" & t_brand.Text & "' and Product_Name='" & t_product.Text & "' and Size='" & t_size.Text & "'"
                    cmd = New OleDbCommand(st1, con)
                    cmd.ExecuteNonQuery()
                End If
                If (bill_amt = 0) Then
                    st2 = ""
                    st2 = "delete from Invoice_Table where Inv_No='" & txt_billno.Text & "'"
                    cmd = New OleDbCommand(st2, con)
                    cmd.ExecuteNonQuery()
                Else
                    st2 = ""
                    st2 = "update Invoice_Table set Bill_Amount=" & bill_amt & " where Inv_No='" & txt_billno.Text & "'"
                    cmd = New OleDbCommand(st2, con)
                    cmd.ExecuteNonQuery()
                    st2 = ""
                    st2 = "update Invoice_Bill set Net_Amount=" & bill_amt & ",Total_Amount=" & amtt & " where Inv_No='" & txt_billno.Text & "'"
                    cmd = New OleDbCommand(st2, con)
                    cmd.ExecuteNonQuery()
                End If
                discon_db()
                MsgBox("Saved")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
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
        End Try
    End Sub

    Private Sub txt_return_LostFocus(sender As Object, e As EventArgs) Handles txt_return.LostFocus
        Try
            txt_stk.Text = Val(txt_stk.Text) - Val(txt_return.Text)
            txt_return_amt.Text = Val(txt_return.Text) * Val(txt_amt.Text)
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

    Private Sub txt_billno_LostFocus(sender As Object, e As EventArgs) Handles txt_billno.LostFocus
        Try
            con_db()
            st = ""
            st = "select Barcode,Brand_Name,Product_Name,Size,Quantity,Rate,Amount from Invoice_Bill where Inv_No='" & txt_billno.Text & "'"
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "Invoice_Bill")
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            st1 = ""
            st1 = "select Vendor_Name from Invoice_Bill where Inv_No='" & txt_billno.Text & "'"
            cmd = New OleDbCommand(st1, con)
            dr = cmd.ExecuteReader
            While (dr.Read())
                txt_customer.Text = dr("Vendor_Name")
                '    mode = dr("Mode")
            End While
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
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
End Class