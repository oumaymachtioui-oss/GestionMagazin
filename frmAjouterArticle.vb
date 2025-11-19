Public Class frmAjouterArticle
    Private Sub label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim A As article

        If ValiderArticle(A) Then
            ajouterArticle(A)
        End If
    End Sub
    Function ValiderArticle(ByRef A As article) As Boolean
        Dim code, qte As Integer
        Dim prix As Double
        Dim valide As Boolean = True

        ErrorProvider1.Clear()
        If Not Integer.TryParse(txtCode.Text, code) Then
            ErrorProvider1.SetError(txtCode, "le code doit etre un nombre entier.")
            valide = False
        Else
            A.code = code

        End If

        If String.IsNullOrWhiteSpace(txtDesignation.Text) Then
            ErrorProvider1.SetError(txtDesignation, " la designation est obligatoire.")
            valide = False
        Else
            A.designation = txtDesignation.Text.Trim()
        End If
    End Function
End Class
