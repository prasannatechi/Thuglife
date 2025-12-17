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
        
    End Sub
    Public Sub load()
        Try
            Dim dt As New DateTime
            dt = Now.Date.ToShortDateString()
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select [Bill_No],[Customer_Name] as [Customer],[Brand_Name] as [Brand],[Product_Name] as [Product],[Size],[Quantity],[Rate],[Amount],[Total_Amount] as [TotalAmount],[Tax_Amount] as [TaxAmount],[Net_Amount] as [NetAmount] from [NormalBill] where [Bill_Date]=Format(#" & dt & "#, 'dd/MM/yyyy')"
            da = New OleDbDataAdapter(st3, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView

            st3 = ""
            st3 = "select sum(Bill_Amount)as Bill_Amount from [Normal_Bill_Table] where [Bill_Date]=Format(#" & dt & "#, 'dd/MM/yyyy')"
            comd = New OleDbCommand(st3, con)
            drd = comd.ExecuteReader
            If (drd.Read()) Then
                txt_tot.Text = drd("Bill_Amount").ToString()
            End If
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Public Sub gstload()
        Try
            Dim dt As New DateTime
            dt = Now.Date.ToShortDateString()
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select [Bill_No],[Customer_Name] as [Customer],[Brand_Name] as [Brand],[Product_Name] as [Product],[Size],[Quantity],[Rate],[Amount],[Total_Amount] as [TotalAmount],[Tax_Amount] as [TaxAmount],[Net_Amount] as [NetAmount] from [Bill] where [Bill_Date]=Format(#" & dt & "#, 'dd/MM/yyyy')"
            da = New OleDbDataAdapter(st3, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView

            st3 = ""
            st3 = "select sum(Bill_Amount)as Bill_Amount from [Bill_Table] where [Bill_Date]=Format(#" & dt & "#, 'dd/MM/yyyy')"
            comd = New OleDbCommand(st3, con)
            drd = comd.ExecuteReader
            If (drd.Read()) Then
                txt_tot.Text = drd("Bill_Amount").ToString()
            End If
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()
    End Sub

    Private Sub rdnormal_CheckedChanged(sender As Object, e As EventArgs) Handles rdnormal.CheckedChanged
        load()
    End Sub

    Private Sub rdgst_CheckedChanged(sender As Object, e As EventArgs) Handles rdgst.CheckedChanged
        gstload()
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class