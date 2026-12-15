Imports System.Globalization

''' <summary>
''' FORMULAIRE - Interface uniquement.
''' Ne communique qu'avec le Manager (classe Article) : aucun SQL, aucune connexion ici.
''' Les contrôles sont créés par code dans ConstruireInterface().
''' </summary>
Public Class FrmArticle

    Private txtId As TextBox
    Private txtCode As TextBox
    Private txtDesignation As TextBox
    Private txtPrix As TextBox
    Private txtDate As TextBox
    Private WithEvents btnNouveau As Button
    Private WithEvents btnAjouter As Button
    Private WithEvents btnModifier As Button
    Private WithEvents btnSupprimer As Button
    Private WithEvents btnActualiser As Button
    Private WithEvents btnFermer As Button
    Private WithEvents dgvArticles As DataGridView

#Region "Construction de l'interface"

    Private Sub ConstruireInterface()
        Me.Text = "Gestion des articles"
        Me.ClientSize = New Size(810, 540)
        Me.MinimumSize = New Size(826, 579)
        Me.StartPosition = FormStartPosition.CenterScreen

        Etiquette("ID", 20)
        Etiquette("Code", 55)
        Etiquette("Désignation", 90)
        Etiquette("Prix", 125)
        Etiquette("Date de création", 160)

        txtId = Champ(17, True)
        txtCode = Champ(52, False)
        txtDesignation = Champ(87, False)
        txtPrix = Champ(122, False)
        txtDate = Champ(157, True)

        btnNouveau = Bouton("Nouveau", 20)
        btnAjouter = Bouton("Ajouter", 150)
        btnModifier = Bouton("Modifier", 280)
        btnSupprimer = Bouton("Supprimer", 410)
        btnActualiser = Bouton("Actualiser", 540)
        btnFermer = Bouton("Fermer", 670)

        dgvArticles = New DataGridView
        dgvArticles.Location = New Point(20, 260)
        dgvArticles.Size = New Size(770, 260)
        dgvArticles.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Me.Controls.Add(dgvArticles)
    End Sub

    Private Sub Etiquette(ByVal texte As String, ByVal y As Integer)
        Dim l As New Label
        l.Text = texte
        l.AutoSize = True
        l.Location = New Point(20, y)
        Me.Controls.Add(l)
    End Sub

    Private Function Champ(ByVal y As Integer, ByVal lectureSeule As Boolean) As TextBox
        Dim t As New TextBox
        t.Location = New Point(150, y)
        t.Size = New Size(300, 25)
        t.ReadOnly = lectureSeule
        t.TabStop = Not lectureSeule
        Me.Controls.Add(t)
        Return t
    End Function

    Private Function Bouton(ByVal texte As String, ByVal x As Integer) As Button
        Dim b As New Button
        b.Text = texte
        b.Location = New Point(x, 205)
        b.Size = New Size(120, 34)
        Me.Controls.Add(b)
        Return b
    End Function

#End Region

#Region "Chargement"

    Private Sub FrmArticle_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        ConstruireInterface()
        ConfigurerGrille()
        ChargerListe()
        NouvelArticle()
    End Sub

    Private Sub ConfigurerGrille()
        dgvArticles.AutoGenerateColumns = False
        dgvArticles.AllowUserToAddRows = False
        dgvArticles.AllowUserToDeleteRows = False
        dgvArticles.ReadOnly = True
        dgvArticles.MultiSelect = False
        dgvArticles.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvArticles.RowHeadersVisible = False
        dgvArticles.Columns.Clear()

        AjouterColonne("ID", "ID", 60, Nothing)
        AjouterColonne("CODE", "Code", 120, Nothing)
        AjouterColonne("DESIGNATION", "Désignation", 250, Nothing)
        AjouterColonne("PRIX", "Prix", 100, "N2")
        AjouterColonne("DATE_CREATION", "Date de création", 150, "dd/MM/yyyy HH:mm")
    End Sub

    Private Sub AjouterColonne(ByVal propriete As String, ByVal titre As String, ByVal largeur As Integer, ByVal format As String)
        Dim col As New DataGridViewTextBoxColumn
        col.DataPropertyName = propriete
        col.HeaderText = titre
        col.Width = largeur
        If format IsNot Nothing Then col.DefaultCellStyle.Format = format
        dgvArticles.Columns.Add(col)
    End Sub

    Private Sub ChargerListe()
        Try
            dgvArticles.DataSource = Nothing
            dgvArticles.DataSource = Article.Lister()
            dgvArticles.ClearSelection()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "Gestion des champs"

    Private Sub NouvelArticle()
        txtId.Text = ""
        txtCode.Text = ""
        txtDesignation.Text = ""
        txtPrix.Text = ""
        txtDate.Text = ""
        dgvArticles.ClearSelection()
        MettreAJourBoutons()
        txtCode.Focus()
    End Sub

    Private Sub AfficherArticle(ByVal a As Article)
        txtId.Text = a.ID.ToString()
        txtCode.Text = a.CODE
        txtDesignation.Text = a.DESIGNATION
        txtPrix.Text = a.PRIX.ToString("N2")
        txtDate.Text = a.DATE_CREATION.ToString("dd/MM/yyyy HH:mm")
        MettreAJourBoutons()
    End Sub

    ''' <summary>Ajouter n'est possible qu'en mode "nouveau" ; Modifier et Supprimer qu'avec un article sélectionné.</summary>
    Private Sub MettreAJourBoutons()
        Dim selectionne As Boolean = (txtId.Text.Length > 0)
        btnAjouter.Enabled = Not selectionne
        btnModifier.Enabled = selectionne
        btnSupprimer.Enabled = selectionne
    End Sub

    ''' <summary>
    ''' Contrôle de saisie côté interface (complète la validation du Manager, qui reste la référence).
    ''' Vérifie dans l'ordre : code, désignation, prix. Affiche un message explicite et place le curseur
    ''' sur le premier champ à corriger. Retourne True si tout est correct.
    ''' </summary>
    Private Function ValiderSaisie(ByRef prix As Decimal) As Boolean
        If txtCode.Text.Trim().Length = 0 Then
            Avertir("Le code de l'article est obligatoire. Veuillez le renseigner.", txtCode)
            Return False
        End If
        If txtDesignation.Text.Trim().Length = 0 Then
            Avertir("La désignation de l'article est obligatoire. Veuillez la renseigner.", txtDesignation)
            Return False
        End If
        If txtPrix.Text.Trim().Length = 0 Then
            Avertir("Le prix de l'article est obligatoire. Veuillez le renseigner.", txtPrix)
            Return False
        End If
        If Not LirePrix(prix) Then
            Avertir("Le prix saisi n'est pas un nombre valide.", txtPrix)
            Return False
        End If
        If prix < 0 Then
            Avertir("Le prix doit être supérieur ou égal à zéro.", txtPrix)
            Return False
        End If
        Return True
    End Function

    Private Sub Avertir(ByVal message As String, ByVal champ As TextBox)
        MessageBox.Show(message, "Champ à compléter", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        champ.Focus()
    End Sub

    ''' <summary>Convertit le texte du prix en nombre. Retourne False si ce n'est pas un nombre.</summary>
    Private Function LirePrix(ByRef prix As Decimal) As Boolean
        Dim texte As String = txtPrix.Text.Trim().Replace(" ", "")
        Return Decimal.TryParse(texte, NumberStyles.Number, CultureInfo.CurrentCulture, prix)
    End Function

