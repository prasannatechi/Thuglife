Imports System.IO
Imports System.Data
Imports System.Data.OleDb

Public Class Stock_Master
    Dim st, st1 As String
    Dim da, da1 As New OleDbDataAdapter
    Dim ds, ds1 As New DataSet
    Dim qty As Double
    Dim dr, dr1, dr2, dr3, dr4, dr5, dr6 As OleDbDataReader
    Dim comd, com1, com As New OleDbCommand
    Dim barcode, bn, pn, mt, si, mo As String
    Dim qt As Double


    Private Sub btn_stock_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_stock_save.Click
        Try
            If txt_qty.Text = "" Then
                MessageBox.Show("Please enter the values ")
            Else
                con_db()
                st = ""
                st = "select * from Stock_Master_Table where Barcode='" & txt_barcode.Text & "'and Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "' and Size='" & txt_size.Text & "'"
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader()
                If dr.HasRows = True Then
                    str = ""
                    str = "update Stock_Master_Table set Quantity=" & txt_qty.Text & " where Barcode='" & txt_barcode.Text & "' and Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "' and Size='" & txt_size.Text & "'"
                    cmd = New OleDbCommand(str, con)
                    cmd.ExecuteNonQuery()
                    MsgBox("Successfully Updated")
                Else
                    str = ""
                    str = "Insert into Stock_Master_Table values('" & txt_barcode.Text & "','" & txt_brand.Text & "','" & txt_product.Text & "','" & txt_size.Text & "'," & txt_qty.Text & ")"
                    cmd = New OleDbCommand(str, con)
                    cmd.ExecuteNonQuery()
                    MsgBox("Successfully Added")
                End If
                discon_db()
                txt_barcode.Text = ""
                txt_product.Text = ""
                txt_brand.Text = ""
                txt_size.Text = ""
                'txt_material.Text = ""
                txt_qty.Text = ""
                txt_stock.Text = ""
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub load_barcode()
        Try
            con_db()
            st = ""
            st = "select distinct(Barcode) from Product_Master_Table where Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "' and Size='" & txt_size.Text & "'"
            com1 = New OleDbCommand(st, con)
            dr4 = com1.ExecuteReader()
            While (dr4.Read())
                txt_barcode.Text = dr4("Barcode")
            End While
            dr4.Close()
            st = ""
            st = "select Quantity from Stock_Master_Table where Barcode='" & txt_barcode.Text & "' and Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "' and Size='" & txt_size.Text & "'"
            cmd = New OleDbCommand(st, con)
            dr2 = cmd.ExecuteReader()
            If dr2.HasRows = True Then
                dr2.Read()
                txt_stock.Text = dr2("Quantity")
            Else
                txt_stock.Text = "0"
            End If
            dr2.Close()
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Sub clr()
        ClearTextBox(Me)
    End Sub

    Private Sub btn_can_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Call clr()
        txt_barcode.Focus()
    End Sub

    'Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
    '    Me.Close()
    'End Sub

    'Private Sub Stock_Entry_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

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

    Private Sub txt_barcode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_barcode.LostFocus
        Try
            con_db()
            If txt_brand.Text = "" Then
                st = ""
                st = "select Barcode,Brand_Name,Product_Name,Size from Product_Master_Table where Barcode='" & txt_barcode.Text & "'"
                comd = New OleDbCommand(st, con)
                dr1 = comd.ExecuteReader()
                If dr1.HasRows = True Then
                    dr1.Read()
                    txt_brand.Text = dr1("Brand_Name")
                    '                    txt_material.Text = dr1("Material_Type")
                    txt_product.Text = dr1("Product_Name")
                    txt_size.Text = dr1("Size")
                End If
                dr1.Close()
                st = ""
                st = "select Quantity from Stock_Master_Table where Barcode='" & txt_barcode.Text & "' and Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "' and Size='" & txt_size.Text & "'"
                cmd = New OleDbCommand(st, con)
                dr2 = cmd.ExecuteReader()
                If dr2.HasRows = True Then
                    dr2.Read()
                    txt_stock.Text = dr2("Quantity")
                Else
                    txt_stock.Text = "0"
                End If
                dr2.Close()
            End If
            discon_db()
            txt_qty.Focus()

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

    Private Sub txt_qty_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_qty.LostFocus
        Try
            If txt_stock.Text = "" Then
                txt_stock.Text = "0"
            End If
            txt_qty.Text = (Convert.ToDouble(txt_qty.Text) + Convert.ToDouble(txt_stock.Text)).ToString()
        Catch ex As Exception
            MsgBox("Enter The Quantity")
        End Try
        
    End Sub

    Private Sub Stock_Master_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            txt_brand.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_brand.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData As New AutoCompleteStringCollection()
            getData(combData)
            txt_brand.AutoCompleteCustomSource = combData
            prodload()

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
        'connetionString = "Provider=SQLOLEDB;Data Source=.;Initial Catalog=mahil;User Id=sa;"


        Dim sql As String = "SELECT DISTINCT [Brand_Name] FROM [Product_Master_Table]"
        'connection = New OleDbConnection(connetionString)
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
        End Try
    End Sub

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        load()
        
    End Sub
    Public Sub load()
        Try
            DataGridView1.Visible = True
            con_db()
            str = ""
            str = "select Barcode,Brand_Name as Brand,Product_Name as Product,Size,Quantity from Stock_Master_Table order by Brand_Name asc"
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
        DataGridView1.Enabled = True
        btn_update.Enabled = True
        btn_Edit.Enabled = False
    End Sub

    Private Sub btn_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_update.Click
        Try

            For i = 0 To DataGridView1.Rows.Count - 2
                barcode = DataGridView1.Rows(i).Cells(0).Value
                bn = DataGridView1.Rows(i).Cells(1).Value
                pn = DataGridView1.Rows(i).Cells(2).Value
                'mt = DataGridView1.Rows(i).Cells(3).Value
                si = DataGridView1.Rows(i).Cells(3).Value
                qt = Convert.ToDouble(DataGridView1.Rows(i).Cells(4).Value)
                con_db()
                str = "update Stock_Master_Table set Quantity=" & qt & " where Barcode='" & barcode & "' and Brand_Name='" & bn & "' and Product_Name='" & pn & "' and Size='" & si & "'"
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

    Private Sub txt_brand_KeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_brand.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub txt_brand_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_brand.LostFocus
        Try
            DataGridView1.Visible = False
            txt_product.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_product.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData1 As New AutoCompleteStringCollection()
            getData1(combData1)
            txt_product.AutoCompleteCustomSource = combData1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub getData1(ByVal dataCollection1 As AutoCompleteStringCollection)
        Dim connetionString As String = Nothing
        Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        'connetionString = "Provider=SQLOLEDB;Data Source=.;Initial Catalog=mahil;User Id=sa;"
        Dim sql As String = "SELECT DISTINCT [Product_Name] FROM [Product_Master_Table] where Brand_Name='" & txt_brand.Text & "'"
        'connection = New OleDbConnection(connetionString)
        Try
            con_db()
            'connection.Open()
            command = New OleDbCommand(sql, con)
            adapter.SelectCommand = command
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
            con.Close()
            For Each row As DataRow In ds.Tables(0).Rows
                dataCollection1.Add(row(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Can not open connection ! ")
        Finally
            com.Dispose()

        End Try
    End Sub
    Public Sub getData3(ByVal dataCollection3 As AutoCompleteStringCollection)
        Dim connetionString As String = Nothing
        Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        'connetionString = "Provider=SQLOLEDB;Data Source=.;Initial Catalog=mahil;User Id=sa;"
        Dim sql As String = "SELECT DISTINCT [Size] FROM [Product_Master_Table] where Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "'"
        'connection = New OleDbConnection(connetionString)
        Try
            'connection.Open()
            con_db()

            command = New OleDbCommand(sql, con)
            adapter.SelectCommand = command
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
            con.Close()
            For Each row As DataRow In ds.Tables(0).Rows
                dataCollection3.Add(row(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Can not open connection ! ")
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()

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

    Private Sub btn_stock_save_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_stock_save.KeyDown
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

    Private Sub txt_stock_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_stock.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Btn_search_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_search.Click
        Try
            con_db()
            str = "select * from Stock_Master_Table where barcode=" & txt_barcode.Text & ""
            comd = New OleDbCommand(str, con)
            dr1 = comd.ExecuteReader()
            If dr1.HasRows = True Then
                dr1.Read()
                txt_brand.Text = dr1("Brand_Name")
                'txt_material.Text = dr1("Material_Type")
                txt_product.Text = dr1("Product_Name")
                txt_size.Text = dr1("Size")
            End If
            dr1.Close()
            st = ""
            st = "select Quantity from Stock_Master_Table where Barcode='" & txt_barcode.Text & "'"
            cmd = New OleDbCommand(st, con)
            dr2 = cmd.ExecuteReader()
            If dr2.HasRows = True Then
                dr2.Read()
                txt_stock.Text = dr2("Quantity")
            Else
                txt_stock.Text = "0"
            End If
            dr2.Close()
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try

    End Sub

    Public Sub prodload()
        Try
            con_db()
            Dim strr As String
            Dim comd As New OleDbCommand
            Dim dar As OleDbDataReader
            strr = "select distinct(Name) from Product"
            comd = New OleDbCommand(strr, con)
            dar = comd.ExecuteReader()
            txt_product.Items.Clear()
            txt_product.Text = "---SELECT---"
            While (dar.Read())
                txt_product.Items.Add(dar("Name"))
            End While
            dar.Close()
            con.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
            con.Dispose()

        End Try
    End Sub
    Public Sub sizeload()
        Try
            con_db()
            Dim strr As String
            Dim comd As New OleDbCommand
            Dim dar As OleDbDataReader
            strr = "select distinct(Size) from Product where Name='" & txt_product.Text & "'"
            comd = New OleDbCommand(strr, con)
            dar = comd.ExecuteReader()

            txt_size.Items.Clear()
            txt_size.Text = "---SELECT---"
            While (dar.Read())
                txt_size.Items.Add(dar("Size"))
            End While
            dar.Close()
            con.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub txt_product_KeyDown2(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_product.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_product_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_product.LostFocus
        sizeload()
        Try
            txt_size.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_size.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData2 As New AutoCompleteStringCollection()
            getData3(combData2)
            txt_size.AutoCompleteCustomSource = combData2
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub txt_size_KeyDown2(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_size.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_size_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_size.LostFocus
        load_barcode()

    End Sub

    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Me.Close()

    End Sub

    Private Sub txt_qty_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_qty.TextChanged

    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub txt_product_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_product.SelectedIndexChanged

    End Sub

    Private Sub txt_barcode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_barcode.TextChanged

    End Sub
End Class