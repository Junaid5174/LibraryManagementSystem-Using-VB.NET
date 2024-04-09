Imports System.Data.OleDb

Public Class IssueBooks

    Public Con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\" & Environment.UserName & "\Documents\Visual Studio 2012\Projects\LibraryMgmtVbTuto\LibraryVBDB.accdb")

    Private Sub DisplayIssuedBooks()
        Try
            Con.Open()
            Dim query = "Select * From IssueTBL"
            Dim adapter As OleDbDataAdapter
            Dim cmd = New OleDbCommand(query, Con)
            adapter = New OleDbDataAdapter(cmd)
            Dim ds = New DataSet()
            adapter.SelectCommand = cmd
            adapter.Fill(ds)
            IssuedBooksDGV.DataSource = ds.Tables(0)
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub FillStudent()
        Try
            Con.Open()
            Dim query = "Select * From StudentTBL"
            Dim cmd As New OleDbCommand(query, Con)
            Dim adapter As OleDbDataAdapter
            adapter = New OleDbDataAdapter(cmd)
            Dim DT As New DataTable()
            adapter.SelectCommand = cmd
            adapter.Fill(DT)
            StRollNoCB.DataSource = DT
            StRollNoCB.DisplayMember = "StudRollNo"
            StRollNoCB.ValueMember = "StudRollNo"
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub FillBooks()
        Try
            Con.Open()
            Dim query = "Select * From BookTBL"
            Dim cmd As New OleDbCommand(query, Con)
            Dim adapter As OleDbDataAdapter
            adapter = New OleDbDataAdapter(cmd)
            Dim DT As New DataTable()
            adapter.SelectCommand = cmd
            adapter.Fill(DT)
            BIDCb.DataSource = DT
            BIDCb.DisplayMember = "BookID"
            BIDCb.ValueMember = "BookID"
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub GetStudNames()
        Try
            Con.Open()
            Dim query = "Select * From StudentTBL Where StudRollNo=" & StRollNoCB.SelectedValue.ToString() & ""
            Dim cmd = New OleDbCommand(query, Con)
            Dim DT As New DataTable()
            Dim reader As OleDbDataReader
            reader = cmd.ExecuteReader()
            While reader.Read
                StNameTb.Text = "" + reader(1).ToString()
            End While
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub GetBookNames()
        Try
            Con.Open()
            Dim query = "Select * From BookTBL Where BookID=" & BIDCb.SelectedValue.ToString() & ""
            Dim cmd = New OleDbCommand(query, Con)
            Dim DT As New DataTable()
            Dim reader As OleDbDataReader
            reader = cmd.ExecuteReader()
            While reader.Read
                BNameTb.Text = "" + reader(1).ToString()
            End While
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub IssueBooks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayIssuedBooks()
        FillStudent()
        FillBooks()
    End Sub

    Private Sub Reset()
        StRollNoCB.Enabled = True
        IssueBtn.Enabled = True
        StRollNoCB.Text = ""
        StNameTb.Clear()
        BIDCb.Text = ""
        BNameTb.Clear()
        IssDateDTP.Text = ""
    End Sub

    Dim Num As Integer = 0
    Dim BQ As Integer = 0
    Dim BID As String

    Private Sub CntBookQty()
        Try
            Con.Open()
            Dim query = "Select BookQty From BookTBL Where BookId=" & BID & ""
            Dim cmd As OleDbCommand
            cmd = New OleDbCommand(query, Con)
            BQ = cmd.ExecuteScalar
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub CountBook()
        Try
            Con.Open()
            Dim query = "Select Count(*) From IssueTBL Where StudRollNo=" & StRollNoCB.SelectedValue.ToString() & ""
            Dim cmd As OleDbCommand
            cmd = New OleDbCommand(query, Con)
            Num = cmd.ExecuteScalar
            Con.Close()
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub IssueBtn_Click(sender As Object, e As EventArgs) Handles IssueBtn.Click
        Try
            If StRollNoCB.SelectedIndex = -1 Or BNameTb.Text = "" Or StNameTb.Text = "" Or BIDCb.SelectedIndex = -1 Or IssDateDTP.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            ElseIf Num = 5 Then
                MsgBox("One Student Cannot Issue More than 5 Books...", MsgBoxStyle.OkOnly, "Warning")
            Else
                Con.open()
                Dim query = "Update BookTBL Set BookQty=" & (BQ = BQ - 1) & " Where BookId=" & BIDCb.Text & ""
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                Con.open()
                BID = BIDCb.Text
                query = "Insert Into IssueTBL Values (" & StRollNoCB.Text & ",'" & StNameTb.Text & "'," & BIDCb.Text & ",'" & BNameTb.Text & "','" & IssDateDTP.Value.Date & "')"
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                StRollNoCB.Enabled = True
                IssueBtn.Enabled = True
                DisplayIssuedBooks()
                MsgBox("Book Issue Details Saved Successfully..!!", 0, "Issued")
                Reset()
            End If
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub EditBtn_Click(sender As Object, e As EventArgs) Handles EditBtn.Click
        Try
            If StRollNoCB.SelectedIndex = -1 Or BNameTb.Text = "" Or StNameTb.Text = "" Or BIDCb.SelectedIndex = -1 Or IssDateDTP.Text = "" Then
                MsgBox("Something Missing Check All Fields Are Filled or Not", 0, "Error")
            ElseIf MsgBox("Do you Really want to Edit Issued Book's Record..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
                Con.open()
                Dim query = "Update IssueTBL Set BookId=" & BIDCb.Text & ",BookName='" & BNameTb.Text & "',StudRollNo=" & StRollNoCB.Text & ",StudName='" & StNameTb.Text & "',IssueDate='" & IssDateDTP.Value.Date & "' Where StudRollNo=" & StRollNoCB.Text & ""
                Dim cmd As OleDbCommand
                cmd = New OleDbCommand(query, Con)
                cmd.ExecuteNonQuery()
                Con.close()
                StRollNoCB.Enabled = True
                IssueBtn.Enabled = True
                DisplayIssuedBooks()
                MsgBox("Book Issue Details Edited Successfully..!!", 0, "Editing")
                Reset()
            End If
        Catch ex As Exception
            Con.Close()
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Dim key As Integer = 0

    Private Sub ResetBtn_Click(sender As Object, e As EventArgs) Handles ResetBtn.Click
        Reset()
    End Sub

    Private Sub BackBtn_Click(sender As Object, e As EventArgs) Handles BackBtn.Click
        Reset()
        Me.Hide()
        MainForm.Show()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If MsgBox("Do you Really want to Exit From System..??", MsgBoxStyle.YesNo, "Caution") = MsgBoxResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub IssuedBooksDGV_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles IssuedBooksDGV.CellMouseClick
        Try
            Dim row As DataGridViewRow = IssuedBooksDGV.Rows(e.RowIndex)
            StRollNoCB.Text = row.Cells(0).Value.ToString
            StNameTb.Text = row.Cells(1).Value.ToString
            BIDCb.Text = row.Cells(2).Value.ToString
            BNameTb.Text = row.Cells(3).Value.ToString
            IssDateDTP.Text = row.Cells(4).Value.ToString
            StRollNoCB.Enabled = False
            IssueBtn.Enabled = False
            If BNameTb.Text = "" Then
                key = 0
            Else
                key = Convert.ToInt32(row.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, 0, "Application Error")
        End Try
    End Sub

    Private Sub StRollNoCB_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles StRollNoCB.SelectionChangeCommitted
        GetStudNames()
    End Sub

    Private Sub BIDCb_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles BIDCb.SelectionChangeCommitted
        GetBookNames()
    End Sub
End Class