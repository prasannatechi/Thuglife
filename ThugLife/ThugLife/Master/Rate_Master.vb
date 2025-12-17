Imports System.IO
Imports System.Data
Imports System.Data.OleDb

Public Class Rate_Master
    Dim st As String
    Dim barcode, bn, pn, mt, si, desc As String
    Dim qty, pur_rate, mrp, r_rate, w_rate, margper, margamt As Double
    Dim com, com1, com2 As New OleDbCommand
    Dim da, da1, da2 As New OleDbDataAdapter
    Dim ds, ds1, ds2 As New DataSet
    Dim dr, dr1, dr2, dr3, dr4, dr5, dr6 As OleDbDataReader
    Dim pr, mrp1, rp, wp As Double

    Private Sub Rate_Master_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            txt_brand.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_brand.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData As New AutoCompleteStringCollection()
            getData(combData)
            txt_brand.AutoCompleteCustomSource = combData
            txt_barcode.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_barcode.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData4 As New AutoCompleteStringCollection()
            getData1(combData4)
            txt_barcode.AutoCompleteCustomSource = combData4
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub
    Public Sub getData(ByVal dataCollection As AutoCompleteStringCollection)
        Dim connetionString As String = Nothing
        Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        Dim sql As String = "SELECT DISTINCT [Description] FROM [Product_Master_Table]"
        Try
            con_db()
            command = New OleDbCommand(sql, con)
            adapter.SelectCommand = command
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
            con.Close()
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
        Dim connetionString As String = Nothing
        Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        Dim sql As String = "SELECT DISTINCT [Barcode] FROM [Product_Master_Table]"
        Try
            con_db()
            command = New OleDbCommand(sql, con)
            adapter.SelectCommand = command
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
            con.Close()
            For Each row As DataRow In ds.Tables(0).Rows
                dataCollection.Add(row(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Can not open connection ! ")
        Finally
            con.Dispose()
        End Try
    End Sub
    Public Sub load1()
        Try
            con_db()
            DataGridView1.Visible = True
            st = ""
            st = "select [Barcode],[Brand_Name] as [Brand],[Product_Name] as [Product],[Size],[Description],[Quantity],[MRP] as [WholeSale],[Retail],[MarginPer],[MarginAmount] from Product_Master_Table  where [Barcode]='" & txt_barcode.Text & "'"
            da = New OleDbDataAdapter(st, con)
            ds1.Clear()
            da.Fill(ds1)
            DataGridView1.DataSource = ds1.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub txt_barcode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_barcode.LostFocus
        Try
            If txt_brand.Text = "" Then
                con_db()
                st = ""
                st = "select * from [Product_Master_Table] where [Barcode]='" & txt_barcode.Text & "'"
                com = New OleDbCommand(st, con)
                dr = com.ExecuteReader()
                If dr.HasRows = True Then
                    dr.Read()
                    txt_brand.Text = dr("Description")
                Else
                    MsgBox("Invalid Barcode")
                End If
                dr.Close()
                discon_db()
            End If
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
                qty = Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                mrp = Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
                r_rate = Convert.ToDouble(DataGridView1.Rows(i).Cells(7).Value)
                margper = Convert.ToDouble(DataGridView1.Rows(i).Cells(8).Value)
                margamt = Convert.ToDouble(DataGridView1.Rows(i).Cells(9).Value)
                con_db()
                str = "update [Product_Master_Table] set [Brand_Name]='" & bn & "',[Product_Name]='" & pn & "',[Size]='" & si & "',[Description]='" & desc & "',[Quantity]=" & qty & ",[MRP]=" & mrp & ",[Retail]=" & r_rate & ",MarginPer=" & margper & ",MarginAmount=" & margamt & " where [Barcode]='" & barcode & "'"
                cmd = New OleDbCommand(str, con)
                cmd.ExecuteNonQuery()
                discon_db()
            Next i
            MsgBox("Data are Updated")
            load1()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub PictureBox6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox6.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        txt_barcode.Text = ""
        txt_brand.Text = ""
        Try
            txt_brand.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_brand.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData As New AutoCompleteStringCollection()
            getData(combData)
            txt_brand.AutoCompleteCustomSource = combData
            txt_barcode.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_barcode.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData4 As New AutoCompleteStringCollection()
            getData1(combData4)
            txt_barcode.AutoCompleteCustomSource = combData4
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

    Private Sub txt_brand_LostFocus(sender As Object, e As EventArgs) Handles txt_brand.LostFocus
        Try
            If txt_barcode.Text = "" Then
                con_db()
                st = ""
                st = "select * from [Product_Master_Table] where [Description]='" & txt_brand.Text & "'"
                com = New OleDbCommand(st, con)
                dr = com.ExecuteReader()
                If dr.HasRows = True Then
                    dr.Read()
                    txt_barcode.Text = dr("Barcode")
                Else
                    MsgBox("Invalid Description")
                End If
                dr.Close()
                discon_db()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_View_Click(sender As Object, e As EventArgs) Handles btn_View.Click
        Try
            load1()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            con_db()
            st = ""
            st = "delete from [Product_Master_Table] where [Barcode]='" & txt_barcode.Text & "'"
            cmd = New OleDbCommand(st, con)
            cmd.ExecuteNonQuery()
            con.Close()
            MsgBox("Product is Deleted")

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

    Private Sub txt_barcode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_barcode.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_brand_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_brand.KeyPress
        Try
            OnlyAlphanumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class