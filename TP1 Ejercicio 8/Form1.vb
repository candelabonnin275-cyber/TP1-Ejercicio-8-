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
                    lblMostrar1.Text = Numero1
                    lblMostrar2.Text = Numero2
                    lblMostrar3.Text = Numero3
                Else lblMostrar1.Text = Numero1
                    lblMostrar2.Text = Numero3
                    lblMostrar3.Text = Numero2
                End If
            Else
                lblMostrar1.Text = Numero3
                lblMostrar2.Text = Numero1
                lblMostrar3.Text = Numero2
            End If
        Else
            If Numero2 > Numero3 Then
                If Numero1 > Numero3 Then
                    lblMostrar1.Text = Numero2
                    lblMostrar2.Text = Numero1
                    lblMostrar3.Text = Numero3

                Else
                    lblMostrar1.Text = Numero2
                    lblMostrar2.Text = Numero3
                    lblMostrar3.Text = Numero1
                End If
            Else
                lblMostrar1.Text = Numero3
                lblMostrar2.Text = Numero2
                lblMostrar3.Text = Numero1
            End If
        End If
    End Sub
End Class
