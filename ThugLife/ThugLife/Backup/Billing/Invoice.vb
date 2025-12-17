Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO

Public Class Invoice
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

    Private Sub Invoice_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            'txt_date.Text = Now.Date
            txt_vendor.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_vendor.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData As New AutoCompleteStringCollection()
            getData(combData)
            txt_vendor.AutoCompleteCustomSource = combData
            txt_vendor.Focus()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub getData(ByVal dataCollection As AutoCompleteStringCollection)
        Dim connetionString As String = Nothing
        Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        connetionString = "Provider=SQLOLEDB;Data Source=.;User ID=sa;Initial Catalog=mahil;"
        Dim sql As String = "SELECT DISTINCT [Vendor_Name] FROM [Vendor_Master_Table]"
        connection = New OleDbConnection(connetionString)
        Try
            connection.Open()
            command = New OleDbCommand(sql, connection)
            adapter.SelectCommand = command
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
            connection.Close()
            For Each row As DataRow In ds.Tables(0).Rows
                dataCollection.Add(row(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Can not open connection ! ")
        End Try
    End Sub

    Private Sub Bill_View_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Bill_View.CellEndEdit
        Try
            con_db()
            st = ""
            st = "select Brand_Name,Product_Name,Size from Product_Master_Table  where Barcode='" & Me.Bill_View.Rows(e.RowIndex).Cells(0).Value & "'"
            cmd = New OleDbCommand(st, con)
            dr = cmd.ExecuteReader()
            While (dr.Read())
                Me.Bill_View.Rows(e.RowIndex).Cells(1).Value = dr("Brand_Name").ToString()
                Me.Bill_View.Rows(e.RowIndex).Cells(2).Value = dr("Product_Name").ToString()
                'Me.Bill_View.Rows(e.RowIndex).Cells(3).Value = dr("Material_Type").ToString()
                Me.Bill_View.Rows(e.RowIndex).Cells(3).Value = dr("Size").ToString()
                '                Me.Bill_View.Rows(e.RowIndex).Cells(6).Value = dr("Retail_Price").ToString()
            End While
            discon_db()
            Me.Bill_View.Rows(e.RowIndex).Cells(6).Value = Val(Me.Bill_View.Rows(e.RowIndex).Cells(4).Value) * Val(Me.Bill_View.Rows(e.RowIndex).Cells(5).Value)
            Call total_amt()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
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
        Dim disc_amt As Double
        Try
            If txt_tax_per.Text = "" Then
                MsgBox("Please check the Tax Percentage")
                txt_tax_per.Text = 0

            Else

                disc_amt = Val(lbltotal.Text) * Val(txt_tax_per.Text) / 100
                txt_Tax_amt.Text = disc_amt.ToString()
                lbl_tot_cgst.Text = Val(txt_Tax_amt.Text) / 2
                lbl_tot_sgst.Text = Val(txt_Tax_amt.Text) / 2
                txt_net.Text = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
            End If

        Catch ex As Exception
            MsgBox("Enter The Tax")
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_casgh_paid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_casgh_paid.Click
        Try
            Dim barcode, brand, product, size As String
            Dim qty, rate, amt As Double
            For i = 0 To Bill_View.Rows.Count
                If Bill_View.Rows(i).Cells(0).Value = "" And Bill_View.Rows(i).Cells(1).Value = "" And Bill_View.Rows(i).Cells(2).Value = "" Then
                    MsgBox("Saved")
                    Exit For
                Else
                    barcode = Bill_View.Rows(i).Cells(0).Value
                    brand = Bill_View.Rows(i).Cells(1).Value
                    product = Bill_View.Rows(i).Cells(2).Value
                    'material = Bill_View.Rows(i).Cells(3).Value
                    size = Bill_View.Rows(i).Cells(3).Value
                    qty = Convert.ToDouble(Bill_View.Rows(i).Cells(4).Value)
                    rate = Convert.ToDouble(Bill_View.Rows(i).Cells(5).Value)
                    amt = Convert.ToDouble(Bill_View.Rows(i).Cells(6).Value)
                    con_db()
                    st = "insert into Invoice_Bill values('" & txt_billno.Text & "','" & Convert.ToDateTime(txt_date.Text) & "','" & txt_vendor.Text & "','" & txt_mode.SelectedItem & "','" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & "," & rate & "," & amt & "," & lbltotal.Text & "," & txt_tax_per.Text & ",," & lbl_tot_cgst.Text & "," & lbl_tot_sgst.Text & "," & txt_Tax_amt.Text & "," & txt_discount.Text & "," & txt_net.Text & ",'" & lbllogin.Text & "')"
                    cmd = New OleDbCommand(st, con)
                    cmd.ExecuteNonQuery()

                    st1 = ""
                    st1 = "select Quantity from Stock_Master_Table where Barcode='" & barcode & "'"
                    cmd = New OleDbCommand(st1, con)
                    dr1 = cmd.ExecuteReader()
                    If dr1.Read Then
                        qt = Convert.ToDouble(dr1("Quantity").ToString())
                        dr1.Close()
                        qt = qt + qty
                        st2 = ""
                        st2 = "update Stock_Master_Table set Quantity=" & qt & " where Barcode='" & barcode & "'  and Brand_Name='" & brand & "' and Product_Name='" & product & "' and Size='" & size & "'"
                        cmd = New OleDbCommand(st2, con)
                        cmd.ExecuteNonQuery()
                    Else
                        dr1.Close()
                        st2 = ""
                        st2 = "insert into Stock_Master_Table values('" & barcode & "','" & brand & "','" & product & "','" & size & "'," & qty & ")"
                        cmd = New OleDbCommand(st2, con)
                        cmd.ExecuteNonQuery()
                    End If
                    discon_db()
                End If
            Next
            con_db()
            st = ""
            st = "insert into Invoice_Table values('" & txt_billno.Text & "','" & Convert.ToDateTime(txt_date.Text) & "','" & txt_vendor.Text & "','" & txt_mode.SelectedItem & "'," & txt_net.Text & "," & txt_net.Text & ",0,'CLOSE')"
            cmd = New OleDbCommand(st, con)
            cmd.ExecuteNonQuery()
            discon_db()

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
            txt_mode.Text = ""
            txt_mode.Text = "---SELECT---"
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

    Private Sub Bill_View_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Bill_View.KeyDown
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

    Private Sub txt_tax_per_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_tax_per.TextChanged

    End Sub

    Private Sub PrintDocument1_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage

    End Sub

    Private Sub Label7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label7.Click

    End Sub

    Private Sub txt_vendor_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_vendor.TextChanged

    End Sub

    Private Sub Label8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label8.Click

    End Sub

    Private Sub txt_mode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_mode.SelectedIndexChanged

    End Sub

    Private Sub Label4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label4.Click

    End Sub

    Private Sub lbltotal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbltotal.Click

    End Sub

    Private Sub Label12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label12.Click

    End Sub

    Private Sub txt_net_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_net.Click

    End Sub

    Private Sub Label10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label10.Click

    End Sub

    Private Sub Label5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub cbx_Tax_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Label11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label11.Click

    End Sub

    Private Sub Label14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label14.Click

    End Sub

    Private Sub txt_Tax_amt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_Tax_amt.Click

    End Sub

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

    End Sub

    Private Sub txt_billno_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_billno.TextChanged

    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

    End Sub

    Private Sub txt_discount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_discount.LostFocus
        Dim dis_amt As Double
        Dim gross_amt As Double
        dis_amt = Val(lbltotal.Text) + Val(txt_Tax_amt.Text)
        gross_amt = dis_amt * Val(txt_discount.Text) / 100
        txt_net.Text = dis_amt - gross_amt
    End Sub
End Class