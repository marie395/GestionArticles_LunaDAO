# GestionArticles_LunaDAO

Application Windows Forms (VB.NET) de gestion des articles, réalisée avec l'architecture **Luna DAO** sur une base **SQL Server**.

L'objectif du projet n'est pas seulement d'obtenir une interface qui fonctionne : il s'agit de comprendre et d'appliquer la séparation entre la représentation des données, l'accès aux données, les règles métier et l'interface utilisateur.

> **Principe fondamental :** aucun accès direct à SQL Server depuis les boutons du formulaire.

---

## 1. Environnement

| Élément | Valeur |
|---|---|
| IDE | Visual Studio |
| Langage | Visual Basic .NET |
| Interface | Windows Forms |
| .NET Framework | 4.7.2 (voir la justification en section 8) |
| SGBD | Microsoft SQL Server (Express) |
| Générateur de code | **Luna 3.4.0.0** (auteur : Diego Lunadei) |

---

## 2. Organisation du projet

```
GestionArticles_LunaDAO
├── Base
│   ├── LunaBaseClasses.vb
│   └── LunaModule.vb
├── DAO
│   └── ArticleDAO.vb
├── Manager
│   └── Article.vb
├── Formulaires
│   └── FrmArticle.vb
├── App.config
└── creation_bdd.sql
```

### Répertoire `Base` : le socle technique Luna
Contient le code de base généré par Luna, commun à toutes les tables.

- `LunaBaseClasses.vb` regroupe les classes de base :
  - `LunaContext` : ouverture et fermeture de la connexion, gestion des transactions ;
  - `LunaBaseClassEntity` : classe mère des objets métier (propriété `IsChanged`) ;
  - `LunaBaseClassDAO(Of T)` : classe mère de tous les DAO (`Read`, `Save`, `Delete`, `Find`, `GetAll`) ;
  - `LunaSearchParameter` : description d'un critère de recherche.
- `LunaModule.vb` conserve la connexion et la transaction courantes.

### Répertoire `DAO` : l'accès aux données
`ArticleDAO.vb` est la **seule** couche qui parle à SQL Server. Elle contient :
- la classe `Article` (partie générée) : une propriété par champ de la table ;
- la classe `ArticleDAO`, qui hérite de `LunaBaseClassDAO(Of Article)` :

| Besoin | Méthode | SQL produit |
|---|---|---|
| Enregistrer ou modifier | `Save` | `INSERT` si `ID = 0`, sinon `UPDATE` |
| Rechercher par identifiant | `Read(Id)` | `SELECT ... WHERE ID = ...` |
| Lister | `GetAll(OrderBy)` | `SELECT ... FROM Article` |
| Filtrer | `Find(paramètres)` | `SELECT ... WHERE ...` |
| Supprimer | `Delete(Id)` | `DELETE ... WHERE ID = ...` |

### Répertoire `Manager` : la logique métier
`Article.vb` reçoit les demandes du formulaire, **vérifie les données**, appelle `ArticleDAO` et renvoie le résultat. Il centralise les règles de gestion :
- le code est obligatoire (50 caractères maximum) ;
- la désignation est obligatoire (150 caractères maximum) ;
- le prix doit être supérieur ou égal à zéro ;
- le code d'un article doit être unique (contrôle avec `Find` et `LunaSearchParameter`) ;
- la date de création est renseignée automatiquement à l'ajout.

Les erreurs sont transformées en messages compréhensibles pour l'utilisateur.

### Répertoire `Formulaires` : l'interface
`FrmArticle.vb` affiche les données et recueille la saisie. Il ne contient **ni SQL ni connexion** : il appelle uniquement le Manager. Il effectue aussi un premier contrôle de saisie (champs obligatoires), qui complète celui du Manager.

---

## 3. Circuit de communication

```
Interface Windows Forms  →  Manager  →  DAO  →  Luna  →  SQL Server
      (FrmArticle)         (Article)  (ArticleDAO)  (classes de base)
```

