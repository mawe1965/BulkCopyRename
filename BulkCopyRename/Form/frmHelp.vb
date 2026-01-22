Public Class frmHelp
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub Help_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblHelp.Text = ""
        Me.lblHelp.Text = Me.lblHelp.Text + "Root Folder:" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Top folder to scan down for the files to add in the list." + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Filter:" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Reduce selection of list with file extension filter." + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "For example *.txt" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Old String:" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "String to be replaced" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "New String:" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Replaced string" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Folder Log File:" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Location log file" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "[Help]" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "This screen" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "[Preview]" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Show action result in log file without executing on physical files" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "[Start]" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Start the action on the physical files" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Log file shows result" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "[Close]" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "Close  the program" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "" + vbCrLf
        Me.lblHelp.Text = Me.lblHelp.Text + "This tool was made by Maarten Weers, VDL ETG Almelo" + vbCrLf
    End Sub
End Class