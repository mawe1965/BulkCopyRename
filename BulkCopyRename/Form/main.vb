Imports System.IO
Public Class main
    Dim AllFiles As New List(Of String)
    Dim LogFileName As String = "BulkCopyRename.txt"

#Region "Events"
    Private Sub main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.tbRootFolder.Text = My.Settings.RootFolder
        Me.tbOldName.Text = My.Settings.OldName
        Me.tbNewName.Text = My.Settings.NewName
        Me.tbFilter.Text = My.Settings.Filter
        Me.tbLogFile.Text = My.Settings.LogFileFolder
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        'fbd.RootFolder = "C:"
        fbd.SelectedPath = Environment.SpecialFolder.Personal
        fbd.Description = "Select the root folder to scan down for files"
        Dim result As DialogResult = fbd.ShowDialog()
        If (result = DialogResult.OK) Then
            Me.tbRootFolder.Text = fbd.SelectedPath
        End If
    End Sub

    Private Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click
        SaveSettings()

        Me.GetAllFiles()
        System.Diagnostics.Process.Start(Me.tbLogFile.Text + "\" + LogFileName)
    End Sub

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        SaveSettings()

        Me.GetAllFiles()
        Me.CopyAllFiles()

        System.Diagnostics.Process.Start(Me.tbLogFile.Text + "\" + LogFileName)
    End Sub

    Private Sub btnBrowseLogFile_Click(sender As Object, e As EventArgs) Handles btnBrowseLogFile.Click
        fbd.SelectedPath = Environment.SpecialFolder.Personal
        fbd.Description = "Select the folder for the log file."
        Dim result As DialogResult = fbd.ShowDialog()
        If (result = DialogResult.OK) Then
            Me.tbLogFile.Text = fbd.SelectedPath
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.SaveSettings()
        Me.Close()
    End Sub
#End Region

#Region "Routines"
    Private Sub SaveSettings()
        My.Settings.RootFolder = Me.tbRootFolder.Text
        My.Settings.OldName = Me.tbOldName.Text
        My.Settings.NewName = Me.tbNewName.Text
        My.Settings.Filter = Me.tbFilter.Text
        My.Settings.LogFileFolder = Me.tbLogFile.Text
        My.Settings.Save()
    End Sub

    Private Sub GetAllFiles()
        Cursor = Cursors.WaitCursor

        Me.lblMsg1.Text = "Searching..."
        Me.lblMsg2.Text = ""

        Me.AllFiles.Clear()
        Me.AllFiles.AddRange(Directory.GetFiles(Me.tbRootFolder.Text, Me.tbFilter.Text, SearchOption.AllDirectories))
        Try
            Dim ProcessStart As New DateTime
            Dim file As System.IO.StreamWriter
            file = My.Computer.FileSystem.OpenTextFileWriter(Me.tbLogFile.Text + "\" + LogFileName, False)
            ProcessStart = DateTime.Now
            file.WriteLine("LOG FILE Bulk Copy Rename - " + ProcessStart.ToString)
            file.Close()
            file = My.Computer.FileSystem.OpenTextFileWriter(Me.tbLogFile.Text + "\" + LogFileName, True)
            file.WriteLine("Root Folder: " + Me.tbRootFolder.Text)
            file.WriteLine("Filter     : " + Me.tbFilter.Text)
            file.WriteLine("Old String : " + Me.tbOldName.Text)
            file.WriteLine("New String : " + Me.tbNewName.Text)
            file.WriteLine("-------------------------------------------------------------------------------------")

            Dim NewFile As String = ""
            Dim ShortName As String = ""
            Dim FullPath As String = ""
            For Each FullName As String In Me.AllFiles
                ShortName = Path.GetFileName(FullName).ToUpper
                FullPath = Path.GetDirectoryName(FullName) + "\"
                Dim o = Me.tbOldName.Text.ToUpper
                Dim n = Me.tbNewName.Text.ToUpper
                NewFile = ShortName.Replace(o, n)

                file.WriteLine(FullName)
                file.WriteLine(FullPath + NewFile)
            Next
            file.WriteLine("")
            Dim ts As TimeSpan = Now - ProcessStart
            file.WriteLine("Finished - " + ts.Seconds.ToString + " seconds")
            file.Close()

            Me.lblMsg1.Text = Me.AllFiles.Count.ToString + " files found."

            Cursor = Cursors.Default
        Catch ex As Exception
            MsgBox("Unable to open the log file (" + Me.tbLogFile.Text + "\" + LogFileName + ")", MsgBoxStyle.Critical, "File IO Error")
        End Try
    End Sub

    Private Sub CopyAllFiles()
        Dim CopyLines As Boolean = False
        Dim Line1 As String = ""
        Dim Line2 As String = ""
        Dim Cnt As Integer = 0
        Dim cnt_error As Integer = 0

        Cursor = Cursors.WaitCursor

        Me.lblMsg2.Text = "Copy files..."

        Dim reader As New StreamReader(Me.tbLogFile.Text + "\" + LogFileName)
        Do While reader.Peek <> -1
            Line1 = reader.ReadLine()
            If CopyLines Then
                Line2 = reader.ReadLine()
            ElseIf Line1.Substring(0, 3) = "---" Then 'start copy next lines
                CopyLines = True
            End If

            If Line1 <> "" And Line2 <> "" Then
                Cnt = Cnt + 1
                Try
                    File.Copy(Line1, Line2, True)
                Catch ex As Exception
                    cnt_error = cnt_error + 1
                End Try

            End If
        Loop

        reader.Close()
        Me.lblMsg2.Text = Cnt.ToString + " files copied" + vbCrLf + cnt_error.ToString + " errors during copy"

        Cursor = Cursors.Default
    End Sub

    Private Sub btnHelp_Click(sender As Object, e As EventArgs) Handles btnHelp.Click
        Dim h As New frmHelp
        h.Show()
    End Sub
#End Region

End Class