Exemple : **ajout d'un article**
1. L'utilisateur saisit le code, la désignation et le prix, puis clique sur **Ajouter**.
2. Le formulaire contrôle les champs obligatoires et appelle `Article.Ajouter(...)`.
3. Le Manager valide les données, vérifie l'unicité du code, crée l'objet `Article` et renseigne la date de création.
4. Le Manager appelle `ArticleDAO.Save`. Comme l'ID vaut 0, le DAO construit un `INSERT` avec des paramètres.
5. SQL Server enregistre la ligne et le DAO récupère l'ID généré (`select @@identity`).
6. Le résultat remonte jusqu'au formulaire, qui affiche une confirmation et actualise la liste.

Les autres opérations suivent le même chemin : **modification** (`Read` puis `Save` avec `ID > 0` : `UPDATE`), **suppression** (`Delete`), **consultation** (`GetAll` pour la liste, `Read` pour un article).

---

## 4. Fonctionnement de Luna dans le projet

Luna est un **générateur de code** : il lit la structure de la base (tables, champs, types, clé primaire) et produit le code VB.NET qui représente chaque table par un objet et qui génère les instructions SQL. Il n'intervient plus pendant l'exécution : ce sont les classes générées qui travaillent.

- **Représentation d'un objet** : une ligne de `ARTICLE` devient un objet `Article` (classe héritant de `LunaBaseClassEntity`). Chaque champ est une propriété. Dès qu'une valeur change, `IsChanged` passe à `True`.
- **Décision INSERT / UPDATE** : `Save` n'écrit rien si `IsChanged` est faux ; sinon, `ID = 0` donne un `INSERT` et `ID > 0` un `UPDATE`.
- **Connexion** : `ArticleDAO` ouvre une connexion à sa création et la referme à sa libération (`Using ... End Using`).

Procédure de génération : Luna, étape 1 (SQL Server, base `GESTION_ARTICLES`, Load DB) ; étape 2 (cocher la table `Article`, langage VB.NET, Create Code) ; étape 3 (récupération des fichiers).

---

## 5. Installation et lancement

1. **Créer la base de données** : ouvrir `creation_bdd.sql` dans SQL Server Management Studio et l'exécuter (F5).
2. **Configurer la connexion** : dans `App.config`, adapter si besoin la chaîne `GestionArticles` (serveur, base).
3. Ouvrir `GestionArticles_LunaDAO.sln` dans Visual Studio.
4. Compiler (Ctrl+Maj+B) puis lancer (F5).

---

## 6. Base de données

| Champ | Type | Contrainte |
|---|---|---|
| ID | INT IDENTITY(1,1) | Clé primaire |
| CODE | VARCHAR(50) | Obligatoire |
| DESIGNATION | VARCHAR(150) | Obligatoire |
| PRIX | DECIMAL(18,2) | Supérieur ou égal à 0 |
| DATE_CREATION | DATETIME | Valeur par défaut : `GETDATE()` |

---

## 7. Nomenclature des fichiers du répertoire `Base`

Le cahier des charges cite `LunaBase.vb` et `LunaProduit.vb`. Avec **Luna 3.4.0.0**, les fichiers générés portent des noms imposés par l'outil :

| Cahier des charges | Fichier du projet | Contenu |
|---|---|---|
| `LunaBase.vb` (classe de base Luna) | `LunaBaseClasses.vb` | `LunaBaseClass`, `LunaBaseClassEntity`, `LunaBaseClassDAO(Of T)`, `LunaContext`, `LunaSearchParameter` |
| (connexion et transaction) | `LunaModule.vb` | Variables de connexion et de transaction |
| `LunaProduit.vb` (représentation de l'objet) | partie `Article` de `ArticleDAO.vb` | Classe `Article` : une propriété par champ |

Les noms sont ceux générés par Luna ; ils n'ont pas été modifiés pour ne pas s'éloigner du code produit par l'outil.

---

## 8. Version du .NET Framework

Le cahier des charges indique le .NET Framework 3.5 « sous réserve de compatibilité avec Luna ». Le projet cible le **.NET Framework 4.7.2**, car c'est la version proposée par défaut par la version de Visual Studio utilisée. Le code généré par Luna 3.4.0.0 fonctionne sans modification sur cette version, et aucun problème de compatibilité n'a été rencontré. Le passage au 3.5 n'a pas été testé.

---

## 9. Captures d'écran



---

## Crédits

Le code des fichiers `LunaBaseClasses.vb`, `LunaModule.vb` et des parties générées de `ArticleDAO.vb` provient de **Luna 3.4.0.0**, auteur Diego Lunadei (http://www.diegolunadei.it).
