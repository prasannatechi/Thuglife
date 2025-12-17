Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO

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

    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub Invoice_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            rdgst.Checked = False
            rdnormal.Checked = False
            txt_billno.Text = ""
            txt_date.Text = Now.Date
            txt_time.Text = Date.Now.ToShortTimeString
            'Call autono()
            txt_customer.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_customer.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData As New AutoCompleteStringCollection()
            getData(combData)
            txt_customer.AutoCompleteCustomSource = combData
            txt_customer.Focus()
            btn_print.Enabled = False
            btn_print.BackColor = Color.Gray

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
        'Try
        '    If "CASH" = txt_mode.SelectedItem Then
        '        txt_receive_amt.Enabled = True
        '    ElseIf "CARD" = txt_mode.SelectedItem Then
        '        txt_receive_amt.Text = txt_net.Text
        '        txt_receive_amt.Enabled = False
        '    ElseIf "CREDIT" = txt_mode.SelectedItem Then
        '        txt_receive_amt.Text = " 0"
        '        txt_receive_amt.Enabled = False
        '        lbl_bal_amt.Text = "0"
        '    End If
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub

 
    Public Sub total_amt()
        Try
            Dim tot As Double = 0
            Dim i As Integer = 0
            If Bill_View.Rows(Bill_View.CurrentRow.Index).IsNewRow <> True Then
                For i = 0 To Bill_View.Rows.Count - 1
                    tot = tot + Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                Next i
            End If
            If Bill_View.Rows.Count > 0 Then
                lbltotal.Text = tot.ToString()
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

    Private Sub txt_tax_per_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_tax_per.LostFocus
        Dim disc_amt As Double
        Try
            If txt_tax_per.Text = "" Then
                MsgBox("Please check the Tax Percentage")
                txt_tax_per.Text = 0
             
            Else
                disc_amt = Convert.ToDouble(lbltotal.Text) * Convert.ToDouble(txt_tax_per.Text) / 100
                txt_Tax_amt.Text = disc_amt.ToString()
                lbl_tot_cgst.Text = Val(txt_Tax_amt.Text) / 2
                lbl_tot_sgst.Text = Val(txt_Tax_amt.Text) / 2
                txt_net.Text = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)

            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    'Private Sub txt_receive_amt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_receive_amt.KeyDown
    '    Try
    '        If e.KeyCode = Keys.Enter Then
    '            e.SuppressKeyPress = True
    '            ProcessTabKey(True)
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Private Sub txt_receive_amt_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_receive_amt.LostFocus
        Try
            lbl_bal_amt.Text = (Convert.ToDouble(txt_receive_amt.Text) - Convert.ToDouble(txt_net.Text)).ToString()
            lbl_bal_amt.Text = Math.Round(Convert.ToDouble(lbl_bal_amt.Text), 2)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_casgh_paid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_casgh_paid.Click
        Try
            If rdgst.Checked = True Then
                If txt_customer.Text = " " Then
                    If txt_customer.Text = True Then
                        ErrorProvider1.SetError(txt_customer, "Enter the CustomerName")
                    End If
                ElseIf txt_customer.Text <> " " Then
                    ErrorProvider1.Dispose()


                    Dim barcode, brand, product, size As String
                    Dim qty, rate, amt As Double
                    For i = 0 To Bill_View.Rows.Count - 1
                        If Bill_View.Rows(i).Cells(1).Value = "" And Bill_View.Rows(i).Cells(2).Value = "" And Bill_View.Rows(i).Cells(3).Value = "" And Bill_View.Rows(i).Cells(4).Value = "" Then
                            MsgBox("Saved")
                            Exit For
                        Else
                            barcode = Bill_View.Rows(i).Cells(0).Value
                            brand = Bill_View.Rows(i).Cells(1).Value
                            product = Bill_View.Rows(i).Cells(2).Value
                            '                  material = Bill_View.Rows(i).Cells(3).Value
                            size = Bill_View.Rows(i).Cells(3).Value
                            qty = Convert.ToDouble(Bill_View.Rows(i).Cells(4).Value)
                            rate = Convert.ToDouble(Bill_View.Rows(i).Cells(5).Value)
                            amt = Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                            con_db()
                            st = "insert into Bill values(" & txt_billno.Text & ",'" & txt_date.Text & "','" & txt_time.Text & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "','" & txt_mob.Text & "','" & txt_Aadhaar.Text & "','" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & "," & rate & "," & amt & "," & lbltotal.Text & "," & txt_tax_per.Text & "," & lbl_tot_cgst.Text & "," & lbl_tot_sgst.Text & "," & txt_Tax_amt.Text & "," & txt_discount.Text & "," & txt_net.Text & ",'" & lbllogin.Text & "')"
                            cmd = New OleDbCommand(st, con)
                            cmd.ExecuteNonQuery()

                            st1 = ""
                            st1 = "select Quantity from Stock_Master_Table where Barcode='" & barcode & "' and Brand_Name='" & brand & "' and Product_Name='" & product & "' and Size='" & size & "'"
                            cmd = New OleDbCommand(st1, con)
                            dr1 = cmd.ExecuteReader()
                            If dr1.Read Then
                                qt = Convert.ToDouble(dr1("Quantity").ToString())
                                dr1.Close()
                                qt = qt - qty
                                st2 = ""
                                st2 = "update Stock_Master_Table set Quantity=" & qt & " where Barcode='" & barcode & "' and Brand_Name='" & brand & "' and Product_Name='" & product & "' and Size='" & size & "'"
                                cmd = New OleDbCommand(st2, con)
                                cmd.ExecuteNonQuery()
                            End If
                            discon_db()
                        End If
                    Next

                    con_db()
                    st = ""
                    st = "insert into Bill_Table values(" & txt_billno.Text & ",'" & txt_date.Text & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_net.Text & ",0,'CLOSE')"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()
                    discon_db()
                End If
                btn_print.Enabled = True
                btn_print.BackColor = Color.FromArgb(255, 128, 0)
            ElseIf rdnormal.Checked = True Then
                If txt_customer.Text = " " Then
                    If txt_customer.Text = True Then
                        ErrorProvider1.SetError(txt_customer, "Enter the CustomerName")
                    End If
                ElseIf txt_customer.Text <> " " Then
                    ErrorProvider1.Dispose()


                    Dim barcode, brand, product, size As String
                    Dim qty, rate, amt As Double
                    For i = 0 To Bill_View.Rows.Count - 1
                        If Bill_View.Rows(i).Cells(1).Value = "" And Bill_View.Rows(i).Cells(2).Value = "" And Bill_View.Rows(i).Cells(3).Value = "" And Bill_View.Rows(i).Cells(4).Value = "" Then
                            MsgBox("Saved")
                            Exit For
                        Else
                            barcode = Bill_View.Rows(i).Cells(0).Value
                            brand = Bill_View.Rows(i).Cells(1).Value
                            product = Bill_View.Rows(i).Cells(2).Value
                            '                  material = Bill_View.Rows(i).Cells(3).Value
                            size = Bill_View.Rows(i).Cells(3).Value
                            qty = Convert.ToDouble(Bill_View.Rows(i).Cells(4).Value)
                            rate = Convert.ToDouble(Bill_View.Rows(i).Cells(5).Value)
                            amt = Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                            con_db()
                            st = "insert into NormalBill values(" & txt_billno.Text & ",'" & txt_date.Text & "','" & txt_time.Text & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "','" & txt_mob.Text & "','" & txt_Aadhaar.Text & "','" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & "," & rate & "," & amt & "," & lbltotal.Text & "," & txt_tax_per.Text & "," & lbl_tot_cgst.Text & "," & lbl_tot_sgst.Text & "," & txt_Tax_amt.Text & "," & txt_discount.Text & "," & txt_net.Text & ",'" & lbllogin.Text & "')"
                            cmd = New OleDbCommand(st, con)
                            cmd.ExecuteNonQuery()

                            st1 = ""
                            st1 = "select Quantity from Stock_Master_Table where Barcode='" & barcode & "' and Brand_Name='" & brand & "' and Product_Name='" & product & "' and Size='" & size & "'"
                            cmd = New OleDbCommand(st1, con)
                            dr1 = cmd.ExecuteReader()
                            If dr1.Read Then
                                qt = Convert.ToDouble(dr1("Quantity").ToString())
                                dr1.Close()
                                qt = qt - qty
                                st2 = ""
                                st2 = "update Stock_Master_Table set Quantity=" & qt & " where Barcode='" & barcode & "' and Brand_Name='" & brand & "' and Product_Name='" & product & "' and Size='" & size & "'"
                                cmd = New OleDbCommand(st2, con)
                                cmd.ExecuteNonQuery()
                            End If
                            discon_db()
                        End If
                    Next

                    con_db()
                    st = ""
                    st = "insert into Normal_Bill_Table values(" & txt_billno.Text & ",'" & txt_date.Text & "','" & txt_customer.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_net.Text & ",0,'CLOSE')"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()
                    discon_db()
                End If
                btn_print.Enabled = True
                btn_print.BackColor = Color.FromArgb(255, 128, 0)

            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try


    End Sub


    Private Sub btn_new_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_new.Click
        Try
            txt_mob.Text = ""
            txt_Aadhaar.Text = ""
            rdgst.Checked = False
            rdnormal.Checked = False
            txt_billno.Text = ""
            'Call autono()
            Bill_View.Rows.Clear()
            txt_receive_amt.Text = ""
            lbl_bal_amt.Text = ""
            txt_customer.Text = ""
            txt_tax_per.Text = ""
            txt_mode.Text = ""
            txt_mode.Text = "---SELECT---"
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
            qt = 0
            'cbx_tax.Text = "--SELECT--"
            'txt_Tax_amt.Text = "0.00"
            btn_print.Enabled = False
            btn_print.BackColor = Color.Gray
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub
    Private Sub btn_print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print.Click
        Try
            If rdgst.Checked = True Then

            con_db()
                str = "select Bill_No,Bill_Date,Brand_Name,Product_Name,Size,Quantity,Rate,Amount,Total_Amount,Tot_CGST,Tot_SGST,Tax_Amount,Discount,Net_Amount from Bill where Bill_No=" & txt_billno.Text & ""
                daa = New OleDbDataAdapter(str, con)
                dss.Clear()
                daa.Fill(dss, "Bill")
                Bill.Database.Tables(0).SetDataSource(dss)
                Bill.PrintToPrinter(1, True, 0, 0)
                discon_db()
            ElseIf rdnormal.Checked = True Then
                con_db()
                str = "select Bill_No,Bill_Date,Brand_Name,Product_Name,Size,Quantity,Rate,Amount,Total_Amount,Tot_CGST,Tot_SGST,Tax_Amount,Discount,Net_Amount from NormalBill where Bill_No=" & txt_billno.Text & ""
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

    Private Sub Bill_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Try
            Dim f As New Home
            f.Label1.Visible = True
            f.DataGridView1.Visible = True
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

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Bill_View_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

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


    Private Sub Bill_View_CellEndEdit1(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Bill_View.CellEndEdit

        Try
            con_db()
            st = ""
            st = "select p.Brand_Name,p.Product_Name,p.Size,r.Retail_Price from Product_Master_Table as p,Rate_Master_Table as r where p.Barcode='" & Me.Bill_View.Rows(e.RowIndex).Cells(0).Value & "' and r.Barcode='" & Me.Bill_View.Rows(e.RowIndex).Cells(0).Value & "'"
            'st = "select Brand_Name,Product_Name,Size from Product_Master_Table  where Barcode='" & Me.Bill_View.Rows(e.RowIndex).Cells(0).Value & "'"
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader()
            While (dr.Read())
                Me.Bill_View.Rows(e.RowIndex).Cells(1).Value = dr("Brand_Name").ToString()
                Me.Bill_View.Rows(e.RowIndex).Cells(2).Value = dr("Product_Name").ToString()
                'Me.Bill_View.Rows(e.RowIndex).Cells(3).Value = dr("Material_Type").ToString()
                Me.Bill_View.Rows(e.RowIndex).Cells(3).Value = dr("Size").ToString()
                Me.Bill_View.Rows(e.RowIndex).Cells(5).Value = dr("Retail_Price").ToString() '                Me.Bill_View.Rows(e.RowIndex).Cells(6).Value = dr("Retail_Price").ToString()
            End While
            discon_db()
            Me.Bill_View.Rows(e.RowIndex).Cells(6).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(4).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(5).Value)
            Call total_amt()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
        'Try
        '    con_db()
        '    st = ""
        '    st = "select p.Brand_Name,p.Product_Name,p.Size,r.Retail_Price from Product_Master_Table as p,Rate_Master_Table as r where p.Barcode='" & Me.Bill_View.Rows(e.RowIndex).Cells(0).Value & "' and r.Barcode='" & Me.Bill_View.Rows(e.RowIndex).Cells(0).Value & "'"
        '    cmd = New OleDbCommand(st, con)
        '    dr = cmd.ExecuteReader()
        '    While (dr.Read())
        '        Me.Bill_View.Rows(e.RowIndex).Cells(1).Value = dr("Brand_Name").ToString()
        '        Me.Bill_View.Rows(e.RowIndex).Cells(2).Value = dr("Product_Name").ToString()
        '        'Me.Bill_View.Rows(e.RowIndex).Cells(3).Value = dr("Material_Type").ToString()
        '        Me.Bill_View.Rows(e.RowIndex).Cells(3).Value = dr("Size").ToString()
        '        Me.Bill_View.Rows(e.RowIndex).Cells(5).Value = dr("Retail_Price").ToString()
        '    End While
        '    discon_db()
        '    Me.Bill_View.Rows(e.RowIndex).Cells(6).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(4).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(5).Value)
        '    Call total_amt()
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'Finally
        '    con.Dispose()

        'End Try
    End Sub


    Private Sub Bill_View_CellLeave(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Bill_View.CellLeave



        'If Me.Bill_View.Rows(e.RowIndex).Cells(0).Selected = True Then
        '    Me.Bill_View.BeginEdit(True)

        '    Me.Bill_View.Rows(e.RowIndex).Cells(4).Selected = True
        '    '            SendKeys.Send("{Tab}")
        'End If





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
    Private Sub txt_discount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_discount.LostFocus
        Dim dis_amt As Double
        Dim gross_amt As Double
        dis_amt = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
        gross_amt = dis_amt * Val(txt_discount.Text) / 100
        txt_net.Text = dis_amt - gross_amt
        txt_net.Text = Math.Round(Convert.ToDouble(txt_net.Text), 2)
    End Sub

    Private Sub rdnormal_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdnormal.CheckedChanged
        Try

            con_db()
            str = "select Bill_No from NormalBill order by Bill_No desc"
            cmd = New OleDbCommand(str, con)
            no = cmd.ExecuteScalar()
            If no > 0 Then
                txt_billno.Text = Val(no) + 1
            Else
                txt_billno.Text = 1
            End If
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub rdgst_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdgst.CheckedChanged
        Try

            con_db()
            str = "select Bill_No from Bill order by Bill_No desc"
            cmd = New OleDbCommand(str, con)
            no = cmd.ExecuteScalar()
            If no > 0 Then
                txt_billno.Text = Val(no) + 1
            Else
                txt_billno.Text = 1
            End If
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub
End Class



