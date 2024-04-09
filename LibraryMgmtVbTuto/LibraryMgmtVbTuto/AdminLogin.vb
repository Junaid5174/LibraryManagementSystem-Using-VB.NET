Public Class AdminLogin

    Dim flag As Integer = 0

    Private Sub LoginBtn_Click_1(sender As Object, e As EventArgs) Handles LoginBtn.Click
        If PassTb.Text = "" Then
            ErrorProvider1.SetError(PassTb, "Please Enter Admin Password...")
        ElseIf PassTb.Text = "Jun5174" Then
            MsgBox("Logged in Successfully", 0, "Login")
            PassTb.Clear()
            Me.Hide()
            Librarians.Show()
        Else
            MsgBox("Wrong Passsword...", 0, "Error")
        End If
        PassTb.Clear()
    End Sub

    Private Sub Label4_Click_1(sender As Object, e As EventArgs) Handles Label4.Click
        Me.Hide()
        Login.Show()
    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs) Handles PictureBox1.Click
        If flag = 0 Then
            PassTb.PasswordChar = ""
            PictureBox1.ImageLocation = "C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\eye-slash.1024x819.png"
            flag = 1
        Else
            PassTb.PasswordChar = "*"
            PictureBox1.ImageLocation = "C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\eye.1024x684.png"
            flag = 0
        End If
    End Sub
End Class