#End Region

#Region "Événements"

    Private Sub dgvArticles_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvArticles.CellClick
        If e.RowIndex < 0 Then Return
        Dim a As Article = TryCast(dgvArticles.Rows(e.RowIndex).DataBoundItem, Article)
        If a IsNot Nothing Then AfficherArticle(a)
    End Sub

    Private Sub btnNouveau_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnNouveau.Click
        NouvelArticle()
    End Sub

    Private Sub btnAjouter_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAjouter.Click
        Dim prix As Decimal
        If Not ValiderSaisie(prix) Then Return
        Try
            Article.Ajouter(txtCode.Text, txtDesignation.Text, prix)
            MessageBox.Show("Article ajouté avec succès.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ChargerListe()
            NouvelArticle()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnModifier_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnModifier.Click
        If txtId.Text.Length = 0 Then
            MessageBox.Show("Sélectionnez d'abord un article dans la liste.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim prix As Decimal
        If Not ValiderSaisie(prix) Then Return
        Try
            Article.Modifier(Integer.Parse(txtId.Text), txtCode.Text, txtDesignation.Text, prix)
            MessageBox.Show("Article modifié avec succès.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ChargerListe()
            NouvelArticle()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnSupprimer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSupprimer.Click
        If txtId.Text.Length = 0 Then
            MessageBox.Show("Sélectionnez d'abord un article dans la liste.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim question As String = "Voulez-vous vraiment supprimer l'article '" & txtCode.Text & "' ?"
        If MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            Article.Supprimer(Integer.Parse(txtId.Text))
            MessageBox.Show("Article supprimé.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ChargerListe()
            NouvelArticle()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnActualiser_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnActualiser.Click
        ChargerListe()
    End Sub

    Private Sub btnFermer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnFermer.Click
        Me.Close()
    End Sub

#End Region

End Class