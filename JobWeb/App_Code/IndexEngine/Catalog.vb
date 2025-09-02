
Imports System.Xml.Serialization
Imports System.Collections.Specialized
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Collections

'
' http://www.dotnetbips.com/displayarticle.aspx?id=43f
' http://www.microbion.co.uk/developers/csharp/dirlist.htm

' Stripping HTML
' http://www.4guysfromrolla.com/webtech/042501-1.shtml

' Opening a file from ASP.NET
' http://aspnet.4guysfromrolla.com/articles/051802-1.aspx

' Practical parsing in Regular Expressions
' http://weblogs.asp.net/rosherove/articles/6946.aspx
Namespace JobSite.IndexEngine

    ''' <summary>Catalog of words and pages</summary>
    Public Class Catalog
        ''' <summary>Internal datastore of Words referencing Files</summary>
        Private index As System.Collections.Hashtable
        'TODO: implement collection with faster searching
        Public ReadOnly Property Length() As Integer
            Get
                Return index.Count
            End Get
        End Property
        ''' <summary>Constructor</summary>
        Public Sub New()
            index = New System.Collections.Hashtable()
        End Sub
        ''' <summary>Add a new Word/File pair to the Catalog</summary>
        Public Function Add(ByVal word As String, ByVal infile As File, ByVal position As Integer) As Boolean
            ' ### Make sure the Word object is in the index ONCE only
            If index.ContainsKey(word) Then
                Dim theword As Word = DirectCast(index(word), Word)
                ' add this file reference to the Word
                theword.Add(infile, position)
            Else
                Dim theword As New Word(word, infile, position)
                ' create a new Word object
                index.Add(word, theword)
            End If
            Return True
        End Function
        ''' <summary>Returns all the Files which contain the searchWord</summary>
        ''' <returns>Hashtable </returns>
        Public Function Search(ByVal searchWord As String) As Hashtable
            ' apply the same 'trim' as when we're building the catalog
            searchWord = searchWord.Trim("?"c, """"c, ","c, "'"c, ";"c, ":"c, _
             "."c, "("c, ")"c).ToLower()
            Dim retval As Hashtable = Nothing
            If index.ContainsKey(searchWord) Then
                ' does all the work !!!
                Dim thematch As Word = DirectCast(index(searchWord), Word)
                ' return the collection of File objects
                retval = thematch.InFiles()
            End If
            Return retval
        End Function
        ''' <summary>Debug string</summary>
        Public Overrides Function ToString() As String
            Dim wordlist As String = ""
            'foreach (object w in index.Keys) temp += ((Word)w).ToString();	// output ALL words, will take a long time
            Return vbLf & "CATALOG :: " & index.Values.Count.ToString() & " words." & vbLf & wordlist
        End Function
    End Class

    ''' <summary>Instance of a word</summary>
    Public Class Word
        ''' <summary>The cataloged word</summary>
        Public Text As String
        ''' <summary>Collection of files the word appears in</summary>
        Private fileCollection As New System.Collections.Hashtable()
        ''' <summary>Constructor with first file reference</summary>
        Public Sub New(ByVal text__1 As String, ByVal infile As File, ByVal position As Integer)
            Text = text__1
            'WordInFile thefile = new WordInFile(filename, position);
            fileCollection.Add(infile, 1)
        End Sub
        ''' <summary>Add a file referencing this word</summary>
        Public Sub Add(ByVal infile As File, ByVal position As Integer)
            If fileCollection.ContainsKey(infile) Then
                Dim wordcount As Integer = CInt(fileCollection(infile))
                'thefile.Add (position);
                fileCollection(infile) = wordcount + 1
            Else
                'WordInFile thefile = new WordInFile(filename, position);
                fileCollection.Add(infile, 1)
            End If
        End Sub
        ''' <summary>Collection of files containing this Word (Value=WordCount)</summary>
        Public Function InFiles() As Hashtable
            Return fileCollection
        End Function
        ''' <summary>Debug string</summary>
        Public Overrides Function ToString() As String
            Dim temp As String = ""
            For Each tempFile As Object In fileCollection.Values
                temp += DirectCast(tempFile, File).ToString()
            Next
            Return vbTab & "WORD :: " & Text & vbLf & vbTab & vbTab & temp & vbLf
        End Function
    End Class

End Namespace