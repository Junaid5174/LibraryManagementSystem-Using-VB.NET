Imports System.Data.OleDb

Public Class ReturnBook

    Public Con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\LibraryVBDB.accdb")

    Private Sub DisplayIssuedBooks()
        Try
            Con.Open()
            Dim query = "Select * From IssueTBL"
            Dim adapter As OleDbDataAdapter
            Dim cmd = New OleDbCommand(query, Con)
            adapter = New OleDbDataAdapter(cmd)
            Dim ds = New DataSet()
            adapter.Fill(ds)
            IssBooksDGV.DataSource = ds.Tables(0)
            Con.Close()
        Catch ex As Exception
            Con.close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub DisplayReturnedBooks()
        Try
            Con.Open()
            Dim query = "Select * From ReturnTBL"
            Dim adapter As OleDbDataAdapter
            Dim cmd = New OleDbCommand(query, Con)
            adapter = New OleDbDataAdapter(cmd)
            Dim builder = New OleDbCommandBuilder(adapter)
            Dim ds = New DataSet()
            adapter.Fill(ds)
            RtrnBooksDGV.DataSource = ds.Tables(0)
            Con.Close()
        Catch ex As Exception
            Con.close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub Reset()
        StudRollNoCb.Text = ""
        StudNameTb.Clear()
        BIDCb.Text = ""
        BNameTb.Clear()
        IssDateDTP.Text = ""
        RtrnDateDTP.Text = ""
        PenaltyTb.Clear()
    End Sub

    Private Sub ReturnBtn_Click(sender As Object, e As EventArgs) Handles ReturnBtn.Click
        Try
            If StudRollNoCb.Text = "" Or BNameTb.Text = "" Or StudNameTb.Text = "" Or BIDCB.Text = "" Or IssDateDTP.Text = "" Or PenaltyTb.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            Else
                Con.open()
                Dim query = "Insert Into ReturnTBL Values (" & StudRollNoCb.Text & ",'" & StudNameTb.Text & "'," & BIDCB.Text & ",'" & BNameTb.Text & "','" & IssDateDTP.Text & "','" & RtrnDateDTP.Text & "'," & PenaltyTb.Text & ")"
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                RemoveFromIssued()
                DisplayReturnedBooks()
                DisplayIssuedBooks()
                MsgBox("Book Return Details Saved Successfully..!!", 0, "Returned")
                Reset()
            End If
        Catch ex As Exception
            Con.close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub RemoveFromIssued()
        Try
            Con.open()
            Dim query = "Delete * From IssueTBL Where StudRollNo=" & StudRollNoCb.Text & " AND BookId=" & BIDCB.Text & ""
            Dim cmd As OleDbCommand
            cmd = New OleDbCommand(query, Con)
            cmd.ExecuteNonQuery()
            Con.close()
        Catch ex As Exception
            Con.close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub ResetBtn_Click(sender As Object, e As EventArgs) Handles ResetBtn.Click
        Reset()
    End Sub

    Private Sub BackBtn_Click(sender As Object, e As EventArgs) Handles BackBtn.Click
        Reset()
        Me.Hide()
        MainForm.Show()
    End Sub
    Dim key As Integer = 0
    Private Sub IssBooksDGV_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles IssBooksDGV.CellContentClick
        Try
            Dim row As DataGridViewRow = IssBooksDGV.Rows(e.RowIndex)
            StudRollNoCb.Text = row.Cells(0).Value.ToString
            StudNameTb.Text = row.Cells(1).Value.ToString
            BIDCB.Text = row.Cells(2).Value.ToString
            BNameTb.Text = row.Cells(3).Value.ToString
            IssDateDTP.Text = row.Cells(4).Value.ToString
            If StudNameTb.Text = "" Then
                key = 0
            Else
                key = Convert.ToInt32(row.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub RtrnBooksDGV_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles RtrnBooksDGV.CellContentClick
        Try
            Dim row As DataGridViewRow = IssBooksDGV.Rows(e.RowIndex)
            StudRollNoCb.Text = row.Cells(0).Value.ToString
            StudNameTb.Text = row.Cells(1).Value.ToString
            BIDCB.Text = row.Cells(2).Value.ToString
            BNameTb.Text = row.Cells(3).Value.ToString
            IssDateDTP.Text = row.Cells(4).Value.ToString
            RtrnDateDTP.Text = row.Cells(5).Value.ToString()
            PenaltyTb.Text = row.Cells(6).Value.ToString()
            If StudNameTb.Text = "" Then
                key = 0
            Else
                key = Convert.ToInt32(row.Cells(0).Value.ToString)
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

    Private Sub ReturnBook_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayIssuedBooks()
        DisplayReturnedBooks()
    End Sub

    Private Sub CalcBtn_Click(sender As Object, e As EventArgs) Handles CalcBtn.Click
        Dim Dif As TimeSpan
        Dim latedays As Integer
        Dif = RtrnDateDTP.Value.Date - IssDateDTP.Value.Date
        Dim Days = Dif.Days
        If Days <= 5 Then
            latedays = 0
            PenaltyTb.Text = "0"
        Else
            latedays = Days - 5
            PenaltyTb.Text = Convert.ToString(latedays * 5)
        End If
    End Sub
End Class