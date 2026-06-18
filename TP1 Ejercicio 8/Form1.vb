Public Class Form1
    Dim Numero1 As Integer
    Dim Numero2 As Integer
    Dim Numero3 As Integer
    Private Sub cmdEjecutar_Click(sender As Object, e As EventArgs) Handles cmdEjecutar.Click
        Numero1 = txtIngreso1.Text
        Numero2 = txtIngreso2.Text
        Numero3 = txtIngreso3.Text

        If Numero1 > Numero2 Then
            If Numero1 > Numero3 Then
                If Numero2 > Numero3 Then
                    lblMostrar1.Text = Numero1 & Numero2 & Numero3
                Else lblMostrar1.Text = Numero1 & Numero3 & Numero2
                End If
            Else
                lblMostrar1.Text = Numero3 & Numero1 & Numero2
            End If
        End If
    End Sub

    Private Sub lblMostrar_Click(sender As Object, e As EventArgs) Handles lblMostrar1.Click

    End Sub
End Class
