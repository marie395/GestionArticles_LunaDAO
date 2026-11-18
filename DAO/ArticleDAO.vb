#Region "Author"
'Class created with Luna 3.4.0.0
'Author: Diego Lunadei
'Date: 17/11/2026
#End Region

Imports System
Imports System.Xml
Imports System.Xml.Serialization
Imports System.Data
Imports System.Data.SqlClient

Partial Public Class Article
	Inherits LUNA.LunaBaseClassEntity
	'******IMPORTANT: Don't write your code here. Write your code in the Class object that use this Partial Class.
	'******So you can replace DAOClass and EntityClass without lost your code

	Public Sub New()

	End Sub

#Region "Database Field Map"

	Protected _ID As Integer = 0

	<XmlElementAttribute("ID")>
	Public Property ID() As Integer
		Get
			Return _ID
		End Get
		Set(ByVal value As Integer)
			If _ID <> value Then
				IsChanged = True
				_ID = value
			End If
		End Set
	End Property

	Protected _CODE As String = ""

	<XmlElementAttribute("CODE")>
	Public Property CODE() As String
		Get
			Return _CODE
		End Get
		Set(ByVal value As String)
			If _CODE <> value Then
				IsChanged = True
				_CODE = value
			End If
		End Set
	End Property

	Protected _DESIGNATION As String = ""

	<XmlElementAttribute("DESIGNATION")>
	Public Property DESIGNATION() As String
		Get
			Return _DESIGNATION
		End Get
		Set(ByVal value As String)
			If _DESIGNATION <> value Then
				IsChanged = True
				_DESIGNATION = value
			End If
		End Set
	End Property

	Protected _PRIX As Decimal = 0

	<XmlElementAttribute("PRIX")>
	Public Property PRIX() As Decimal
		Get
			Return _PRIX
		End Get
		Set(ByVal value As Decimal)
			If _PRIX <> value Then
				IsChanged = True
				_PRIX = value
			End If
		End Set
	End Property

	Protected _DATE_CREATION As DateTime = Nothing

	<XmlElementAttribute("DATE_CREATION")>
	Public Property DATE_CREATION() As DateTime
		Get
			Return _DATE_CREATION
		End Get
		Set(ByVal value As DateTime)
			If _DATE_CREATION <> value Then
				IsChanged = True
				_DATE_CREATION = value
			End If
		End Set
	End Property
#End Region

#Region "Method"
	''' <summary>
	'''This method read an Article from DB.
	''' </summary>
	''' <returns>
	'''Return 0 if all ok, 1 if error
	''' </returns>
	Public Overridable Function Read(Id As Integer) As Integer
		'Return 0 if all ok
		Dim Ris As Integer = 0
		Try
			Dim Mgr As New ArticleDAO
			Dim int As Article = Mgr.Read(Id)
			_ID = int.ID
			_CODE = int.CODE
			_DESIGNATION = int.DESIGNATION
			_PRIX = int.PRIX
			_DATE_CREATION = int.DATE_CREATION
		Catch ex As Exception
			ManageError(ex)
			Ris = 1
		End Try
		Return Ris
	End Function

	''' <summary>
	'''This method save an Article on DB.
	''' </summary>
	''' <returns>
	'''Return Id insert in DB if all ok, 0 if error
	''' </returns>
	Public Overridable Function Save() As Integer
		'Return the id Inserted
		Dim Ris As Integer = 0
		Try
			Dim Mgr As New ArticleDAO
			Ris = Mgr.Save(Me)
		Catch ex As Exception
			ManageError(ex)
		End Try
		Return Ris
	End Function

#End Region

#Region "Embedded Class"

#End Region

End Class

