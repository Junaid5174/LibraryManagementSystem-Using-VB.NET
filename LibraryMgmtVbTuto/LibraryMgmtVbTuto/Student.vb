Imports System.Data.OleDb

Public Class Student
    
    Public Con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\LibraryVBDB.accdb")

    Private Sub DisplayStudents()
        Try
            Con.Open()
            Dim query = "Select * From StudentTBL"
            Dim adapter As OleDbDataAdapter
            Dim cmd = New OleDbCommand(query, Con)
            adapter = New OleDbDataAdapter(cmd)
            Dim ds = New DataSet()
            adapter.SelectCommand = cmd
            adapter.Fill(ds)
            StudDGV.DataSource = ds.Tables(0)
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Dim key As Integer = 0

    Private Sub Student_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayStudents()
    End Sub

    Private Sub Reset()
        StRollNoTb.Clear()
        StNameTb.Clear()
        StdeptTb.Clear()
        StSemCb.SelectedIndex = -1
        StPhoneTb.Clear()
    End Sub

    Private Sub SaveBtn_Click(sender As Object, e As EventArgs) Handles SaveBtn.Click
        Try
            If StRollNoTb.Text = "" Or StNameTb.Text = "" Or StdeptTb.Text = "" Or StSemCb.SelectedIndex = -1 Or StPhoneTb.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            Else
                Con.open()
                Dim query = "Insert Into StudentTBL Values(" & StRollNoTb.Text & ",'" & StNameTb.Text & "','" & StdeptTb.Text & "'," & StSemCb.Text & ",'" & StPhoneTb.Text & "')"
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                DisplayStudents()
                MsgBox("Student Details Saved Successfully..!!", 0, "Saved")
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

    Private Sub EditBtn_Click(sender As Object, e As EventArgs) Handles EditBtn.Click
        Try
            If StNameTb.Text = "" Or StRollNoTb.Text = "" Or StdeptTb.Text = "" Or StSemCb.SelectedIndex = -1 Or StPhoneTb.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            Else
                Con.open()
                Dim query = "Update StudentTBL Set StudRollNo=" & StRollNoTb.Text & ",StudName='" & StNameTb.Text & "',StudDep='" & StdeptTb.Text & "',StudSem=" & StSemCb.SelectedItem & ",StudPhone='" & StPhoneTb.Text & "' Where StudRollNo=" & key & ""
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                StRollNoTb.Enabled = True
                SaveBtn.Enabled = True
                DisplayStudents()
                MsgBox("Student Details Edited Successfully..!!", 0, "Editing")
                Reset()
            End If
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub DelBtn_Click(sender As Object, e As EventArgs) Handles DelBtn.Click
        Try
            If key = 0 Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            ElseIf MsgBox("Do you Really want to Delete Student Record..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
                Con.open()
                Dim query = "Delete From StudentTBL Where StudRollNo =" & key & ""
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                StRollNoTb.Enabled = True
                SaveBtn.Enabled = True
                DisplayStudents()
                MsgBox("Student Details Deleted Successfully..!!", 0, "Deletion")
                Reset()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If MsgBox("Do you Really want to Exit From System..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub BackBtn_Click(sender As Object, e As EventArgs) Handles BackBtn.Click
        Reset()
        Me.Hide()
        MainForm.Show()
    End Sub

    Private Sub StudDGV_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles StudDGV.CellMouseClick
        Try
            Dim row As DataGridViewRow = StudDGV.Rows(e.RowIndex)
            StRollNoTb.Text = row.Cells(0).Value.ToString
            StNameTb.Text = row.Cells(1).Value.ToString
            StdeptTb.Text = row.Cells(2).Value.ToString
            StSemCb.Text = row.Cells(3).Value.ToString
            StPhoneTb.Text = row.Cells(4).Value.ToString
            StRollNoTb.Enabled = False
            SaveBtn.Enabled = False
            If StRollNoTb.Text = "" Then
                key = 0
            Else
                key = Convert.ToInt32(row.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

End Class
