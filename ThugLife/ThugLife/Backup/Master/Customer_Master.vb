Imports System.IO
Imports System.Data
Imports System.Data.OleDb

Public Class Customer_Master
    Dim st, st1, st2, st3 As String
    Dim cmd, cmd1, cmd2 As New OleDbCommand
    Dim dr As OleDbDataReader
    Dim da As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim no As String
    Dim code As Integer
    Dim name, addr, tin, aadhaar, email, mob, mode As String

    Private Sub Customer_Master_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call autono()
    End Sub
    Public Sub autono()
        Try
            con_db()
            st = "select Customer_code from Customer_Master_Table order by Customer_code desc"
            cmd = New OleDbCommand(st, con)
            no = cmd.ExecuteScalar()
            If (Val(no) > 0) Then
                Txt_Code.Text = Val(no) + 1
            Else
                Txt_Code.Text = 1
            End If
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_cat_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_cat_save.Click
        Try
            If Txt_Name.Text = "" Then
                MsgBox("Enter the Customer_Name")
            ElseIf Txt_Address.Text = "" Then
                MsgBox("Enter the Address")
            ElseIf Txt_Mobile.Text = "" Then
                MsgBox("Enter the Mobile")
                'ElseIf txt_mode.Text = "---SELECT---" Then
                '    MsgBox("Select the Mode")
            Else
                con_db()
                st2 = ""
                st2 = "insert into Customer_Master_Table values(" & Txt_Code.Text & ",'" & Txt_Name.Text & "','" & Txt_Address.Text & "','" & Txt_TIN.Text & "','" & Txt_Aadhaar.Text & "','" & Txt_Email.Text & "','" & Txt_Mobile.Text & "')"
                cmd2 = New OleDbCommand(st2, con)
                cmd2.ExecuteNonQuery()
                MsgBox("Customer Details are Stored")
                Txt_Aadhaar.Text = ""
                Txt_Address.Text = ""
                Txt_Email.Text = ""
                Txt_Mobile.Text = ""
                'txt_mode.Text = ""
                Txt_Name.Text = ""
                Txt_TIN.Text = ""
                discon_db()
                autono()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_View.Click
        load()
        btn_Edit.Visible = True
        btn_update.Visible = True
    End Sub

    Public Sub load()
        Try
            DataGridView1.Visible = True
            con_db()
            st3 = ""
            st3 = "select Customer_code as Code,Customer_Name as Name,Address,TIN,Aadhaar,Email,Mobile from Customer_Master_Table order by Customer_code asc"
            da = New OleDbDataAdapter(st3, con)
            ds.Clear()
            da.Fill(ds)
            DataGridView1.DataSource = ds.Tables(0).DefaultView
            discon_db()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btn_Edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Edit.Click
        DataGridView1.Enabled = True
        btn_update.Enabled = True
        MsgBox("Table can be Edited")
    End Sub

    Private Sub btn_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_update.Click
        Try
            For i = 0 To DataGridView1.Rows.Count - 2
                code = Convert.ToInt32(DataGridView1.Rows(i).Cells(0).Value)
                name = DataGridView1.Rows(i).Cells(1).Value
                addr = DataGridView1.Rows(i).Cells(2).Value
                tin = DataGridView1.Rows(i).Cells(3).Value
                aadhaar = DataGridView1.Rows(i).Cells(4).Value
                email = DataGridView1.Rows(i).Cells(5).Value
                mob = DataGridView1.Rows(i).Cells(6).Value
                'mode = DataGridView1.Rows(i).Cells(7).Value
                con_db()
                str = "update Customer_Master_Table set Customer_Name='" & name & "',Address='" & addr & "',TIN='" & tin & "',Aadhaar='" & aadhaar & "',Email='" & email & "',Mobile='" & mob & "' where Customer_code=" & code & ""
                cmd = New OleDbCommand(str, con)
                cmd.ExecuteNonQuery()
                discon_db()
            Next i
            DataGridView1.Enabled = False
            btn_update.Enabled = False
            btn_Edit.Enabled = True
            load()
            MsgBox("Data are Updated")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PictureBox4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox4.Click
        Me.Close()

    End Sub

    'Private Sub Customer_Master_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
    '    RepaintForm(Me)
    'End Sub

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

    Private Sub Txt_Aadhaar_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Aadhaar.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_Address_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Address.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_Code_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Code.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_Email_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Email.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_Mobile_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Mobile.KeyDown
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

    Private Sub Txt_Name_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_Name.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Txt_TIN_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Txt_TIN.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                ProcessTabKey(True)

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

   
End Class