Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Printing.PrintDocument
Imports SetPrinter
Public Class FrmExpensesReport

    Dim st As String
    Dim com As New OleDbCommand
    Dim da, da1 As New OleDbDataAdapter
    Dim ds, ds1 As New DataSet

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        Try
            If rbExpenses.Checked = True Then
                Dim dt1 As New DateTime
                Dim dt2 As New DateTime
                dt1 = Me.DateTimePicker1.Value.ToString()
                dt2 = Me.DateTimePicker2.Value.ToString()
                con_db()
                st = ""
                st = "select * from Expenses where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Expenses")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                con.Close()
            ElseIf rbReturn.Checked = True Then
                Dim dt1 As New DateTime
                Dim dt2 As New DateTime
                dt1 = Me.DateTimePicker1.Value.ToString()
                dt2 = Me.DateTimePicker2.Value.ToString()
                con_db()
                st = ""
                st = "select * from [ExpenseReturn] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
                da1 = New OleDbDataAdapter(st, con)
                ds1.Clear()
                da1.Fill(ds1, "ExpenseReturn")
                DataGridView1.DataSource = ds1.Tables(0).DefaultView
                con.Close()
            Else
                MsgBox("Please Select the Expenses or Return Expense")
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

    Private Sub btn_minim_Click(sender As Object, e As EventArgs) Handles btn_minim.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            ''PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            Dim exdaa, exdaa1 As New OleDbDataAdapter
            Dim exdss, exdss1 As New DataSet
            Dim rtbill As New rptExpensesrpt
            Dim retbill As New rptExpensesReturn
            If rbExpenses.Checked = True Then
                con_db()
                st = ""
                st = "select * from [Expenses] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
                exdaa = New OleDbDataAdapter(st, con)
                exdss.Clear()
                exdaa.Fill(exdss, "Expenses")
                rtbill.Database.Tables(0).SetDataSource(exdss)
                rtbill.SetParameterValue("FromDate", DateTimePicker1.Value)
                rtbill.SetParameterValue("ToDate", DateTimePicker2.Value)
                rtbill.PrintToPrinter(1, True, 0, 0)
                con.Close()
            ElseIf rbReturn.Checked = True Then
                con_db()
                st = ""
                st = "select * from [ExpenseReturn] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "'"
                exdaa1 = New OleDbDataAdapter(st, con)
                exdss1.Clear()
                exdaa1.Fill(exdss1, "ExpenseReturn")
                retbill.Database.Tables(0).SetDataSource(exdss1)
                retbill.SetParameterValue("FromDate", DateTimePicker1.Value)
                retbill.SetParameterValue("ToDate", DateTimePicker2.Value)
                retbill.PrintToPrinter(1, True, 0, 0)
                con.Close()
            Else
                MsgBox("Please Select the Expenses or Return Expense")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub

    Private Sub FrmExpensesReport_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Private Sub rbExpenses_CheckedChanged(sender As Object, e As EventArgs) Handles rbExpenses.CheckedChanged
        Try
            txt_exp_name.Items.Clear()
            If rbExpenses.Checked = True Then
                txt_exp_name.Items.Add("SALARY WAGES")
                txt_exp_name.Items.Add("DIRECT Expenses")
                txt_exp_name.Items.Add("INDIRECT Expenses")
                txt_exp_name.Items.Add("CREDIT RETURN")
                txt_exp_name.Items.Add("OTHER Expenses")
                txt_exp_name.Text = ""
                txt_exp_name.Text = "---SELECT---"
            ElseIf rbReturn.Checked = True Then
                txt_exp_name.Items.Add("Credit to SomeOne")
                txt_exp_name.Text = ""
                txt_exp_name.Text = "---SELECT---"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub rbReturn_CheckedChanged(sender As Object, e As EventArgs) Handles rbReturn.CheckedChanged
        Try
            txt_exp_name.Items.Clear()
            If rbExpenses.Checked = True Then
                txt_exp_name.Items.Add("SALARY WAGES")
                txt_exp_name.Items.Add("DIRECT Expenses")
                txt_exp_name.Items.Add("INDIRECT Expenses")
                txt_exp_name.Items.Add("CREDIT RETURN")
                txt_exp_name.Items.Add("OTHER Expenses")
                txt_exp_name.Text = ""
                txt_exp_name.Text = "---SELECT---"
            ElseIf rbReturn.Checked = True Then
                txt_exp_name.Items.Add("Credit to SomeOne")
                txt_exp_name.Text = ""
                txt_exp_name.Text = "---SELECT---"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            If rbExpenses.Checked = True Then
                Dim dt1 As New DateTime
                Dim dt2 As New DateTime
                dt1 = Me.DateTimePicker1.Value.ToString()
                dt2 = Me.DateTimePicker2.Value.ToString()
                con_db()
                st = ""
                st = "select * from Expenses where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='" & txt_exp_name.SelectedItem & "'"
                da = New OleDbDataAdapter(st, con)
                ds.Clear()
                da.Fill(ds, "Expenses")
                DataGridView1.DataSource = ds.Tables(0).DefaultView
                con.Close()
            ElseIf rbReturn.Checked = True Then
                Dim dt1 As New DateTime
                Dim dt2 As New DateTime
                dt1 = Me.DateTimePicker1.Value.ToString()
                dt2 = Me.DateTimePicker2.Value.ToString()
                con_db()
                st = ""
                st = "select * from [ExpenseReturn] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='" & txt_exp_name.SelectedItem & "'"
                da1 = New OleDbDataAdapter(st, con)
                ds1.Clear()
                da1.Fill(ds1, "ExpenseReturn")
                DataGridView1.DataSource = ds1.Tables(0).DefaultView
                con.Close()
            Else
                MsgBox("Please Select the Expenses or Return Expense")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            ''PrinterNative.SetDefaultPrinter("RP3150 STAR(U) 1")
            Dim dt1 As New DateTime
            Dim dt2 As New DateTime
            dt1 = Me.DateTimePicker1.Value.ToString()
            dt2 = Me.DateTimePicker2.Value.ToString()

            Dim exdaa, exdaa1 As New OleDbDataAdapter
            Dim exdss, exdss1 As New DataSet
            Dim rtbill As New rptExpensesrpt
            Dim retbill As New rptExpensesReturn
            If rbExpenses.Checked = True Then
                con_db()
                st = ""
                st = "select * from [Expenses] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='" & txt_exp_name.SelectedItem & "'"
                exdaa = New OleDbDataAdapter(st, con)
                exdss.Clear()
                exdaa.Fill(exdss, "Expenses")
                rtbill.Database.Tables(0).SetDataSource(exdss)
                rtbill.SetParameterValue("FromDate", DateTimePicker1.Value)
                rtbill.SetParameterValue("ToDate", DateTimePicker2.Value)
                rtbill.PrintToPrinter(1, True, 0, 0)
                con.Close()
            ElseIf rbReturn.Checked = True Then
                con_db()
                st = ""
                st = "select * from [ExpenseReturn] where Date >= '" & dt1.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Date <= '" & dt2.ToString("yyyy'-'MM'-'dd' 'HH':'mm':'ss.fff") & "' and Expenses='" & txt_exp_name.SelectedItem & "'"
                exdaa1 = New OleDbDataAdapter(st, con)
                exdss1.Clear()
                exdaa1.Fill(exdss1, "ExpenseReturn")
                retbill.Database.Tables(0).SetDataSource(exdss1)
                retbill.SetParameterValue("FromDate", DateTimePicker1.Value)
                retbill.SetParameterValue("ToDate", DateTimePicker2.Value)
                retbill.PrintToPrinter(1, True, 0, 0)
                con.Close()
            Else
                MsgBox("Please Select the Expenses or Return Expense")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()

        End Try
    End Sub
End Class