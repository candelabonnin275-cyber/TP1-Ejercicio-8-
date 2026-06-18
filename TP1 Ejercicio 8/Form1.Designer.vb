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
        txtIngreso1 = New TextBox()
        txtIngreso2 = New TextBox()
        txtIngreso3 = New TextBox()
        lblMostrar1 = New Label()
        lblMostrar2 = New Label()
        lblMostrar3 = New Label()
        SuspendLayout()
        ' 
        ' cmdEjecutar
        ' 
        cmdEjecutar.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmdEjecutar.Location = New Point(324, 206)
        cmdEjecutar.Name = "cmdEjecutar"
        cmdEjecutar.Size = New Size(141, 53)
        cmdEjecutar.TabIndex = 0
        cmdEjecutar.Text = "Ejecutar"
        cmdEjecutar.UseVisualStyleBackColor = True
        ' 
        ' txtIngreso1
        ' 
        txtIngreso1.Location = New Point(73, 67)
        txtIngreso1.Name = "txtIngreso1"
        txtIngreso1.Size = New Size(176, 23)
        txtIngreso1.TabIndex = 1
        ' 
        ' txtIngreso2
        ' 
        txtIngreso2.Location = New Point(308, 67)
        txtIngreso2.Name = "txtIngreso2"
        txtIngreso2.Size = New Size(176, 23)
        txtIngreso2.TabIndex = 2
        ' 
        ' txtIngreso3
        ' 
        txtIngreso3.Location = New Point(546, 67)
        txtIngreso3.Name = "txtIngreso3"
        txtIngreso3.Size = New Size(176, 23)
        txtIngreso3.TabIndex = 3
        ' 
        ' lblMostrar1
        ' 
        lblMostrar1.AutoSize = True
        lblMostrar1.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMostrar1.Location = New Point(324, 121)
        lblMostrar1.Name = "lblMostrar1"
        lblMostrar1.Size = New Size(0, 19)
        lblMostrar1.TabIndex = 4
        ' 
        ' lblMostrar2
        ' 
        lblMostrar2.AutoSize = True
        lblMostrar2.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMostrar2.Location = New Point(324, 140)
        lblMostrar2.Name = "lblMostrar2"
        lblMostrar2.Size = New Size(0, 19)
        lblMostrar2.TabIndex = 5
        ' 
        ' lblMostrar3
        ' 
        lblMostrar3.AutoSize = True
        lblMostrar3.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMostrar3.Location = New Point(324, 155)
        lblMostrar3.Name = "lblMostrar3"
        lblMostrar3.Size = New Size(0, 19)
        lblMostrar3.TabIndex = 6
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblMostrar3)
        Controls.Add(lblMostrar2)
        Controls.Add(lblMostrar1)
        Controls.Add(txtIngreso3)
        Controls.Add(txtIngreso2)
        Controls.Add(txtIngreso1)
        Controls.Add(cmdEjecutar)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmdEjecutar As Button
    Friend WithEvents txtIngreso1 As TextBox
    Friend WithEvents txtIngreso2 As TextBox
    Friend WithEvents txtIngreso3 As TextBox
    Friend WithEvents lblMostrar1 As Label
    Friend WithEvents lblMostrar2 As Label
    Friend WithEvents lblMostrar3 As Label

End Class
