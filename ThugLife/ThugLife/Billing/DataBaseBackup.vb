Imports System.Data
Imports System.Data.OleDb
Imports System.IO

Public Class DataBaseBackup
    Dim cn As New OleDbConnection
    Dim cm As New OleDbCommand
    Dim st As String
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            cn = New OleDbConnection("Provider=SQLNCLI11;Data Source=THUGLIFE-PC;Integrated Security=SSPI;Initial Catalog=ThugLife")
            cn.Open()
            Dim fileDateTime As String = "ThugLife" & DateTime.Now.ToString("yyyyMMdd") & ""
            Dim path As String = "E:\DATABASE\"
            If Not Directory.Exists(path) Then
                Directory.CreateDirectory(path)
            End If
            Dim driv As String = path & fileDateTime
            Dim bk As String = "mdb"
            Dim dbname = driv + bk
            'File.Copy("D:\ThugLife.mdb", "E:\ThugLife.mdb")
            st = ""
            st = "backup database ThugLife to disk='" & driv & "." & bk & "'"
            cm = New OleDbCommand(st, cn)
            cm.ExecuteNonQuery()
            cn.Close()
            MsgBox("Database Backup Finished")
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            con.Dispose()
        End Try
    End Sub

    Private Sub DataBaseBackup_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class