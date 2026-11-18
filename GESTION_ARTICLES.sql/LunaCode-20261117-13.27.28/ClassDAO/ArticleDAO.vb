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

Protected _ID as integer = 0 

<XmlElementAttribute("ID")> _
Public property ID() as integer
Get
	Return _ID
End Get
Set (byval value as integer)
	If _ID <> value Then
	IsChanged = True
	_ID= value
	End If
End Set
End property 

Protected _CODE as string = "" 

<XmlElementAttribute("CODE")> _
Public property CODE() as string
Get
	Return _CODE
End Get
Set (byval value as string)
	If _CODE <> value Then
	IsChanged = True
	_CODE= value
	End If
End Set
End property 

Protected _DESIGNATION as string = "" 

<XmlElementAttribute("DESIGNATION")> _
Public property DESIGNATION() as string
Get
	Return _DESIGNATION
End Get
Set (byval value as string)
	If _DESIGNATION <> value Then
	IsChanged = True
	_DESIGNATION= value
	End If
End Set
End property 

Protected _PRIX as decimal = 0 

<XmlElementAttribute("PRIX")> _
Public property PRIX() as decimal
Get
	Return _PRIX
End Get
Set (byval value as decimal)
	If _PRIX <> value Then
	IsChanged = True
	_PRIX= value
	End If
End Set
End property 

Protected _DATE_CREATION as datetime = Nothing 

<XmlElementAttribute("DATE_CREATION")> _
Public property DATE_CREATION() as datetime
Get
	Return _DATE_CREATION
End Get
Set (byval value as datetime)
	If _DATE_CREATION <> value Then
	IsChanged = True
	_DATE_CREATION= value
	End If
End Set
End property 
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
''' <returns>
'''
''' </returns>
Public Sub New()
	MyBase.New()
End Sub

''' <summary>
'''New() create an istance of this class and specify a DB connection
''' </summary>
''' <returns>
'''
''' </returns>
Public Sub New(ByVal Connection As Data.SqlClient.SqlConnection)
	MyBase.New(Connection)
End Sub

''' <summary>
'''New() create an istance of this class and specify a DB connectionstring
''' </summary>
''' <returns>
'''
''' </returns>
Public Sub New(ByVal ConnectionString As string)
	MyBase.New(ConnectionString)
End Sub

''' <summary>
'''Read from DB table Article
''' </summary>
''' <returns>
'''Return an Article object
''' </returns>
Public Overrides Function Read(Id as integer) as Article
Dim cls as new Article

Try
Dim myCommand As SqlCommand = _cn.CreateCommand()
myCommand.CommandText = "SELECT * FROM Article where ID = " & Id
If Not DbTransaction Is Nothing Then myCommand.Transaction = DbTransaction
Dim myReader As SqlDataReader = myCommand.ExecuteReader()
myReader.Read()
if myReader.HasRows then
	cls.ID= myReader("ID")
	cls.CODE= myReader("CODE")
	cls.DESIGNATION= myReader("DESIGNATION")
	cls.PRIX= myReader("PRIX")
	cls.DATE_CREATION= myReader("DATE_CREATION")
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
Public Overrides Function Save(byRef cls as Article) as Integer

Dim Ris as integer=0 'in Ris return Insert Id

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
		End if
		DbCommand.CommandText = sql
		Dim NomePar as string = string.empty
		Dim ValuePar as string = string.empty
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
		if cls.DATE_CREATION <> Date.Minvalue then
			ValuePar = cls.DATE_CREATION
		else
			ValuePar = "null"
		end if
		DbCommand.Parameters.AddWithValue(NomePar, ValuePar)
		DbCommand.ExecuteNonQuery()

		 If cls.ID=0 Then
			Dim IdInserito as integer = 0
			Sql = "select @@identity"
			DbCommand.CommandText = Sql
			Idinserito = DbCommand.ExecuteScalar()
			cls.ID = Idinserito
			Ris  = Idinserito
		else
			Ris  =  cls.ID
		End If

		DbCommand.Dispose()

	Catch ex As Exception
		ManageError(ex)
	End Try
else
	Ris  =  cls.ID
End If

Return Ris
End Function

Private Sub DestroyPermanently(Id as integer) 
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
''' <returns>
'''
''' </returns>
Public Overrides Sub Delete(Id as integer) 

