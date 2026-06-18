<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        cmdEjecutar = New Button()
        Me.txtIngreso1 = New TextBox()
        Me.txtIngreso2 = New TextBox()
        txtIngreso3 = New TextBox()
        lblMostar = New Label()
        SuspendLayout()
        ' 
        ' cmdEjecutar
        ' 
        cmdEjecutar.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmdEjecutar.Location = New Point(324, 206)
        cmdEjecutar.Name = "cmdEjecutar"
        cmdEjecutar.Size = New Size(141, 53)
        cmdEjecutar.TabIndex = 0
        cmdEjecutar.Text = "Ejecutar"
        cmdEjecutar.UseVisualStyleBackColor = True
        ' 
        ' txtIngreso1
        ' 
        Me.txtIngreso1.Location = New Point(73, 67)
        Me.txtIngreso1.Name = "txtIngreso1"
        Me.txtIngreso1.Size = New Size(176, 23)
        Me.txtIngreso1.TabIndex = 1
        ' 
        ' txtIngreso2
        ' 
        Me.txtIngreso2.Location = New Point(308, 67)
        Me.txtIngreso2.Name = "txtIngreso2"
        Me.txtIngreso2.Size = New Size(176, 23)
        Me.txtIngreso2.TabIndex = 2
        ' 
        ' txtIngreso3
        ' 
        txtIngreso3.Location = New Point(546, 67)
        txtIngreso3.Name = "txtIngreso3"
        txtIngreso3.Size = New Size(176, 23)
        txtIngreso3.TabIndex = 3
        ' 
        ' lblMostar
        ' 
        lblMostar.AutoSize = True
        lblMostar.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMostar.Location = New Point(324, 147)
        lblMostar.Name = "lblMostar"
        lblMostar.Size = New Size(69, 19)
        lblMostar.TabIndex = 4
        lblMostar.Text = "Resultado"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblMostar)
        Controls.Add(txtIngreso3)
        Controls.Add(Me.txtIngreso2)
        Controls.Add(Me.txtIngreso1)
        Controls.Add(cmdEjecutar)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmdEjecutar As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents txtIngreso3 As TextBox
    Friend WithEvents lblMostar As Label

End Class
