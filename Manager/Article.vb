'#Region "Author"
'Class created with Luna 3.4.0.0
'Author: Diego Lunadei
'Date: 17/11/2026
'#End Region

'' <summary>
''Entity Class for table Article
'' </summary>
'' <remarks>
''Write your custom method and property here
'' </remarks>
'Public Class Article

#Region "Logic Field"

#End Region

#Region "Method"

#End Region

'End Class

'' <summary>
''DAO Class for table Article
'' </summary>
'' <remarks>
''Write your DATABASE custom method here
'' </remarks>
'Public Class ArticleDAO

'End Class


''' <summary>
''' MANAGER - Logique métier des articles.
''' Reçoit les demandes du formulaire, vérifie les données,
''' appelle ArticleDAO (Luna) et renvoie le résultat au formulaire.
''' Les propriétés (ID, CODE, DESIGNATION, PRIX, DATE_CREATION) sont
''' dans la partie générée par Luna (ArticleDAO.vb).
''' </summary>
Partial Public Class Article

#Region "Règles de gestion"

    Private Const LONGUEUR_CODE As Integer = 50
    Private Const LONGUEUR_DESIGNATION As Integer = 150

    ''' <summary>Vérifie la cohérence des informations. Lève une exception avec un message clair si une règle n'est pas respectée.</summary>
    Public Shared Sub Valider(ByVal pCode As String, ByVal pDesignation As String, ByVal pPrix As Decimal)
        If pCode Is Nothing OrElse pCode.Trim().Length = 0 Then
            Throw New ApplicationException("Le code de l'article est obligatoire.")
        End If
        If pCode.Trim().Length > LONGUEUR_CODE Then
            Throw New ApplicationException("Le code ne doit pas dépasser " & LONGUEUR_CODE & " caractères.")
        End If
        If pDesignation Is Nothing OrElse pDesignation.Trim().Length = 0 Then
            Throw New ApplicationException("La désignation de l'article est obligatoire.")
        End If
        If pDesignation.Trim().Length > LONGUEUR_DESIGNATION Then
            Throw New ApplicationException("La désignation ne doit pas dépasser " & LONGUEUR_DESIGNATION & " caractères.")
        End If
        If pPrix < 0 Then
            Throw New ApplicationException("Le prix doit être supérieur ou égal à zéro.")
        End If
    End Sub

    ''' <summary>Règle : un code d'article doit être unique. Utilise Find de Luna avec un LunaSearchParameter.</summary>
    Private Shared Sub VerifierCodeUnique(ByVal dao As ArticleDAO, ByVal pCode As String, ByVal pIdCourant As Integer)
        Dim trouves As IEnumerable(Of Article) = dao.Find(New LUNA.LunaSearchParameter("CODE", pCode.Trim(), "="))
        For Each a As Article In trouves
            If a.ID <> pIdCourant Then
                Throw New ApplicationException("Le code '" & pCode.Trim() & "' existe déjà.")
            End If
        Next
    End Sub

#End Region

#Region "Opérations appelées par le formulaire"

    ''' <summary>Retourne la liste de tous les articles.</summary>
    Public Shared Function Lister() As List(Of Article)
        Try
            Using dao As New ArticleDAO
                Return New List(Of Article)(dao.GetAll("ID"))
            End Using
        Catch ex As Exception
            Throw New ApplicationException("Impossible de charger la liste des articles : " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>Recherche un article par son identifiant. Retourne Nothing s'il n'existe pas.</summary>
    Public Shared Function Rechercher(ByVal pId As Integer) As Article
        Try
            Using dao As New ArticleDAO
                Dim a As Article = dao.Read(pId)
                If a.ID = 0 Then Return Nothing
                Return a
            End Using
        Catch ex As Exception
            Throw New ApplicationException("Impossible de rechercher l'article : " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>Ajoute un article. Retourne l'ID créé.</summary>
    Public Shared Function Ajouter(ByVal pCode As String, ByVal pDesignation As String, ByVal pPrix As Decimal) As Integer
        Valider(pCode, pDesignation, pPrix)
        Try
            Using dao As New ArticleDAO
                VerifierCodeUnique(dao, pCode, 0)

                Dim a As New Article
                a.CODE = pCode.Trim()
                a.DESIGNATION = pDesignation.Trim()
                a.PRIX = pPrix
                a.DATE_CREATION = DateTime.Now   ' date automatique à la création

                Dim id As Integer = dao.Save(a)  ' ID = 0 -> INSERT
                If id = 0 Then Throw New ApplicationException("L'article n'a pas été enregistré.")
                Return id
            End Using
        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException("Erreur lors de l'ajout : " & ex.Message, ex)
        End Try
    End Function

    ''' <summary>Modifie un article existant.</summary>
    Public Shared Sub Modifier(ByVal pId As Integer, ByVal pCode As String, ByVal pDesignation As String, ByVal pPrix As Decimal)
        If pId <= 0 Then Throw New ApplicationException("Aucun article sélectionné.")
        Valider(pCode, pDesignation, pPrix)
        Try
            Using dao As New ArticleDAO
                Dim a As Article = dao.Read(pId)
                If a.ID = 0 Then Throw New ApplicationException("Cet article n'existe plus.")

                VerifierCodeUnique(dao, pCode, pId)

                a.CODE = pCode.Trim()
                a.DESIGNATION = pDesignation.Trim()
                a.PRIX = pPrix
                a.IsChanged = True               ' ID <> 0 -> UPDATE
                dao.Save(a)
            End Using
        Catch ex As ApplicationException
            Throw
        Catch ex As Exception
            Throw New ApplicationException("Erreur lors de la modification : " & ex.Message, ex)
        End Try
    End Sub

    ''' <summary>Supprime un article.</summary>
    Public Shared Sub Supprimer(ByVal pId As Integer)
        If pId <= 0 Then Throw New ApplicationException("Aucun article sélectionné.")
        Try
            Using dao As New ArticleDAO
                dao.Delete(pId)
            End Using
        Catch ex As Exception
            Throw New ApplicationException("Erreur lors de la suppression : " & ex.Message, ex)
        End Try
    End Sub

#End Region

End Class