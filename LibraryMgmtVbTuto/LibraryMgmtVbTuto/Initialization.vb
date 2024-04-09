Public Class Initialization

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        MyProgress.Increment(1)
        Label2.Text = "Loading... " & MyProgress.Value & "%"
        If MyProgress.Value = 100 Then
            Me.Hide()
            Login.Show()
            Timer1.Enabled = False
        End If
    End Sub

    Private Sub Initialization_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub
End Class
