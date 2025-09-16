<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.dateTimePickerBirthdate = New System.Windows.Forms.DateTimePicker()
        Me.buttom1 = New System.Windows.Forms.Button()
        Me.label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'dateTimePickerBirthdate
        '
        Me.dateTimePickerBirthdate.Location = New System.Drawing.Point(279, 53)
        Me.dateTimePickerBirthdate.Name = "dateTimePickerBirthdate"
        Me.dateTimePickerBirthdate.Size = New System.Drawing.Size(200, 20)
        Me.dateTimePickerBirthdate.TabIndex = 0
        '
        'buttom1
        '
        Me.buttom1.Location = New System.Drawing.Point(467, 148)
        Me.buttom1.Name = "buttom1"
        Me.buttom1.Size = New System.Drawing.Size(75, 23)
        Me.buttom1.TabIndex = 1
        Me.buttom1.Text = "calculate Age"
        Me.buttom1.UseVisualStyleBackColor = True
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Location = New System.Drawing.Point(254, 158)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(99, 13)
        Me.label1.TabIndex = 2
        Me.label1.Text = "Enter your birthdate"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.label1)
        Me.Controls.Add(Me.buttom1)
        Me.Controls.Add(Me.dateTimePickerBirthdate)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dateTimePickerBirthdate As DateTimePicker
    Friend WithEvents bnth As Button
    Friend WithEvents label1 As Label
    Friend WithEvents buttom1 As Button
End Class
