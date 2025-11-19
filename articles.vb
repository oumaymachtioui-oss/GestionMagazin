Imports System.Linq.Expressions

Module Articles
    Public Structure article
        Dim code As Integer
        Dim qte As Integer
        Dim designation As String
        Dim prix As Double
    End Structure
    Public Listearticles As New List(Of article)
    Public Sub ajouterArticle(A As article)
        Dim x As Integer = existe(A)
        If x >= 0 Then
            Dim temp As article = Listearticles(x)
            temp.qte += A.qte
            temp.prix = A.prix
            Listearticles(x) = temp
        Else
            Listearticles.Add(A)
        End If
    End Sub
    Private Function existe(A As article) As Integer
        Dim p As Integer = -1
        For i As Integer = 0 To Listearticles.Count - 1
            If Listearticles(i).code = A.code Then
                p = i
            End If
        Next
        Return p
    End Function

End Module

Module programme
    Sub main()
        Dim a As Articles.article
        Dim n As Integer = 5
        For i As Integer = 1 To n
            Console.WriteLine("Article " & i)
            Console.Write("Code: ")
            a.code = Convert.ToInt32(Console.ReadLine())
            Console.Write("Désignation: ")
            a.designation = Console.ReadLine()
            Console.Write("Prix: ")
            a.prix = Convert.ToDouble(Console.ReadLine())
            Console.Write("Quantité: ")
            a.qte = Convert.ToInt32(Console.ReadLine())
            Articles.ajouterArticle(a)
            Console.WriteLine()
        Next
        Dim valeurTotale As Double = 0
        For Each art In Articles.Listearticles
            valeurTotale += art.prix * art.qte
        Next
        Console.WriteLine("Valeur totale du stock: " & valeurTotale)
        Dim plusCher As Articles.article = Articles.Listearticles(0)
        For Each art In Articles.Listearticles
            If art.prix > plusCher.prix Then
                plusCher = art
            End If
        Next
        Console.WriteLine(vbCrLf & "Article le plus cher :")
        Console.WriteLine("Code: " & plusCher.code)
        Console.WriteLine("Désignation: " & plusCher.designation)
        Console.WriteLine("Prix: " & plusCher.prix)
        Console.WriteLine("Quantité: " & plusCher.qte)

        Console.ReadLine()
    End Sub
End Module

