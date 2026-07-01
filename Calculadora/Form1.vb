Public Class Form1
    Dim valor1 As Decimal
    Dim valor2 As Decimal
    Dim resultado As Decimal
    Dim operador As String

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btn8.Click

    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles btn8.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btn9.Click

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles btn5.Click

    End Sub

    Private Sub btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn3.Text
        Else
            lblResultado.Text = lblResultado.Text & btn3.Text
        End If
    End Sub
    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn1.Text
        Else
            lblResultado.Text = lblResultado.Text & btn1.Text
        End If
    End Sub
    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn2.Text
        Else
            lblResultado.Text = lblResultado.Text & btn2.Text
        End If
    End Sub
    Private Sub btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn4.Text
        Else
            lblResultado.Text = lblResultado.Text & btn4.Text
        End If
    End Sub
    Private Sub btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn5.Text
        Else
            lblResultado.Text = lblResultado.Text & btn5.Text
        End If
    End Sub
    Private Sub btn6_Click(sender As Object, e As EventArgs) Handles btn6.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn6.Text
        Else
            lblResultado.Text = lblResultado.Text & btn6.Text
        End If
    End Sub
    Private Sub btn7_Click(sender As Object, e As EventArgs) Handles btn7.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn7.Text
        Else
            lblResultado.Text = lblResultado.Text & btn7.Text
        End If
    End Sub
    Private Sub btn8_Click(sender As Object, e As EventArgs) Handles btn8.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn8.Text
        Else
            lblResultado.Text = lblResultado.Text & btn8.Text
        End If
    End Sub
    Private Sub btn9_Click(sender As Object, e As EventArgs) Handles btn9.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn9.Text
        Else
            lblResultado.Text = lblResultado.Text & btn9.Text
        End If
    End Sub
    Private Sub btn0_Click(sender As Object, e As EventArgs) Handles btn0.Click
        If lblResultado.Text = 0 Then
            lblResultado.Text = btn0.Text
        Else
            lblResultado.Text = lblResultado.Text & btn0.Text
        End If
    End Sub

    Private Sub lblResultado_Click(sender As Object, e As EventArgs) Handles lblResultado.Click

    End Sub

    Private Sub btnSoma_Click(sender As Object, e As EventArgs) Handles btnSoma.Click
        valor1 = lblResultado.Text

        lblResultado.Text = 0

        operador = btnSoma.Text

    End Sub

    Private Sub btnIgual_Click(sender As Object, e As EventArgs) Handles btnIgual.Click
        valor2 = lblResultado.Text

        If operador = "+" Then
            resultado = valor1 + valor2
            lblResultado.Text = resultado
        End If

        If operador = "-" Then
            resultado = valor1 - valor2
            lblResultado.Text = resultado
        End If

        If operador = "/" Then
            resultado = valor1 / valor2
            lblResultado.Text = resultado
        End If

        If operador = "*" Then
            resultado = valor1 * valor2
            lblResultado.Text = resultado
        End If
    End Sub

    Private Sub btnC_Click(sender As Object, e As EventArgs) Handles btnC.Click
        lblResultado.Text = 0
        valor1 = 0
        valor2 = 0
        resultado = 0
        operador = ""
    End Sub

    Private Sub btnSubtracao_Click(sender As Object, e As EventArgs) Handles btnSubtracao.Click
        valor1 = lblResultado.Text

        lblResultado.Text = 0

        operador = btnSubtracao.Text
    End Sub

    Private Sub btnMultiplicacao_Click(sender As Object, e As EventArgs) Handles btnMultiplicacao.Click
        valor1 = lblResultado.Text

        lblResultado.Text = 0

        operador = btnMultiplicacao.Text
    End Sub

    Private Sub btnDivisao_Click(sender As Object, e As EventArgs) Handles btnDivisao.Click
        valor1 = lblResultado.Text

        lblResultado.Text = 0

        operador = btnDivisao.Text
    End Sub
End Class
