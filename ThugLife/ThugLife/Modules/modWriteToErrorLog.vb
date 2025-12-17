'Imports System
'Imports System.IO
'Imports System.Data

'Public Module mod_WriteToErrorLog

'    Private sDirectory As String = My.Settings.ErrorLogsDirectory.ToString
'    Private sLogName As String = My.Settings.ErrorLogName.ToString
'    Private sFilePath As String = sDirectory & sLogName
'    Private fStream As FileStream
'    Private objWriter As StreamWriter

'    ' Full Notes: http://www.thedesilva.com/2009/08/write-error-log-using-vb-net/

'    Public Sub OpenFile()

'        If (Not System.IO.Directory.Exists(sDirectory)) Then
'            System.IO.Directory.CreateDirectory(sDirectory)
'        End If

'        If System.IO.File.Exists(sFilePath) Then
'            fStream = New FileStream(sFilePath, FileMode.Append, FileAccess.Write)
'        Else
'            fStream = New FileStream(sFilePath, FileMode.Create, FileAccess.Write)
'        End If

'        objWriter = New StreamWriter(fStream)

'    End Sub


'    Public Sub WriteLog(ByVal sComments As String)

'        Try
'            OpenFile()
'            objWriter.WriteLine(sComments)
'            CloseFile()
'            MsgBox("Error Written To Log File: " & sFilePath)
'        Catch ex As Exception
'            MsgBox(ex.Message)
'        End Try

'    End Sub


'    Public Sub CloseFile()

'        objWriter.Close()
'        fStream.Close()

'    End Sub


'End Module