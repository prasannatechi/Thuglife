Imports System.Data.OleDb

Public Class Product_Master
    Dim da As OleDbDataAdapter
    Dim ds As New DataSet
    Dim barcode, bn, pn, mt, si, mo As String

    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Me.Close()
    End Sub

    Private Sub btn_cat_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_cat_save.Click
        Try
            If txt_product.Text = "" Or txt_barcode.Text = "" Then
                If txt_barcode.Text = "" Then
                    ErrorProvider1.SetError(txt_product, "Enter the Barcode")
                End If
                If txt_product.Text = "" Then
                    ErrorProvider4.SetError(txt_product, "Enter the Product Name")
                End If

                'If txt_mode.Text = "---SELECT---" Then
                '    ErrorProvider6.SetError(txt_mode, "Enter the Mode")
                'End If
            ElseIf txt_product.Text <> "" And txt_barcode.Text <> "" Then
                ErrorProvider1.Dispose()
                ErrorProvider2.Dispose()
                ErrorProvider3.Dispose()
                ErrorProvider4.Dispose()
                ErrorProvider5.Dispose()
                'ErrorProvider6.Dispose()

                con_db()
                str = ""
                str = "select * from Product_Master_Table where Barcode='" & txt_barcode.Text & "'"
                str = str & " and Brand_Name='" & txt_brand.Text & "'"
                str = str & " and Product_Name='" & txt_product.Text & "'"
                str = str & " and Size='" & txt_size.Text & "'"
                'str = str & " and Meter='" & txt_meter.Text & "'"
                'str = str & " and Mode='" & txt_mode.Text & "'"
                cmd = New OleDbCommand(str, con)
                dr = cmd.ExecuteReader()
                If dr.HasRows = True Then
                    dr.Read()
                    txt_barcode.Text = dr("Barcode")
                    txt_brand.Text = dr("Brand_Name")
                    'txt_material.Text = dr("Material_Type")
                    txt_product.Text = dr("Product_Name")
                    txt_size.Text = dr("Size")
                    'txt_meter.Text = dr("Meter")
                    'txt_mode.Text = dr("Mode")
                    MsgBox("Already Exists")
                    dr.Close()
                    discon_db()
                    txt_barcode.Text = ""
                    txt_product.Text = ""
                    txt_brand.Text = ""
                    'txt_material.Text = "---SELECT---"
                    txt_size.Text = ""
                    'txt_meter.Text = " "

                    'txt_mode.Text = "---SELECT---"
                Else
                    dr.Close()
                    str = ""
                    str = "Insert into Product_Master_Table values('" & txt_barcode.Text & "','" & txt_brand.Text & "','" & txt_product.Text & "','" & txt_size.Text & "')"
                    cmd = New OleDbCommand(str, con)
                    cmd.ExecuteNonQuery()
                    MsgBox("Successfully Added")
                    discon_db()
                    txt_barcode.Text = ""
                    txt_product.Text = ""
                    txt_brand.Text = ""
                    'txt_material.Text = "---SELECT---"
                    txt_size.Text = ""
                    
                    'txt_mode.Text = "---SELECT---"
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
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

    'Private Sub Add_Category_Form_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    Try
    '        RepaintForm(Me)
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try

    'End Sub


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

    Private Sub txt_size_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_size_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        Try
            Call OnlyAlphanumeric(e)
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

    Private Sub Add_Category_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            txt_product.AutoCompleteMode = AutoCompleteMode.Suggest
            txt_product.AutoCompleteSource = AutoCompleteSource.CustomSource
            Dim combData As New AutoCompleteStringCollection()
            getData(combData)
            txt_product.AutoCompleteCustomSource = combData
            txt_barcode.Focus()
            prodload()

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
            'txt_product.Text = "---SELECT---"
            While (dar.Read())
                txt_product.Items.Add(dar("Name"))
            End While
            dar.Close()
            con.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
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
            'txt_size.Text = "---SELECT---"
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

    Public Sub getData(ByVal dataCollection As AutoCompleteStringCollection)
        Dim connetionString As String = Nothing
        'Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        con_db()

        Dim sql As String = "SELECT DISTINCT [NAME] FROM [PRODUCT]"
        Try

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
        'Dim connection As OleDbConnection
        Dim command As OleDbCommand
        Dim adapter As New OleDbDataAdapter()
        Dim ds As New DataSet()
        con_db()

        Dim sql As String = "SELECT DISTINCT [SIZE] FROM [PRODUCT] WHERE NAME='" & txt_product.Text & "'"

        Try
            con.Open()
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

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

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

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txt_product_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub txt_product_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            load()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Public Sub load()
        Try
            DataGridView1.Visible = True
            con_db()
            str = ""
            str = "select Barcode,Brand_Name as Brand,Product_Name as Product,Size from Product_Master_Table order by Brand_Name asc"
            da = New OleDbDataAdapter(str, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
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
        End Try

    End Sub

    Private Sub btn_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_update.Click
        Try

            For i = 0 To DataGridView1.Rows.Count - 2
                barcode = DataGridView1.Rows(i).Cells(0).Value
                bn = DataGridView1.Rows(i).Cells(1).Value
                pn = DataGridView1.Rows(i).Cells(2).Value
                'mt = DataGridView1.Rows(i).Cells(3).Value
                si = DataGridView1.Rows(i).Cells(3).Value
                'mo = DataGridView1.Rows(i).Cells(5).Value
                con_db()
                str = "update Product_Master_Table set Brand_Name='" & bn & "',Size='" & si & "' where Barcode='" & barcode & "' and Product_Name='" & pn & "'"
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

    'Private Sub txt_mode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
    '    Try
    '        If e.KeyCode = Keys.Enter Then
    '            e.SuppressKeyPress = True
    '            ProcessTabKey(True)

    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try

    'End Sub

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

    Private Sub txt_product_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_product.LostFocus
        'Try
        '    sizeload()

        '    txt_size.AutoCompleteMode = AutoCompleteMode.Suggest
        '    txt_size.AutoCompleteSource = AutoCompleteSource.CustomSource
        '    Dim combData As New AutoCompleteStringCollection()
        '    getData1(combData)
        '    txt_size.AutoCompleteCustomSource = combData

        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'Finally
        '    con.Dispose()

        'End Try
    End Sub

    Private Sub txt_barcode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_barcode.LostFocus
        Try
            con_db()
            str = ""
            str = "select * from Product_Master_Table where Barcode='" & txt_barcode.Text & "'"
            cmd = New OleDbCommand(str, con)
            dr = cmd.ExecuteReader()
            If dr.HasRows = True Then
                MsgBox("Already Exist")
                txt_barcode.Text = ""
                con.Close()

            End If
            dr.Close()
            con.Close()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txt_barcode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_barcode.TextChanged

    End Sub

    Private Sub PictureBox6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox6.Click
        Me.Close()

    End Sub

    Private Sub txt_product_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_product.SelectedIndexChanged

    End Sub

    Private Sub txt_size_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_size.SelectedIndexChanged

    End Sub
End Class
