Public Class Form1



    Private Sub buttom1_Click(sender As Object, e As EventArgs) Handles buttom1.Click
        Dim birthDate As Date = dateTimePickerBirthdate.Value
        Dim today As Date = Date.Today


        If birthDate > today Then
            MessageBox.Show("Please select a valid birthdate that is not in the future.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim age As Integer = today.Year - birthDate.Year


        If birthDate.Date > today.AddYears(-age) Then
            age -= 1
        End If

        MessageBox.Show("You are " & age.ToString() & " years old.", "Age Calculator")
    End Sub
End Class