''' <summary>
'''This class manage persistency on db of Article object
''' </summary>
''' <remarks>
'''
''' </remarks>
Partial Public Class ArticleDAO
	Inherits LUNA.LunaBaseClassDAO(Of Article)

	''' <summary>
	'''New() create an istance of this class. Use default DB Connection
	''' </summary>
	Public Sub New()
		MyBase.New()
	End Sub

	''' <summary>
	'''New() create an istance of this class and specify a DB connection
	''' </summary>
	Public Sub New(ByVal Connection As Data.SqlClient.SqlConnection)
		MyBase.New(Connection)
	End Sub

	''' <summary>
	'''New() create an istance of this class and specify a DB connectionstring
	''' </summary>
	Public Sub New(ByVal ConnectionString As String)
		MyBase.New(ConnectionString)
	End Sub

	''' <summary>
	'''Read from DB table Article
	''' </summary>
	''' <returns>
	'''Return an Article object
	''' </returns>
	Public Overrides Function Read(Id As Integer) As Article
		Dim cls As New Article

		Try
			Dim myCommand As SqlCommand = _cn.CreateCommand()
			myCommand.CommandText = "SELECT * FROM Article where ID = " & Id
			If Not DbTransaction Is Nothing Then myCommand.Transaction = DbTransaction
			Dim myReader As SqlDataReader = myCommand.ExecuteReader()
			myReader.Read()
			If myReader.HasRows Then
				cls.ID = myReader("ID")
				cls.CODE = myReader("CODE")
				cls.DESIGNATION = myReader("DESIGNATION")
				cls.PRIX = myReader("PRIX")
				cls.DATE_CREATION = myReader("DATE_CREATION")
			End If
			myReader.Close()
			myCommand.Dispose()

		Catch ex As Exception
			ManageError(ex)
		End Try
		Return cls
	End Function

	''' <summary>
	'''Save on DB table Article
	''' </summary>
	''' <returns>
	'''Return ID insert in DB
	''' </returns>
	Public Overrides Function Save(ByRef cls As Article) As Integer

		Dim Ris As Integer = 0 'in Ris return Insert Id

		If cls.IsChanged Then
			Dim DbCommand As SqlCommand = New SqlCommand()
			Try
				Dim sql As String
				DbCommand.Connection = _cn
				If Not DbTransaction Is Nothing Then DbCommand.Transaction = DbTransaction
				If cls.ID = 0 Then
					sql = "INSERT INTO Article("
					sql &= "CODE,"
					sql &= "DESIGNATION,"
					sql &= "PRIX,"
					sql &= "DATE_CREATION"
					sql &= ") VALUES ("
					sql &= "@CODE,"
					sql &= "@DESIGNATION,"
					sql &= "@PRIX,"
					sql &= "@DATE_CREATION"
					sql &= ")"
				Else
					sql = "UPDATE Article SET "
					sql &= "CODE = @CODE,"
					sql &= "DESIGNATION = @DESIGNATION,"
					sql &= "PRIX = @PRIX,"
					sql &= "DATE_CREATION = @DATE_CREATION"
					sql &= " WHERE ID= " & cls.ID
				End If
				DbCommand.CommandText = sql
				Dim NomePar As String = String.Empty
				Dim ValuePar As Object = Nothing
				NomePar = "@CODE"
				ValuePar = cls.CODE
				DbCommand.Parameters.AddWithValue(NomePar, ValuePar)
				NomePar = "@DESIGNATION"
				ValuePar = cls.DESIGNATION
				DbCommand.Parameters.AddWithValue(NomePar, ValuePar)
				NomePar = "@PRIX"
				ValuePar = cls.PRIX
				DbCommand.Parameters.AddWithValue(NomePar, ValuePar)
				NomePar = "@DATE_CREATION"
				If cls.DATE_CREATION <> Date.MinValue Then
					ValuePar = cls.DATE_CREATION
				Else
					ValuePar = DBNull.Value
				End If
				DbCommand.Parameters.AddWithValue(NomePar, ValuePar)
				DbCommand.ExecuteNonQuery()

				If cls.ID = 0 Then
					Dim IdInserito As Integer = 0
					sql = "select @@identity"
					DbCommand.CommandText = sql
					IdInserito = DbCommand.ExecuteScalar()
					cls.ID = IdInserito
					Ris = IdInserito
				Else
					Ris = cls.ID
				End If

				DbCommand.Dispose()

			Catch ex As Exception
				ManageError(ex)
			End Try
		Else
			Ris = cls.ID
		End If

		Return Ris
	End Function

	Private Sub DestroyPermanently(Id As Integer)
		Try

			Dim UpdateCommand As SqlCommand = New SqlCommand()
			UpdateCommand.Connection = _cn

			'******IMPORTANT: You can use this commented instruction to make a logical delete .
			'******Replace DELETED Field with your logic deleted field name.
			'Dim Sql As String = "UPDATE Article SET DELETED=True "
			Dim Sql As String = "DELETE FROM Article"
			Sql &= " Where ID = " & Id

			UpdateCommand.CommandText = Sql
			If Not DbTransaction Is Nothing Then UpdateCommand.Transaction = DbTransaction
			UpdateCommand.ExecuteNonQuery()
			UpdateCommand.Dispose()
		Catch ex As Exception
			ManageError(ex)
		End Try
	End Sub

	''' <summary>
	'''Delete from DB table Article. Accept id of object to delete.
	''' </summary>
	Public Overrides Sub Delete(Id As Integer)

		DestroyPermanently(Id)

	End Sub

	''' <summary>
	'''Delete from DB table Article. Accept object to delete and optional a List to remove the object from.
	''' </summary>
	Public Overrides Sub Delete(ByRef obj As Article, Optional ByRef ListaObj As List(Of Article) = Nothing)

		DestroyPermanently(obj.ID)
		If Not ListaObj Is Nothing Then ListaObj.Remove(obj)

	End Sub

	Public Overloads Function Find(ByVal OrderBy As String, ByVal ParamArray Parameter() As LUNA.LunaSearchParameter) As IEnumerable(Of Article)
		Return FindReal(OrderBy, Parameter)
	End Function

	Public Overrides Function Find(ByVal ParamArray Parameter() As LUNA.LunaSearchParameter) As IEnumerable(Of Article)
		Return FindReal("", Parameter)
	End Function

	Private Function FindReal(ByVal OrderBy As String, ByVal ParamArray Parameter() As LUNA.LunaSearchParameter) As IEnumerable(Of Article)
		Dim Ls As New List(Of Article)
		Try

			Dim sql As String = ""
			sql = "SELECT ID," &
				"CODE," &
				"DESIGNATION," &
				"PRIX," &
				"DATE_CREATION"
			sql &= " from Article"
			For Each Par As LUNA.LunaSearchParameter In Parameter
				If Not Par Is Nothing Then
					If sql.IndexOf("WHERE") = -1 Then sql &= " WHERE " Else sql &= " " & Par.LogicOperatorStr & " "
					sql &= Par.FieldName & " " & Par.SqlOperator & " " & Ap(Par.Value)
				End If
			Next

			If OrderBy.Length Then sql &= " ORDER BY " & OrderBy

			Ls = GetData(sql)

		Catch ex As Exception
			ManageError(ex)
		End Try
		Return Ls
	End Function

	Public Overrides Function GetAll(Optional OrderByField As String = "", Optional ByVal AddEmptyItem As Boolean = False) As IEnumerable(Of Article)
		Dim Ls As New List(Of Article)
		Try

			Dim sql As String = ""
			sql = "SELECT ID," &
				"CODE," &
				"DESIGNATION," &
				"PRIX," &
				"DATE_CREATION"
			sql &= " from Article"
			If OrderByField.Length Then
				sql &= " ORDER BY " & OrderByField
			End If

			Ls = GetData(sql, AddEmptyItem)

		Catch ex As Exception
			ManageError(ex)
		End Try
		Return Ls
	End Function
	Private Function GetData(sql As String, Optional ByVal AddEmptyItem As Boolean = False) As IEnumerable(Of Article)
		Dim Ls As New List(Of Article)
		Try
			Dim myCommand As SqlCommand = _cn.CreateCommand()
			myCommand.CommandText = sql
			If Not DbTransaction Is Nothing Then myCommand.Transaction = DbTransaction
			Dim myReader As SqlDataReader = myCommand.ExecuteReader()
			If AddEmptyItem Then Ls.Add(New Article() With {.ID = 0, .CODE = "", .DESIGNATION = "", .PRIX = 0, .DATE_CREATION = Nothing})
			While myReader.Read
				Dim classe As New Article
				If Not myReader("ID") Is DBNull.Value Then classe.ID = myReader("ID")
				If Not myReader("CODE") Is DBNull.Value Then classe.CODE = myReader("CODE")
				If Not myReader("DESIGNATION") Is DBNull.Value Then classe.DESIGNATION = myReader("DESIGNATION")
				If Not myReader("PRIX") Is DBNull.Value Then classe.PRIX = myReader("PRIX")
				If Not myReader("DATE_CREATION") Is DBNull.Value Then classe.DATE_CREATION = myReader("DATE_CREATION")
				Ls.Add(classe)
			End While
			myReader.Close()
			myCommand.Dispose()

		Catch ex As Exception
			ManageError(ex)
		End Try
		Return Ls
	End Function
End Class