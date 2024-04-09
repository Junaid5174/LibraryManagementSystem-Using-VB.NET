<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReturnBook
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ReturnBook))
        Me.IssDateDTP = New System.Windows.Forms.DateTimePicker()
        Me.BIDCB = New System.Windows.Forms.ComboBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.BackBtn = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ResetBtn = New System.Windows.Forms.Button()
        Me.ReturnBtn = New System.Windows.Forms.Button()
        Me.StudRollNoCb = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.BNameTb = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.StudNameTb = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.LineShape1 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.LineShape2 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.LineShape3 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.RtrnDateDTP = New System.Windows.Forms.DateTimePicker()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.PenaltyTb = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.IssBooksDGV = New System.Windows.Forms.DataGridView()
        Me.RtrnBooksDGV = New System.Windows.Forms.DataGridView()
        Me.CalcBtn = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.IssBooksDGV, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RtrnBooksDGV, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'IssDateDTP
        '
        Me.IssDateDTP.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.IssDateDTP.Location = New System.Drawing.Point(588, 172)
        Me.IssDateDTP.Name = "IssDateDTP"
        Me.IssDateDTP.Size = New System.Drawing.Size(111, 20)
        Me.IssDateDTP.TabIndex = 5
        Me.IssDateDTP.Value = New Date(2024, 3, 19, 0, 0, 0, 0)
        '
        'BIDCB
        '
        Me.BIDCB.FormattingEnabled = True
        Me.BIDCB.Location = New System.Drawing.Point(302, 175)
        Me.BIDCB.Name = "BIDCB"
        Me.BIDCB.Size = New System.Drawing.Size(97, 21)
        Me.BIDCB.TabIndex = 3
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(43, 42)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 12
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(45, 6)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(146, 29)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Return Book"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(955, 0)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(25, 24)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 11
        Me.PictureBox2.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label8.Location = New System.Drawing.Point(297, 117)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(98, 29)
        Me.Label8.TabIndex = 66
        Me.Label8.Text = "Book ID"
        '
        'BackBtn
        '
        Me.BackBtn.BackColor = System.Drawing.Color.AliceBlue
        Me.BackBtn.FlatAppearance.BorderSize = 0
        Me.BackBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.BackBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackBtn.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.BackBtn.Location = New System.Drawing.Point(424, 596)
        Me.BackBtn.Name = "BackBtn"
        Me.BackBtn.Size = New System.Drawing.Size(121, 41)
        Me.BackBtn.TabIndex = 14
        Me.BackBtn.Text = "Back"
        Me.BackBtn.UseVisualStyleBackColor = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label7.Location = New System.Drawing.Point(111, 316)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(178, 31)
        Me.Label7.TabIndex = 63
        Me.Label7.Text = "Issued Books"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label6.Location = New System.Drawing.Point(384, 63)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(187, 31)
        Me.Label6.TabIndex = 62
        Me.Label6.Text = "Return Details"
        '
        'ResetBtn
        '
        Me.ResetBtn.BackColor = System.Drawing.Color.AliceBlue
        Me.ResetBtn.FlatAppearance.BorderSize = 0
        Me.ResetBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ResetBtn.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.ResetBtn.Location = New System.Drawing.Point(561, 240)
        Me.ResetBtn.Name = "ResetBtn"
        Me.ResetBtn.Size = New System.Drawing.Size(121, 41)
        Me.ResetBtn.TabIndex = 11
        Me.ResetBtn.Text = "Reset"
        Me.ResetBtn.UseVisualStyleBackColor = False
        '
        'ReturnBtn
        '
        Me.ReturnBtn.BackColor = System.Drawing.Color.AliceBlue
        Me.ReturnBtn.FlatAppearance.BorderSize = 0
        Me.ReturnBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReturnBtn.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.ReturnBtn.Location = New System.Drawing.Point(335, 240)
        Me.ReturnBtn.Name = "ReturnBtn"
        Me.ReturnBtn.Size = New System.Drawing.Size(121, 41)
        Me.ReturnBtn.TabIndex = 8
        Me.ReturnBtn.Text = "Return"
        Me.ReturnBtn.UseVisualStyleBackColor = False
        '
        'StudRollNoCb
        '
        Me.StudRollNoCb.FormattingEnabled = True
        Me.StudRollNoCb.Location = New System.Drawing.Point(27, 175)
        Me.StudRollNoCb.Name = "StudRollNoCb"
        Me.StudRollNoCb.Size = New System.Drawing.Size(114, 21)
        Me.StudRollNoCb.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label5.Location = New System.Drawing.Point(574, 117)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(126, 29)
        Me.Label5.TabIndex = 56
        Me.Label5.Text = "Issue Date"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label3.Location = New System.Drawing.Point(413, 117)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(140, 29)
        Me.Label3.TabIndex = 54
        Me.Label3.Text = "Book Name"
        '
        'BNameTb
        '
        Me.BNameTb.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.BNameTb.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BNameTb.Location = New System.Drawing.Point(419, 169)
        Me.BNameTb.Name = "BNameTb"
        Me.BNameTb.Size = New System.Drawing.Size(131, 22)
        Me.BNameTb.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label1.Location = New System.Drawing.Point(158, 117)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(127, 29)
        Me.Label1.TabIndex = 52
        Me.Label1.Text = "StudName"
        '
        'StudNameTb
        '
        Me.StudNameTb.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.StudNameTb.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StudNameTb.Location = New System.Drawing.Point(166, 169)
        Me.StudNameTb.Name = "StudNameTb"
        Me.StudNameTb.Size = New System.Drawing.Size(117, 22)
        Me.StudNameTb.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label4.Location = New System.Drawing.Point(8, 117)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(143, 29)
        Me.Label4.TabIndex = 55
        Me.Label4.Text = "StudRollNo."
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(980, 42)
        Me.Panel1.TabIndex = 50
        '
        'LineShape1
        '
        Me.LineShape1.BorderWidth = 5
        Me.LineShape1.Name = "LineShape1"
        Me.LineShape1.X1 = 164
        Me.LineShape1.X2 = 280
        Me.LineShape1.Y1 = 196
        Me.LineShape1.Y2 = 196
        '
        'LineShape2
        '
        Me.LineShape2.BorderWidth = 5
        Me.LineShape2.Name = "LineShape2"
        Me.LineShape2.X1 = 418
        Me.LineShape2.X2 = 550
        Me.LineShape2.Y1 = 196
        Me.LineShape2.Y2 = 196
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape3, Me.LineShape2, Me.LineShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(980, 640)
        Me.ShapeContainer1.TabIndex = 69
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape3
        '
        Me.LineShape3.BorderWidth = 5
        Me.LineShape3.Name = "LineShape3"
        Me.LineShape3.X1 = 879
        Me.LineShape3.X2 = 955
        Me.LineShape3.Y1 = 190
        Me.LineShape3.Y2 = 190
        '
        'RtrnDateDTP
        '
        Me.RtrnDateDTP.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.RtrnDateDTP.Location = New System.Drawing.Point(735, 172)
        Me.RtrnDateDTP.Name = "RtrnDateDTP"
        Me.RtrnDateDTP.Size = New System.Drawing.Size(104, 20)
        Me.RtrnDateDTP.TabIndex = 6
        Me.RtrnDateDTP.Value = New Date(2024, 3, 19, 0, 0, 0, 0)
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label9.Location = New System.Drawing.Point(715, 117)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(140, 29)
        Me.Label9.TabIndex = 70
        Me.Label9.Text = "Return Date"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label10.Location = New System.Drawing.Point(874, 117)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(92, 29)
        Me.Label10.TabIndex = 73
        Me.Label10.Text = "Penalty"
        '
        'PenaltyTb
        '
        Me.PenaltyTb.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.PenaltyTb.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PenaltyTb.Location = New System.Drawing.Point(880, 162)
        Me.PenaltyTb.Name = "PenaltyTb"
        Me.PenaltyTb.Size = New System.Drawing.Size(78, 22)
        Me.PenaltyTb.TabIndex = 7
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label11.Location = New System.Drawing.Point(613, 316)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(209, 31)
        Me.Label11.TabIndex = 74
        Me.Label11.Text = "Returned Books"
        '
        'IssBooksDGV
        '
        Me.IssBooksDGV.AllowUserToOrderColumns = True
        Me.IssBooksDGV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.IssBooksDGV.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.IssBooksDGV.BackgroundColor = System.Drawing.Color.White
        Me.IssBooksDGV.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        Me.IssBooksDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.IssBooksDGV.Location = New System.Drawing.Point(5, 364)
        Me.IssBooksDGV.Name = "IssBooksDGV"
        Me.IssBooksDGV.Size = New System.Drawing.Size(468, 212)
        Me.IssBooksDGV.TabIndex = 12
        '
        'RtrnBooksDGV
        '
        Me.RtrnBooksDGV.AllowUserToOrderColumns = True
        Me.RtrnBooksDGV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.RtrnBooksDGV.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.RtrnBooksDGV.BackgroundColor = System.Drawing.Color.White
        Me.RtrnBooksDGV.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        Me.RtrnBooksDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RtrnBooksDGV.Location = New System.Drawing.Point(508, 364)
        Me.RtrnBooksDGV.Name = "RtrnBooksDGV"
        Me.RtrnBooksDGV.Size = New System.Drawing.Size(465, 212)
        Me.RtrnBooksDGV.TabIndex = 13
        '
        'CalcBtn
        '
        Me.CalcBtn.BackColor = System.Drawing.Color.AliceBlue
        Me.CalcBtn.FlatAppearance.BorderSize = 0
        Me.CalcBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CalcBtn.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.CalcBtn.Location = New System.Drawing.Point(872, 211)
        Me.CalcBtn.Name = "CalcBtn"
        Me.CalcBtn.Size = New System.Drawing.Size(96, 39)
        Me.CalcBtn.TabIndex = 75
        Me.CalcBtn.Text = "Calculate"
        Me.CalcBtn.UseVisualStyleBackColor = False
        '
        'ReturnBook
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(980, 640)
        Me.Controls.Add(Me.CalcBtn)
        Me.Controls.Add(Me.RtrnBooksDGV)
        Me.Controls.Add(Me.IssBooksDGV)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.PenaltyTb)
        Me.Controls.Add(Me.RtrnDateDTP)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.IssDateDTP)
        Me.Controls.Add(Me.BIDCB)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.BackBtn)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.ResetBtn)
        Me.Controls.Add(Me.ReturnBtn)
        Me.Controls.Add(Me.StudRollNoCb)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.BNameTb)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.StudNameTb)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "ReturnBook"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ReturnBook"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.IssBooksDGV, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RtrnBooksDGV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents IssDateDTP As System.Windows.Forms.DateTimePicker
    Friend WithEvents BIDCB As System.Windows.Forms.ComboBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents BackBtn As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ResetBtn As System.Windows.Forms.Button
    Friend WithEvents ReturnBtn As System.Windows.Forms.Button
    Friend WithEvents StudRollNoCb As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents BNameTb As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents StudNameTb As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents LineShape1 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape2 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RtrnDateDTP As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents LineShape3 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents PenaltyTb As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents IssBooksDGV As System.Windows.Forms.DataGridView
    Friend WithEvents RtrnBooksDGV As System.Windows.Forms.DataGridView
    Friend WithEvents CalcBtn As System.Windows.Forms.Button
End Class
