Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Public Class Product_Report_Form
    Dim st, st1, st2 As String
    Dim da, da1, da2, da3 As New OleDbDataAdapter
    Dim ds, ds1, ds2, ds3 As New DataSet
    Dim bill As New Product_Report

    Private Sub btn_view_all_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view_all.Click
        Try
            con_db()
            st = ""
            st = "select Barcode,Brand_Name as Brand,Product_Name as Product,Material_Type as Type,Size from Product_Master_Table  order by Brand_Name asc"
            da1 = New OleDbDataAdapter(st, con)
            ds1.Clear()
            da1.Fill(ds1, "Product_Master_Table")
            DataGridView1.DataSource = ds1.Tables(0).DefaultView
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_view_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view.Click
        Try
            con_db()
            st = ""
            st = "select Barcode,Brand_Name as Brand,Product_Name as Product,Material_Type,Size from Product_Master_Table where Brand_Name='" & txt_customercode.Text & "' order by Product_Name asc"
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "Product_Master_Table")
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print.Click
        Try
            con_db()
            st1 = ""
            st1 = "select Barcode,Brand_Name,Product_Name,Material_Type,Size from Product_Master_Table where Brand_Name='" & txt_customercode.Text & "' order by Product_Name asc"
            da2 = New OleDbDataAdapter(st1, con)
            ds2.Clear()
            da2.Fill(ds2, "Product_Master_Table")
            bill.Database.Tables(0).SetDataSource(ds2)
            bill.PrintToPrinter(1, True, 0, 0)
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_print_all_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print_all.Click
        Try
            con_db()
            st1 = ""
            st1 = "select * from Product_Master_Table  order by Brand_Name asc"
            da3 = New OleDbDataAdapter(st1, con)
            ds3.Clear()
            da3.Fill(ds3, "Product_Master_Table")
            bill.Database.Tables(0).SetDataSource(ds3)
            bill.PrintToPrinter(1, True, 0, 0)
            discon_db()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()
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

    Private Sub btn_print_all_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_print_all.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_view_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_view.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub btn_view_all_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles btn_view_all.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txt_customercode_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_customercode.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    'Private Sub Product_Report_Form_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub PictureBox6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox6.Click
        Me.Close()
    End Sub

    Private Sub Product_Report_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class