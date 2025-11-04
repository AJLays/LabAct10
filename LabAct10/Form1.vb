Imports System.IO

Public Class Form1
    Private filePath As String = "numbers.txt"
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text.Trim() = " " Then
            MessageBox.Show("Please enter a number")
            Return
        End If
        Dim num As Integer
        If Integer.TryParse(TextBox1.Text, num) Then

            Using writer As New StreamWriter(filePath, True)
                writer.WriteLine(num)
            End Using
            MessageBox.Show("Number saved successfully!")
            TextBox1.Clear()
        Else
            MessageBox.Show("Please enter a valid integer.")
        End If

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click


        ListBox1.Items.Clear()

        Using reader As New StreamReader(filePath)
            While Not reader.EndOfStream
                ListBox1.Items.Add(reader.ReadLine())
            End While
        End Using

    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim numbers As New List(Of Integer)

        Using reader As New StreamReader(filePath)
            While Not reader.EndOfStream
                Dim line As String = reader.ReadLine()
                Dim num As Integer
                If Integer.TryParse(line, num) Then
                    numbers.Add(num)
                End If
            End While
        End Using


        Dim sortedNumbers = numbers.OrderBy(Function(n) n).ToList()


        ListBox1.Items.Clear()
        For Each n In sortedNumbers
            ListBox1.Items.Add(n)
        Next

        MessageBox.Show("Numbers sorted in ascending order.")

    End Sub
End Class
