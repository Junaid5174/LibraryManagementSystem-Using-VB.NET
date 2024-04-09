Imports System.Data.OleDb

Public Class Book

    Dim Con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\LibraryVBDB.accdb")

    Private Sub DisplayBooks()
        Try
            Con.Open()
            Dim query = "Select * From BookTBL"
            Dim adapter As OleDbDataAdapter
            Dim cmd = New OleDbCommand(query, Con)
            adapter = New OleDbDataAdapter(cmd)
            Dim ds = New DataSet()
            adapter.SelectCommand = cmd
            adapter.Fill(ds)
            BooksDGV.DataSource = ds.Tables(0)
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub Book_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayBooks()
    End Sub

    Private Sub Reset()
        BIDTb.Clear()
        BNameTb.Clear()
        BAuthorTb.Clear()
        BPublisherTb.Clear()
        BPriceTb.Clear()
        BQtyTb.Clear()
    End Sub

    Private Sub SaveBtn_Click(sender As Object, e As EventArgs) Handles SaveBtn.Click
        Try
            If BIDTb.Text = "" Or BNameTb.Text = "" Or BAuthorTb.Text = "" Or BPublisherTb.Text = "" Or BPriceTb.Text = "" Or BQtyTb.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            Else
                Con.open()
                Dim query = "Insert Into BookTBL Values (" & BIDTb.Text & ",'" & BNameTb.Text & "','" & BAuthorTb.Text & "','" & BPublisherTb.Text & "'," & BPriceTb.Text & "," & BQtyTb.Text & ")"
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                DisplayBooks()
                MsgBox("Book Details Saved Successfully..!!", 0, "Saved")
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
            If BIDTb.Text = "" Or BNameTb.Text = "" Or BAuthorTb.Text = "" Or BPublisherTb.Text = "" Or BPriceTb.Text = "" Or BQtyTb.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            ElseIf MsgBox("Do you Really want to Edit Books details..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
                Con.open()
                Dim query = "Update BookTBL Set BookId=" & BIDTb.Text & ",BookName='" & BNameTb.Text & "',BookAuth='" & BAuthorTb.Text & "',BookPub='" & BPublisherTb.Text & "',BookPrice=" & BPriceTb.Text & ",BookQty=" & BQtyTb.Text & " Where BookId =" & key & ""
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                BIDTb.Enabled = True
                SaveBtn.Enabled = True
                DisplayBooks()
                MsgBox("Book Details Edited Successfully..!!", 0, "Edited")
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
            ElseIf MsgBox("Do you Really want to Delete Book's Record..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
                Con.open()
                Dim query = "Delete From BookTBL Where BookId =" & key & ""
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                BIDTb.Enabled = True
                SaveBtn.Enabled = True
                DisplayBooks()
                MsgBox("Book Details Deleted Successfully..!!", 0, "Deletion")
                Reset()
            End If
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If MsgBox("Do you Really want to Exit From System..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub BackBtn_Click(sender As Object, e As EventArgs) Handles BackBtn.Click
        Dim MF = New MainForm
        Reset()
        MF.Show()
        Me.Hide()
    End Sub

    Dim key = 0

    Private Sub BooksDGV_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles BooksDGV.CellMouseClick
        Try
            Dim row As DataGridViewRow = BooksDGV.Rows(e.RowIndex)
            BIDTb.Text = row.Cells(0).Value.ToString
            BNameTb.Text = row.Cells(1).Value.ToString
            BAuthorTb.Text = row.Cells(2).Value.ToString
            BPublisherTb.Text = row.Cells(3).Value.ToString
            BPriceTb.Text = row.Cells(4).Value.ToString
            BQtyTb.Text = row.Cells(5).Value.ToString
            BIDTb.Enabled = False
            SaveBtn.Enabled = False
            If BNameTb.Text = "" Then
                key = 0
            Else
                key = Convert.ToInt32(row.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub
End Class