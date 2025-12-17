Imports System.Data.OleDb

Public Class Product_Master
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim barcode, bn, pn, mt, si, mo As String
    Dim qt As Integer
    Dim desc As String
    Dim mrprate, retailrate, margiper, margiamt As Double


    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Me.Close()
    End Sub

    Private Sub btn_cat_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_cat_save.Click
        Try
            If txt_product.Text = "" Or txt_barcode.Text = "" Then
                If txt_barcode.Text = "" Then
                    ErrorProvider1.SetError(txt_barcode, "Enter the Barcode")
                    txt_barcode.Focus()
                End If
                If txt_product.Text = "" Then
                    ErrorProvider4.SetError(txt_product, "Enter the Product Name")
                    txt_product.Focus()
                End If
            ElseIf txt_product.Text <> "" And txt_barcode.Text <> "" Then
                ErrorProvider1.Dispose()
                ErrorProvider2.Dispose()
                ErrorProvider3.Dispose()
                ErrorProvider4.Dispose()
                ErrorProvider5.Dispose()
                'ErrorProvider6.Dispose()
                txt_description.Text = txt_description.Text.Trim()
                txt_qty.Text = "0"
                txt_mrp.Text = "0"
                txt_retail.Text = "0"
                txtMarginPer.Text = "0"
                txtMarginAmt.Text = "0"
                con_db()
                str = ""
                str = "select * from [Product_Master_Table] where [Brand_Name]='" & txt_brand.Text.Trim() & "'"
                str = str & " and [Product_Name]='" & txt_product.Text.Trim() & "'"
                str = str & " and [Size]='" & txt_size.Text.Trim() & "'"
                str = str & " and [Barcode]='" & txt_barcode.Text.Trim() & "'"
                str = str & " and [Description]='" & txt_description.Text.Trim() & "'"
                cmd = New OleDbCommand(str, con)
                dr = cmd.ExecuteReader()
                If dr.HasRows = True Then
                    dr.Read()
                    MsgBox("Already Exists")
                    dr.Close()
                    discon_db()
                    txt_barcode.Text = ""
                    txt_product.Text = ""
                    txt_brand.Text = ""
                    'txt_material.Text = "---SELECT---"
                    txt_size.Text = ""
                    txt_qty.Text = ""
                    txt_description.Text = ""
                    txt_mrp.Text = ""
                    txt_retail.Text = ""

                Else
                    dr.Close()
                    str = ""
                    str = "Insert into [Product_Master_Table] values('" & txt_barcode.Text.Trim() & "','" & txt_brand.Text.Trim() & "','" & txt_product.Text.Trim() & "','" & txt_size.Text.Trim() & "','" & txt_description.Text.Trim() & "'," & txt_qty.Text.Trim() & "," & txt_mrp.Text.Trim() & "," & txt_retail.Text.Trim() & "," & txtMarginPer.Text.Trim() & "," & txtMarginAmt.Text.Trim() & ")"
                    cmd = New OleDbCommand(str, con)
                    cmd.ExecuteNonQuery()
                    MsgBox("Successfully Added")
                    discon_db()
                    txt_barcode.Text = ""
                    txt_product.Text = ""
                    txt_brand.Text = ""
                    txt_size.Text = ""
                    txt_qty.Text = ""
                    txt_description.Text = ""
                    txt_mrp.Text = ""
                    txt_retail.Text = ""
                    txtMarginPer.Text = "0"
                    txtMarginAmt.Text = "0"
                End If
            End If
            txt_qty.Text = "0"
            txt_mrp.Text = "0"
            txt_retail.Text = "0"
            txtMarginPer.Text = "0"
            txtMarginAmt.Text = "0"
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub PictureBox2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox2.Click
        Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub txt_cat_code_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_barcode.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_cat_name_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_cat_code_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_barcode.KeyPress
        Try
            Call OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_cat_name_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        Try
            Call OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_brand_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_brand.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_material_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    
   
    Private Sub txt_material_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        Try
            Call OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_color_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        Try
            Call OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_brand_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_brand.KeyPress
        Try
            Call OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_material_KeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

   

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            load()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try

    End Sub
    Public Sub load()
        Try
            DataGridView1.Visible = True
            con_db()
            str = ""
            str = "select [Barcode],[Brand_Name] as [Brand],[Product_Name] as [Product],[Size],[Description],[Quantity],[MRP] as [WholeSale],[Retail],[MarginPer],[MarginAmount] from Product_Master_Table where Product_Name='" & txt_product.Text & "' and size='" & txt_size.Text & "' order by [Barcode] asc"
            'str = "select * from [Product_Master_Table]"
            da = New OleDbDataAdapter(str, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Private Sub btn_Edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Edit.Click
        Try
            DataGridView1.Enabled = True
            btn_update.Enabled = True
            btn_Edit.Enabled = False
            MsgBox("Table can be Edited")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try

    End Sub

    Private Sub btn_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_update.Click
        Try

            For i = 0 To DataGridView1.Rows.Count - 2
                barcode = Convert.ToString(DataGridView1.Rows(i).Cells(0).Value)
                bn = Convert.ToString(DataGridView1.Rows(i).Cells(1).Value)
                pn = Convert.ToString(DataGridView1.Rows(i).Cells(2).Value)
                si = Convert.ToString(DataGridView1.Rows(i).Cells(3).Value)
                desc = Convert.ToString(DataGridView1.Rows(i).Cells(4).Value)
                qt = Convert.ToInt32(DataGridView1.Rows(i).Cells(5).Value)
                mrprate = Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
                retailrate = Convert.ToDouble(DataGridView1.Rows(i).Cells(7).Value)
                margiper = Convert.ToDouble(DataGridView1.Rows(i).Cells(8).Value)
                margiamt = Convert.ToDouble(DataGridView1.Rows(i).Cells(9).Value)
                desc = desc.Trim()
                con_db()
                str = "update [Product_Master_Table] set [Product_Name]='" & pn.Trim() & "',[Brand_Name]='" & bn.Trim() & "',[Size]='" & si.Trim() & "',[Description]='" & desc.Trim() & "',[Quantity]=" & qt & ",[MRP]=" & mrprate & ",[Retail]=" & retailrate & ",[MarginPer]=" & margiper & ",[MarginAmount]=" & margiamt & " where [Barcode]='" & barcode.Trim() & "'"
                cmd = New OleDbCommand(str, con)
                cmd.ExecuteNonQuery()
                discon_db()
            Next i
            DataGridView1.Enabled = False
            btn_update.Enabled = False
            btn_Edit.Enabled = True
            MsgBox("Data are Updated")
            load()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_cat_save_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_cat_save.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_Edit_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_Edit.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_update_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_update.KeyDown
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

    Private Sub txt_barcode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_barcode.LostFocus
        Try
            con_db()
            str = ""
            str = "select * from [Product_Master_Table] where [Barcode]='" & txt_barcode.Text.Trim() & "'"
            cmd = New OleDbCommand(str, con)
            dr = cmd.ExecuteReader()
            If dr.HasRows = True Then
                MsgBox("Already Exist")
                txt_barcode.Text = ""
                txt_barcode.Focus()
                con.Close()
            End If
            dr.Close()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub PictureBox6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox6.Click
        Me.Close()
    End Sub

    Private Sub txt_qty_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_qty.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_description_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_description.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_product_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_product.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_size_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_size.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_mrp_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_mrp.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_retail_KeyDown(sender As Object, e As KeyEventArgs) Handles txt_retail.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_size_LostFocus(sender As Object, e As EventArgs) Handles txt_size.LostFocus
        Try
            txt_description.Text = txt_brand.Text.Trim() + txt_product.Text.Trim() + txt_size.Text.Trim()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub DataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        Try
            Me.DataGridView1.Rows(e.RowIndex).Cells(4).Value = Me.DataGridView1.Rows(e.RowIndex).Cells(1).Value + Me.DataGridView1.Rows(e.RowIndex).Cells(2).Value + Me.DataGridView1.Rows(e.RowIndex).Cells(3).Value
            If Me.DataGridView1.Rows(e.RowIndex).Cells(9).Value <> 0 Then
                Me.DataGridView1.Rows(e.RowIndex).Cells(9).Value = Val(Me.DataGridView1.Rows(e.RowIndex).Cells(7).Value) - Val(Me.DataGridView1.Rows(e.RowIndex).Cells(6).Value)
                Dim marginamount As Double
                marginamount = (Val(Me.DataGridView1.Rows(e.RowIndex).Cells(9).Value) * 100) / Val(Me.DataGridView1.Rows(e.RowIndex).Cells(6).Value)
                marginamount = Math.Round(marginamount, 2)
                Me.DataGridView1.Rows(e.RowIndex).Cells(8).Value = marginamount
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Product_Master_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txt_product_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_product.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_size_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_size.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_qty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_qty.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_mrp_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_mrp.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_retail_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_retail.KeyPress
        Try
            onlyDecimalNumber(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_retail_LostFocus(sender As Object, e As EventArgs) Handles txt_retail.LostFocus
        Try
            txtMarginAmt.Text = Val(txt_retail.Text) - Val(txt_mrp.Text)
            txtMarginPer.Text = (Val(txtMarginAmt.Text) * 100) / Val(txt_mrp.Text)
            Dim maramt As Double
            maramt = Convert.ToDouble(txtMarginPer.Text)
            maramt = Math.Round(maramt, 2)
            txtMarginPer.Text = maramt
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub txt_brand_LostFocus(sender As Object, e As EventArgs) Handles txt_brand.LostFocus
        Try
            txt_description.Text = txt_brand.Text.Trim() + txt_product.Text.Trim() + txt_size.Text.Trim()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_product_LostFocus(sender As Object, e As EventArgs) Handles txt_product.LostFocus
        Try
            txt_description.Text = txt_brand.Text.Trim() + txt_product.Text.Trim() + txt_size.Text.Trim()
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
