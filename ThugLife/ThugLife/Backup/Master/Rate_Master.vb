Imports System.IO
Imports System.Data
Imports System.Data.OleDb

Public Class Rate_Master
    Dim st As String
    Dim barcode, bn, pn, mt, si As String
    Dim qty, pur_rate, mrp, r_rate, w_rate As Double
    Dim com, com1, com2 As New OleDbCommand
    Dim da, da1, da2 As New OleDbDataAdapter
    Dim ds, ds1, ds2 As New DataSet
    Dim dr, dr1, dr2, dr3, dr4, dr5, dr6 As OleDbDataReader
    Dim pr, mrp1, rp, wp As Double



    Private Sub Rate_Master_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Dim f As New Home
            f.DataGridView1.Visible = False
            prodload()

            If txt_barcode.Text = "" Then
                txt_brand.AutoCompleteMode = AutoCompleteMode.Suggest
                txt_brand.AutoCompleteSource = AutoCompleteSource.CustomSource
                Dim combData As New AutoCompleteStringCollection()
                getData(combData)
                txt_brand.AutoCompleteCustomSource = combData
            ElseIf txt_brand.Text = "" Then
                txt_barcode.AutoCompleteMode = AutoCompleteMode.Suggest
                txt_barcode.AutoCompleteSource = AutoCompleteSource.CustomSource
                Dim combData4 As New AutoCompleteStringCollection()
                getData4(combData4)
                txt_barcode.AutoCompleteCustomSource = combData4
            End If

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
            '   connection.Open()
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
            DataGridView2.Visible = False
            btn_save.Visible = False
            'PictureBox4.Visible = False
            con_db()
            st = ""
            st = "select Barcode,Brand_Name as Brand,Product_Name as Product,Size,Purchase_Price as PurchaseRate,MRP,Retail_Price as RetailRate from Rate_Master_Table"
            da = New OleDbDataAdapter(st, con)
            ds1.Clear()
            da.Fill(ds1)
            DataGridView1.DataSource = ds1.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_barcode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_barcode.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)

        End If
    End Sub
    Private Sub txt_barcode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_barcode.LostFocus
        Try
            con_db()
            If txt_brand.Text = "" Then
                st = ""
                st = "select * from Product_Master_Table where Barcode='" & txt_barcode.Text & "'"
                com = New OleDbCommand(st, con)
                dr = com.ExecuteReader()
                If dr.HasRows = True Then
                    dr.Read()
                    txt_brand.Text = dr("Brand_Name")
                    'txt_material.Text = dr("Material_Type")
                    txt_product.Text = dr("Product_Name")
                    txt_size.Text = dr("Size")
                Else
                    MsgBox("Invalid Barcode")
                End If
                dr.Close()
                discon_db()
                btn_stock_save.Focus()



            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_stock_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_stock_save.Click
        Try
            If txt_barcode.Text = "" Or txt_product.Text = "" Then
                MessageBox.Show("Please Select the values")

            Else
                con_db()
                st = ""
                st = "select * from Rate_Master_Table where Barcode='" & txt_barcode.Text & "' and Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "' and Size='" & txt_size.Text & "'"
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader()
                If dr.HasRows = True Then
                    MsgBox("Already Rate Fixed")
                    txt_barcode.Text = ""
                    txt_brand.Text = ""
                    '    txt_material.Text = ""
                    txt_product.Text = ""
                    txt_size.Text = ""

                Else
                    dr.Close()
                    DataGridView2.Visible = True
                    DataGridView1.Visible = False
                    btn_save.Visible = True
                    'PictureBox4.Visible = True

                    st = ""
                    st = "select Barcode,Brand_Name,Product_Name,Size from Product_Master_Table where Barcode='" & txt_barcode.Text & "' and Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "' and Size='" & txt_size.Text & "'"
                    da = New OleDbDataAdapter(st, con)
                    ds.Clear()
                    da.Fill(ds)
                    DataGridView2.DataSource = ds.Tables(0).DefaultView
                    ds.Tables(0).Columns.Add("Purchase_Price")
                    ds.Tables(0).Columns.Add("MRP")
                    ds.Tables(0).Columns.Add("Retail_Price")
                    'ds.Tables(0).Columns.Add("Whole_Price")
                    DataGridView2.Rows(0).Cells(4).Value = 0
                    DataGridView2.Rows(0).Cells(5).Value = 0
                    DataGridView2.Rows(0).Cells(6).Value = 0
                    'DataGridView2.Rows(0).Cells(8).Value = 0
                    ''st = ""
                    'st = "insert into Rate_Master_Table values('" & txt_barcode.Text & "','" & txt_brand.Text & "','" & txt_product.Text & "','" & txt_material.Text & "','" & txt_size.Text & "',0,0,0,0)"
                    'cmd = New OleDbCommand(st, con)
                    'cmd.ExecuteNonQuery()
                    'MsgBox("Saved")
                End If
                dr.Close()
                discon_db()

            End If
            'load1()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
    '    Me.Close()
    'End Sub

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
                pur_rate = Convert.ToDouble(DataGridView1.Rows(i).Cells(4).Value)
                mrp = Convert.ToDouble(DataGridView1.Rows(i).Cells(5).Value)
                r_rate = Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
                'w_rate = Convert.ToDouble(DataGridView1.Rows(i).Cells(8).Value)
                con_db()
                str = "update Rate_Master_Table set Purchase_Price=" & pur_rate & ",MRP=" & mrp & ",Retail_Price=" & r_rate & " where Barcode='" & barcode & "'  and Brand_Name='" & bn & "' and Product_Name='" & pn & "' and Size='" & si & "'"
                cmd = New OleDbCommand(str, con)
                cmd.ExecuteNonQuery()
                discon_db()
            Next i
            DataGridView1.Enabled = False
            btn_update.Enabled = False
            btn_Edit.Enabled = True
            MsgBox("Data are Updated")
            load1()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_brand_KeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_brand.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ProcessTabKey(True)

        End If
    End Sub

    Private Sub txt_brand_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_brand.LostFocus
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
            'connection.Open()
            con_db()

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
            con.Dispose()

        End Try
    End Sub

    Public Sub getData3(ByVal dataCollection3 As AutoCompleteStringCollection)
        Dim connetionString As String = Nothing
        Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        'connetionString = "Provider=SQLOLEDB;Data Source=.;Initial Catalog=mahil;User Id=sa;"
        Dim sql As String = "SELECT DISTINCT [Size] FROM [Product_Master_Table] where Brand_Name='" & txt_brand.Text & "' and Product_Name='" & txt_product.Text & "' "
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

    Private Sub txt_size_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)
        load_barcode()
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
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub getData4(ByVal dataCollection4 As AutoCompleteStringCollection)
        Try
            Dim connetionString As String = Nothing
            Dim command As OleDbCommand
            Dim adapter As New OleDbDataAdapter()
            Dim ds As New DataSet()
            con_db()
            'connetionString = "Provider=SQLOLEDB;Data Source=.;Initial Catalog=mahil;User Id=sa;"
            Dim sql As String = "SELECT DISTINCT [Barcode] FROM [Product_Master_Table]"
            command = New OleDbCommand(sql, con)
            adapter.SelectCommand = command
            adapter.Fill(ds)
            adapter.Dispose()
            command.Dispose()
            discon_db()

            For Each row As DataRow In ds.Tables(0).Rows
                dataCollection4.Add(row(0).ToString())
            Next
        Catch ex As Exception
            MessageBox.Show("Can not open connection ! ")
        End Try
    End Sub

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        load1()
        DataGridView1.Visible = True
    End Sub

    Private Sub btn_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save.Click
        Try
            con_db()

            st = ""
            st = "insert into Rate_Master_Table values('" & txt_barcode.Text & "','" & txt_brand.Text & "','" & txt_product.Text & "','" & txt_size.Text & "'," & pr & "," & mrp1 & "," & rp & ")"
            cmd = New OleDbCommand(st, con)
            cmd.ExecuteNonQuery()
            MsgBox("Saved")
            discon_db()
            btn_save.Visible = False
            'PictureBox4.Visible = False
            DataGridView2.Visible = False
            txt_barcode.Text = ""
            txt_brand.Text = ""
            ' txt_material.Text = ""
            txt_product.Text = ""
            txt_size.Text = ""
            ds.Tables(0).Columns.Remove("Purchase_Price")
            ds.Tables(0).Columns.Remove("MRP")
            ds.Tables(0).Columns.Remove("Retail_Price")
            'ds.Tables(0).Columns.Remove("Whole_Price")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub DataGridView2_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellEndEdit
        Try
            SendKeys.Send("{up}")
            SendKeys.Send("{right}")
            pr = Convert.ToDouble(DataGridView2.Rows(0).Cells(4).Value)
            mrp1 = Convert.ToDouble(DataGridView2.Rows(0).Cells(5).Value)
            rp = Convert.ToDouble(DataGridView2.Rows(0).Cells(6).Value)
            'wp = Convert.ToDouble(DataGridView2.Rows(0).Cells(8).Value)

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub PictureBox6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox6.Click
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

    Private Sub btn_save_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_save.KeyDown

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

    Private Sub txt_product_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_product.LostFocus
        Try

            txt_size.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_size.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData2 As New AutoCompleteStringCollection()
            getData3(combData2)
            txt_size.AutoCompleteCustomSource = combData2
            sizeload()

        Catch ex As Exception
            MsgBox(ex.Message)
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
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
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
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_size_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_size.LostFocus
        load_barcode()
    End Sub
    'Private Sub Rate_Master_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

    Private Sub txt_barcode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_barcode.TextChanged

    End Sub
End Class