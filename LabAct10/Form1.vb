Public Class Form1
    Private filePath As String = "numbers.txt"
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text.Trim() = " " Then
            MessageBox.Show("Please enter a number")
            Return
        End If

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click


    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click


    End Sub
End Class
