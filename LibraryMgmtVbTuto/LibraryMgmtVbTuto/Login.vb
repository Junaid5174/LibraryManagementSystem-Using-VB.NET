Imports System.Data
Imports System.Data.OleDb

Public Class Login

    Dim Con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\LibraryVBDB.accdb")

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        UNameTb.Clear()
        PassTb.Clear()
        Me.Hide()
        AdminLogin.Show()
    End Sub

    Private Sub LoginBtn_Click(sender As Object, e As EventArgs) Handles LoginBtn.Click
        Try
            Dim flag = 0, a As Integer
            If UNameTb.Text = "" Then
                ErrorProvider1.SetError(UNameTb, "Enter Username Plz...")
                flag = 1
            End If
            If PassTb.Text = "" Then
                ErrorProvider1.SetError(PassTb, "Enter Password Plz...")
                flag = 1
            End If

            If flag = 0 Then
                Con.Open()
                Dim query = "Select * From LibrarianTBL Where LibName='" & UNameTb.Text & "' And LibPassword='" & PassTb.Text & "'"
                Dim cmd = New OleDbCommand(query, Con)
                Dim da = New OleDbDataAdapter
                da = New OleDbDataAdapter(cmd)
                Dim builder = New OleDbCommandBuilder(da)
                Dim ds As New DataSet()
                da.Fill(ds)
                a = ds.Tables(0).Rows.Count
                If a = 0 Then
                    MsgBox("User Name Or Password Is Wrong...", 0, "Invalid Credentials..")
                Else
                    MsgBox("Logged in Successfully..!", 0, "Login")
                    PassTb.Clear()
                    UNameTb.Clear()
                    Me.Hide()
                    MainForm.Show()
                End If
                Con.Close()
            End If
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Dim flag As Integer = 0
    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        If flag = 0 Then
            PassTb.PasswordChar = ""
            PictureBox3.ImageLocation = "C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\eye-slash.1024x819.png"
            flag = 1
        Else
            PassTb.PasswordChar = "*"
            PictureBox3.ImageLocation = "C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\eye.1024x684.png"
            flag = 0
        End If
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If MsgBox("Do you Really want to Exit From System..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
            Application.Exit()
        End If
    End Sub

End Class