Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument

Public Class Purchase_Return_Report_Form

    Dim st As String
    Dim com As New OleDbCommand
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim tot As Double
    Dim bill As New PurchaseReturn_Report

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            tot = 0
            con_db()
            st = ""
            st = "select Inv_No as InvNo,Return_Date as Date,Reason,Amount from Purchase_Return_Table where Return_Date>='" & DateTimePicker1.Value & "' and Return_Date<='" & DateTimePicker2.Value & "' order by Return_Date asc"
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "Purchase_Return_Table")
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            For i = 0 To ds.Tables(0).Rows.Count - 1
                tot = tot + Convert.ToDouble(ds.Tables(0).Rows(i)(3).ToString())
            Next
            txt_tot.Text = tot.ToString()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print.Click
        Try

            con_db()
            st = ""
            st = "select Inv_No,Return_Date,Amount,Reason from Purchase_Return_Table where Return_Date>='" & DateTimePicker1.Value & "' and Return_Date<='" & DateTimePicker2.Value & "' order by Return_Date asc"
            da = New OleDbDataAdapter(st, con)
            ds.Clear()
            da.Fill(ds, "Purchase_Return_Table")
            bill.Database.Tables(0).SetDataSource(ds)
            bill.SetParameterValue("FromDate", DateTimePicker1.Value)
            bill.SetParameterValue("ToDate", DateTimePicker2.Value)
            bill.PrintToPrinter(1, True, 0, 0)
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()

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
    Private Sub DateTimePicker1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DateTimePicker1.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub DateTimePicker2_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DateTimePicker2.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    'Private Sub Purchase_Return_Report_Form_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

    Private Sub PictureBox3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox3.Click
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Purchase_Return_Report_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class