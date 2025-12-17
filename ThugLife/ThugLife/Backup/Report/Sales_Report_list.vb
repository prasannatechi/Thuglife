Imports System.Data.OleDb
Imports System.Data
Imports System.IO
Public Class Sales_Report_list
    Dim st3 As String
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet

    Private Sub Sales_Report_list_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        load()
    End Sub
    Public Sub load()
        Try
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select b.Brand_Name as Brand,b.Product_Name as Product,b.Size,sum(b.Quantity) as SalesQuantity,s.Quantity as Stock from Bill as b,Stock_Master_Table as s where b.Barcode=s.Barcode and b.Brand_Name=s.Brand_Name and b.Product_Name=s.Product_Name and b.Size=s.Size and b.Bill_Date='" & Now.Date & "' group by b.Barcode,b.Product_Name,b.Size,b.Brand_Name,s.Quantity"
            da = New OleDbDataAdapter(st3, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Me.Close()
    End Sub

    'Private Sub Sales_Report_list_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub
End Class