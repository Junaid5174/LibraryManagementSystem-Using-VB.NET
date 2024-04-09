Imports System.Data.OleDb
Imports System.Text.RegularExpressions

Public Class Librarians
    Dim key As String
    Dim mo_number As New Regex("^([0-9]{10})$")

    Public Con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\LibraryVBDB.accdb")

    Private Sub DisplayLibrarian()
        Try
            Con.Open()
            Dim query = "Select * from LibrarianTBL"
            Dim adapter As OleDbDataAdapter
            Dim cmd = New OleDbCommand(query, Con)
            adapter = New OleDbDataAdapter(cmd)
            Dim ds = New DataSet()
            adapter.SelectCommand = cmd
            adapter.Fill(ds)
            LibrarianDGV.DataSource = ds.Tables(0)
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub Student_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayLibrarian()
    End Sub

    Private Sub Reset()
        LNameTb.Clear()
        LPhoneTb.Clear()
        LPassTb.Clear()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If MsgBox("Do you Really want to Exit From System..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub SaveBtn_Click(sender As Object, e As EventArgs) Handles SaveBtn.Click
        Try
            If LNameTb.Text = "" Or LPhoneTb.Text = "" Or LPassTb.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            ElseIf Not mo_number.IsMatch(LPhoneTb.Text) Then
                ErrorProvider1.SetError(LPhoneTb, "Invalid Mobile No.")
            Else
                Con.open()
                Dim query = "Insert Into LibrarianTBL Values ('" & LNameTb.Text & "','" & LPhoneTb.Text & "','" & LPassTb.Text & "')"
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                DisplayLibrarian()
                MsgBox("Librarian Details Saved Successfully..!!", 0, "Saved")
                Reset()
            End If
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub EditBtn_Click(sender As Object, e As EventArgs) Handles EditBtn.Click
        Try
            If LNameTb.Text = "" Or LPhoneTb.Text = "" Or LPassTb.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            ElseIf Not mo_number.IsMatch(LPhoneTb.Text) Then
                ErrorProvider1.SetError(LPhoneTb, "Invalid Mobile No.")
            ElseIf MsgBox("Do you Really want to Edit Librarians Information..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
                Con.open()
                Dim query = "Update LibrarianTBL Set LibName='" & LNameTb.Text & "',LibPhone='" & LPhoneTb.Text & "',LibPassword='" & LPassTb.Text & "' Where LibName='" & LNameTb.Text & "'"
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                DisplayLibrarian()
                MsgBox("Librarian Details Edited Successfully..!!", 0, "Edited")
                Reset()
            End If
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub DelBtn_Click(sender As Object, e As EventArgs) Handles DelBtn.Click
        Try
            If key = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            ElseIf MsgBox("Do you Really want to Delete Librarians Information..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
                Con.open()
                Dim query = "Delete From LibrarianTBL Where LibName ='" & LNameTb.Text & "'"
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                DisplayLibrarian()
                MsgBox("Librarian Details Deleted Successfully..!!", 0, "Deletion")
                Reset()
            End If
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub ResetBtn_Click(sender As Object, e As EventArgs) Handles ResetBtn.Click
        Reset()
    End Sub

    Private Sub BackBtn_Click(sender As Object, e As EventArgs) Handles BackBtn.Click
        Reset()
        Me.Hide()
        Login.Show()
    End Sub

    Private Sub LibrarianDGV_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles LibrarianDGV.CellContentClick
        Try
            Dim row As DataGridViewRow = LibrarianDGV.Rows(e.RowIndex)
            LNameTb.Text = row.Cells(0).Value.ToString
            LPhoneTb.Text = row.Cells(1).Value.ToString
            LPassTb.Text = row.Cells(2).Value.ToString
            If LNameTb.Text = "" Then
                key = ""
            Else
                key = Convert.ToString(row.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub
End Class