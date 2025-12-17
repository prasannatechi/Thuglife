Imports System.Data.OleDb
Imports System.Data
Imports System.IO

Public Class Sales_Report_Particulars
    Dim st3 As String
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim comd As New OleDbCommand
    Dim drd As OleDbDataReader

    Private Sub Sales_Report_Particulars_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        load()

    End Sub
    Public Sub load()
        Try
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select Bill_No,Customer_Name as Customer,Brand_Name as Brand,Product_Name as Product,Size,Quantity,Rate,Amount,Total_Amount as TotalAmount,Tax_Amount as TaxAmount,Net_Amount as NetAmount from Bill where Bill_Date='" & Now.Date & "'"
            da = New OleDbDataAdapter(st3, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView

            st3 = ""
            st3 = "select sum(Bill_Amount)as Bill_Amount from Bill_Table where Bill_Date='" & Now.Date & "'"
            comd = New OleDbCommand(st3, con)
            drd = comd.ExecuteReader
            If (drd.Read()) Then
                txt_tot.Text = drd("Bill_Amount").ToString()
            End If
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()

    End Sub

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class