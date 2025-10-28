<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.txtArtTitle = New System.Windows.Forms.TextBox()
        Me.txtArtistName = New System.Windows.Forms.MaskedTextBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.lblArtTitle = New System.Windows.Forms.Label()
        Me.lblArtistName = New System.Windows.Forms.Label()
        Me.cbCategory = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtPrice = New System.Windows.Forms.MaskedTextBox()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.btnCheck = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lstItems = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'txtArtTitle
        '
        Me.txtArtTitle.Location = New System.Drawing.Point(12, 25)
        Me.txtArtTitle.Name = "txtArtTitle"
        Me.txtArtTitle.Size = New System.Drawing.Size(100, 20)
        Me.txtArtTitle.TabIndex = 0
        '
        'txtArtistName
        '
        Me.txtArtistName.Location = New System.Drawing.Point(165, 25)
        Me.txtArtistName.Name = "txtArtistName"
        Me.txtArtistName.Size = New System.Drawing.Size(100, 20)
        Me.txtArtistName.TabIndex = 1
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(14, 312)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 23)
        Me.btnAdd.TabIndex = 4
        Me.btnAdd.Text = "Add Artwork"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'lblArtTitle
        '
        Me.lblArtTitle.AutoSize = True
        Me.lblArtTitle.Location = New System.Drawing.Point(12, 9)
        Me.lblArtTitle.Name = "lblArtTitle"
        Me.lblArtTitle.Size = New System.Drawing.Size(66, 13)
        Me.lblArtTitle.TabIndex = 5
        Me.lblArtTitle.Text = "Artwork Title"
        '
        'lblArtistName
        '
        Me.lblArtistName.AutoSize = True
        Me.lblArtistName.Location = New System.Drawing.Point(162, 9)
        Me.lblArtistName.Name = "lblArtistName"
        Me.lblArtistName.Size = New System.Drawing.Size(61, 13)
        Me.lblArtistName.TabIndex = 5
        Me.lblArtistName.Text = "Artist Name"
        '
        'cbCategory
        '
        Me.cbCategory.FormattingEnabled = True
        Me.cbCategory.Items.AddRange(New Object() {"Painting", "Sculpture", "Crafts", "Digital", "Photography"})
        Me.cbCategory.Location = New System.Drawing.Point(15, 99)
        Me.cbCategory.Name = "cbCategory"
        Me.cbCategory.Size = New System.Drawing.Size(323, 21)
        Me.cbCategory.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 83)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Painting"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(63, 83)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Sculpture"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(219, 83)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Photography"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(161, 83)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 13)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Digital Art"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(121, 83)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(34, 13)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Crafts"
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(14, 286)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(283, 20)
        Me.txtPrice.TabIndex = 1
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.Location = New System.Drawing.Point(14, 270)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(31, 13)
        Me.lblPrice.TabIndex = 5
        Me.lblPrice.Text = "Price"
        '
        'btnCheck
        '
        Me.btnCheck.Location = New System.Drawing.Point(95, 310)
        Me.btnCheck.Name = "btnCheck"
        Me.btnCheck.Size = New System.Drawing.Size(102, 23)
        Me.btnCheck.TabIndex = 7
        Me.btnCheck.Text = "Analyze Exhibit"
        Me.btnCheck.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(203, 310)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(102, 23)
        Me.btnClear.TabIndex = 7
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'lstItems
        '
        Me.lstItems.FormattingEnabled = True
        Me.lstItems.Location = New System.Drawing.Point(17, 126)
        Me.lstItems.Name = "lstItems"
        Me.lstItems.Size = New System.Drawing.Size(515, 134)
        Me.lstItems.TabIndex = 9
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(544, 345)
        Me.Controls.Add(Me.lstItems)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCheck)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblPrice)
        Me.Controls.Add(Me.lblArtistName)
        Me.Controls.Add(Me.lblArtTitle)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.cbCategory)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.txtArtistName)
        Me.Controls.Add(Me.txtArtTitle)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtArtTitle As TextBox
    Friend WithEvents txtArtistName As MaskedTextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents lblArtTitle As Label
    Friend WithEvents lblArtistName As Label
    Friend WithEvents cbCategory As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtPrice As MaskedTextBox
    Friend WithEvents lblPrice As Label
    Friend WithEvents btnCheck As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents lstItems As ListBox
End Class