DestroyPermanently (Id)

End Sub

''' <summary>
'''Delete from DB table Article. Accept object to delete and optional a List to remove the object from.
''' </summary>
''' <returns>
'''
''' </returns>
Public Overrides Sub Delete(byref obj as Article, Optional ByRef ListaObj as List (of Article) = Nothing)

DestroyPermanently (obj.ID)
If Not ListaObj Is Nothing Then ListaObj.Remove(obj)

End Sub

Public Overloads Function Find(ByVal OrderBy As String, ByVal ParamArray Parameter() As LUNA.LunaSearchParameter) as iEnumerable(Of Article)
Return FindReal(OrderBy, Parameter)
End Function

Public Overrides Function Find(ByVal ParamArray Parameter() As LUNA.LunaSearchParameter) as iEnumerable(Of Article)
Return FindReal("", Parameter)
End Function

Private Function FindReal(ByVal OrderBy As String, ByVal ParamArray Parameter() As LUNA.LunaSearchParameter) as iEnumerable(Of Article)
Dim Ls As New List(Of Article)
Try

Dim sql As String = "
sql ="SELECT ID," & _
	"CODE," & _
	"DESIGNATION," & _
	"PRIX," & _
	"DATE_CREATION"
sql &=" from Article" 
For Each Par As LUNA.LunaSearchParameter In Parameter
	If Not Par Is Nothing Then
		If Sql.IndexOf("WHERE") = -1 Then Sql &= " WHERE " Else Sql &=  " " & Par.LogicOperatorStr & " "
		Sql &= Par.FieldName & " " & Par.SqlOperator & " " & Ap(Par.Value)
	End if
Next

If OrderBy.Length Then Sql &= " ORDER BY " & OrderBy

Ls = GetData(Sql)

Catch ex As Exception
	ManageError(ex)
End Try
Return Ls
End Function

Public Overrides Function GetAll(Optional OrderByField as string = "", Optional ByVal AddEmptyItem As Boolean = False) as iEnumerable(Of Article)
Dim Ls As New List(Of Article)
Try

Dim sql As String = "
sql ="SELECT ID," & _
	"CODE," & _
	"DESIGNATION," & _
	"PRIX," & _
	"DATE_CREATION"
sql &=" from Article" 
If OrderByField.Length Then
	Sql &= " ORDER BY " & OrderByField
End If

Ls = GetData(Sql,AddEmptyItem)

Catch ex As Exception
	ManageError(ex)
End Try
Return Ls
End Function
Private Function GetData(sql as string, Optional ByVal AddEmptyItem As Boolean = False) as iEnumerable(Of Article)
Dim Ls As New List(Of Article)
Try
Dim myCommand As SqlCommand = _cn.CreateCommand()
myCommand.CommandText = sql
If Not DbTransaction Is Nothing Then myCommand.Transaction = DbTransaction
Dim myReader As SqlDataReader = myCommand.ExecuteReader()
If AddEmptyItem Then Ls.Add(New  Article() With {.ID = 0 ,.CODE = "" ,.DESIGNATION = "" ,.PRIX = 0 ,.DATE_CREATION = Nothing })
while myReader.Read
	Dim classe as new Article
	if not myReader("ID") is DBNull.Value then classe.ID = myReader("ID")
	if not myReader("CODE") is DBNull.Value then classe.CODE = myReader("CODE")
	if not myReader("DESIGNATION") is DBNull.Value then classe.DESIGNATION = myReader("DESIGNATION")
	if not myReader("PRIX") is DBNull.Value then classe.PRIX = myReader("PRIX")
	if not myReader("DATE_CREATION") is DBNull.Value then classe.DATE_CREATION = myReader("DATE_CREATION")
	Ls.Add(classe)
end while
myReader.Close()
myCommand.Dispose()

Catch ex As Exception
	ManageError(ex)
End Try
Return Ls
End Function
End Class


