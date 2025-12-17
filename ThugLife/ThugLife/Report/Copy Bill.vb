Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Public Class Copy_Bill

    Dim st, st1, st2 As String
    Dim da, da1, da2, da3 As New OleDbDataAdapter
    Dim ds, ds1, ds2, ds3 As New DataSet
    Dim bill As New Bill_Report
    Dim bill1 As New Normal_Bill_Report

    Private Sub btn_view_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view.Click
        Try
            If rdgst.Checked = False And rdnormal.Checked = False Then
                MsgBox("Please Select the GST Bill or Normal Bill")
            ElseIf txt_customercode.Text = "" Then
                MsgBox("Please Enter the Bill No.")
            Else
                DataGridView2.Visible = False
                DataGridView1.Visible = True
                If rdgst.Checked = True Then
                    con_db()
                    st = ""
                    st = "select * from [Bill] where [Bill_No]=" & txt_customercode.Text & ""
                    da = New OleDbDataAdapter(st, con)
                    ds.Clear()
                    da.Fill(ds, "Bill")
                    DataGridView1.DataSource = ds.Tables(0).DefaultView
                    discon_db()
                ElseIf rdnormal.Checked = True Then
                    con_db()
                    st = ""
                    st = "select * from [NormalBill] where [Bill_No]=" & txt_customercode.Text & ""
                    da = New OleDbDataAdapter(st, con)
                    ds1.Clear()
                    da.Fill(ds1, "NormalBill")
                    DataGridView1.DataSource = ds1.Tables(0).DefaultView
                    discon_db()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_print_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print.Click
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            If rdgst.Checked = False And rdnormal.Checked = False Then
                MsgBox("Please Select the GST Bill or Normal Bill")
            ElseIf txt_customercode.Text = "" Then
                MsgBox("Please Enter the Bill No.")
            Else
                If rdgst.Checked = True Then
                    con_db()
                    st1 = ""
                    st1 = "select * from [Bill] where [Bill_No]=" & txt_customercode.Text & ""
                    da2 = New OleDbDataAdapter(st1, con)
                    ds2.Clear()
                    da2.Fill(ds2, "Bill")
                    bill.Database.Tables(0).SetDataSource(ds2)
                    bill.PrintToPrinter(1, True, 0, 0)
                    discon_db()
                ElseIf rdnormal.Checked = True Then
                    con_db()
                    st1 = ""
                    st1 = "select * from [NormalBill] where [Bill_No]=" & txt_customercode.Text & ""
                    da2 = New OleDbDataAdapter(st1, con)
                    ds3.Clear()
                    da2.Fill(ds3, "NormalBill")
                    bill1.Database.Tables(0).SetDataSource(ds3)
                    bill1.PrintToPrinter(1, True, 0, 0)
                    discon_db()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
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
   
   
    Private Sub txt_customercode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_customercode.KeyPress
        Try
            onlynumeric(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            DataGridView1.Visible = False
            DataGridView2.Visible = True
            Dim tbl As String
            tbl = ""
            If rdgst.Checked = True Then
                tbl = "Bill"
            ElseIf rdnormal.Checked = True Then
                tbl = "NormalBill"
            End If
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()
            Dim srds As New DataSet
            con_db()
            st = ""
            st = "select * from " & tbl & " where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' order by [Bill_No] asc"
            da = New OleDbDataAdapter(st, con)
            srds.Clear()
            da.Fill(srds, tbl)
            Me.DataGridView2.DataSource = srds.Tables(0).DefaultView
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            DataGridView1.Visible = False
            DataGridView2.Visible = True
            Dim tbl As String
            tbl = ""
            If rdgst.Checked = True Then
                tbl = "Bill"
            ElseIf rdnormal.Checked = True Then
                tbl = "NormalBill"
            End If
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()
            Dim srds As New DataSet
            con_db()
            st = ""
            st = "select * from " & tbl & " where Bill_Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Bill_Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Customer_Name='" & TextBox1.Text & "'order by [Bill_No] asc"
            da = New OleDbDataAdapter(st, con)
            srds.Clear()
            da.Fill(srds, tbl)
            Me.DataGridView2.DataSource = srds.Tables(0).DefaultView
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Copy_Bill_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class