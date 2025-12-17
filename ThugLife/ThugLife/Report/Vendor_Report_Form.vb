Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument

Public Class Vendor_Report_Form
    Dim st, st1, st2 As String
    Dim da, da1, da2, da3 As New OleDbDataAdapter
    Dim ds, ds1, ds2, ds3 As New DataSet
    Dim bill As New Vendor_Report

    Private Sub btn_view_all_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view_all.Click
        Try
            con_db()
            st = ""
            st = "select [Vendor_Code] as Code,[Vendor_Name] as Name,[Vendor_Address] as Address,[TIN],[Aadhaar],[Email],[Mobile],[Bank_Name] as Bank,Branch,[Account_No] as AccountNo,[Account_Name] as AccName,Account_Type as Type,IFSC from Vendor_Master_Table order by Vendor_Code asc"
            da1 = New OleDbDataAdapter(st, con)
            ds1.Clear()
            da1.Fill(ds1, "Vendor_Master_Table")
            DataGridView1.DataSource = ds1.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_view_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_view.Click
        Try
            If txt_customercode.Text = "" Then
                MsgBox("Please Enter the Vendor Name")
            Else
                con_db()
                st = ""
                st = "select [Vendor_Code] as Code,[Vendor_Name] as Name,[Vendor_Address] as Address,[TIN],[Aadhaar],[Email],[Mobile],[Bank_Name] as Bank,[Branch],[Account_No] as AccountNo,[Account_Name] as AccName,[Account_Type] as Type,[IFSC] from [Vendor_Master_Table] where [Vendor_Name]='" & txt_customercode.Text & "'"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Vendor_Master_Table")
                DataGridView1.DataSource = ds.Tables(0).DefaultView


                st = ""
                st = "select * from [VendorPayment] where Customer_Name='" & txt_customercode.Text & "'"
                cmd = New OleDbCommand(st, con)
                dr = cmd.ExecuteReader()

                lbl_vendor_Amount.Text = ""
                lbl_paid_amt.Text = ""
                lbl_receive_amt.Text = ""
                If (dr.Read()) Then

                    lbl_vendor_Amount.Text = dr("Bill_Amount")
                    lbl_paid_amt.Text = dr("Paid_Amount")
                    lbl_receive_amt.Text = dr("Balance_Amount")
                End If
                dr.Close()




                discon_db()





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
            If txt_customercode.Text = "" Then
                MsgBox("Please Enter the Vendor Name")
            Else
                con_db()
                st1 = ""
                st1 = "select * from [Vendor_Master_Table] where [Vendor_Name]='" & txt_customercode.Text & "'"
                da2 = New OleDbDataAdapter(st1, con)
                ds2.Clear()
                da2.Fill(ds2, "Vendor_Master_Table")
                bill.Database.Tables(0).SetDataSource(ds2)
                bill.PrintToPrinter(1, True, 0, 0)
                discon_db()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub btn_print_all_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_print_all.Click
        Try
            'PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            con_db()
            st1 = ""
            st1 = "select * from [Vendor_Master_Table] order by [Vendor_Code] asc"
            da3 = New OleDbDataAdapter(st1, con)
            ds3.Clear()
            da3.Fill(ds3, "Vendor_Master_Table")
            bill.Database.Tables(0).SetDataSource(ds3)
            bill.PrintToPrinter(1, True, 0, 0)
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
    Private Sub Vendor_Report_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

    'Private Sub Vendor_Report_Form_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

    Private Sub PictureBox6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox6.Click
        Me.Close()
    End Sub

    Private Sub txt_customercode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_customercode.KeyPress
        Try
            onlyAlphabetics(e)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
End Class