Imports System.Data.OleDb
Imports System.Data
Imports System.IO
Public Class Sales_Report_list
    Dim st3 As String
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet

    Private Sub Sales_Report_list_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
    Public Sub load()
        Try
            Dim dt1 As New DateTime
            dt1 = Now.Date.ToShortDateString()
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select [b.Brand_Name] as Brand,[b.Product_Name] as Product,[b.Size],sum(b.Quantity) as SalesQuantity,[s.Quantity] as Stock from [NormalBill] as b,[Product_Master_Table] as s where [b.Barcode]=[s.Barcode] and [b.Brand_Name]=[s.Brand_Name] and [b.Product_Name]=[s.Product_Name] and [b.Size]=[s.Size] and [b.Bill_Date]=Format(#" & dt1 & "#, 'dd/MM/yyyy') group by [b.Barcode],[b.Product_Name],[b.Size],[b.Brand_Name],[s.Quantity]"
            da = New OleDbDataAdapter(st3, con)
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
    Public Sub gstload()
        Try
            Dim dt1 As New DateTime
            dt1 = Now.Date.ToShortDateString()
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select [b.Brand_Name] as Brand,[b.Product_Name] as Product,[b.Size],sum(b.Quantity) as SalesQuantity,[s.Quantity] as Stock from [Bill] as b,[Product_Master_Table] as s where [b.Barcode]=[s.Barcode] and [b.Brand_Name]=[s.Brand_Name] and [b.Product_Name]=[s.Product_Name] and [b.Size]=[s.Size] and [b.Bill_Date]=Format(#" & dt1 & "#, 'dd/MM/yyyy') group by [b.Barcode],[b.Product_Name],[b.Size],[b.Brand_Name],[s.Quantity]"
            da = New OleDbDataAdapter(st3, con)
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
    Private Sub pic_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pic_close.Click
        Me.Close()
    End Sub

    Private Sub rdgst_CheckedChanged(sender As Object, e As EventArgs) Handles rdgst.CheckedChanged
        gstload()
    End Sub

    Private Sub rdnormal_CheckedChanged(sender As Object, e As EventArgs) Handles rdnormal.CheckedChanged
        load()
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class