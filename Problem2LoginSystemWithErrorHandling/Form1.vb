

Public Class Form1
    Private Sub btnEnter_Click(sender As Object, e As EventArgs) Handles btnEnter.Click

        Try
            Dim username As String = txtUsername.Text
            Dim password As String = txtPassword.Text

            ' Throw ApplicationException if username is empty
            If username = "" Then
                Throw New ApplicationException("Username cannot be empty.")
            End If

            ' Throw ApplicationException if password is empty
            If password = "" Then
                Throw New ApplicationException("Password cannot be empty.")
            End If

            ' Check login
            If username = "Mazie" AndAlso password = "77@123" Then
                lblResult.ForeColor = Color.Green
                lblResult.Text = "Login successful!"
            Else
                lblResult.ForeColor = Color.Red
                lblResult.Text = "Invalid username or password."
            End If

        Catch ex As ApplicationException
            lblResult.ForeColor = Color.Red
            lblResult.Text = ex.Message

        End Try

    End Sub

End Class