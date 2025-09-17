<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PwdBox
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
        Me.Txt_TextEntry = New System.Windows.Forms.TextBox()
        Me.Lbl_Prompt = New System.Windows.Forms.Label()
        Me.But_Ok = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Txt_TextEntry
        '
        Me.Txt_TextEntry.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt_TextEntry.Location = New System.Drawing.Point(12, 35)
        Me.Txt_TextEntry.Name = "Txt_TextEntry"
        Me.Txt_TextEntry.Size = New System.Drawing.Size(438, 21)
        Me.Txt_TextEntry.TabIndex = 0
        Me.Txt_TextEntry.UseSystemPasswordChar = True
        '
        'Lbl_Prompt
        '
        Me.Lbl_Prompt.AutoSize = True
        Me.Lbl_Prompt.Location = New System.Drawing.Point(12, 9)
        Me.Lbl_Prompt.Name = "Lbl_Prompt"
        Me.Lbl_Prompt.Size = New System.Drawing.Size(39, 13)
        Me.Lbl_Prompt.TabIndex = 1
        Me.Lbl_Prompt.Text = "Label1"
        '
        'But_Ok
        '
        Me.But_Ok.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.But_Ok.Location = New System.Drawing.Point(456, 35)
        Me.But_Ok.Name = "But_Ok"
        Me.But_Ok.Size = New System.Drawing.Size(88, 24)
        Me.But_Ok.TabIndex = 2
        Me.But_Ok.Text = "Ok"
        Me.But_Ok.UseVisualStyleBackColor = True
        '
        'PwdBox
        '
        Me.AcceptButton = Me.But_Ok
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(554, 68)
        Me.Controls.Add(Me.But_Ok)
        Me.Controls.Add(Me.Lbl_Prompt)
        Me.Controls.Add(Me.Txt_TextEntry)
        Me.Name = "PwdBox"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.Text = "InputBox"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Txt_TextEntry As TextBox
    Friend WithEvents Lbl_Prompt As Label
    Friend WithEvents But_Ok As Button
End Class
